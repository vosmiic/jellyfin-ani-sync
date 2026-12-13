using System.Text.Json;
using jellyfin_ani_sync.Configuration;
using NUnit.Framework;

namespace jellyfin_ani_sync_unit_tests;

public class UserConfigTests {
    [TestCase("""{}""")]
    [TestCase("""{"KeyPairs":null}""")]
    public void DeserializeDashboardConfiguration_InitializesMissingOrNullKeyPairs(string userConfigJson) {
        var config = JsonSerializer.Deserialize<PluginConfiguration>(
            $$"""{"UserConfig":[{{userConfigJson}}]}""");

        Assert.That(config!.UserConfig[0].KeyPairs, Is.Not.Null.And.Empty);
    }
}
