namespace COSXML.Utils
{
	public sealed class CosValueAttribute : Attribute
	{
		public string Value { get; private set; }

		public CosValueAttribute(string value)
		{
			Value = value;
		}
	}
}
