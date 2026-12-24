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
		byte[] array = new byte[220093];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.738272D96029023D9893C54CABA3000100E05241AF174069333A3949D34C9D77), 220093, 55, -117412566);
		result.FilePathsData = array;
		byte[] array2 = new byte[144279];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.E758765A711F4619CF94671FEB924BCDE1B31A2D64D064A4CE5089D1848B9301), 144279, 114, -1263055874);
		result.TypesData = array2;
		result.TotalFiles = 2437;
		result.TotalTypes = 2836;
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
