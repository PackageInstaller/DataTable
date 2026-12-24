namespace COSXML.Model.Object
{
	public sealed class GetObjectACLRequest : ObjectRequest
	{
		public GetObjectACLRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "GET";
			queryParameters.Add("acl", null);
		}
	}
}
