using Soenneker.Dtos.MinMax;
using Soenneker.Tests.Unit;
using System.Collections.Generic;
using System.Linq;
using AwesomeAssertions;

namespace Soenneker.Extensions.Dictionaries.IntMinMax.Tests;

public sealed class DictionaryIntMinMaxExtensionTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void ToAverageMinMax_with_one_should_be_equal_to_max()
    {
        var minMaxDict = AutoFaker.Generate<Dictionary<int, MinMax>>();

        MinMax minMaxAvg = minMaxDict.ToAverageMinMax();

        minMaxAvg.Max.Should().Be(minMaxDict.First().Value.Max);
    }

    [Test]
    public void ToAverageMinMax_with_three_should_average()
    {
        var minMaxDict = new Dictionary<int, MinMax>
        {
            {Faker.Random.Int(), AutoFaker.Generate<MinMax>()},
            {Faker.Random.Int(), AutoFaker.Generate<MinMax>()},
            {Faker.Random.Int(), AutoFaker.Generate<MinMax>()}
        };

        decimal averageMax = 0;
        decimal averageMin = 0;

        foreach (KeyValuePair<int, MinMax> kvp in minMaxDict)
        {
            averageMax += kvp.Value.Max;
            averageMin += kvp.Value.Min;
        }

        averageMax /= 3;
        averageMin /= 3;

        MinMax minMaxAvg = minMaxDict.ToAverageMinMax();

        minMaxAvg.Max.Should().Be(averageMax);
        minMaxAvg.Min.Should().Be(averageMin);
    }

    [Test]
    public void ToAverageMinMax_empty_results_do_not_share_mutable_state()
    {
        var empty = new Dictionary<int, MinMax>();

        MinMax first = empty.ToAverageMinMax();
        first.Min = 42;
        first.Max = 84;

        MinMax second = empty.ToAverageMinMax();

        second.Should().NotBeSameAs(first);
        second.Min.Should().Be(0);
        second.Max.Should().Be(0);
    }

    [Test]
    public void Single_value_preserves_zero_sign_and_scale_after_removal()
    {
        foreach (byte scale in new byte[] { 0, 2, 28 })
        {
            decimal negativeZero = new decimal(0, 0, 0, true, scale);
            var values = new Dictionary<int, MinMax>
            {
                [0] = new MinMax { Min = 1m, Max = 2m },
                [1] = new MinMax { Min = negativeZero, Max = 1.000m }
            };
            values.Remove(0);

            MinMax result = values.ToAverageMinMax();
            decimal.GetBits(result.Min).Should().Equal(decimal.GetBits(0m + negativeZero));
            decimal.GetBits(result.Max).Should().Equal(decimal.GetBits(1.000m));
        }
    }
}
