namespace VGame.YIUI.CultivationMain
{
	public abstract class CultivationMatchConditionBase : BaseComponent
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "CultivationMatchCondition";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/Items/CultivationMatchCondition.prefab";

		public TextMeshProUGUI u_ComText_ConditionTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_CompleteMarkRectTransform { get; private set; }

		public RectTransform u_ComImg_UnCompleteMarkRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationMatchConditionBase)(this)).u_ComText_ConditionTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ConditionTextMeshProUGUI")));
			((CultivationMatchConditionBase)(this)).u_ComImg_CompleteMarkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_CompleteMarkRectTransform")));
			((CultivationMatchConditionBase)(this)).u_ComImg_UnCompleteMarkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_UnCompleteMarkRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
