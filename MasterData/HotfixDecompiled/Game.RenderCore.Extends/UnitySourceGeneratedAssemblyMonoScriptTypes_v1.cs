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
		byte[] array = new byte[9008];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.6E0FDD5C50B2D5CBC01C6EFB8A5791DFFAC7DE3D332E5F27D96047880E0288F0), 9008, 162, -2104819906);
		result.FilePathsData = array;
		byte[] array2 = new byte[6709];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.25876003D571559CBB56CF0A553554205D13224A4E0042BD359DCCE742B58F42), 6709, 61, -2119951280);
		result.TypesData = array2;
		result.TotalFiles = 95;
		result.TotalTypes = ExprUtility.Multiply((1606790861), (-2054853249));
		result.IsEditorOnly = (byte)(0) != 0;
		return result;
	}
}
