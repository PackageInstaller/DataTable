namespace Obfuz
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct DefaultDynamicEncryptionScope : IEncryptionScope
	{
		public void ForcePreserveAOT()
		{
			EncryptionService<DefaultDynamicEncryptionScope>.Encrypt(0, 0, 0);
		}
	}
}
