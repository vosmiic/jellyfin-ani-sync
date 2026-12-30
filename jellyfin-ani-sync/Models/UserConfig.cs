using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using jellyfin_ani_sync.Configuration;

namespace jellyfin_ani_sync.Models {
    public class UserConfig : UserEditableConfig {
        private List<KeyPairs> _keyPairs = new();
        private readonly object _keyPairsLock = new();

        public UserConfig() {
            // set default options here
            PlanToWatchOnly = true;
            RewatchCompleted = true;
        }

        /// <summary>
        /// ID of the user.
        /// </summary>
        public Guid UserId { get; set; }

        /// <summary>
        /// API authentication details of the user.
        /// </summary>
        public UserApiAuth[] UserApiAuth { get; set; }
        
        /// <summary>
        /// Key pair values for any data that needs to be stored but doesn't fit anywhere else.
        /// </summary>
        public List<KeyPairs> KeyPairs {
            get => _keyPairs;
            set => _keyPairs = value ?? new List<KeyPairs>();
        }

        [return: MaybeNull]
        internal string GetKeyPairValue(string key) {
            lock (_keyPairsLock) {
                return _keyPairs.Find(pair => pair.Key == key)?.Value;
            }
        }

        internal bool SetKeyPairValue(string key, string value) {
            lock (_keyPairsLock) {
                var existing = _keyPairs.FindAll(pair => pair.Key == key);
                if (existing.Count == 1 && existing[0].Value == value) {
                    return false;
                }

                _keyPairs.RemoveAll(pair => pair.Key == key);
                _keyPairs.Add(new KeyPairs { Key = key, Value = value });
                return true;
            }
        }

        public void AddUserApiAuth(UserApiAuth userApiAuth) {
            if (UserApiAuth != null) {
                var apiAuthList = UserApiAuth.ToList();
                apiAuthList.Add(userApiAuth);
                UserApiAuth = apiAuthList.ToArray();
            } else {
                UserApiAuth = new[] { userApiAuth };
            }
        }
    }

    public class UserEditableConfig {
        /// <summary>
        /// Gets or sets a value indicating whether the API should only search for shows on the users plan to watch list.
        /// </summary>
        public bool PlanToWatchOnly { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the plugin should automatically set completed shows as re-watching.
        /// </summary>
        public bool RewatchCompleted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether only media tagged jas-track (on the item, its season or its series) should be synced.
        /// </summary>
        public bool OnlyTaggedSeries { get; set; }

        public string[] LibraryToCheck { get; set; }
    }
}
