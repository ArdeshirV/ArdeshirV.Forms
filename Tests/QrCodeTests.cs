using System;
using System.Collections;
using ArdeshirV.Tools.QrCode;
using Xunit;
using Qr = ArdeshirV.Tools.QrCode.QrCode;

namespace ArdeshirV.Forms.Tests
{
    public class QrCodeTests
    {
        [Fact]
        public void EncodeText_ProducesValidQrCode()
        {
            Qr code = Qr.EncodeText("hello", Qr.Ecc.Low);
            Assert.True(code.Version >= Qr.MinVersion && code.Version <= Qr.MaxVersion);
            Assert.Equal(code.Version * 4 + 17, code.Size);
            Assert.Equal(Qr.Ecc.High, code.ErrorCorrectionLevel);
        }

        [Fact]
        public void EncodeBinary_ProducesValidQrCode()
        {
            Qr code = Qr.EncodeBinary(new byte[] { 1, 2, 3, 4 }, Qr.Ecc.High);
            Assert.True(code.Size > 0);
            Assert.Equal(Qr.Ecc.High, code.ErrorCorrectionLevel);
        }

        [Fact]
        public void EncodeSegments_ProducesValidQrCode()
        {
            var segments = QrSegment.MakeSegments("HELLO WORLD");
            Qr code = Qr.EncodeSegments(segments, Qr.Ecc.Medium);
            Assert.True(code.Size > 0);
        }

        [Fact]
        public void EncodeText_TooLongData_Throws()
        {
            string text = new string('A', 10000);
            Assert.Throws<DataTooLongException>(() => Qr.EncodeText(text, Qr.Ecc.High));
        }

        [Fact]
        public void AppendBits_ZeroLength_IsNoOp()
        {
            var bits = new BitArray(0);
            Assert.Same(bits, BitArrayExtensions.AppendBits(bits, 0, 0));
            Assert.Equal(0, bits.Length);
        }

        [Fact]
        public void AppendBits_AppendsMostSignificantBitsFirst()
        {
            var bits = new BitArray(0);
            BitArrayExtensions.AppendBits(bits, 5, 3);
            Assert.Equal(3, bits.Length);
            Assert.True(bits[0]);
            Assert.False(bits[1]);
            Assert.True(bits[2]);
        }

        [Fact]
        public void AppendBits_ValueOutOfRange_Throws()
        {
            var bits = new BitArray(0);
            Assert.Throws<ArgumentOutOfRangeException>(() => BitArrayExtensions.AppendBits(bits, 8, 3));
            Assert.Throws<ArgumentOutOfRangeException>(() => BitArrayExtensions.AppendBits(bits, 0, -1));
        }

        [Fact]
        public void AppendBits_MaxLength_UsesAllBits()
        {
            var bits = new BitArray(0);
            BitArrayExtensions.AppendBits(bits, (1U << 31) - 1, 31);
            Assert.Equal(31, bits.Length);
        }

        [Fact]
        public void AppendBits_ZeroLengthWithValue_Throws()
        {
            var bits = new BitArray(0);
            Assert.Throws<ArgumentOutOfRangeException>(() => BitArrayExtensions.AppendBits(bits, 123, 0));
        }

        [Fact]
        public void AppendBits_InvalidArgument_Throws()
        {
            var bits = new BitArray(0);
            Assert.Throws<ArgumentOutOfRangeException>(() => BitArrayExtensions.AppendBits(bits, 0, 32));
        }

        [Fact]
        public void AppendData_AppendsExistingBits()
        {
            var bits = new BitArray(0);
            var other = new BitArray(new[] { true, false, true });
            BitArrayExtensions.AppendData(bits, other);
            Assert.Equal(3, bits.Length);
            Assert.True(bits[0]);
            Assert.False(bits[1]);
            Assert.True(bits[2]);
        }
    }
}
