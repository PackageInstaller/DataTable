namespace VGame.YIUI.Common
{
	public abstract class List_ConditionMetBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "List_ConditionMet";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/List_ConditionMet.prefab";

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComList_ConditionMetYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComTipsRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI_1 { get; private set; }

		protected sealed override void UIBind()
		{
			((List_ConditionMetBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((List_ConditionMetBase)(this)).u_ComList_ConditionMetYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComList_ConditionMetYIUIMatchUIElementSlot")));
			((List_ConditionMetBase)(this)).u_ComTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsRectTransform")));
			((List_ConditionMetBase)(this)).u_ComTxtTextMeshProUGUI_1 = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI_1")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
