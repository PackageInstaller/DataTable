namespace VGame.YIUI.Common
{
	public sealed class Item_StyleTxtContent : Item_StyleTxtContentBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void UpdateData(string title, string content, bool isLast)
		{
			((TMP_Text)(((Item_StyleTxtContentBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(5), (string)(title), (((byte)(1))) != 0);
			((TMP_Text)(((Item_StyleTxtContentBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(5), (string)(content), (((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_StyleTxtContentBase)(this)).u_ComImg_LineRectTransform)).gameObject)).Active(((((isLast ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}

		public void UpdateData(string title, string content, bool isLast, Color titleColor, Color contentColor)
		{
			((TMP_Text)(((Item_StyleTxtContentBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(5), (string)(title), (((byte)(1))) != 0);
			((TMP_Text)(((Item_StyleTxtContentBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(5), (string)(content), (((byte)(1))) != 0);
			((Graphic)(((Item_StyleTxtContentBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).color = (titleColor);
			((Graphic)(((Item_StyleTxtContentBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).color = (contentColor);
			((GameObject)(((UnityEngine.Component)(((Item_StyleTxtContentBase)(this)).u_ComImg_LineRectTransform)).gameObject)).Active(((((isLast ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
