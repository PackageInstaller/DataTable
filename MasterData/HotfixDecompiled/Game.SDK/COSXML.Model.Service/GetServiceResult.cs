namespace COSXML.Model.Service
{
	public sealed class GetServiceResult : CosDataResult<ListAllMyBuckets>
	{
		public ListAllMyBuckets listAllMyBuckets => _data;
	}
}
