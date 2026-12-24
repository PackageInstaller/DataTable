namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_Cultivation_HeadBase : BaseComponent
	{
		public enum EisSelected
		{
			选中,
			未选中
		}

		public enum EisArranged
		{
			未安排,
			已安排
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_Cultivation_Head";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_Cultivation_Head.prefab";

		public UIStateBinder u_ComSelectedStateBinder { get; private set; }

		public UIStateBinder u_ComArrangeStateBinder { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Cultivation_HeadBase)(this)).u_ComSelectedStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectedStateBinder")));
			((Item_Cultivation_HeadBase)(this)).u_ComArrangeStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComArrangeStateBinder")));
			((Item_Cultivation_HeadBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_Cultivation_HeadBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateisSelected(EisSelected stateEnum)
		{
			((UIStateBinder)(((Item_Cultivation_HeadBase)(this)).u_ComSelectedStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateisArranged(EisArranged stateEnum)
		{
			((UIStateBinder)(((Item_Cultivation_HeadBase)(this)).u_ComArrangeStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
