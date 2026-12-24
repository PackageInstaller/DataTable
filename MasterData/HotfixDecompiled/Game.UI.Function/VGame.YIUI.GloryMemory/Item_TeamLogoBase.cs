namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_TeamLogoBase : BaseComponent
	{
		public enum EIsBrief
		{
			NotBrief,
			Brief
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_TeamLogo";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamLogo.prefab";

		public UIStateBinder u_ComIsBrief { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Image u_ComImg_LogoImage { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public YIUIMatchUIElementSlot u_ComTeamSwitchListYIUIMatchUIElementSlot { get; private set; }

		public UIClickOutsideMask u_ComTeamSwitchListUIClickOutsideMask { get; private set; }

		public YIUIMatchUIElementSlot u_ComTagListYIUIMatchUIElementSlot { get; private set; }

		public UIEventP0 u_EventToggleSwitchList { get; private set; }

		protected UIEventHandleP0 u_EventToggleSwitchListHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamLogoBase)(this)).u_ComIsBrief = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsBrief")));
			((Item_TeamLogoBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_TeamLogoBase)(this)).u_ComImg_LogoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_LogoImage")));
			((Item_TeamLogoBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((Item_TeamLogoBase)(this)).u_ComTeamSwitchListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComTeamSwitchListYIUIMatchUIElementSlot")));
			((Item_TeamLogoBase)(this)).u_ComTeamSwitchListUIClickOutsideMask = (UIClickOutsideMask)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIClickOutsideMask>((string)("u_ComTeamSwitchListUIClickOutsideMask")));
			((Item_TeamLogoBase)(this)).u_ComTagListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComTagListYIUIMatchUIElementSlot")));
			((Item_TeamLogoBase)(this)).u_EventToggleSwitchList = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventToggleSwitchList")));
			((Item_TeamLogoBase)(this)).u_EventToggleSwitchListHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TeamLogoBase)(this)).u_EventToggleSwitchList)).Add((UIEventDelegate)(new UIEventDelegate(OnEventToggleSwitchListAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_TeamLogoBase)(this)).u_EventToggleSwitchList)).Remove((UIEventHandleP0)(((Item_TeamLogoBase)(this)).u_EventToggleSwitchListHandle));
		}

		protected virtual void OnEventToggleSwitchListAction()
		{
		}

		public virtual void ApplyStateIsBrief(EIsBrief stateEnum)
		{
			((UIStateBinder)(((Item_TeamLogoBase)(this)).u_ComIsBrief)).ApplyState(((int)stateEnum));
		}
	}
}
