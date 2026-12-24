namespace VGame.YIUI.PVPTreasureChest
{
	public abstract class Item_BoxProgressBase : BaseComponent
	{
		public enum ESlider
		{
			Completed,
			Unfinished,
			Current
		}

		public enum ETap
		{
			Win,
			Lose,
			Current
		}

		public const string PkgName = "PVPTreasureChest";

		public const string ResName = "Item_BoxProgress";

		public const string ResLoadPath = "VGameUI/PVPTreasureChest/Prefabs/DependentRes/Item_BoxProgress.prefab";

		public UIStateBinder u_ComItem_BoxProgressUIStateBinder { get; private set; }

		public UIStateBinder u_ComTap { get; private set; }

		public UIAnimationAdapter u_ComItem_BoxProgressUIAnimationAdapter { get; private set; }

		public RectTransform u_ComArrowRectTransform { get; private set; }

		public RectTransform u_ComTapsRectTransform { get; private set; }

		public UIDataValueString u_DataRound { get; private set; }

		public UIDataValueInt u_DataRoundNum { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BoxProgressBase)(this)).u_ComItem_BoxProgressUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_BoxProgressUIStateBinder")));
			((Item_BoxProgressBase)(this)).u_ComTap = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTap")));
			((Item_BoxProgressBase)(this)).u_ComItem_BoxProgressUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_BoxProgressUIAnimationAdapter")));
			((Item_BoxProgressBase)(this)).u_ComArrowRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComArrowRectTransform")));
			((Item_BoxProgressBase)(this)).u_ComTapsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTapsRectTransform")));
			((Item_BoxProgressBase)(this)).u_DataRound = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataRound")));
			((Item_BoxProgressBase)(this)).u_DataRoundNum = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataRoundNum")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSlider(ESlider stateEnum)
		{
			((UIStateBinder)(((Item_BoxProgressBase)(this)).u_ComItem_BoxProgressUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTap(ETap stateEnum)
		{
			((UIStateBinder)(((Item_BoxProgressBase)(this)).u_ComTap)).ApplyState(((int)stateEnum));
		}
	}
}
