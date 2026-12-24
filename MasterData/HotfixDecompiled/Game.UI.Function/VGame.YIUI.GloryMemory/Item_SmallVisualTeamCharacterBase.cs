namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_SmallVisualTeamCharacterBase : BaseComponent
	{
		public enum EIsEmpty
		{
			Yes,
			No
		}

		public enum EIsChampion
		{
			Champion,
			NotChampion
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_SmallVisualTeamCharacter";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_SmallVisualTeamCharacter.prefab";

		public UIStateBinder u_ComItem_SmallVisualTeamCharacterUIStateBinder { get; private set; }

		public UIStateBinder u_ComItem_SmallVisualTeamCharacterUIStateBinder_1 { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SmallVisualTeamCharacterBase)(this)).u_ComItem_SmallVisualTeamCharacterUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_SmallVisualTeamCharacterUIStateBinder")));
			((Item_SmallVisualTeamCharacterBase)(this)).u_ComItem_SmallVisualTeamCharacterUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_SmallVisualTeamCharacterUIStateBinder_1")));
			((Item_SmallVisualTeamCharacterBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsEmpty(EIsEmpty stateEnum)
		{
			((UIStateBinder)(((Item_SmallVisualTeamCharacterBase)(this)).u_ComItem_SmallVisualTeamCharacterUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsChampion(EIsChampion stateEnum)
		{
			((UIStateBinder)(((Item_SmallVisualTeamCharacterBase)(this)).u_ComItem_SmallVisualTeamCharacterUIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
