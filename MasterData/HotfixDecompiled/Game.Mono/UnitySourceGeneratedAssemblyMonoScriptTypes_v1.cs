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
		byte[] array = new byte[25689];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.7567B159CF7E7C010B737D4958D03C390674A6C3F2CD10B608222425A5392E73), 25689, 218, -1934688000);
		result.FilePathsData = array;
		byte[] array2 = new byte[25035];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.ACC35A5462E57841588DA2335823529E14A2FA4DE0F147E2EC07FB02D09B0F05), 25035, 203, -400259536);
		result.TypesData = array2;
		result.TotalFiles = 339;
		result.TotalTypes = 585;
		result.IsEditorOnly = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		return result;
	}
}
