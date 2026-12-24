namespace VGame.YIUI.Common
{
	public abstract class Pnl_EXPTipsReardBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Pnl_EXPTipsReard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Pnl_EXPTipsReard.prefab";

		public TextMeshProUGUI u_ComW_HoldOnTitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComW_HoldOnDescTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImgRectTransform { get; private set; }

		public RectTransform u_ComExtraContentRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Pnl_EXPTipsReardBase)(this)).u_ComW_HoldOnTitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_HoldOnTitleTextMeshProUGUI")));
			((Pnl_EXPTipsReardBase)(this)).u_ComW_HoldOnDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_HoldOnDescTextMeshProUGUI")));
			((Pnl_EXPTipsReardBase)(this)).u_ComImgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImgRectTransform")));
			((Pnl_EXPTipsReardBase)(this)).u_ComExtraContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComExtraContentRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
