namespace VGame.YIUI.Common
{
	public abstract class Tog_CommonSwitchBase : BaseComponent
	{
		public enum ETogswitch
		{
			Selected_status,
			Unselected_state
		}

		public const string PkgName = "Common";

		public const string ResName = "Tog_CommonSwitch";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Tog_CommonSwitch.prefab";

		public UIStateBinder u_ComTogswitch { get; private set; }

		public UIButton u_ComTog_CommonSwitchUIButton { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImg_LockRectTransform { get; private set; }

		public RectTransform u_ComImg_ActiveRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Tog_CommonSwitchBase)(this)).u_ComTogswitch = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTogswitch")));
			((Tog_CommonSwitchBase)(this)).u_ComTog_CommonSwitchUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComTog_CommonSwitchUIButton")));
			((Tog_CommonSwitchBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Tog_CommonSwitchBase)(this)).u_ComImg_LockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_LockRectTransform")));
			((Tog_CommonSwitchBase)(this)).u_ComImg_ActiveRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_ActiveRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateTogswitch(ETogswitch stateEnum)
		{
			((UIStateBinder)(((Tog_CommonSwitchBase)(this)).u_ComTogswitch)).ApplyState(((int)stateEnum));
		}
	}
}
