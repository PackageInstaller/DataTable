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
		byte[] array = new byte[7139];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.A49F989214ABE6268D7793C3A3F2561CC2E112D04F8D71A3D88629E6DA7F4395), 7139, 194, -1043058096);
		result.FilePathsData = array;
		byte[] array2 = new byte[6112];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.398CC6337404B56622E9DA3B5502F782B7963B8C7F601238A278318D4DD2338F), 6112, 206, 165140335);
		result.TypesData = array2;
		result.TotalFiles = 78;
		result.TotalTypes = 147;
		result.IsEditorOnly = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		return result;
	}
}
