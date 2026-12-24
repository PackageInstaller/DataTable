namespace UnityEngine
{
	[Serializable]
	public class UnassignedReferenceException : Exception
	{
		public UnassignedReferenceException()
			: base("A Unity Runtime error occurred!")
		{
			HResult = -2147467261;
		}

		public UnassignedReferenceException(string message)
			: base(message)
		{
			HResult = -2147467261;
		}

		protected UnassignedReferenceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
