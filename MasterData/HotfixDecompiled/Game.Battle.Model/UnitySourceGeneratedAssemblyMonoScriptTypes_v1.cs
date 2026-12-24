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
		byte[] array = new byte[189186];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.8FC63BEA3D4B44556FE278BE01EDE1F3534BFD563DA8B1F91CC38A5D53289307), 189186, 61, -1659516903);
		result.FilePathsData = array;
		byte[] array2 = new byte[164870];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.36F6E4371260E62813074B10C9CC3709426B210D89FF8AE369D27B81E6AFD59A), 164870, 27, 1149747091);
		result.TypesData = array2;
		result.TotalFiles = 2178;
		result.TotalTypes = 4298;
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
