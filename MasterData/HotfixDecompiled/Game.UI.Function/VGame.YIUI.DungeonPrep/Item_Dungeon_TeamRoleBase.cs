namespace VGame.YIUI.DungeonPrep
{
	public abstract class Item_Dungeon_TeamRoleBase : BaseComponent
	{
		public enum EEmptyStates
		{
			Add,
			Lock,
			None
		}

		public const string PkgName = "DungeonPrep";

		public const string ResName = "Item_Dungeon_TeamRole";

		public const string ResLoadPath = "VGameUI/DungeonPrep/Prefabs/DependentRes/Item_Dungeon_TeamRole.prefab";

		public UIStateBinder u_ComEmptyStates { get; private set; }

		public UIAnimationAdapter u_ComItem_Dungeon_TeamRoleUIAnimationAdapter { get; private set; }

		public RectTransform u_ComEmptyRectTransform { get; private set; }

		public UIButton u_ComBtnUIButton { get; private set; }

		public RectTransform u_ComNormalRectTransform { get; private set; }

		public RawImage u_ComImg_CharacterImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NumTextMeshProUGUI { get; private set; }

		public UIButton u_ComStatusUIButton { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComCaptainRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_SpecialityYIUIMatchUIElementSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_AttriValueYIUIMatchUIElementSlot { get; private set; }

		public ProceduralImage u_ComImg_MaskProceduralImage { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Dungeon_TeamRoleBase)(this)).u_ComEmptyStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComEmptyStates")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComItem_Dungeon_TeamRoleUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_Dungeon_TeamRoleUIAnimationAdapter")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComEmptyRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComEmptyRectTransform")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtnUIButton")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComNormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalRectTransform")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_CharacterImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImg_CharacterImage")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NumTextMeshProUGUI")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComStatusUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComStatusUIButton")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComCaptainRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCaptainRectTransform")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComSlot_SpecialityYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_SpecialityYIUIMatchUIElementSlot")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComSlot_AttriValueYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_AttriValueYIUIMatchUIElementSlot")));
			((Item_Dungeon_TeamRoleBase)(this)).u_ComImg_MaskProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComImg_MaskProceduralImage")));
			((Item_Dungeon_TeamRoleBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_Dungeon_TeamRoleBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_Dungeon_TeamRoleBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_Dungeon_TeamRoleBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_Dungeon_TeamRoleBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateEmptyStates(EEmptyStates stateEnum)
		{
			((UIStateBinder)(((Item_Dungeon_TeamRoleBase)(this)).u_ComEmptyStates)).ApplyState(((int)stateEnum));
		}
	}
}
