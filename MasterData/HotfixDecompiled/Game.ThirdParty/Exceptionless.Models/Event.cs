namespace Exceptionless.Models
{
	public class Event : IData
	{
		public static class KnownTypes
		{
			public const string Error = "error";

			public const string FeatureUsage = "usage";

			public const string Log = "log";

			public const string NotFound = "404";

			public const string Session = "session";
		}

		public static class KnownTags
		{
			public const string Critical = "Critical";

			public const string Internal = "Internal";
		}

		public static class KnownDataKeys
		{
			public const string Error = "@error";

			public const string SimpleError = "@simple_error";

			public const string RequestInfo = "@request";

			public const string TraceLog = "@trace";

			public const string EnvironmentInfo = "@environment";

			public const string UserInfo = "@user";

			public const string UserDescription = "@user_description";

			public const string Version = "@version";

			public const string Level = "@level";

			public const string SubmissionMethod = "@submission_method";

			public const string ManualStackingInfo = "@stack";
		}

		private static readonly ISet<string> _exclusions = new HashSet<string>(StringComparer.InvariantCultureIgnoreCase) { "@trace" };

		public string Type { get; set; }

		public string Source { get; set; }

		public DateTimeOffset Date { get; set; }

		public TagSet Tags { get; set; }

		public string Message { get; set; }

		public string Geo { get; set; }

		public decimal? Value { get; set; }

		public int? Count { get; set; }

		public DataDictionary Data { get; set; }

		public string ReferenceId { get; set; }

		public Event()
		{
			Tags = new TagSet();
			Data = new DataDictionary();
		}

		protected bool Equals(Event other)
		{
			if (string.Equals(Type, other.Type) && string.Equals(Source, other.Source) && Tags.CollectionEquals(other.Tags) && string.Equals(Message, other.Message) && string.Equals(Geo, other.Geo) && Value == other.Value)
			{
				return object.Equals(Data, other.Data);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (this == obj)
			{
				return true;
			}
			if (obj.GetType() != GetType())
			{
				return false;
			}
			return Equals((Event)obj);
		}

		public override int GetHashCode()
		{
			return (((((((((((((Type != null) ? Type.GetHashCode() : 0) * 397) ^ ((Source != null) ? Source.GetHashCode() : 0)) * 397) ^ ((Tags != null) ? Tags.GetCollectionHashCode() : 0)) * 397) ^ ((Message != null) ? Message.GetHashCode() : 0)) * 397) ^ ((Geo != null) ? Geo.GetHashCode() : 0)) * 397) ^ Value.GetHashCode()) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode(_exclusions) : 0);
		}
	}
}
