namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class Item_AvatarFrameBase : BaseComponent
	{
		public enum EShowAvtar
		{
			Show,
			None
		}

		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "Item_AvatarFrame";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/Item_AvatarFrame.prefab";

		public YIUIMatchUIElementSlot u_ComSlot_SpecialityYIUIMatchUIElementSlot { get; private set; }

		public UIStateBinder u_ComShowAvtar { get; private set; }

		public Image u_ComImg_LogoImage { get; private set; }

		public UIButton u_ComBtn_SwitchUIButton { get; private set; }

		public TextMeshProUGUI u_ComTxt_TeamNameTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_HelpUIButton { get; private set; }

		public UIEventP0 u_EventBtnSwitch { get; private set; }

		protected UIEventHandleP0 u_EventBtnSwitchHandle { get; private set; }

		public UIEventP0 u_EventBtnHelp { get; private set; }

		protected UIEventHandleP0 u_EventBtnHelpHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_AvatarFrameBase)(this)).u_ComSlot_SpecialityYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SpecialityYIUIMatchUIElementSlot")));
			((Item_AvatarFrameBase)(this)).u_ComShowAvtar = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComShowAvtar")));
			((Item_AvatarFrameBase)(this)).u_ComImg_LogoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_LogoImage")));
			((Item_AvatarFrameBase)(this)).u_ComBtn_SwitchUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_SwitchUIButton")));
			((Item_AvatarFrameBase)(this)).u_ComTxt_TeamNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TeamNameTextMeshProUGUI")));
			((Item_AvatarFrameBase)(this)).u_ComBtn_HelpUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_HelpUIButton")));
			((Item_AvatarFrameBase)(this)).u_EventBtnSwitch = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnSwitch")));
			((Item_AvatarFrameBase)(this)).u_EventBtnSwitchHandle = (UIEventHandleP0)(((UIEventP0)(((Item_AvatarFrameBase)(this)).u_EventBtnSwitch)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnSwitchAction))));
			((Item_AvatarFrameBase)(this)).u_EventBtnHelp = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnHelp")));
			((Item_AvatarFrameBase)(this)).u_EventBtnHelpHandle = (UIEventHandleP0)(((UIEventP0)(((Item_AvatarFrameBase)(this)).u_EventBtnHelp)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnHelpAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_AvatarFrameBase)(this)).u_EventBtnSwitch)).Remove((UIEventHandleP0)(((Item_AvatarFrameBase)(this)).u_EventBtnSwitchHandle));
			((UIEventP0)(((Item_AvatarFrameBase)(this)).u_EventBtnHelp)).Remove((UIEventHandleP0)(((Item_AvatarFrameBase)(this)).u_EventBtnHelpHandle));
		}

		protected virtual void OnEventBtnSwitchAction()
		{
		}

		protected virtual void OnEventBtnHelpAction()
		{
		}

		public virtual void ApplyStateShowAvtar(EShowAvtar stateEnum)
		{
			((UIStateBinder)(((Item_AvatarFrameBase)(this)).u_ComShowAvtar)).ApplyState(((int)stateEnum));
		}
	}
}
