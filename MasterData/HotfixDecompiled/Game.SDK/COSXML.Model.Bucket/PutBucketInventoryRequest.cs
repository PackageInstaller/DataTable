namespace COSXML.Model.Bucket
{
	public sealed class PutBucketInventoryRequest : BucketRequest
	{
		private InventoryConfiguration inventoryConfiguration;

		public PutBucketInventoryRequest(string bucket, string id)
			: base(bucket)
		{
			method = "PUT";
			queryParameters.Add("inventory", null);
			queryParameters.Add("id", id);
			inventoryConfiguration = new InventoryConfiguration();
			inventoryConfiguration.isEnabled = true;
			inventoryConfiguration.id = id;
			inventoryConfiguration.schedule = new InventoryConfiguration.Schedule();
			inventoryConfiguration.destination = new InventoryConfiguration.Destination();
			inventoryConfiguration.destination.cosBucketDestination = new InventoryConfiguration.COSBucketDestination();
		}

		public void IsEnable(bool isEnabled)
		{
			inventoryConfiguration.isEnabled = isEnabled;
		}

		public void SetFilter(string prefix)
		{
			if (!string.IsNullOrEmpty(prefix))
			{
				inventoryConfiguration.filter = new InventoryConfiguration.Filter();
				inventoryConfiguration.filter.prefix = prefix;
			}
		}

		public void SetDestination(string format, string accountId, string bucket, string region, string prefix)
		{
			if (format != null)
			{
				inventoryConfiguration.destination.cosBucketDestination.format = format;
			}
			if (accountId != null)
			{
				inventoryConfiguration.destination.cosBucketDestination.accountId = accountId;
			}
			if (bucket != null && region != null)
			{
				inventoryConfiguration.destination.cosBucketDestination.bucket = "qcs::cos:" + region + "::" + bucket;
			}
			if (prefix != null)
			{
				inventoryConfiguration.destination.cosBucketDestination.prefix = prefix;
			}
		}

		public void EnableSSE()
		{
			inventoryConfiguration.destination.cosBucketDestination.encryption = new InventoryConfiguration.Encryption();
			inventoryConfiguration.destination.cosBucketDestination.encryption.sSECOS = "";
		}

		public void SetScheduleFrequency(string frequency)
		{
			if (frequency != null)
			{
				inventoryConfiguration.schedule.frequency = frequency;
			}
		}

		public void SetOptionalFields(string field)
		{
			if (field != null)
			{
				if (inventoryConfiguration.optionalFields == null)
				{
					inventoryConfiguration.optionalFields = new InventoryConfiguration.OptionalFields();
					inventoryConfiguration.optionalFields.fields = new List<string>(6);
				}
				inventoryConfiguration.optionalFields.fields.Add(field);
			}
		}

		public void SetIncludedObjectVersions(string includedObjectVersions)
		{
			if (includedObjectVersions != null)
			{
				inventoryConfiguration.includedObjectVersions = includedObjectVersions;
			}
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(inventoryConfiguration);
		}
	}
}
