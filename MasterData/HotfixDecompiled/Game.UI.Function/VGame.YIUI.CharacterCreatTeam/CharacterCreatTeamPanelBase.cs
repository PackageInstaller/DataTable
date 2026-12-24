namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class CharacterCreatTeamPanelBase : BasePanel
	{
		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "CharacterCreatTeamPanel";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/CharacterCreatTeamPanel.prefab";

		public static string CharacterSpeciality = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/CharacterSpeciality.prefab";

		public static string Item_Attribute_big = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/Item_Attribute_big.prefab";

		public static string Item_AvatarFrame = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/Item_AvatarFrame.prefab";

		public static string Item_SkillRating = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/Item_SkillRating.prefab";

		public static string Item_SwitchItem = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/Item_SwitchItem.prefab";

		public static string RoleItem = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/RoleItem.prefab";

		public static string StarLevelItem = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/StarLevelItem.prefab";

		public static string TeamerItem = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/TeamerItem.prefab";

		public static string Btn_MenuPath = "VGameUI/Common/Prefabs/Item/Btn_Menu.prefab";

		public override EWindowOption WindowOption => (EWindowOption)(0);

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)(0);

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)(1) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)(0);

		public UIAnimationAdapter u_ComCharacterCreatTeamPanelUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComCommonCopyProcessBgUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCommissionTipsRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect u_ComLoopScrollVerticalGroupLoopHorizontalScrollRect { get; private set; }

		public Image u_ComBtn_StatusImage { get; private set; }

		public YIUIButton u_ComBtn_StatusYIUIButton { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_TeamYIUIMatchUIElementSlot { get; private set; }

		public Panel_Back u_UIPanel_Back { get; private set; }

		public Item_AvatarFrame u_UIItem_AvatarFrame { get; private set; }

		public Btn_Common_Big u_UIBtn_Common_Big { get; private set; }

		public SwitchTeamPopup u_UISwitchTeamPopup { get; private set; }

		public UIEventP0 u_EventBtnStatus { get; private set; }

		protected UIEventHandleP0 u_EventBtnStatusHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(CharacterSpeciality);
			lstRes.Add(Item_Attribute_big);
			lstRes.Add(Item_AvatarFrame);
			lstRes.Add(Item_SkillRating);
			lstRes.Add(Item_SwitchItem);
			lstRes.Add(RoleItem);
			lstRes.Add(StarLevelItem);
			lstRes.Add(TeamerItem);
			lstRes.Add(Btn_MenuPath);
		}

		protected sealed override void UIBind()
		{
			((CharacterCreatTeamPanelBase)(this)).u_ComCharacterCreatTeamPanelUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCharacterCreatTeamPanelUIAnimationAdapter")));
			((CharacterCreatTeamPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComCommonCopyProcessBgUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = ((CharacterCreatTeamPanelBase)(this)).u_ComCommonCopyProcessBgUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((CharacterCreatTeamPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
			((CharacterCreatTeamPanelBase)(this)).u_ComCommissionTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCommissionTipsRectTransform")));
			((CharacterCreatTeamPanelBase)(this)).u_ComLoopScrollVerticalGroupLoopHorizontalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect>((string)("u_ComLoopScrollVerticalGroupLoopHorizontalScrollRect")));
			((CharacterCreatTeamPanelBase)(this)).u_ComBtn_StatusImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComBtn_StatusImage")));
			((CharacterCreatTeamPanelBase)(this)).u_ComBtn_StatusYIUIButton = (YIUIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIButton>((string)("u_ComBtn_StatusYIUIButton")));
			((CharacterCreatTeamPanelBase)(this)).u_ComSlot_TeamYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_TeamYIUIMatchUIElementSlot")));
			((CharacterCreatTeamPanelBase)(this)).u_EventBtnStatus = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBtnStatus")));
			((CharacterCreatTeamPanelBase)(this)).u_EventBtnStatusHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterCreatTeamPanelBase)(this)).u_EventBtnStatus)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBtnStatusAction))));
			((CharacterCreatTeamPanelBase)(this)).u_UIPanel_Back = (Panel_Back)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_Back>((string)("Panel_Back")));
			((CharacterCreatTeamPanelBase)(this)).u_UIItem_AvatarFrame = (Item_AvatarFrame)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_AvatarFrame>((string)("Item_AvatarFrame")));
			((CharacterCreatTeamPanelBase)(this)).u_UIBtn_Common_Big = (Btn_Common_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Big>((string)("Btn_Common_Big")));
			((CharacterCreatTeamPanelBase)(this)).u_UISwitchTeamPopup = (SwitchTeamPopup)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<SwitchTeamPopup>((string)("SwitchTeamPopup")));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CharacterCreatTeamPanelBase)(this)).u_EventBtnStatus)).Remove((UIEventHandleP0)(((CharacterCreatTeamPanelBase)(this)).u_EventBtnStatusHandle));
		}

		protected virtual void OnEventBtnStatusAction()
		{
		}
	}
}
