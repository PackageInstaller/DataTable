namespace GameDevWare.Dynamic.Expressions.CSharp
{
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = true)]
	internal class TokenAttribute : Attribute
	{
		public string Value { get; set; }

		public TokenAttribute(string value)
		{
			Value = value;
		}
	}
}
