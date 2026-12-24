namespace VGame.YIUI.RubbingAssist
{
	public abstract class SetImgRubbBase : BaseComponent
	{
		public enum EIsclick
		{
			Is,
			No
		}

		public const string PkgName = "RubbingAssist";

		public const string ResName = "SetImgRubb";

		public const string ResLoadPath = "VGameUI/RubbingAssist/Prefabs/DependentRes/SetImgRubb.prefab";

		public UIStateBinder u_ComIsclick { get; private set; }

		public RectTransform u_ComProgress20RectTransform { get; private set; }

		public RectTransform u_ComProgress40RectTransform { get; private set; }

		public UIButton u_ComRubbingAddButtonUIButton { get; private set; }

		public PowerProgress20 u_UIPowerProgress20 { get; private set; }

		public PowerProgress40 u_UIPowerProgress40 { get; private set; }

		protected sealed override void UIBind()
		{
			((SetImgRubbBase)(this)).u_ComIsclick = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsclick")));
			((SetImgRubbBase)(this)).u_ComProgress20RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComProgress20RectTransform")));
			((SetImgRubbBase)(this)).u_ComProgress40RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComProgress40RectTransform")));
			((SetImgRubbBase)(this)).u_ComRubbingAddButtonUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComRubbingAddButtonUIButton")));
			((SetImgRubbBase)(this)).u_UIPowerProgress20 = (PowerProgress20)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PowerProgress20>((string)("PowerProgress20")));
			((SetImgRubbBase)(this)).u_UIPowerProgress40 = (PowerProgress40)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<PowerProgress40>((string)("PowerProgress40")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsclick(EIsclick stateEnum)
		{
			((UIStateBinder)(((SetImgRubbBase)(this)).u_ComIsclick)).ApplyState(((int)stateEnum));
		}
	}
}
