namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_CharacterDetailsBase : BaseComponent
	{
		public enum ECharacterColor
		{
			Orange,
			Green,
			Pink
		}

		public enum EIsChampion
		{
			Champion,
			NotChampion
		}

		public enum EIsLeader
		{
			Leader,
			NotLeader
		}

		public enum EIsEmpty
		{
			Empty,
			NotEmpty
		}

		public enum ESkillGrade
		{
			Grey,
			Green,
			Blue,
			Purple,
			Yellow
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_CharacterDetails";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_CharacterDetails.prefab";

		public UIStateBinder u_ComCharacterColor { get; private set; }

		public UIStateBinder u_ComIsChampion { get; private set; }

		public UIStateBinder u_ComIsLeader { get; private set; }

		public UIStateBinder u_ComIsEmpty { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComSkillGrade { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_AttributeYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComSkillRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_SkillDescTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SkillNameTextMeshProUGUI { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public Image u_ComImg_CharacterImage { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_CharacterStarsYIUIMatchUIElementSlot { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CharacterDetailsBase)(this)).u_ComCharacterColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCharacterColor")));
			((Item_CharacterDetailsBase)(this)).u_ComIsChampion = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsChampion")));
			((Item_CharacterDetailsBase)(this)).u_ComIsLeader = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsLeader")));
			((Item_CharacterDetailsBase)(this)).u_ComIsEmpty = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsEmpty")));
			((Item_CharacterDetailsBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_CharacterDetailsBase)(this)).u_ComSkillGrade = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSkillGrade")));
			((Item_CharacterDetailsBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_CharacterDetailsBase)(this)).u_ComSlot_AttributeYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_AttributeYIUIMatchUIElementSlot")));
			((Item_CharacterDetailsBase)(this)).u_ComSkillRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSkillRectTransform")));
			((Item_CharacterDetailsBase)(this)).u_ComTxt_SkillDescTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SkillDescTextMeshProUGUI")));
			((Item_CharacterDetailsBase)(this)).u_ComTxt_SkillNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SkillNameTextMeshProUGUI")));
			((Item_CharacterDetailsBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_CharacterDetailsBase)(this)).u_ComImg_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CharacterImage")));
			((Item_CharacterDetailsBase)(this)).u_ComSlot_CharacterStarsYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_CharacterStarsYIUIMatchUIElementSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateCharacterColor(ECharacterColor stateEnum)
		{
			((UIStateBinder)(((Item_CharacterDetailsBase)(this)).u_ComCharacterColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsChampion(EIsChampion stateEnum)
		{
			((UIStateBinder)(((Item_CharacterDetailsBase)(this)).u_ComIsChampion)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsLeader(EIsLeader stateEnum)
		{
			((UIStateBinder)(((Item_CharacterDetailsBase)(this)).u_ComIsLeader)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsEmpty(EIsEmpty stateEnum)
		{
			((UIStateBinder)(((Item_CharacterDetailsBase)(this)).u_ComIsEmpty)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSkillGrade(ESkillGrade stateEnum)
		{
			((UIStateBinder)(((Item_CharacterDetailsBase)(this)).u_ComSkillGrade)).ApplyState(((int)stateEnum));
		}
	}
}
