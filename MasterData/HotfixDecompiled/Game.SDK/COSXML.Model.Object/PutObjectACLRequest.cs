namespace COSXML.Model.Object
{
	public sealed class PutObjectACLRequest : ObjectRequest
	{
		public PutObjectACLRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "PUT";
			queryParameters.Add("acl", null);
		}

		public void SetCosACL(string cosACL)
		{
			if (cosACL != null)
			{
				SetRequestHeader("x-cos-acl", cosACL);
			}
		}

		public void SetCosACL(CosACL cosACL)
		{
			SetCosACL(EnumUtils.GetValue(cosACL));
		}

		public void SetXCosGrantRead(GrantAccount grantAccount)
		{
			if (grantAccount != null)
			{
				SetRequestHeader("x-cos-grant-read", grantAccount.GetGrantAccounts());
			}
		}

		public void SetXCosReadWrite(GrantAccount grantAccount)
		{
			if (grantAccount != null)
			{
				SetRequestHeader("x-cos-grant-full-control", grantAccount.GetGrantAccounts());
			}
		}
	}
}
