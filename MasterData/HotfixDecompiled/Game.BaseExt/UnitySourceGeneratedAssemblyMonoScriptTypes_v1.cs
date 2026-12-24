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
		byte[] array = new byte[767];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.E658D300B8CF717584A07F0E64CA8C3D7AD391766A0BFA5AD8AB5DAD3BBBBB06), 767, 80, -2021868574);
		result.FilePathsData = array;
		byte[] array2 = new byte[0x39809379 ^ 964726975];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.2E68E67E8766C6D8419D24C1F6C4E845779BADFD965F01E6BBE1E54AB486A381), 966, 202, 1922402257);
		result.TypesData = array2;
		result.TotalFiles = 10;
		result.TotalTypes = 18;
		result.IsEditorOnly = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		return result;
	}
}
