namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_TeamCharacterBase : BaseComponent
	{
		public enum EIsEmpty
		{
			Yes,
			No
		}

		public enum EIsChampion
		{
			Yes,
			No
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_TeamCharacter";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamCharacter.prefab";

		public UIStateBinder u_ComIsEmpty { get; private set; }

		public UIStateBinder u_ComIsChampion { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public Image u_ComImg_CharacterImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamCharacterBase)(this)).u_ComIsEmpty = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsEmpty")));
			((Item_TeamCharacterBase)(this)).u_ComIsChampion = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsChampion")));
			((Item_TeamCharacterBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_TeamCharacterBase)(this)).u_ComImg_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CharacterImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsEmpty(EIsEmpty stateEnum)
		{
			((UIStateBinder)(((Item_TeamCharacterBase)(this)).u_ComIsEmpty)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsChampion(EIsChampion stateEnum)
		{
			((UIStateBinder)(((Item_TeamCharacterBase)(this)).u_ComIsChampion)).ApplyState(((int)stateEnum));
		}
	}
}
