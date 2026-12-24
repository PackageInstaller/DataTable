namespace COSXML.Model.Bucket
{
	public sealed class PutBucketReplicationRequest : BucketRequest
	{
		public sealed class RuleStruct
		{
			public string appid;

			public string region;

			public string bucket;

			public string storageClass;

			public string id;

			public string prefix;

			public bool isEnable;
		}

		private ReplicationConfiguration replicationConfiguration;

		public PutBucketReplicationRequest(string bucket)
			: base(bucket)
		{
			method = "PUT";
			queryParameters.Add("replication", null);
			replicationConfiguration = new ReplicationConfiguration();
			replicationConfiguration.rules = new List<ReplicationConfiguration.Rule>();
		}

		public override RequestBody GetRequestBody()
		{
			return GetXmlRequestBody(replicationConfiguration);
		}

		public void SetReplicationConfiguration(string ownerUin, string subUin, List<RuleStruct> ruleStructs)
		{
			SetReplicationConfigurationWithRole(ownerUin, subUin);
			if (ruleStructs == null)
			{
				return;
			}
			foreach (RuleStruct ruleStruct in ruleStructs)
			{
				SetReplicationConfigurationWithRule(ruleStruct);
			}
		}

		private void SetReplicationConfigurationWithRole(string ownerUin, string subUin)
		{
			if (ownerUin != null && subUin != null)
			{
				string role = "qcs::cam::uin/" + ownerUin + ":uin/" + subUin;
				replicationConfiguration.role = role;
			}
		}

		private void SetReplicationConfigurationWithRule(RuleStruct ruleStruct)
		{
			if (ruleStruct != null)
			{
				ReplicationConfiguration.Rule rule = new ReplicationConfiguration.Rule();
				rule.id = ruleStruct.id;
				rule.status = (ruleStruct.isEnable ? "Enabled" : "Disabled");
				rule.prefix = ruleStruct.prefix;
				ReplicationConfiguration.Destination destination = new ReplicationConfiguration.Destination();
				destination.storageClass = ruleStruct.storageClass;
				string value = ruleStruct.bucket;
				if (ruleStruct.bucket.EndsWith("-" + ruleStruct.appid))
				{
					value = ruleStruct.bucket.Replace("-" + ruleStruct.appid, "");
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("qcs:id/0:cos:").Append(ruleStruct.region).Append(":appid/")
					.Append(ruleStruct.appid)
					.Append(":")
					.Append(value);
				destination.bucket = stringBuilder.ToString();
				rule.destination = destination;
				replicationConfiguration.rules.Add(rule);
			}
		}

		public override void CheckParameters()
		{
			base.CheckParameters();
			if (replicationConfiguration.rules.Count == 0)
			{
				throw new CosClientException(10000, "replicationConfiguration.rules.Count = 0");
			}
		}
	}
}
