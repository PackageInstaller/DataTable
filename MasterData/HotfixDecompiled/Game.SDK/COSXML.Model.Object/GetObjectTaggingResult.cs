namespace COSXML.Model.Object
{
	public sealed class GetObjectTaggingResult : CosDataResult<Tagging>
	{
		public Tagging tagging => _data;
	}
}
