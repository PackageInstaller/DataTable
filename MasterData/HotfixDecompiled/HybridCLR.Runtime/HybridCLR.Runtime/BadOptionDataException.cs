namespace HybridCLR.Runtime
{
	public class BadOptionDataException : Exception
	{
		public BadOptionDataException(string err)
			: base(err)
		{
		}
	}
}
