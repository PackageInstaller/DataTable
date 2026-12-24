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
		byte[] array = new byte[6911];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.3B0F431DB1C4ECB26742E682A9A5A45E318BEB2E65E5319C9EB09D1596FC12D0), 6911, 76, -1969434637);
		result.FilePathsData = array;
		byte[] array2 = new byte[7935];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.38B3EF76E546CFF20288BE508B3DF543FBBBFAC670F871139F114C64D91B91C6), 7935, 148, -1597531369);
		result.TypesData = array2;
		result.TotalFiles = 93;
		result.TotalTypes = 170;
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
