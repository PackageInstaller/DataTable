namespace VGame.YIUI.Common
{
	public abstract class Tips_UnlockConditionBase : BaseComponent
	{
		public enum ESwitchBackground
		{
			ExpCard,
			CoreBox
		}

		public const string PkgName = "Common";

		public const string ResName = "Tips_UnlockCondition";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Tips_UnlockCondition.prefab";

		public UIStateBinder u_ComTips_UnlockConditionUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComTips_UnlockConditionUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImg_BgRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Tips_UnlockConditionBase)(this)).u_ComTips_UnlockConditionUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTips_UnlockConditionUIStateBinder")));
			((Tips_UnlockConditionBase)(this)).u_ComTips_UnlockConditionUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComTips_UnlockConditionUIAnimationAdapter")));
			((Tips_UnlockConditionBase)(this)).u_ComImg_BgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_BgRectTransform")));
			((Tips_UnlockConditionBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((Tips_UnlockConditionBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSwitchBackground(ESwitchBackground stateEnum)
		{
			((UIStateBinder)(((Tips_UnlockConditionBase)(this)).u_ComTips_UnlockConditionUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
