namespace Exceptionless.Configuration
{
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public class ExceptionlessSettingAttribute : Attribute
	{
		public string Name { get; set; }

		public string Value { get; set; }

		public ExceptionlessSettingAttribute(string name, string value)
		{
			Name = name;
			Value = value;
		}
	}
}
