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
		byte[] array = new byte[56114];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.BD4131FDF2F47FA061BEA47AB8DE412A47F4E79CEBA1FC9C755E19CA902B8B39), 56114, 126, 2055600783);
		result.FilePathsData = array;
		byte[] array2 = new byte[35088];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.5A8EE26BF41192DEDBCF08B9AF475A4D12173809985FAD52BCCEEF51DBCD4DA3), 35088, 140, -871205339);
		result.TypesData = array2;
		result.TotalFiles = 578;
		result.TotalTypes = 693;
		result.IsEditorOnly = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		return result;
	}
}
