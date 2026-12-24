namespace COSXML.Model.Object
{
	public sealed class ListPartsResult : CosDataResult<ListParts>
	{
		public ListParts listParts => _data;
	}
}
