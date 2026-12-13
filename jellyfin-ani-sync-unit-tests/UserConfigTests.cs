using System.IO;
using System.Xml.Serialization;
using jellyfin_ani_sync.Models;
using NUnit.Framework;

namespace jellyfin_ani_sync_unit_tests;

public class UserConfigTests {
    [TestCase("")]
    [TestCase("<KeyPairs xsi:nil=\"true\" />")]
    public void Deserialize_KeyPairsIsEmpty_WhenMissingOrNil(string keyPairsXml) {
        var config = Deserialize(keyPairsXml);

        Assert.That(config.KeyPairs, Is.Empty);
    }

    [Test]
    public void Deserialize_PreservesExistingKeyPairs() {
        var config = Deserialize("""
            <KeyPairs>
                <KeyPairs><Key>KitsuUserId</Key><Value>42</Value></KeyPairs>
            </KeyPairs>
            """);

        Assert.That(config.KeyPairs, Has.Count.EqualTo(1));
        Assert.That(config.KeyPairs[0].Key, Is.EqualTo("KitsuUserId"));
        Assert.That(config.KeyPairs[0].Value, Is.EqualTo("42"));
    }

    [Test]
    public void KeyPairs_IsEmptyAfterNullAssignment() {
        var config = new UserConfig { KeyPairs = null! };

        Assert.That(config.KeyPairs, Is.Empty);
    }

    private static UserConfig Deserialize(string keyPairsXml) {
        var serializer = new XmlSerializer(typeof(UserConfig));
        using var reader = new StringReader($"""
            <UserConfig xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
                {keyPairsXml}
            </UserConfig>
            """);
        return (UserConfig)serializer.Deserialize(reader)!;
    }
}
