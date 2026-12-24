[CompilerGenerated]
[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("Unity.MonoScriptGenerator.MonoScriptInfoGenerator", null)]
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		MonoScriptData result = default;
		byte[] array = new byte[19313];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.2AE4D663B5301B3561D241D69F5F66A06F2B5B1DFE7F02D1EBC5B09EEC5DB5E7), 19313, 64, 340257225);
		result.FilePathsData = array;
		byte[] array2 = new byte[16482];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.A425C557B586ED054DC794E4605D9A702FBE915A6C8EE7BCFE78FC1774431120), 16482, 244, -428831664);
		result.TypesData = array2;
		result.TotalFiles = 226;
		result.TotalTypes = 300;
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
