namespace COSXML.Model.Object
{
	public sealed class DeleteMultiObjectRequest : ObjectRequest
	{
		private Delete delete;

		public DeleteMultiObjectRequest(string bucket)
			: base(bucket, "/")
		{
			method = "POST";
			queryParameters.Add("delete", null);
			delete = new Delete();
			delete.deleteObjects = new List<Delete.DeleteObject>();
		}

		public void SetDeleteQuiet(bool quiet)
		{
			delete.quiet = quiet;
		}

		public void SetDeleteKey(string key)
		{
			SetDeleteKey(key, null);
		}

		public void SetDeleteKey(string key, string versionId)
		{
			if (!string.IsNullOrEmpty(key))
			{
				if (key.StartsWith("/"))
				{
					key = key.Substring(1);
				}
				Delete.DeleteObject deleteObject = new Delete.DeleteObject();
				deleteObject.key = key;
				if (versionId != null)
				{
					deleteObject.versionId = versionId;
				}
				delete.deleteObjects.Add(deleteObject);
			}
		}

		public void SetObjectKeys(List<string> keys)
		{
			if (keys == null)
			{
				return;
			}
			foreach (string key in keys)
			{
				SetDeleteKey(key, null);
			}
		}

		public override void CheckParameters()
		{
			if (delete.deleteObjects.Count == 0)
			{
				throw new CosClientException(10000, "delete keys（null or empty) is invalid");
			}
			base.CheckParameters();
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(delete);
		}
	}
}
