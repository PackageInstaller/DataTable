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
		byte[] array = new byte[46347];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.DB3D6F06F139940DAC7EE9B7DAB57B42B5019926C9FDE2C0FBD8970ACC34B8C2), 46347, 176, 601405257);
		result.FilePathsData = array;
		byte[] array2 = new byte[41540];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.48AF5AED935F494F02EEE83D0DBE0F9FDFD2586C0385A6116CCA4156098CD014), 41540, 82, -885506136);
		result.TypesData = array2;
		result.TotalFiles = 486;
		result.TotalTypes = 806;
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
