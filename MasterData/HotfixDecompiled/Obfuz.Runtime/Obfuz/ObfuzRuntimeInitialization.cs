namespace Obfuz
{
	public static class ObfuzRuntimeInitialization
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		public static void Initialize()
		{
			_ = EncryptionService<DefaultStaticEncryptionScope>.Encryptor;
			_ = EncryptionService<DefaultDynamicEncryptionScope>.Encryptor;
		}
	}
}
