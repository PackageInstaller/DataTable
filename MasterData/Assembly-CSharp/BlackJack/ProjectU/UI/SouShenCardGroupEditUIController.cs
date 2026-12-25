using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditUIController : UIControllerBase
{
	public Action<int, int> EventOnDetailButtonClick;

	public Action<int, ENSouShenCardGroupCardType, bool> EventOnCardModify;

	public Action EventOnDelGroup;

	public Action EventOnGetExportCode;

	public Action EventOnReplaceByImportCode;

	private int m_groupId;

	private List<int> m_panelCardIds = new List<int>();

	private List<int> m_panelCostTypes = new List<int>();

	private List<int> m_tmpIds = new List<int>();

	private SouShenCardGroupEditButtonGroupController m_editPanelCtrl;

	private SouShenCardGroupRefinerSkillController m_refineSkillCtrl;

	private SouShenCardGroupCostPreviewController m_previewCtrl;

	private GameObjectPool<SouShenCardGroupEditLeftItemUIController> m_leftEmptyPool;

	private GameObjectPool<SouShenCardGroupEditLeftItemUIController> m_leftCharPool;

	private GameObjectPool<SouShenCardGroupEditLeftItemUIController> m_leftMonsterPool;

	private GameObjectPool<SouShenCardGroupEditLeftItemUIController> m_leftSpellPool;

	private ENSouShenCardGroupViewType m_viewType = ENSouShenCardGroupViewType.Have;

	private ENSouShenCardGroupCardType m_cardType;

	private CharFiltrateInfo m_heroFiltrateInfo = new CharFiltrateInfo();

	private bool m_delCharacterTip = true;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/ListButton", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_panelTypeBtnParent;

	[AutoBind("./Detail/PreviewPopup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_previewCloseBtn;

	[AutoBind("./Detail/PreviewPopup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_previewStateCtrl;

	[AutoBind("./Detail/PreviewPopup/Detail/Symbol/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_cardPreviewParent;

	[AutoBind("./Detail/PreviewPopup/Detail/Power/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_costPreviewParent;

	[AutoBind("./Detail/EditPopup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_editTrans;

	[AutoBind("./Detail/LeftGroup/ButtonGroup/TipsButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hintBtn;

	[AutoBind("./Detail/LeftGroup/ButtonGroup/ListButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_editBtn;

	[AutoBind("./Detail/LeftGroup/ButtonGroup/FeeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_previewBtn;

	[AutoBind("./Detail/LeftGroup/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_refinerCtrl;

	[AutoBind("./Detail/LeftGroup/HeadGroup/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_refinerHeadImg;

	[AutoBind("./Detail/LeftGroup/HeadGroup/DetailScorllView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillIconDesc;

	[AutoBind("./Detail/LeftGroup/HeadGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public InputField m_nameTxt;

	[AutoBind("./Detail/LeftGroup/ValueGroup2/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardNumTxt;

	[AutoBind("./Detail/LeftGroup/ValueGroup1/Text (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_refinerNumTxt;

	[AutoBind("./Detail/LeftGroup/ArraySrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_selectCardScroll;

	[AutoBind("./Detail/LeftGroup/ArraySrollView/Prefab/HeroPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_leftCharPrefab;

	[AutoBind("./Detail/LeftGroup/ArraySrollView/Prefab/MonsterPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_leftMonsterPrefab;

	[AutoBind("./Detail/LeftGroup/ArraySrollView/Prefab/SpellPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_leftSpellPrefab;

	[AutoBind("./Detail/LeftGroup/ArraySrollView/Prefab/EmptyPrefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_leftEmptyPrefab;

	[AutoBind("./Detail/RightGroup/SelectGroup/ListGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_costBtnParent;

	[AutoBind("./Detail/RightGroup/SelectGroup/FeeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_viewTypeBtn;

	[AutoBind("./Detail/RightGroup/SelectGroup/FeeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_viewTypeCtrl;

	[AutoBind("./Detail/RightGroup/SelectGroup/CharFilterButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_charFilterBtn;

	[AutoBind("./Detail/RightGroup/GroupingScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_refineScroll;

	[AutoBind("./Detail/RightGroup/GroupingScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_refinePool;

	[AutoBind("./Detail/RightGroup/GroupingScrollView/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_refinePrefabParent;

	[AutoBind("./Detail/RightGroup/ItemCharScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_charScroll;

	[AutoBind("./Detail/RightGroup/ItemCharScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_charPool;

	[AutoBind("./Detail/RightGroup/ItemCharScrollView/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_charPrefabParent;

	[AutoBind("./Detail/RightGroup/ItemMonsScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_monsterScroll;

	[AutoBind("./Detail/RightGroup/ItemMonsScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_monsterPool;

	[AutoBind("./Detail/RightGroup/ItemMonsScrollView/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_monsterPrefabParent;

	[AutoBind("./Detail/RightGroup/ItemSpellScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_spellScroll;

	[AutoBind("./Detail/RightGroup/ItemSpellScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_spellPool;

	[AutoBind("./Detail/RightGroup/ItemSpellScrollView/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_spellPrefabParent;

	[AutoBind("./Detail/RightGroup/ItemScrollViewFlag", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bgFlagScroll;

	private int MaxCost => m_costBtnParent.childCount;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_editPanelCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditButtonGroupController>(m_editTrans.gameObject);
		m_editBtn.OnClick.AddListener(() =>
		{
			m_editPanelCtrl.Show();
		});
		m_editPanelCtrl.EventOnEdit2BtnClick = OnCopyCodeBtnClick;
		m_editPanelCtrl.EventOnEdit3BtnClick = OnReplaceByImportCodeBtnClick;
		m_editPanelCtrl.EventOnEdit4BtnClick = OnDelGroupBtnClick;
		m_previewCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupCostPreviewController>(m_previewStateCtrl.gameObject);
		m_previewCtrl.Init(m_cardPreviewParent, m_costPreviewParent);
		m_previewBtn.OnClick.AddListener(OnShowPreviewBtnClick);
		m_previewCloseBtn.OnClick.AddListener(() =>
		{
			m_previewStateCtrl.SetToUIStateExtra("Out");
		});
		m_refineSkillCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupRefinerSkillController>(m_refinerCtrl.gameObject);
		m_refineSkillCtrl.Init(null, m_skillIconDesc, m_refinerHeadImg);
		m_viewTypeBtn.OnClick.AddListener(OnChgViewTypeBtnClick);
		m_charFilterBtn.OnClick.AddListener(OnCharFilterBtnClick);
		for (int num = 0; num < m_panelTypeBtnParent.childCount; num++)
		{
			int idx = num;
			m_panelTypeBtnParent.GetChild(num).GetComponent<ButtonEx>().OnClick.AddListener(() =>
			{
				UpdateRedPoint();
				ChangeRightScrollToType((ENSouShenCardGroupCardType)idx, p2: false, p3: true);
				UpdatePanelCost();
			});
		}
		for (int num2 = 0; num2 < m_costBtnParent.childCount; num2++)
		{
			int idx2 = num2;
			ButtonEx component = m_costBtnParent.GetChild(num2).GetComponent<ButtonEx>();
			component.SetCanTriggerLongPress(p1: true);
			component.OnClick.AddListener(() =>
			{
				OnChgPanelToCostBtnClick(idx2 + 1);
			});
			component.onLongPressEnd.AddListener(OnClearPanelCostBtnClick);
		}
		m_refinePool.CreatePools();
		m_refinePool.EventOnPoolObjectCreated += OnRefinePoolObjectCreated;
		m_charPool.CreatePools();
		m_charPool.EventOnPoolObjectCreated += OnCharPoolObjectCreated;
		m_monsterPool.CreatePools();
		m_monsterPool.EventOnPoolObjectCreated += OnMonsterPoolObjectCreated;
		m_spellPool.CreatePools();
		m_spellPool.EventOnPoolObjectCreated += OnSpellPoolObjectCreated;
		m_charScroll.onValueChanged.AddListener(OnScrollValueChange);
		m_spellScroll.onValueChanged.AddListener(OnScrollValueChange);
		m_monsterScroll.onValueChanged.AddListener(OnScrollValueChange);
		m_leftEmptyPool = new GameObjectPool<SouShenCardGroupEditLeftItemUIController>();
		m_leftEmptyPool.Setup(m_leftEmptyPrefab.gameObject, m_selectCardScroll.gameObject);
		m_leftCharPool = new GameObjectPool<SouShenCardGroupEditLeftItemUIController>();
		m_leftCharPool.Setup(m_leftCharPrefab.gameObject, m_selectCardScroll.gameObject);
		m_leftMonsterPool = new GameObjectPool<SouShenCardGroupEditLeftItemUIController>();
		m_leftMonsterPool.Setup(m_leftMonsterPrefab.gameObject, m_selectCardScroll.gameObject);
		m_leftSpellPool = new GameObjectPool<SouShenCardGroupEditLeftItemUIController>();
		m_leftSpellPool.Setup(m_leftSpellPrefab.gameObject, m_selectCardScroll.gameObject);
		m_nameTxt.onEndEdit.AddListener(OnChangeGroupName);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1, int p2)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		SouShenCardGroupInfo souShenCardGroupInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024IFe(p2) : null);
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && souShenCardGroupInfo != null)
		{
			m_groupId = p2;
			m_nameTxt.text = SouShenCardGroupEditUtil.GetGroupName(souShenCardGroupInfo);
			int groupCardCount = SouShenCardGroupEditUtil.GetGroupCardCount(souShenCardGroupInfo);
			string text = "<color=#FF1818FF>{0}/{1}</color>";
			string text2 = "<color=#6B4129FF>{0}/{1}</color>";
			string format = ((groupCardCount >= ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum) ? text2 : text);
			m_cardNumTxt.text = string.Format(format, groupCardCount, ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum);
			format = ((souShenCardGroupInfo.MonsterRefinerId > 0) ? text2 : text);
			m_refinerNumTxt.text = $"<color=#6B4129FF>{souShenCardGroupInfo.CharacterCards.Count}</color>";
			m_refinerCtrl.SetToUIStateExtra((souShenCardGroupInfo.MonsterRefinerId > 0) ? "Normal" : "Empty");
			m_refineSkillCtrl.UpdateView(souShenCardGroupInfo.MonsterRefinerId);
			m_viewTypeCtrl.SetToUIStateExtra((m_viewType == ENSouShenCardGroupViewType.Have) ? "Owned" : "All");
			if (p1)
			{
				m_delCharacterTip = true;
				m_cardType = ((souShenCardGroupInfo.MonsterRefinerId > 0) ? ENSouShenCardGroupCardType.Character : ENSouShenCardGroupCardType.Refiner);
				m_heroFiltrateInfo.ClearValue();
				m_heroFiltrateInfo.AddValue(typeof(OwnStateCharFiltrateType), 1);
			}
			UpdateRedPoint();
			UpdateSelectCardListView();
			UpdateRightPanel(p1, p1);
		}
	}

	private void OnCharPoolObjectCreated(string p1, GameObject p2)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditRightItemUIController>(p2);
		souShenCardGroupEditRightItemUIController.Init(souShenCardGroupEditRightItemUIController);
		souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnCharUIItemNeedFill));
		souShenCardGroupEditRightItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnRightUIItemClick));
		souShenCardGroupEditRightItemUIController.EventOnDetailButtonClick = OnDetailButtonClick;
		souShenCardGroupEditRightItemUIController.EventOnSelectButtonClick = OnRightSelectTipClick;
	}

	private void OnRightUIItemClick(UIControllerBase p1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = p1 as SouShenCardGroupEditRightItemUIController;
		int cardId = souShenCardGroupEditRightItemUIController.CardId;
		ENSouShenCardGroupCardType cardType = souShenCardGroupEditRightItemUIController.CardType;
		bool flag = SouShenCardGroupEditUtil.IsCardInGroup(cardId, m_groupId, cardType);
		int cardNumInGroup = SouShenCardGroupEditUtil.GetCardNumInGroup(cardId, m_groupId, cardType);
		int cardNum = SouShenCardGroupEditUtil.GetCardNum(cardId, cardType);
		bool flag2 = !flag;
		if (cardType == ENSouShenCardGroupCardType.Monster || cardType == ENSouShenCardGroupCardType.Spell)
		{
			flag2 = !flag || (cardNumInGroup < ConfigDataSouShenConstInfo.ConstValue.OriginalCardNumMax && cardNumInGroup < cardNum);
		}
		if (flag2)
		{
			ModifyCard(souShenCardGroupEditRightItemUIController.CardId, m_groupId, souShenCardGroupEditRightItemUIController.CardType, p4: false, !flag2);
		}
	}

	private void OnRightSelectTipClick(int p1, int p2, ENSouShenCardGroupCardType p3)
	{
		ModifyCard(p1, p2, p3, p4: true);
	}

	private void OnCharUIItemNeedFill(UIControllerBase p1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = p1 as SouShenCardGroupEditRightItemUIController;
		souShenCardGroupEditRightItemUIController.UpdateView(m_panelCardIds.get_Item(souShenCardGroupEditRightItemUIController.ItemIndex), ENSouShenCardGroupCardType.Character, m_groupId);
	}

	private void OnMonsterPoolObjectCreated(string p1, GameObject p2)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditRightItemUIController>(p2);
		souShenCardGroupEditRightItemUIController.Init(souShenCardGroupEditRightItemUIController);
		souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnMonsterUIItemNeedFill));
		souShenCardGroupEditRightItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnRightUIItemClick));
		souShenCardGroupEditRightItemUIController.EventOnDetailButtonClick = OnDetailButtonClick;
		souShenCardGroupEditRightItemUIController.EventOnSelectButtonClick = OnRightSelectTipClick;
	}

	private void OnMonsterUIItemNeedFill(UIControllerBase p1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = p1 as SouShenCardGroupEditRightItemUIController;
		souShenCardGroupEditRightItemUIController.UpdateView(m_panelCardIds.get_Item(souShenCardGroupEditRightItemUIController.ItemIndex), ENSouShenCardGroupCardType.Monster, m_groupId);
	}

	private void OnRefinePoolObjectCreated(string p1, GameObject p2)
	{
		SouShenCardGroupEditRightRefinerUIController souShenCardGroupEditRightRefinerUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditRightRefinerUIController>(p2);
		souShenCardGroupEditRightRefinerUIController.Init(souShenCardGroupEditRightRefinerUIController);
		souShenCardGroupEditRightRefinerUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightRefinerUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnRefineUIItemNeedFill));
		souShenCardGroupEditRightRefinerUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightRefinerUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnRefineUIItemClick));
	}

	private void OnRefineUIItemClick(UIControllerBase p1)
	{
		SouShenCardGroupEditRightRefinerUIController souShenCardGroupEditRightRefinerUIController = p1 as SouShenCardGroupEditRightRefinerUIController;
		ModifyCard(souShenCardGroupEditRightRefinerUIController.RefinerCnfId, m_groupId, ENSouShenCardGroupCardType.Refiner, p4: true);
	}

	private void OnRefineUIItemNeedFill(UIControllerBase p1)
	{
		SouShenCardGroupEditRightRefinerUIController souShenCardGroupEditRightRefinerUIController = p1 as SouShenCardGroupEditRightRefinerUIController;
		souShenCardGroupEditRightRefinerUIController.UpdateView(m_panelCardIds.get_Item(souShenCardGroupEditRightRefinerUIController.ItemIndex), m_groupId);
	}

	private void OnSpellPoolObjectCreated(string p1, GameObject p2)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditRightItemUIController>(p2);
		souShenCardGroupEditRightItemUIController.Init(souShenCardGroupEditRightItemUIController);
		souShenCardGroupEditRightItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnRightUIItemClick));
		souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnSpellUIItemNeedFill));
		souShenCardGroupEditRightItemUIController.EventOnDetailButtonClick = OnDetailButtonClick;
		souShenCardGroupEditRightItemUIController.EventOnSelectButtonClick = OnRightSelectTipClick;
	}

	private void OnSpellUIItemNeedFill(UIControllerBase p1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = p1 as SouShenCardGroupEditRightItemUIController;
		souShenCardGroupEditRightItemUIController.UpdateView(m_panelCardIds.get_Item(souShenCardGroupEditRightItemUIController.ItemIndex), ENSouShenCardGroupCardType.Spell, m_groupId);
	}

	private void ChangeRightScrollToType(ENSouShenCardGroupCardType p1, bool p2, bool p3)
	{
		m_cardType = p1;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return;
		}
		for (int i = 0; i < m_panelTypeBtnParent.childCount; i++)
		{
			m_panelTypeBtnParent.GetChild(i).GetComponent<CommonUIStateController>().SetToUIStateExtra((p1 == (ENSouShenCardGroupCardType)i) ? "Select" : "Normal");
		}
		m_bgFlagScroll.SetActiveSafely(p1 != ENSouShenCardGroupCardType.Refiner);
		m_refineScroll.SetActiveSafely(p1 == ENSouShenCardGroupCardType.Refiner);
		m_charScroll.SetActiveSafely(p1 == ENSouShenCardGroupCardType.Character);
		m_monsterScroll.SetActiveSafely(p1 == ENSouShenCardGroupCardType.Monster);
		m_spellScroll.SetActiveSafely(p1 == ENSouShenCardGroupCardType.Spell);
		m_charFilterBtn.SetActiveSafely(p1 == ENSouShenCardGroupCardType.Character);
		m_viewTypeBtn.SetActiveSafely(p1 != ENSouShenCardGroupCardType.Character);
		if (p3)
		{
			m_panelCardIds.Clear();
			GetCardIdList(ref m_panelCardIds, p1, m_panelCostTypes, m_groupId);
			SortRightPanelCardIds(m_panelCardIds, p1);
		}
		LoopVerticalScrollRect loopVerticalScrollRect = null;
		if (p1 == ENSouShenCardGroupCardType.Refiner)
		{
			loopVerticalScrollRect = m_refineScroll;
		}
		if (p1 == ENSouShenCardGroupCardType.Character)
		{
			loopVerticalScrollRect = m_charScroll;
		}
		if (p1 == ENSouShenCardGroupCardType.Monster)
		{
			loopVerticalScrollRect = m_monsterScroll;
		}
		if (p1 == ENSouShenCardGroupCardType.Spell)
		{
			loopVerticalScrollRect = m_spellScroll;
		}
		if (!(null == loopVerticalScrollRect))
		{
			int childCount = loopVerticalScrollRect.content.childCount;
			p2 = p2 || childCount < 2;
			float verticalNormalizedPosition = loopVerticalScrollRect.verticalNormalizedPosition;
			loopVerticalScrollRect.totalCount = m_panelCardIds.Count;
			int num = ((!p2) ? loopVerticalScrollRect.StartItemIndex : 0);
			num = ((m_panelCardIds.Count > num) ? num : 0);
			loopVerticalScrollRect.RefillCells(num, p2);
			if (!p2)
			{
				loopVerticalScrollRect.verticalNormalizedPosition = verticalNormalizedPosition;
			}
			m_bgFlagScroll.content.anchoredPosition = loopVerticalScrollRect.content.anchoredPosition;
		}
	}

	private void GetCardIdList(ref List<int> p1, ENSouShenCardGroupCardType p2, List<int> p3, int p4)
	{
		if (p1 == null)
		{
			p1 = new List<int>();
		}
		p1.Clear();
		ENSouShenCardGroupViewType p5 = m_viewType;
		if (p2 == ENSouShenCardGroupCardType.Character)
		{
			bool flag = m_heroFiltrateInfo.ContainsValue(typeof(OwnStateCharFiltrateType), 2);
			bool flag2 = m_heroFiltrateInfo.ContainsValue(typeof(OwnStateCharFiltrateType), 1);
			p5 = (flag ? ENSouShenCardGroupViewType.NotHave : (flag2 ? ENSouShenCardGroupViewType.Have : ENSouShenCardGroupViewType.All));
		}
		SouShenCardGroupEditUtil.GetCardIdList(p2, ref p1, p5);
		for (int num = p1.Count - 1; num >= 0; num--)
		{
			int p6 = p1.get_Item(num);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ((p2 == ENSouShenCardGroupCardType.Refiner) ? null : ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p6));
			if (configDataSouShenCardInfo != null && configDataSouShenCardInfo.IsDisabled)
			{
				p1.RemoveAt(num);
			}
			else if (p2 != ENSouShenCardGroupCardType.Refiner)
			{
				int cardCost = SouShenCardGroupEditUtil.GetCardCost(p6, p2, p4);
				cardCost = Mathf.Clamp(cardCost, 1, MaxCost);
				if (p3 != null && p3.Count > 0 && !p3.Contains(cardCost))
				{
					p1.RemoveAt(num);
				}
			}
		}
		if (p2 != ENSouShenCardGroupCardType.Character)
		{
			return;
		}
		for (int num2 = p1.Count - 1; num2 >= 0; num2--)
		{
			if (!m_heroFiltrateInfo.FiltrateChar(p1.get_Item(num2)))
			{
				p1.RemoveAt(num2);
			}
		}
	}

	private void UpdateRightPanel(bool p1, bool p2)
	{
		UpdatePanelCost();
		for (int i = 0; i < m_panelTypeBtnParent.childCount; i++)
		{
			ENSouShenCardGroupCardType p3 = (ENSouShenCardGroupCardType)i;
			m_tmpIds.Clear();
			GetCardIdList(ref m_tmpIds, p3, m_panelCostTypes, m_groupId);
			m_panelTypeBtnParent.GetChild(i).Find("ValueText").GetComponent<Text>()
				.text = m_tmpIds.Count.ToString();
		}
		ChangeRightScrollToType(m_cardType, p1, p2);
	}

	private void SortRightPanelCardIds(List<int> p1, ENSouShenCardGroupCardType p2)
	{
		if (p1 == null || p1.Count < 2)
		{
			return;
		}
		if (p2 == ENSouShenCardGroupCardType.Refiner)
		{
			p1.Sort((int num, int num2) =>
			{
				bool flag = SouShenCardGroupEditUtil.HaveCard(num, p2);
				bool flag2 = SouShenCardGroupEditUtil.HaveCard(num2, p2);
				if (flag != flag2)
				{
					if (!flag)
					{
						return 1;
					}
					return -1;
				}
				Rarity rarity = SouShenCardGroupEditUtil.GetCardRarity(num, p2);
				if (CharacterUtil.IsURLCollectionChr(num))
				{
					rarity++;
				}
				Rarity rarity2 = SouShenCardGroupEditUtil.GetCardRarity(num2, p2);
				if (CharacterUtil.IsURLCollectionChr(num2))
				{
					rarity2++;
				}
				return (rarity != rarity2) ? (rarity2 - rarity) : (num2 - num);
			});
			return;
		}
		p1.Sort((int num, int num2) =>
		{
			bool flag = SouShenCardGroupEditUtil.HaveCard(num, p2);
			bool flag2 = SouShenCardGroupEditUtil.HaveCard(num2, p2);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			int cardCost = SouShenCardGroupEditUtil.GetCardCost(num, p2, m_groupId);
			int cardCost2 = SouShenCardGroupEditUtil.GetCardCost(num2, p2, m_groupId);
			if (cardCost != cardCost2)
			{
				return cardCost - cardCost2;
			}
			Rarity rarity = SouShenCardGroupEditUtil.GetCardRarity(num, p2);
			if (CharacterUtil.IsURLCollectionChr(num))
			{
				rarity++;
			}
			Rarity rarity2 = SouShenCardGroupEditUtil.GetCardRarity(num2, p2);
			if (CharacterUtil.IsURLCollectionChr(num2))
			{
				rarity2++;
			}
			return (rarity != rarity2) ? (rarity2 - rarity) : (num - num2);
		});
	}

	private void SortLeftPanelCardIds(List<int> p1)
	{
		if (p1 == null || p1.Count < 2)
		{
			return;
		}
		p1.Sort((int num, int num2) =>
		{
			int cardCost = SouShenCardGroupEditUtil.GetCardCost(num, ENSouShenCardGroupCardType.Character, m_groupId);
			int cardCost2 = SouShenCardGroupEditUtil.GetCardCost(num2, ENSouShenCardGroupCardType.Character, m_groupId);
			if (cardCost != cardCost2)
			{
				return cardCost - cardCost2;
			}
			Rarity rarity = SouShenCardGroupEditUtil.GetCardRarity(num, ENSouShenCardGroupCardType.Character);
			if (CharacterUtil.IsURLCollectionChr(num))
			{
				rarity++;
			}
			Rarity rarity2 = SouShenCardGroupEditUtil.GetCardRarity(num2, ENSouShenCardGroupCardType.Character);
			if (CharacterUtil.IsURLCollectionChr(num2))
			{
				rarity2++;
			}
			return (rarity != rarity2) ? (rarity2 - rarity) : (num - num2);
		});
	}

	private void OnScrollValueChange(Vector2 p1)
	{
		if (m_cardType == ENSouShenCardGroupCardType.Character)
		{
			m_bgFlagScroll.content.anchoredPosition = m_charScroll.content.anchoredPosition;
		}
		if (m_cardType == ENSouShenCardGroupCardType.Monster)
		{
			m_bgFlagScroll.content.anchoredPosition = m_monsterScroll.content.anchoredPosition;
		}
		if (m_cardType == ENSouShenCardGroupCardType.Spell)
		{
			m_bgFlagScroll.content.anchoredPosition = m_spellScroll.content.anchoredPosition;
		}
	}

	private void OnChgPanelToCostBtnClick(int p1)
	{
		if (m_cardType != ENSouShenCardGroupCardType.Refiner)
		{
			if (m_panelCostTypes.Contains(p1))
			{
				m_panelCostTypes.Remove(p1);
			}
			else
			{
				m_panelCostTypes.Add(p1);
			}
			UpdateRightPanel(p1: true, p2: true);
		}
	}

	private void OnClearPanelCostBtnClick()
	{
		if (m_cardType != ENSouShenCardGroupCardType.Refiner)
		{
			m_panelCostTypes.Clear();
			UpdateRightPanel(p1: true, p2: true);
		}
	}

	private void UpdatePanelCost()
	{
		for (int i = 0; i < m_costBtnParent.childCount; i++)
		{
			CommonUIStateController component = m_costBtnParent.GetChild(i).GetComponent<CommonUIStateController>();
			string p;
			if (m_cardType != ENSouShenCardGroupCardType.Refiner)
			{
				p = (m_panelCostTypes.Contains(i + 1) ? "Normal" : "Dark");
			}
			else
			{
				p = "Dark";
			}
			component.SetToUIStateExtra(p);
		}
	}

	private void UpdateSelectCardListView()
	{
		m_leftEmptyPool.Deactive();
		m_leftCharPool.Deactive();
		m_leftMonsterPool.Deactive();
		m_leftSpellPool.Deactive();
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024IFe(m_groupId);
		int num = 0;
		if (souShenCardGroupInfo != null)
		{
			m_tmpIds.Clear();
			foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in souShenCardGroupInfo.CharacterCards)
			{
				m_tmpIds.Add(characterCard.Key);
				num++;
			}
			foreach (KeyValuePair<int, int> monsterCardId in souShenCardGroupInfo.MonsterCardIds)
			{
				m_tmpIds.Add(monsterCardId.Key);
				num += monsterCardId.Value;
			}
			foreach (KeyValuePair<int, int> spellCardId in souShenCardGroupInfo.SpellCardIds)
			{
				m_tmpIds.Add(spellCardId.Key);
				num += spellCardId.Value;
			}
			SortLeftPanelCardIds(m_tmpIds);
		}
		bool p = false;
		SouShenCardGroupEditLeftItemUIController souShenCardGroupEditLeftItemUIController = null;
		for (int i = 0; i < m_tmpIds.Count; i++)
		{
			int num2 = m_tmpIds.get_Item(i);
			ENSouShenCardGroupCardType eNSouShenCardGroupCardType = (souShenCardGroupInfo.CharacterCards.ContainsKey(num2) ? ENSouShenCardGroupCardType.Character : (souShenCardGroupInfo.MonsterCardIds.ContainsKey(num2) ? ENSouShenCardGroupCardType.Monster : ENSouShenCardGroupCardType.Spell));
			souShenCardGroupEditLeftItemUIController = (eNSouShenCardGroupCardType switch
			{
				ENSouShenCardGroupCardType.Monster => m_leftMonsterPool, 
				ENSouShenCardGroupCardType.Character => m_leftCharPool, 
				_ => m_leftSpellPool, 
			}).Allocate(out p, m_selectCardScroll.content.gameObject);
			if (p && null != souShenCardGroupEditLeftItemUIController)
			{
				souShenCardGroupEditLeftItemUIController.Init(souShenCardGroupEditLeftItemUIController);
				souShenCardGroupEditLeftItemUIController.EventOnDetailButtonClick = OnDetailButtonClick;
				SouShenCardGroupEditLeftItemUIController souShenCardGroupEditLeftItemUIController2 = souShenCardGroupEditLeftItemUIController;
				souShenCardGroupEditLeftItemUIController2.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditLeftItemUIController2.EventOnUIItemClick, new Action<UIControllerBase>(OnLeftUIItemClick));
			}
			souShenCardGroupEditLeftItemUIController.UpdateView(num2, eNSouShenCardGroupCardType, m_groupId);
		}
		int num3 = ConfigDataSouShenConstInfo.ConstValue.CardGroupCardNum - num;
		for (int j = 0; j < num3; j++)
		{
			souShenCardGroupEditLeftItemUIController = m_leftEmptyPool.Allocate(out p, m_selectCardScroll.content.gameObject);
			souShenCardGroupEditLeftItemUIController.UpdateView(0, ENSouShenCardGroupCardType.Character, m_groupId);
		}
	}

	private void OnLeftUIItemClick(UIControllerBase p1)
	{
		SouShenCardGroupEditLeftItemUIController pctrl = p1 as SouShenCardGroupEditLeftItemUIController;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(pctrl.CardId);
		string p2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip7), (configDataSouShenCardInfo != null) ? configDataSouShenCardInfo.Name : string.Empty);
		string p3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip13);
		Action p4 = () =>
		{
			ModifyCard(pctrl.CardId, m_groupId, pctrl.CardType, p4: false, p5: true);
		};
		Action<bool> p5 = (bool flag) =>
		{
			m_delCharacterTip = !flag;
		};
		if (m_delCharacterTip)
		{
			MessageBox.Show(p2, p4, null, p5, p3, MessageBoxType.Normal, p7: true);
		}
		else
		{
			ModifyCard(pctrl.CardId, m_groupId, pctrl.CardType, p4: false, p5: true);
		}
	}

	private void ModifyCard(int p1, int p2, ENSouShenCardGroupCardType p3, bool p4 = false, bool p5 = false)
	{
		bool flag = SouShenCardGroupEditUtil.IsCardInGroup(p1, p2, p3);
		bool arg = (p4 ? (!flag) : (!p5));
		if (EventOnCardModify != null)
		{
			EventOnCardModify(p1, p3, arg);
		}
	}

	private void OnChgViewTypeBtnClick()
	{
		if (m_viewType == ENSouShenCardGroupViewType.All)
		{
			m_viewType = ENSouShenCardGroupViewType.Have;
			m_viewTypeCtrl.SetToUIStateExtra("Owned");
		}
		else
		{
			m_viewType = ENSouShenCardGroupViewType.All;
			m_viewTypeCtrl.SetToUIStateExtra("All");
		}
		UpdateRightPanel(p1: true, p2: true);
	}

	private void OnCharFilterBtnClick()
	{
		List<Type> p = new List<Type>
		{
			typeof(Rarity),
			typeof(ActorSign),
			typeof(CareerType),
			typeof(OwnStateCharFiltrateType)
		};
		CharacterFiltrateUITask.StartUITask(null, m_heroFiltrateInfo, p, () =>
		{
			UpdateRightPanel(p1: true, p2: true);
		});
	}

	private void OnShowPreviewBtnClick()
	{
		m_previewStateCtrl.SetToUIStateExtra("Show");
		SouShenCardGroupInfo p = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024IFe(m_groupId) : null);
		m_previewCtrl.UpdateView(p);
	}

	private void OnCopyCodeBtnClick()
	{
		if (EventOnGetExportCode != null)
		{
			EventOnGetExportCode();
		}
	}

	private void OnReplaceByImportCodeBtnClick()
	{
		if (EventOnReplaceByImportCode != null)
		{
			EventOnReplaceByImportCode();
		}
	}

	private void OnDelGroupBtnClick()
	{
		m_editPanelCtrl.Close();
		if (EventOnDelGroup != null)
		{
			EventOnDelGroup();
		}
	}

	private void OnDetailButtonClick(int p1, int p2)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(p1, p2);
		}
	}

	private void OnChangeGroupName(string p1)
	{
		SouShenCardGroupEditUtil.SendRenameReq(m_groupId, p1, (bool flag) =>
		{
			SouShenCardGroupInfo p2 = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024IFe(m_groupId) : null);
			m_nameTxt.text = SouShenCardGroupEditUtil.GetGroupName(p2);
		});
	}

	private void UpdateRedPoint()
	{
		for (int i = 0; i < m_panelTypeBtnParent.childCount; i++)
		{
			ENSouShenCardGroupCardType p = (ENSouShenCardGroupCardType)i;
			m_tmpIds.Clear();
			SouShenCardGroupEditUtil.GetCardIdList(p, ref m_tmpIds, ENSouShenCardGroupViewType.Have);
			bool p2 = false;
			for (int j = 0; j < m_tmpIds.Count; j++)
			{
				if (SouShenCardGroupEditUtil.HaveRedPoint(p, m_tmpIds.get_Item(j)))
				{
					p2 = true;
					break;
				}
			}
			m_panelTypeBtnParent.GetChild(i).Find("RedMark").SetActiveSafely(p2);
		}
	}
}
