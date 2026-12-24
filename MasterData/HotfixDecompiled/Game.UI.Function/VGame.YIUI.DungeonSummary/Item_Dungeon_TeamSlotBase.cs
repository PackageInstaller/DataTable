namespace VGame.YIUI.DungeonSummary
{
	public abstract class Item_Dungeon_TeamSlotBase : BaseComponent
	{
		public enum ESlotStates
		{
			Normal,
			Empty
		}

		public enum EIsCaptain
		{
			Yes,
			No
		}

		public const string PkgName = "DungeonSummary";

		public const string ResName = "Item_Dungeon_TeamSlot";

		public const string ResLoadPath = "VGameUI/DungeonSummary/Prefabs/DependentRes/Item_Dungeon_TeamSlot.prefab";

		public UIStateBinder u_ComSlotStates { get; private set; }

		public UIStateBinder u_ComIsCaptain { get; private set; }

		public UIAnimationAdapter u_ComItem_Dungeon_TeamSlotUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImg_CharavterImage { get; private set; }

		public RawImage u_ComImg_CharavterRawImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Dungeon_TeamSlotBase)(this)).u_ComSlotStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSlotStates")));
			((Item_Dungeon_TeamSlotBase)(this)).u_ComIsCaptain = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsCaptain")));
			((Item_Dungeon_TeamSlotBase)(this)).u_ComItem_Dungeon_TeamSlotUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Dungeon_TeamSlotUIAnimationAdapter")));
			((Item_Dungeon_TeamSlotBase)(this)).u_ComImg_CharavterImage = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_CharavterImage")));
			((Item_Dungeon_TeamSlotBase)(this)).u_ComImg_CharavterRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImg_CharavterRawImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateSlotStates(ESlotStates stateEnum)
		{
			((UIStateBinder)(((Item_Dungeon_TeamSlotBase)(this)).u_ComSlotStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsCaptain(EIsCaptain stateEnum)
		{
			((UIStateBinder)(((Item_Dungeon_TeamSlotBase)(this)).u_ComIsCaptain)).ApplyState(((int)stateEnum));
		}
	}
}
