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
		byte[] array = new byte[150167];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.BEF2D662741DB7912D572464BFA73C6C3554685ED83A464E8C5D0CE06D91FF87), 150167, 127, 1162067233);
		result.FilePathsData = array;
		byte[] array2 = new byte[89465];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.7691709794EBE7E89940EFDCB0E3CC2F8B6797B4F92B2201EEAB5F30CAC056F2), 89465, 134, 697756846);
		result.TypesData = array2;
		result.TotalFiles = 1261;
		result.TotalTypes = 1853;
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
