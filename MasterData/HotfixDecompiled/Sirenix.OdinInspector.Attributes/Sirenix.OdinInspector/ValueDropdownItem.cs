namespace Sirenix.OdinInspector
{
	public struct ValueDropdownItem(string text, object value) : IValueDropdownItem
	{
		public string Text = text;

		public object Value = value;

		public override string ToString()
		{
			return Text ?? Value?.ToString() ?? "";
		}

		string IValueDropdownItem.GetText()
		{
			return Text;
		}

		object IValueDropdownItem.GetValue()
		{
			return Value;
		}
	}
}
