namespace Exceptionless
{
	public static class EventBuilderExtensions
	{
		public static EventBuilder SetUserIdentity(this EventBuilder builder, string identity)
		{
			builder.Target.SetUserIdentity(identity);
			return builder;
		}

		public static EventBuilder SetUserIdentity(this EventBuilder builder, string identity, string name)
		{
			builder.Target.SetUserIdentity(identity, name);
			return builder;
		}

		public static EventBuilder SetUserIdentity(this EventBuilder builder, UserInfo userInfo)
		{
			builder.Target.SetUserIdentity(userInfo);
			return builder;
		}

		public static EventBuilder SetUserDescription(this EventBuilder builder, string emailAddress, string description)
		{
			builder.Target.SetUserDescription(emailAddress, description);
			return builder;
		}

		public static EventBuilder SetVersion(this EventBuilder builder, string version)
		{
			builder.Target.SetVersion(version);
			return builder;
		}

		public static EventBuilder SetManualStackingInfo(this EventBuilder builder, IDictionary<string, string> signatureData)
		{
			builder.Target.SetManualStackingInfo(signatureData);
			return builder;
		}

		public static EventBuilder SetManualStackingInfo(this EventBuilder builder, string title, IDictionary<string, string> signatureData)
		{
			builder.Target.SetManualStackingInfo(title, signatureData);
			return builder;
		}

		public static EventBuilder SetManualStackingKey(this EventBuilder builder, string manualStackingKey)
		{
			builder.Target.SetManualStackingKey(manualStackingKey);
			return builder;
		}

		public static EventBuilder SetManualStackingKey(this EventBuilder builder, string title, string manualStackingKey)
		{
			builder.Target.SetManualStackingKey(title, manualStackingKey);
			return builder;
		}
	}
}
