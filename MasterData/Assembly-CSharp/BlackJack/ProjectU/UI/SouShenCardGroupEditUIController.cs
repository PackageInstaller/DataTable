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
				ChangeRightScrollToType((ENSouShenCardGroupCardType)idx, false, true);
				UpdatePanelCost();
			});
		}
		for (int num2 = 0; num2 < m_costBtnParent.childCount; num2++)
		{
			int idx2 = num2;
			ButtonEx component = m_costBtnParent.GetChild(num2).GetComponent<ButtonEx>();
			component.SetCanTriggerLongPress(_1: true);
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

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close", false, true));
	}

	public void UpdatePanelInfo(bool _1, int _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		SouShenCardGroupInfo souShenCardGroupInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024czD(_1) : null);
		if (projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null && souShenCardGroupInfo != null)
		{
			m_groupId = _1;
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
			if (_1)
			{
				m_delCharacterTip = true;
				m_cardType = ((souShenCardGroupInfo.MonsterRefinerId > 0) ? ENSouShenCardGroupCardType.Character : ENSouShenCardGroupCardType.Refiner);
				m_heroFiltrateInfo.ClearValue();
				m_heroFiltrateInfo.AddValue(typeof(OwnStateCharFiltrateType), 1);
			}
			UpdateRedPoint();
			UpdateSelectCardListView();
			UpdateRightPanel(_1, _1);
		}
	}

	private void OnCharPoolObjectCreated(string _1, GameObject _1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditRightItemUIController>(_1);
		souShenCardGroupEditRightItemUIController.Init(souShenCardGroupEditRightItemUIController);
		souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnCharUIItemNeedFill));
		souShenCardGroupEditRightItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnRightUIItemClick));
		souShenCardGroupEditRightItemUIController.EventOnDetailButtonClick = OnDetailButtonClick;
		souShenCardGroupEditRightItemUIController.EventOnSelectButtonClick = OnRightSelectTipClick;
	}

	private void OnRightUIItemClick(UIControllerBase _1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = _1 as SouShenCardGroupEditRightItemUIController;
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
			ModifyCard(souShenCardGroupEditRightItemUIController.CardId, m_groupId, souShenCardGroupEditRightItemUIController.CardType, _1: false, !flag2);
		}
	}

	private void OnRightSelectTipClick(int _1, int _1, ENSouShenCardGroupCardType _1)
	{
		ModifyCard(_1, _1, _1, _1: true);
	}

	private void OnCharUIItemNeedFill(UIControllerBase _1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = _1 as SouShenCardGroupEditRightItemUIController;
		souShenCardGroupEditRightItemUIController.UpdateView(m_panelCardIds.get_Item(souShenCardGroupEditRightItemUIController.ItemIndex), ENSouShenCardGroupCardType.Character, m_groupId);
	}

	private void OnMonsterPoolObjectCreated(string _1, GameObject _1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditRightItemUIController>(_1);
		souShenCardGroupEditRightItemUIController.Init(souShenCardGroupEditRightItemUIController);
		souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnMonsterUIItemNeedFill));
		souShenCardGroupEditRightItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnRightUIItemClick));
		souShenCardGroupEditRightItemUIController.EventOnDetailButtonClick = OnDetailButtonClick;
		souShenCardGroupEditRightItemUIController.EventOnSelectButtonClick = OnRightSelectTipClick;
	}

	private void OnMonsterUIItemNeedFill(UIControllerBase _1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = _1 as SouShenCardGroupEditRightItemUIController;
		souShenCardGroupEditRightItemUIController.UpdateView(m_panelCardIds.get_Item(souShenCardGroupEditRightItemUIController.ItemIndex), ENSouShenCardGroupCardType.Monster, m_groupId);
	}

	private void OnRefinePoolObjectCreated(string _1, GameObject _1)
	{
		SouShenCardGroupEditRightRefinerUIController souShenCardGroupEditRightRefinerUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditRightRefinerUIController>(_1);
		souShenCardGroupEditRightRefinerUIController.Init(souShenCardGroupEditRightRefinerUIController);
		souShenCardGroupEditRightRefinerUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightRefinerUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnRefineUIItemNeedFill));
		souShenCardGroupEditRightRefinerUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightRefinerUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnRefineUIItemClick));
	}

	private void OnRefineUIItemClick(UIControllerBase _1)
	{
		SouShenCardGroupEditRightRefinerUIController souShenCardGroupEditRightRefinerUIController = _1 as SouShenCardGroupEditRightRefinerUIController;
		ModifyCard(souShenCardGroupEditRightRefinerUIController.RefinerCnfId, m_groupId, ENSouShenCardGroupCardType.Refiner, _1: true);
	}

	private void OnRefineUIItemNeedFill(UIControllerBase _1)
	{
		SouShenCardGroupEditRightRefinerUIController souShenCardGroupEditRightRefinerUIController = _1 as SouShenCardGroupEditRightRefinerUIController;
		souShenCardGroupEditRightRefinerUIController.UpdateView(m_panelCardIds.get_Item(souShenCardGroupEditRightRefinerUIController.ItemIndex), m_groupId);
	}

	private void OnSpellPoolObjectCreated(string _1, GameObject _1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardGroupEditRightItemUIController>(_1);
		souShenCardGroupEditRightItemUIController.Init(souShenCardGroupEditRightItemUIController);
		souShenCardGroupEditRightItemUIController.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemClick, new Action<UIControllerBase>(OnRightUIItemClick));
		souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(souShenCardGroupEditRightItemUIController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnSpellUIItemNeedFill));
		souShenCardGroupEditRightItemUIController.EventOnDetailButtonClick = OnDetailButtonClick;
		souShenCardGroupEditRightItemUIController.EventOnSelectButtonClick = OnRightSelectTipClick;
	}

	private void OnSpellUIItemNeedFill(UIControllerBase _1)
	{
		SouShenCardGroupEditRightItemUIController souShenCardGroupEditRightItemUIController = _1 as SouShenCardGroupEditRightItemUIController;
		souShenCardGroupEditRightItemUIController.UpdateView(m_panelCardIds.get_Item(souShenCardGroupEditRightItemUIController.ItemIndex), ENSouShenCardGroupCardType.Spell, m_groupId);
	}

	private void ChangeRightScrollToType(ENSouShenCardGroupCardType _1, bool _1, bool _1)
	{
		m_cardType = _1;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return;
		}
		for (int i = 0; i < m_panelTypeBtnParent.childCount; i++)
		{
			m_panelTypeBtnParent.GetChild(i).GetComponent<CommonUIStateController>().SetToUIStateExtra((_1 == (ENSouShenCardGroupCardType)i) ? "Select" : "Normal");
		}
		m_bgFlagScroll.SetActiveSafely(_1 != ENSouShenCardGroupCardType.Refiner);
		m_refineScroll.SetActiveSafely(_1 == ENSouShenCardGroupCardType.Refiner);
		m_charScroll.SetActiveSafely(_1 == ENSouShenCardGroupCardType.Character);
		m_monsterScroll.SetActiveSafely(_1 == ENSouShenCardGroupCardType.Monster);
		m_spellScroll.SetActiveSafely(_1 == ENSouShenCardGroupCardType.Spell);
		m_charFilterBtn.SetActiveSafely(_1 == ENSouShenCardGroupCardType.Character);
		m_viewTypeBtn.SetActiveSafely(_1 != ENSouShenCardGroupCardType.Character);
		if (_1)
		{
			m_panelCardIds.Clear();
			GetCardIdList(ref m_panelCardIds, _1, m_panelCostTypes, m_groupId);
			SortRightPanelCardIds(m_panelCardIds, _1);
		}
		LoopVerticalScrollRect loopVerticalScrollRect = null;
		if (_1 == ENSouShenCardGroupCardType.Refiner)
		{
			loopVerticalScrollRect = m_refineScroll;
		}
		if (_1 == ENSouShenCardGroupCardType.Character)
		{
			loopVerticalScrollRect = m_charScroll;
		}
		if (_1 == ENSouShenCardGroupCardType.Monster)
		{
			loopVerticalScrollRect = m_monsterScroll;
		}
		if (_1 == ENSouShenCardGroupCardType.Spell)
		{
			loopVerticalScrollRect = m_spellScroll;
		}
		if (!(null == loopVerticalScrollRect))
		{
			int childCount = loopVerticalScrollRect.content.childCount;
			_1 = _1 || childCount < 2;
			float verticalNormalizedPosition = loopVerticalScrollRect.verticalNormalizedPosition;
			loopVerticalScrollRect.totalCount = m_panelCardIds.Count;
			int num = ((!_1) ? loopVerticalScrollRect.StartItemIndex : 0);
			num = ((m_panelCardIds.Count > num) ? num : 0);
			loopVerticalScrollRect.RefillCells(num, _1);
			if (!_1)
			{
				loopVerticalScrollRect.verticalNormalizedPosition = verticalNormalizedPosition;
			}
			m_bgFlagScroll.content.anchoredPosition = loopVerticalScrollRect.content.anchoredPosition;
		}
	}

	private void GetCardIdList(ref List<int> _1, ENSouShenCardGroupCardType _1, List<int> _1, int _1)
	{
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		_1.Clear();
		ENSouShenCardGroupViewType eNSouShenCardGroupViewType = m_viewType;
		if (_1 == ENSouShenCardGroupCardType.Character)
		{
			bool flag = m_heroFiltrateInfo.ContainsValue(typeof(OwnStateCharFiltrateType), 2);
			bool flag2 = m_heroFiltrateInfo.ContainsValue(typeof(OwnStateCharFiltrateType), 1);
			eNSouShenCardGroupViewType = (flag ? ENSouShenCardGroupViewType.NotHave : (flag2 ? ENSouShenCardGroupViewType.Have : ENSouShenCardGroupViewType.All));
		}
		SouShenCardGroupEditUtil.GetCardIdList(_1, ref _1, eNSouShenCardGroupViewType);
		for (int num = _1.Count - 1; num >= 0; num--)
		{
			int num2 = _1.get_Item(num);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ((_1 == ENSouShenCardGroupCardType.Refiner) ? null : ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num2));
			if (configDataSouShenCardInfo != null && configDataSouShenCardInfo.IsDisabled)
			{
				_1.RemoveAt(num);
			}
			else if (_1 != ENSouShenCardGroupCardType.Refiner)
			{
				int cardCost = SouShenCardGroupEditUtil.GetCardCost(num2, _1, _1);
				cardCost = Mathf.Clamp(cardCost, 1, MaxCost);
				if (_1 != null && _1.Count > 0 && !_1.Contains(cardCost))
				{
					_1.RemoveAt(num);
				}
			}
		}
		if (_1 != ENSouShenCardGroupCardType.Character)
		{
			return;
		}
		for (int num3 = _1.Count - 1; num3 >= 0; num3--)
		{
			if (!m_heroFiltrateInfo.FiltrateChar(_1.get_Item(num3)))
			{
				_1.RemoveAt(num3);
			}
		}
	}

	private void UpdateRightPanel(bool _1, bool _1)
	{
		UpdatePanelCost();
		for (int i = 0; i < m_panelTypeBtnParent.childCount; i++)
		{
			ENSouShenCardGroupCardType eNSouShenCardGroupCardType = (ENSouShenCardGroupCardType)i;
			m_tmpIds.Clear();
			GetCardIdList(ref m_tmpIds, eNSouShenCardGroupCardType, m_panelCostTypes, m_groupId);
			m_panelTypeBtnParent.GetChild(i).Find("ValueText").GetComponent<Text>()
				.text = m_tmpIds.Count.ToString();
		}
		ChangeRightScrollToType(m_cardType, _1, _1);
	}

	private void SortRightPanelCardIds(List<int> _1, ENSouShenCardGroupCardType _1)
	{
		if (_1 == null || _1.Count < 2)
		{
			return;
		}
		if (_1 == ENSouShenCardGroupCardType.Refiner)
		{
			_1.Sort((int num, int num2) =>
			{
				bool flag = SouShenCardGroupEditUtil.HaveCard(num, _1);
				bool flag2 = SouShenCardGroupEditUtil.HaveCard(num2, _1);
				if (flag != flag2)
				{
					if (!flag)
					{
						return 1;
					}
					return -1;
				}
				Rarity rarity = SouShenCardGroupEditUtil.GetCardRarity(num, _1);
				if (CharacterUtil.IsURLCollectionChr(num))
				{
					rarity++;
				}
				Rarity rarity2 = SouShenCardGroupEditUtil.GetCardRarity(num2, _1);
				if (CharacterUtil.IsURLCollectionChr(num2))
				{
					rarity2++;
				}
				return (rarity != rarity2) ? (rarity2 - rarity) : (num2 - num);
			});
			return;
		}
		_1.Sort((int num, int num2) =>
		{
			bool flag = SouShenCardGroupEditUtil.HaveCard(num, _1);
			bool flag2 = SouShenCardGroupEditUtil.HaveCard(num2, _1);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			int cardCost = SouShenCardGroupEditUtil.GetCardCost(num, _1, m_groupId);
			int cardCost2 = SouShenCardGroupEditUtil.GetCardCost(num2, _1, m_groupId);
			if (cardCost != cardCost2)
			{
				return cardCost - cardCost2;
			}
			Rarity rarity = SouShenCardGroupEditUtil.GetCardRarity(num, _1);
			if (CharacterUtil.IsURLCollectionChr(num))
			{
				rarity++;
			}
			Rarity rarity2 = SouShenCardGroupEditUtil.GetCardRarity(num2, _1);
			if (CharacterUtil.IsURLCollectionChr(num2))
			{
				rarity2++;
			}
			return (rarity != rarity2) ? (rarity2 - rarity) : (num - num2);
		});
	}

	private void SortLeftPanelCardIds(List<int> _1)
	{
		if (_1 == null || _1.Count < 2)
		{
			return;
		}
		_1.Sort((int num, int num2) =>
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

	private void OnScrollValueChange(Vector2 _1)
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

	private void OnChgPanelToCostBtnClick(int _1)
	{
		if (m_cardType != ENSouShenCardGroupCardType.Refiner)
		{
			if (m_panelCostTypes.Contains(_1))
			{
				m_panelCostTypes.Remove(_1);
			}
			else
			{
				m_panelCostTypes.Add(_1);
			}
			UpdateRightPanel(true, true);
		}
	}

	private void OnClearPanelCostBtnClick()
	{
		if (m_cardType != ENSouShenCardGroupCardType.Refiner)
		{
			m_panelCostTypes.Clear();
			UpdateRightPanel(true, true);
		}
	}

	private void UpdatePanelCost()
	{
		for (int i = 0; i < m_costBtnParent.childCount; i++)
		{
			CommonUIStateController component = m_costBtnParent.GetChild(i).GetComponent<CommonUIStateController>();
			string text;
			if (m_cardType != ENSouShenCardGroupCardType.Refiner)
			{
				text = (m_panelCostTypes.Contains(i + 1) ? "Normal" : "Dark");
			}
			else
			{
				text = "Dark";
			}
			component.SetToUIStateExtra(text);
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
		SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024czD(m_groupId);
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
		bool  = false;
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
			}).Allocate(out , m_selectCardScroll.content.gameObject);
			if ( && null != souShenCardGroupEditLeftItemUIController)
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
			souShenCardGroupEditLeftItemUIController = m_leftEmptyPool.Allocate(out , m_selectCardScroll.content.gameObject);
			souShenCardGroupEditLeftItemUIController.UpdateView(0, ENSouShenCardGroupCardType.Character, m_groupId);
		}
	}

	private void OnLeftUIItemClick(UIControllerBase _1)
	{
		SouShenCardGroupEditLeftItemUIController pctrl = _1 as SouShenCardGroupEditLeftItemUIController;
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(pctrl.CardId);
		string text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip7), (configDataSouShenCardInfo != null) ? configDataSouShenCardInfo.Name : string.Empty);
		string text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip13);
		Action action = () =>
		{
			ModifyCard(pctrl.CardId, m_groupId, pctrl.CardType, false, true);
		};
		Action<bool> action2 = (bool flag) =>
		{
			m_delCharacterTip = !flag;
		};
		if (m_delCharacterTip)
		{
			MessageBox.Show(text, action, null, action2, text2, MessageBoxType.Normal, _1: true);
		}
		else
		{
			ModifyCard(pctrl.CardId, m_groupId, pctrl.CardType, false, true);
		}
	}

	private void ModifyCard(int _1, int _1, ENSouShenCardGroupCardType _1, bool _1 = false, bool _1 = false)
	{
		bool flag = SouShenCardGroupEditUtil.IsCardInGroup(_1, _1, _1);
		bool arg = (_1 ? (!flag) : (!_1));
		if (EventOnCardModify != null)
		{
			EventOnCardModify(_1, _1, arg);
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
		UpdateRightPanel(true, true);
	}

	private void OnCharFilterBtnClick()
	{
		List<Type> list = new List<Type>
		{
			typeof(Rarity),
			typeof(ActorSign),
			typeof(CareerType),
			typeof(OwnStateCharFiltrateType)
		};
		CharacterFiltrateUITask.StartUITask(null, m_heroFiltrateInfo, list, () =>
		{
			UpdateRightPanel(true, true);
		});
	}

	private void OnShowPreviewBtnClick()
	{
		m_previewStateCtrl.SetToUIStateExtra("Show");
		SouShenCardGroupInfo souShenCardGroupInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024czD(m_groupId) : null);
		m_previewCtrl.UpdateView(souShenCardGroupInfo);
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

	private void OnDetailButtonClick(int _1, int _1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(_1, _1);
		}
	}

	private void OnChangeGroupName(string _1)
	{
		SouShenCardGroupEditUtil.SendRenameReq(m_groupId, _1, delegate
		{
			SouShenCardGroupInfo souShenCardGroupInfo = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024czD(m_groupId) : null);
			m_nameTxt.text = SouShenCardGroupEditUtil.GetGroupName(souShenCardGroupInfo);
		});
	}

	private void UpdateRedPoint()
	{
		for (int i = 0; i < m_panelTypeBtnParent.childCount; i++)
		{
			ENSouShenCardGroupCardType eNSouShenCardGroupCardType = (ENSouShenCardGroupCardType)i;
			m_tmpIds.Clear();
			SouShenCardGroupEditUtil.GetCardIdList(eNSouShenCardGroupCardType, ref m_tmpIds, ENSouShenCardGroupViewType.Have);
			bool flag = false;
			for (int j = 0; j < m_tmpIds.Count; j++)
			{
				if (SouShenCardGroupEditUtil.HaveRedPoint(eNSouShenCardGroupCardType, m_tmpIds.get_Item(j)))
				{
					flag = true;
					break;
				}
			}
			m_panelTypeBtnParent.GetChild(i).Find("RedMark").SetActiveSafely(flag);
		}
	}
}
