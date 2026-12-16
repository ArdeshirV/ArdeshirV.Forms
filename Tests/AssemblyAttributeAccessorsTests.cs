using ArdeshirV.Tools;
using Xunit;

namespace ArdeshirV.Forms.Tests
{
    public class AssemblyAttributeAccessorsTests
    {
        [Fact]
        public void ReadsTestAssemblyMetadata()
        {
            var accessors = new AssemblyAttributeAccessors(typeof(AssemblyAttributeAccessorsTests));
            Assert.False(string.IsNullOrEmpty(accessors.AssemblyTitle));
            Assert.False(string.IsNullOrEmpty(accessors.AssemblyVersion));
        }
    }
}
