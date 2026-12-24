namespace VGame.YIUI.GloryMemory
{
	public abstract class Group_TeamMembersBase : BaseComponent
	{
		public enum ECharacterStates
		{

		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Group_TeamMembers";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Group_TeamMembers.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComCharacterStates { get; private set; }

		public Image u_ComImg_LogoImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Member_1YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Member_2YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Member_3YIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Member_4YIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_ExplainTextMeshProUGUI { get; private set; }

		public Item_TeamStoryCharacter u_UIItem_TeamStoryCharacter_1 { get; private set; }

		public Item_TeamStoryCharacter u_UIItem_TeamStoryCharacter_2 { get; private set; }

		public Item_TeamStoryCharacter u_UIItem_TeamStoryCharacter_3 { get; private set; }

		public Item_TeamStoryCharacter u_UIItem_TeamStoryCharacter_4 { get; private set; }

		public List<Item_TeamStoryCharacter> Item_TeamStoryCharacterList { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_TeamMembersBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Group_TeamMembersBase)(this)).u_ComCharacterStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCharacterStates")));
			((Group_TeamMembersBase)(this)).u_ComImg_LogoImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_LogoImage")));
			((Group_TeamMembersBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Group_TeamMembersBase)(this)).u_ComSlot_Member_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Member_1YIUIPrefabSlot")));
			((Group_TeamMembersBase)(this)).u_ComSlot_Member_2YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Member_2YIUIPrefabSlot")));
			((Group_TeamMembersBase)(this)).u_ComSlot_Member_3YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Member_3YIUIPrefabSlot")));
			((Group_TeamMembersBase)(this)).u_ComSlot_Member_4YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Member_4YIUIPrefabSlot")));
			((Group_TeamMembersBase)(this)).u_ComTxt_ExplainTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ExplainTextMeshProUGUI")));
			((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_1 = (Item_TeamStoryCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamStoryCharacter>((RectTransform)(((Group_TeamMembersBase)(this)).u_ComSlot_Member_1YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamStoryCharacter_1"), (UIBase)(((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_1));
			((Group_TeamMembersBase)(this)).u_ComSlot_Member_1YIUIPrefabSlot.rumTimeChildUIBase = ((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_1;
			((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_2 = (Item_TeamStoryCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamStoryCharacter>((RectTransform)(((Group_TeamMembersBase)(this)).u_ComSlot_Member_2YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamStoryCharacter_2"), (UIBase)(((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_2));
			((Group_TeamMembersBase)(this)).u_ComSlot_Member_2YIUIPrefabSlot.rumTimeChildUIBase = ((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_2;
			((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_3 = (Item_TeamStoryCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamStoryCharacter>((RectTransform)(((Group_TeamMembersBase)(this)).u_ComSlot_Member_3YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamStoryCharacter_3"), (UIBase)(((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_3));
			((Group_TeamMembersBase)(this)).u_ComSlot_Member_3YIUIPrefabSlot.rumTimeChildUIBase = ((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_3;
			((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_4 = (Item_TeamStoryCharacter)(YIUIFactory.InstantiateResetToFullScreen<Item_TeamStoryCharacter>((RectTransform)(((Group_TeamMembersBase)(this)).u_ComSlot_Member_4YIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIItem_TeamStoryCharacter_4"), (UIBase)(((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_4));
			((Group_TeamMembersBase)(this)).u_ComSlot_Member_4YIUIPrefabSlot.rumTimeChildUIBase = ((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_4;
			((Group_TeamMembersBase)(this)).Item_TeamStoryCharacterList = (List<Item_TeamStoryCharacter>)(new List<Item_TeamStoryCharacter>(ExprUtility.Add((2018297415), (-2018297411)))
			{
				((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_1,
				((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_2,
				((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_3,
				((Group_TeamMembersBase)(this)).u_UIItem_TeamStoryCharacter_4
			});
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateCharacterStates(ECharacterStates stateEnum)
		{
			((UIStateBinder)(((Group_TeamMembersBase)(this)).u_ComCharacterStates)).ApplyState(((int)stateEnum));
		}
	}
}
