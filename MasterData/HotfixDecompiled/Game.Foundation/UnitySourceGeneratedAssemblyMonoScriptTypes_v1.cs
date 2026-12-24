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
		byte[] array = new byte[104];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.15C6F77457AD52FF75EFD4FE18CB82516976BBE5B692F37CCE6EFB6DE5447F81), 104, 133, 1650181608);
		result.FilePathsData = array;
		byte[] array2 = new byte[72];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.32C36E0A4DCE87524FB6B9F27C6679DED620B7F5406C2F36334BC5D0951973D7), 72, 199, -2051478702);
		result.TypesData = array2;
		result.TotalFiles = 2;
		result.TotalTypes = 2;
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
