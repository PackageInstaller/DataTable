namespace VGame.YIUI
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class TextMeshProUGUIProxy : MonoBehaviour
	{
		public ETextStyle eTextStyle;

		[SerializeField]
		private TextMeshProUGUI textMeshProUGUI;

		public void SetTextWithStyle(string text, bool replaceDefault = true)
		{
			((TMP_Text)(textMeshProUGUI)).SetTextWithStyle((ETextStyle)((int)eTextStyle), (string)(text), ((replaceDefault ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetText(string text)
		{
			((TMP_Text)(textMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
		}
	}
}
