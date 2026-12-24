namespace System
{
	[Serializable]
	public sealed class DataMisalignedException : SystemException
	{
		public DataMisalignedException()
			: base("A datatype misalignment was detected in a load or store instruction.")
		{
			HResult = -2146233023;
		}

		public DataMisalignedException(string message)
			: base(message)
		{
			HResult = -2146233023;
		}

		internal DataMisalignedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
