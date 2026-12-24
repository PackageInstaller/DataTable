namespace System
{
	[Serializable]
	public class MemberAccessException : SystemException
	{
		public MemberAccessException()
			: base("Cannot access member.")
		{
			HResult = -2146233062;
		}

		public MemberAccessException(string message)
			: base(message)
		{
			HResult = -2146233062;
		}

		protected MemberAccessException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
