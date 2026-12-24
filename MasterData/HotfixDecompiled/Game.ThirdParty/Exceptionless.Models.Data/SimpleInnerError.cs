namespace Exceptionless.Models.Data
{
	public class SimpleInnerError : IData
	{
		public string Message { get; set; }

		public string Type { get; set; }

		public string StackTrace { get; set; }

		public DataDictionary Data { get; set; }

		public SimpleInnerError Inner { get; set; }

		public SimpleInnerError()
		{
			Data = new DataDictionary();
		}

		protected bool Equals(SimpleInnerError other)
		{
			if (string.Equals(Message, other.Message) && string.Equals(Type, other.Type) && string.Equals(StackTrace, other.StackTrace) && object.Equals(Data, other.Data))
			{
				return object.Equals(Inner, other.Inner);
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
			return Equals((SimpleInnerError)obj);
		}

		public override int GetHashCode()
		{
			return (((((((((Message != null) ? Message.GetHashCode() : 0) * 397) ^ ((Type != null) ? Type.GetHashCode() : 0)) * 397) ^ ((StackTrace != null) ? StackTrace.GetHashCode() : 0)) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode() : 0)) * 397) ^ ((Inner != null) ? Inner.GetHashCode() : 0);
		}
	}
}
