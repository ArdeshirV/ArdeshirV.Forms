using ArdeshirV.Tools;
using Xunit;

namespace ArdeshirV.Forms.Tests
{
    public class ExtractorTests
    {
        [Fact]
        public void ExtractFirstEmail_ReturnsFirstAddress()
        {
            Assert.Equal("support@example.com",
                Extractor.ExtractFirstEmail("Contact support@example.com or sales@example.com"));
        }

        [Fact]
        public void ExtractFirstEmail_NoAddress_ReturnsEmpty()
        {
            Assert.Equal(string.Empty, Extractor.ExtractFirstEmail("no address here"));
        }

        [Fact]
        public void ExtractFirstUrl_ReturnsFirstUrl()
        {
            Assert.Equal("https://example.com/path",
                Extractor.ExtractFirstURL("Visit https://example.com/path now"));
        }

        [Fact]
        public void ExtractFirstUrl_NoUrl_ReturnsEmpty()
        {
            Assert.Equal(string.Empty, Extractor.ExtractFirstURL("no url here"));
        }
    }
}
