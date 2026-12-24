namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_BoxLogicHeadBase : BaseComponent
	{
		public enum Estates
		{
			State0_normal,
			State1_empty
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_BoxLogicHead";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_BoxLogicHead.prefab";

		public Image u_ComImg_HeadImage { get; private set; }

		public UIStateBinder u_ComItem_BoxLogicHeadUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BoxLogicHeadBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_BoxLogicHeadBase)(this)).u_ComItem_BoxLogicHeadUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_BoxLogicHeadUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStatestates(Estates stateEnum)
		{
			((UIStateBinder)(((Item_BoxLogicHeadBase)(this)).u_ComItem_BoxLogicHeadUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
