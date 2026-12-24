namespace Obfuz
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct DefaultStaticEncryptionScope : IEncryptionScope
	{
		public void ForcePreserveAOT()
		{
			EncryptionService<DefaultStaticEncryptionScope>.Encrypt(0, 0, 0);
		}
	}
}
