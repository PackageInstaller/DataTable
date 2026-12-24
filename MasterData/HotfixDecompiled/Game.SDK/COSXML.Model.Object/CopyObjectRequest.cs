namespace COSXML.Model.Object
{
	public sealed class CopyObjectRequest : ObjectRequest
	{
		private CopySourceStruct copySourceStruct;

		public CopyObjectRequest(string bucket, string key)
			: base(bucket, key)
		{
			method = "PUT";
		}

		public void SetCopySource(CopySourceStruct copySource)
		{
			copySourceStruct = copySource;
		}

		public void SetCopyMetaDataDirective(CosMetaDataDirective metaDataDirective)
		{
			SetRequestHeader("x-cos-metadata-directive", EnumUtils.GetValue(metaDataDirective));
		}

		public void SetCosStorageClass(CosStorageClass cosStorageClass)
		{
			SetCosStorageClass(EnumUtils.GetValue(cosStorageClass));
		}

		public void SetCosStorageClass(string cosStorageClass)
		{
			SetRequestHeader("x-cos-storage-class", cosStorageClass);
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

		public override void CheckParameters()
		{
			if (copySourceStruct == null)
			{
				throw new CosClientException(10000, "copy source is null");
			}
			copySourceStruct.CheckParameters();
			base.CheckParameters();
		}

		protected override void InteranlUpdateHeaders()
		{
			try
			{
				headers.Add("x-cos-copy-source", copySourceStruct.GetCopySouce());
			}
			catch (ArgumentException)
			{
				headers["x-cos-copy-source"] = copySourceStruct.GetCopySouce();
			}
		}
	}
}
