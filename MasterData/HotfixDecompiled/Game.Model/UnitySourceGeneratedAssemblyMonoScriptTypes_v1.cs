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
		byte[] array = new byte[23164];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.BEBE26B24CBE758D7BC49CDC7F50C2C85A4D4D6577FD5ECD71831799EF0D8C40), 23164, 181, -1982711557);
		result.FilePathsData = array;
		byte[] array2 = new byte[62774];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.A53A11FC5EC4F589BBB20B988834AFADDC8CD18B4F28ED73D7FE506C0AE7C899), 62774, 212, 1813727415);
		result.TypesData = array2;
		result.TotalFiles = 298;
		result.TotalTypes = ExprUtility.Xor((-848078980), (-848080193));
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
