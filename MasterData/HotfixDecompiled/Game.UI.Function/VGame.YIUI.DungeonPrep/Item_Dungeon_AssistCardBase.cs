namespace VGame.YIUI.DungeonPrep
{
	public abstract class Item_Dungeon_AssistCardBase : BaseComponent
	{
		public enum ECardStates
		{
			Normal,
			Empty
		}

		public enum EEmptyStates
		{
			Add,
			None
		}

		public const string PkgName = "DungeonPrep";

		public const string ResName = "Item_Dungeon_AssistCard";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Dungeon_AssistCard.prefab";

		public UIStateBinder u_ComCardStates { get; private set; }

		public UIStateBinder u_ComEmptyStates { get; private set; }

		public UIAnimationAdapter u_ComItem_Dungeon_AssistCardUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtnUIButton { get; private set; }

		public ProceduralImage u_ComImg_MaskProceduralImage { get; private set; }

		public Item_AssistCardSelect u_UIItem_AssistCardSelect { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Dungeon_AssistCardBase)(this)).u_ComCardStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCardStates")));
			((Item_Dungeon_AssistCardBase)(this)).u_ComEmptyStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComEmptyStates")));
			((Item_Dungeon_AssistCardBase)(this)).u_ComItem_Dungeon_AssistCardUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Dungeon_AssistCardUIAnimationAdapter")));
			((Item_Dungeon_AssistCardBase)(this)).u_ComBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnUIButton")));
			((Item_Dungeon_AssistCardBase)(this)).u_ComImg_MaskProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComImg_MaskProceduralImage")));
			((Item_Dungeon_AssistCardBase)(this)).u_UIItem_AssistCardSelect = (Item_AssistCardSelect)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_AssistCardSelect>((string)("Item_AssistCardSelect")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateCardStates(ECardStates stateEnum)
		{
			((UIStateBinder)(((Item_Dungeon_AssistCardBase)(this)).u_ComCardStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateEmptyStates(EEmptyStates stateEnum)
		{
			((UIStateBinder)(((Item_Dungeon_AssistCardBase)(this)).u_ComEmptyStates)).ApplyState(((int)stateEnum));
		}
	}
}
