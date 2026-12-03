namespace Hasher.Tests
{
    public class GenerateHashServiceTests
    {
        [Theory]
        [InlineData("cat", "d077f244def8a70e5ea758bd8352fcd8")]
        [InlineData("dog", "06d80eb0c50b49a509b49f2424e8c805")]
        [InlineData("parrot", "68238cd792d215bdfdddc7bbb6d10db4")]
        public void GenerateMD5_GeneratesCorrectHash(string input, string expected) =>
            Assert.Equal(expected, new GenerateHashService().GenerateMD5(input));

        [Fact]
        public void GenerateMD5_ThrowsOnNull() =>
            Assert.Throws<ArgumentNullException>(() => new GenerateHashService().GenerateMD5(null));
    }
}
