namespace COSXML.Model.Bucket
{
	public sealed class ListMultiUploadsResult : CosDataResult<ListMultipartUploads>
	{
		public ListMultipartUploads listMultipartUploads => _data;
	}
}
