namespace COSXML.Model.CI
{
	public sealed class GetTextCensorJobResult : CosDataResult<TextCensorResult>
	{
		public TextCensorResult resultStruct => _data;
	}
}
