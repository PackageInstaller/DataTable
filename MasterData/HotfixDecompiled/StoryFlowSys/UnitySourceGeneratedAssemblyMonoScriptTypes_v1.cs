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
		byte[] array = new byte[11287];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.10C6C52243323518D1712B947501FE8A948317E14DDEBADEC0F175DE880AEB9D), 11287, 39, -954108459);
		result.FilePathsData = array;
		byte[] array2 = new byte[7657];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.37EC1D3AD99CE38155BE0DF60CEA077BB7F329DC68B2F812C7E3C055EEE29BF2), 7657, 137, -12136347);
		result.TypesData = array2;
		result.TotalFiles = 87;
		result.TotalTypes = 194;
		result.IsEditorOnly = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		return result;
	}
}
