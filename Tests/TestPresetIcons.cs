using Integra7AuralAlchemist.Models.Data;

namespace Tests;

public class PresetIconTests
{
    [TestCase("SN-A", "🪕", "Supernatural acoustic")]
    [TestCase("SN-S", "", "Supernatural synth")]
    [TestCase("SN-D", "🥁", "Supernatural drums")]
    [TestCase("PCMS", "🎹", "PCM synth")]
    [TestCase("PCMD", "🪘", "PCM drums")]
    public void Tone_type_icon_and_description_match_its_code(string toneType, string icon, string description)
    {
        var preset = Preset(toneType, "Ac.Piano");

        Assert.That(preset.ToneTypeIcon, Is.EqualTo(icon));
        Assert.That(preset.ToneTypeDescription, Is.EqualTo(description));
    }

    [Test]
    public void Every_supported_tone_type_has_a_distinct_icon()
    {
        var icons = new HashSet<string>();
        foreach (var toneType in new[] { "SN-A", "SN-D", "PCMS", "PCMD" })
        {
            var preset = Preset(toneType, "Ac.Piano");
            Assert.That(preset.ToneTypeIcon, Is.Not.Empty, $"'{toneType}' should have an icon");
            Assert.That(icons.Add(preset.ToneTypeIcon), Is.True, $"'{toneType}' shares the '{preset.ToneTypeIcon}' icon");
        }

        Assert.That(Preset("SN-S", "Ac.Piano").ToneTypeUsesEnvelopeIcon, Is.True);
    }

    [Test]
    public void Every_supported_category_has_an_icon()
    {
        var icons = new HashSet<string>();
        foreach (var category in Integra7Preset.ToneCategories)
        {
            var preset = Preset("SN-S", category);
            if (category == "Wind")
            {
                Assert.That(preset.CategoryUsesClarinetIcon, Is.True);
                Assert.That(preset.CategoryIcon, Is.Empty);
                continue;
            }

            Assert.That(preset.CategoryIcon, Is.Not.Empty, $"'{category}' should have an icon");
            Assert.That(icons.Add(preset.CategoryIcon), Is.True, $"'{category}' shares the '{preset.CategoryIcon}' icon");
        }
    }

    private static Integra7Preset Preset(string toneType, string category) =>
        new(0, "INT", toneType, "PRST", 1, "Test", 0, 0, 1, category);
}