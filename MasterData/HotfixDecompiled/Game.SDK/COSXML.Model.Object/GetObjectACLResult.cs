namespace COSXML.Model.Object
{
	public sealed class GetObjectACLResult : CosDataResult<AccessControlPolicy>
	{
		public AccessControlPolicy accessControlPolicy => _data;
	}
}
