namespace Exceptionless.Models.Data
{
	public class InnerError : IData
	{
		public string Message { get; set; }

		public string Type { get; set; }

		public string Code { get; set; }

		public DataDictionary Data { get; set; }

		public InnerError Inner { get; set; }

		public StackFrameCollection StackTrace { get; set; }

		public Method TargetMethod { get; set; }

		public InnerError()
		{
			Data = new DataDictionary();
			StackTrace = new StackFrameCollection();
		}

		protected bool Equals(InnerError other)
		{
			if (string.Equals(Message, other.Message) && string.Equals(Type, other.Type) && string.Equals(Code, other.Code) && object.Equals(Data, other.Data) && object.Equals(Inner, other.Inner) && StackTrace.CollectionEquals(other.StackTrace))
			{
				return object.Equals(TargetMethod, other.TargetMethod);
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
			return Equals((InnerError)obj);
		}

		public override int GetHashCode()
		{
			return (((((((((((((Message != null) ? Message.GetHashCode() : 0) * 397) ^ ((Type != null) ? Type.GetHashCode() : 0)) * 397) ^ ((Code != null) ? Code.GetHashCode() : 0)) * 397) ^ ((Data != null) ? Data.GetCollectionHashCode() : 0)) * 397) ^ ((Inner != null) ? Inner.GetHashCode() : 0)) * 397) ^ ((StackTrace != null) ? StackTrace.GetCollectionHashCode() : 0)) * 397) ^ ((TargetMethod != null) ? TargetMethod.GetHashCode() : 0);
		}
	}
}
