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
		byte[] array = new byte[20172];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.BCA340F3ED5205EF78A595F44AD2CF0C301C631831FF8D7B7241412DC9BA6507), 20172, 242, -793650147);
		result.FilePathsData = array;
		byte[] array2 = new byte[15770];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.B7800A939FC46FF9C66A881C9AC695EE93C2146AB36CC85C1186D34D44438D96), 15770, 108, -1658941268);
		result.TypesData = array2;
		result.TotalFiles = 227;
		result.TotalTypes = 321;
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
