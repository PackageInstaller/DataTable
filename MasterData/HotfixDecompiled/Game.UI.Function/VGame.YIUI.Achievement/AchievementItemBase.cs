namespace VGame.YIUI.Achievement
{
	public abstract class AchievementItemBase : BaseComponent
	{
		public enum ELevelSwitching
		{
			Gold,
			Silvery,
			Copper,
			HideAchieve
		}

		public enum EUnlocked
		{
			unLocked,
			Locked
		}

		public const string PkgName = "Achievement";

		public const string ResName = "AchievementItem";

		public const string ResLoadPath = "VGameUI/Achievement/Prefabs/DependentRes/Item/AchievementItem.prefab";

		public UIAnimationAdapter u_ComAchievementItemUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComLevelSwitching { get; private set; }

		public UIStateBinder u_ComUnlocked { get; private set; }

		public Image u_ComIcon_AwardImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_InfoTextMeshProUGUI { get; private set; }

		public RectTransform u_ComNode_TimeRectTransform { get; private set; }

		public RectTransform u_ComBtn_MidRectTransform { get; private set; }

		public RectTransform u_ComU_btnGetRewardObj { get; private set; }

		public RectTransform u_ComU_btnGoObj { get; private set; }

		public RectTransform u_ComNode_LayoutRectTransform { get; private set; }

		public RectTransform u_ComItem_RedPointRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public UIDataValueBool u_DataHasReward { get; private set; }

		public UIDataValueString u_DataAchievementName { get; private set; }

		public UIDataValueString u_DataCompleteTime { get; private set; }

		public UIDataValueBool u_DataShowRewardBtn { get; private set; }

		public Btn_Common_Mid u_UIBtn_Option { get; private set; }

		public Item_GoodsNew u_UIItem_GoodsNew { get; private set; }

		public Item_GoodsNew u_UIItem_GoodsNew_1 { get; private set; }

		public List<Item_GoodsNew> Item_GoodsNewList { get; private set; }

		public UIEventP0 u_EventOnClickBtn { get; private set; }

		protected UIEventHandleP0 u_EventOnClickBtnHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((AchievementItemBase)(this)).u_ComAchievementItemUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComAchievementItemUIAnimationAdapter")));
			((AchievementItemBase)(this)).u_ComLevelSwitching = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComLevelSwitching")));
			((AchievementItemBase)(this)).u_ComUnlocked = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComUnlocked")));
			((AchievementItemBase)(this)).u_ComIcon_AwardImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIcon_AwardImage")));
			((AchievementItemBase)(this)).u_ComTxt_InfoTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_InfoTextMeshProUGUI")));
			((AchievementItemBase)(this)).u_ComNode_TimeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TimeRectTransform")));
			((AchievementItemBase)(this)).u_ComBtn_MidRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_MidRectTransform")));
			((AchievementItemBase)(this)).u_ComU_btnGetRewardObj = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComU_btnGetRewardObj")));
			((AchievementItemBase)(this)).u_ComU_btnGoObj = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComU_btnGoObj")));
			((AchievementItemBase)(this)).u_ComNode_LayoutRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_LayoutRectTransform")));
			((AchievementItemBase)(this)).u_ComItem_RedPointRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComItem_RedPointRectTransform")));
			((AchievementItemBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((AchievementItemBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((AchievementItemBase)(this)).u_DataHasReward = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataHasReward")));
			((AchievementItemBase)(this)).u_DataAchievementName = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataAchievementName")));
			((AchievementItemBase)(this)).u_DataCompleteTime = (UIDataValueString)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueString>((string)("u_DataCompleteTime")));
			((AchievementItemBase)(this)).u_DataShowRewardBtn = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataShowRewardBtn")));
			((AchievementItemBase)(this)).u_EventOnClickBtn = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnClickBtn")));
			((AchievementItemBase)(this)).u_EventOnClickBtnHandle = (UIEventHandleP0)(((UIEventP0)(((AchievementItemBase)(this)).u_EventOnClickBtn)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnClickBtnAction))));
			((AchievementItemBase)(this)).u_UIBtn_Option = (Btn_Common_Mid)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Mid>((string)("Btn_Option")));
			((AchievementItemBase)(this)).u_UIItem_GoodsNew = (Item_GoodsNew)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_GoodsNew>((string)("Item_GoodsNew")));
			((AchievementItemBase)(this)).u_UIItem_GoodsNew_1 = (Item_GoodsNew)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_GoodsNew>((string)("Item_GoodsNew_1")));
			((AchievementItemBase)(this)).Item_GoodsNewList = (List<Item_GoodsNew>)(new List<Item_GoodsNew>(2)
			{
				((AchievementItemBase)(this)).u_UIItem_GoodsNew,
				((AchievementItemBase)(this)).u_UIItem_GoodsNew_1
			});
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((AchievementItemBase)(this)).u_EventOnClickBtn)).Remove((UIEventHandleP0)(((AchievementItemBase)(this)).u_EventOnClickBtnHandle));
		}

		protected virtual void OnEventOnClickBtnAction()
		{
		}

		public virtual void ApplyStateLevelSwitching(ELevelSwitching stateEnum)
		{
			((UIStateBinder)(((AchievementItemBase)(this)).u_ComLevelSwitching)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateUnlocked(EUnlocked stateEnum)
		{
			((UIStateBinder)(((AchievementItemBase)(this)).u_ComUnlocked)).ApplyState(((int)stateEnum));
		}
	}
}
