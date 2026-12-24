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
		byte[] array = new byte[38738];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.0C90B7FE5152FD30AE2B3857B9C0E8D9732491DFD66BB09724E19F3CF27BD519), 38738, 22, -1487355746);
		result.FilePathsData = array;
		byte[] array2 = new byte[44288];
		EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.13D3727109FDC73115B1F7D8065461F29ED6B23BE16F00BE8E113A3957E02A1D), 44288, 50, -410477926);
		result.TypesData = array2;
		result.TotalFiles = 397;
		result.TotalTypes = 755;
		result.IsEditorOnly = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		return result;
	}
}
