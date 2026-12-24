namespace VGame.YIUI.Common
{
	public abstract class Item_CommonSwitchBase : BaseComponent
	{
		public enum ESwitchStates
		{
			On,
			Off
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_CommonSwitch";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CommonSwitch.prefab";

		public UIStateBinder u_ComSwitchStates { get; private set; }

		public UIButton u_ComClickNodeUIButton { get; private set; }

		public Animator u_ComClickNodeAnimator { get; private set; }

		public Image u_ComBg_Switch_OnImage { get; private set; }

		public Image u_ComBg_Switch_OffImage { get; private set; }

		public Image u_ComImg_BlockImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonSwitchBase)(this)).u_ComSwitchStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSwitchStates")));
			((Item_CommonSwitchBase)(this)).u_ComClickNodeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickNodeUIButton")));
			((Item_CommonSwitchBase)(this)).u_ComClickNodeAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComClickNodeAnimator")));
			((Item_CommonSwitchBase)(this)).u_ComBg_Switch_OnImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Switch_OnImage")));
			((Item_CommonSwitchBase)(this)).u_ComBg_Switch_OffImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBg_Switch_OffImage")));
			((Item_CommonSwitchBase)(this)).u_ComImg_BlockImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_BlockImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSwitchStates(ESwitchStates stateEnum)
		{
			((UIStateBinder)(((Item_CommonSwitchBase)(this)).u_ComSwitchStates)).ApplyState(((int)stateEnum));
		}
	}
}
