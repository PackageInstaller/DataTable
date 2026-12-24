namespace VGame.YIUI.CultivationSchedule
{
	public abstract class Item_ScheduleList_Head_SmallBase : BaseComponent
	{
		public enum EisSupport
		{
			notSupport,
			Support
		}

		public const string PkgName = "CultivationSchedule";

		public const string ResName = "Item_ScheduleList_Head_Small";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/New/Item_ScheduleList_Head_Small.prefab";

		public UIStateBinder u_ComIsSupport { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public RectTransform u_ComImg_HostRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ScheduleList_Head_SmallBase)(this)).u_ComIsSupport = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsSupport")));
			((Item_ScheduleList_Head_SmallBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
			((Item_ScheduleList_Head_SmallBase)(this)).u_ComImg_HostRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_HostRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateisSupport(EisSupport stateEnum)
		{
			((UIStateBinder)(((Item_ScheduleList_Head_SmallBase)(this)).u_ComIsSupport)).ApplyState(((int)stateEnum));
		}
	}
}
