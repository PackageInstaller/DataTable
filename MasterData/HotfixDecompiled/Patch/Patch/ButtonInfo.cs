namespace Patch
{
	public class ButtonInfo
	{
		public string Label;

		public Color Color;

		public UnityAction Callback;

		public bool CloseOnClick = true;

		public ButtonInfo(string label = "", UnityAction callback = null, Color color = default(Color), bool closeOnClick = true)
		{
			Label = label;
			Callback = callback;
			Color = color;
			CloseOnClick = closeOnClick;
		}
	}
}
