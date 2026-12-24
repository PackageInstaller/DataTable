namespace System.Security.Cryptography
{
	[TypeForwardedFrom("System.Core, Version=2.0.5.0, Culture=Neutral, PublicKeyToken=7cec85d7bea7798e")]
	public abstract class Aes : SymmetricAlgorithm
	{
		private static KeySizes[] s_legalBlockSizes = new KeySizes[1]
		{
			new KeySizes(128, 128, 0)
		};

		private static KeySizes[] s_legalKeySizes = new KeySizes[1]
		{
			new KeySizes(128, 256, 64)
		};

		protected Aes()
		{
			LegalBlockSizesValue = s_legalBlockSizes;
			LegalKeySizesValue = s_legalKeySizes;
			BlockSizeValue = 128;
			FeedbackSizeValue = 8;
			KeySizeValue = 256;
			ModeValue = CipherMode.CBC;
		}
	}
}
