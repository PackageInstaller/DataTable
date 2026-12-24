namespace Game.Base.Utils.Text
{
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class PlaceholderAttribute : Attribute
	{
		public string Placeholder { get; }

		public PlaceholderAttribute(string placeholder)
		{
			Placeholder = placeholder;
		}
	}
}
