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
		byte[] array = new byte[198];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.823B382B0E772EB7A43BC8549298FB83B268AF1B0D1CFD1634CCD1C676DCD120), 198, 99, -658413058);
		result.FilePathsData = array;
		byte[] array2 = new byte[146];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.B5DEF263A71A96220B7F3A5F61A4F2AA1D2661B6C5A4FBCB50A7476BF2007C0D), 146, 35, -56709862);
		result.TypesData = array2;
		result.TotalFiles = 3;
		result.TotalTypes = 6;
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
