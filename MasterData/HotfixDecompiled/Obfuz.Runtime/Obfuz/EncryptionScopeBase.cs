namespace Obfuz
{
	public abstract class EncryptionScopeBase : IEncryptionScope
	{
		public void ForcePreserveAOT()
		{
			EncryptionService<EncryptionScopeBase>.Encrypt(0, 0, 0);
		}
	}
}
