using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using FixMath.NET;
using MarchingBytes;
using ProjectU.LogicBase.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SoulIntensifyUIController : UIControllerBase
{
	private Coroutine m_coroutine;

	private List<BagItem> commonItem = new List<BagItem>();

	private List<BagItem> matItem = new List<BagItem>();

	private List<RaycastResult> mRCastResults = new List<RaycastResult>();

	private CommonItemIconUIController m_curLongpressCtrl;

	private CommonItemIconUIController m_curInputExpItemCtrl;

	public int m_lackExp;

	public int m_lackExpToNextLv;

	public int m_totalMatExp;

	public bool m_bexpOverFill;

	private List<long> soulinstanceList = new List<long>();

	private bool m_chooseallstate;

	public SoulItemInfo m_soulItemInfo;

	public int m_curLevel;

	public int m_desLevel;

	public bool m_bGoldLack;

	public int m_isAscend = -1;

	private Rarity m_FilterRarity;

	public List<BagItem> m_bagItems = new List<BagItem>();

	public SoulBigIcon m_curItemCtrl;

	public UpgradeItemInputCtrl m_ItemInputCtrl;

	public SoulFilterPanel_V2 m_sortAndFilterCtrl;

	public List<BagItem> m_matItems = new List<BagItem>();

	public List<BagItem> m_expItems = new List<BagItem>();

	private UIItemList<SoulPropItemUp> m_sucPropItemUps = new UIItemList<SoulPropItemUp>();

	private UIItemList<SoulPropItemRes> m_resPropItemUps = new UIItemList<SoulPropItemRes>();

	public SoulIntensifyUITask BelongTask;

	[AutoBind("./SoulIntensifyPanel/ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickButton;

	[AutoBind("./SoulIntensifyPanel/DescGroup/PropretyGroup/Group/LevelItem/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sucTxtLevelPre;

	[AutoBind("./SoulIntensifyPanel/DescGroup/PropretyGroup/Group/LevelItem/AddValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sucTxtLevelNext;

	[AutoBind("./SoulIntensifyPanel/DescGroup/PropretyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propPoolRoot;

	[AutoBind("./SoulIntensifyPanel/DescGroup/PropretyGroup/Group/PropretyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_successPropItemProType;

	[AutoBind("./SoulIntensifyPanel/DescGroup/PropretyGroup/Group", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propRoot;

	[AutoBind("./SoulIntensifyPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_soulIntensifyPanelUIState;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ItemListScrollView/Viewport/PointList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_pointList;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ItemListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemListObj;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ItemListScrollView/EmptyDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyDesc;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_listItemPool;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ItemListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollView;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/SortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortButton;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/SortButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortTitleText;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnOrder;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/OrdertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiSortOrderState;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ChooseAllButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chooseAllButton;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/ChooseAllButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_chooseAllState;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ReturnBgImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_returnSortBtn;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/CostGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costValueText;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/CostGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_costIconImg;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/SoulIntensifyButton/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_soulIntensifyButton;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ConsumePanel/SoulIntensifyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_soulIntensifyButtonUIState;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDiscard;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateDiscard;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLock;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateLock;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1Obj;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTip;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/ProgressGroup/AddProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBarAdd;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/ProgressGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevelCur;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/ProgressGroup/NextLevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevelNext;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/ProgressGroup/ExpText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExp;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/DescScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtItemDesc;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/ItemGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtItemName;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/SoulIntensifyResult/PropretyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_respropRoot;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/SoulIntensifyResult", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_respropPoolRoot;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/SoulIntensifyInfo/SoulIntensifyResult/PropretyGroup/PropretyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_respropPrefab;

	[AutoBind("./PutInPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemInput;

	[AutoBind("./SortList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_filterItemPanel;

	[AutoBind("./Margin/SoulIntensifyItemListPanel/ItemList/SortGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortPanel;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./Margin", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_marginObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ShowEndButton", AutoBindAttribute.InitState.Inactive, false)]
	public Button m_showEndButton;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnBackCb;

	public event Action<long, List<long>, List<BagItem>> EventOnMergeCb;

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateSuccessUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_soulIntensifyPanelUIState, "Show", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(SoulItemInfo _1)
	{
		m_txtTip.SetActiveSafely(_1: false);
		m_soulItemInfo = _1;
		m_curLevel = _1.Level;
		m_matItems.Clear();
		m_expItems.Clear();
		if (m_isAscend == -1)
		{
			m_uiSortOrderState.SetToUIStateExtra("Up");
		}
		else
		{
			m_uiSortOrderState.SetToUIStateExtra("Down");
		}
		m_sortAndFilterCtrl.OnReset();
		ShowItemLstInfo();
		ShowIntensityInfo();
		ShowCostMat();
		SetChooseAllState(_1: true);
	}

	public void UpdateAftMerge(SoulItemInfo _1)
	{
		m_soulItemInfo = _1;
		m_bagItems.Clear();
		m_matItems.Clear();
		m_expItems.Clear();
		if (m_progressBar.GetComponent<Animation>() == null)
		{
			UpdateAftMerge();
		}
		else
		{
			m_coroutine = StartCoroutine(UpdateUpgrade());
		}
	}

	private IEnumerator UpdateUpgrade()
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_LianHun_Slide");
		m_showEndButton.SetActiveSafely(_1: true);
		m_progressBarAdd.SetActiveSafely(_1: false);
		m_progressBar.SetActiveSafely(_1: true);
		Animation animation = m_progressBar.GetComponent<Animation>();
		AnimationState anistate = animation.get_Item("SoulIntensifyProgress_Ani");
		anistate.speed = 1f;
		float timestep = anistate.length;
		int lvdiffer = Math.Min(3, m_soulItemInfo.Level - m_curLevel);
		float startamount = m_progressBar.fillAmount;
		if (lvdiffer > 0)
		{
			startamount = 0f;
			float num = 1f - m_progressBar.fillAmount;
			if (num > 0.02f)
			{
				animation.enabled = true;
				animation.Play("SoulIntensifyProgress_Ani");
				anistate.normalizedTime = m_progressBar.fillAmount;
				yield return new WaitForSeconds(timestep * num);
			}
			lvdiffer--;
			while (lvdiffer > 0)
			{
				animation.enabled = true;
				animation.Play("SoulIntensifyProgress_Ani");
				anistate.normalizedTime = 0f;
				lvdiffer--;
				yield return new WaitForSeconds(timestep);
			}
		}
		UpdateUpgradeProgress();
		animation.enabled = false;
		if (Math.Min(1f, m_progressBar.fillAmount - startamount) > 0.02f)
		{
			float fillAmount = m_progressBar.fillAmount;
			m_progressBar.fillAmount = startamount;
			DOTween.To(() => m_progressBar.fillAmount, (float fillAmount2) =>
			{
				m_progressBar.fillAmount = fillAmount2;
			}, fillAmount, 0.4f);
			yield return new WaitForSeconds(0.4f);
		}
		AudioPlayUtility.PlaySoundIndependently("UI_Character_LianHun_Stop");
		UpdateAftMerge();
	}

	public void UpdateAftMerge()
	{
		m_showEndButton.SetActiveSafely(_1: false);
		if (m_soulItemInfo.Level > m_curLevel)
		{
			m_soulIntensifyPanelUIState.SetToUIStateExtra("Show");
			ShowSoulSuccessResult();
		}
		m_curLevel = m_soulItemInfo.Level;
		ShowItemLstInfo();
		ShowIntensityInfo();
		ShowCostMat();
	}

	public void CleanCache()
	{
		m_soulItemInfo = null;
		m_isAscend = -1;
		m_FilterRarity = Rarity.Rarity_None;
		m_bagItems.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackCb);
		m_clickButton.onClick.AddListener(ClickButtonCb);
		m_sortButton.onClick.AddListener(OnSortBtnCb);
		m_btnOrder.onClick.AddListener(OnOrderBtnCb);
		m_chooseAllButton.onClick.AddListener(OnChooseAllCb);
		m_returnSortBtn.onClick.AddListener(() =>
		{
			CloseSortTypesPanel(_1: false);
		});
		m_soulIntensifyButton.onClick.AddListener(SoulIntensifyBtnCb);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_soulItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(m_itemDummy1Obj.transform, worldPositionStays: false);
		m_curItemCtrl = GameObjectUtility.AddControllerToGameObject<SoulBigIcon>(gameObject);
		m_curItemCtrl.SetActiveSafely(_1: false);
		PoolInfo poolInfoByName = m_listItemPool.GetPoolInfoByName("bagItem");
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(asset, transform);
		PrefabControllerCreater.CreateAllControllers(gameObject2);
		poolInfoByName.prefab = gameObject2;
		m_listItemPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_listItemPool.CreatePools();
		gameObject2.SetActiveSafely(_1: false);
		m_ItemInputCtrl = GameObjectUtility.AddControllerToGameObject<UpgradeItemInputCtrl>(m_itemInput);
		m_ItemInputCtrl.onConfirm = OnItemInputConfirm;
		m_sortAndFilterCtrl = SoulFilterPanel_V2.CreateCtrl(base.gameObject.transform);
		m_sortAndFilterCtrl.OnClose = OnFilterItemClose;
		m_sortAndFilterCtrl.SetButtonClickListener("m_closeBtn", OnCloseSortItemfilter);
		m_sucPropItemUps.Create(m_propPoolRoot.gameObject, m_propRoot, m_successPropItemProType, 8);
		m_resPropItemUps.Create(m_respropPoolRoot, m_respropRoot.transform, m_respropPrefab, 8);
		ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(CurrencyType.CurrencyType_Gold);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCurrencyInfo.ID);
		if (configDataItemInfo != null)
		{
			m_costIconImg.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		}
		CloseSortTypesPanel(_1: true);
		if (SoulIntensifyUITask.LossExpLv > 0)
		{
			m_txtTip.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulIntensifyExLoss), SoulIntensifyUITask.LossExpLv);
		}
		else
		{
			m_txtTip.text = "";
		}
		m_btnDiscard.AddClickListener(OnDiscard);
		m_btnLock.AddClickListener(OnLock);
		m_showEndButton.SetActiveSafely(_1: false);
		m_showEndButton.onClick.AddListener(OnShowEndCb);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		CommonItemIconUIController component = _1.gameObject.GetComponent<CommonItemIconUIController>();
		component.Init();
		component.RegisterItemClickEvent(SoulItemClick);
		component.RegisterItemLongClickStart(SoulItemLongPress);
		component.RegisterItemNeedFillEvent(OnBagItemNeedFill);
	}

	private bool UpdateItemCtrlLockState()
	{
		bool flag = false;
		for (int i = 0; i < m_loopScrollView.content.childCount; i++)
		{
			CommonItemIconUIController component = m_loopScrollView.content.GetChild(i).GetComponent<CommonItemIconUIController>();
			if (component != null && component.BagItem != null && component.BagItem is SoulItemInfo soulItemInfo)
			{
				component.SetLock(soulItemInfo.IsLocked);
				component.SetDiscard(soulItemInfo.PreDiscard);
				component.UpdateSoulLabel(soulItemInfo);
				if (soulItemInfo.IsLocked && m_matItems.Contains(component.BagItem))
				{
					m_matItems.Remove(component.BagItem);
					component.ShowCheckFrame(_1: false);
					flag = true;
				}
			}
		}
		int num = 0;
		while (num < m_matItems.Count)
		{
			if (m_matItems.get_Item(num) is SoulItemInfo { IsLocked: not false })
			{
				m_matItems.RemoveAt(num);
				flag = true;
			}
			else
			{
				num++;
			}
		}
		if (flag)
		{
			SetChooseAllState(_1: true);
		}
		return flag;
	}

	private void OnBagItemNeedFill(UIControllerBase _1)
	{
		CommonItemIconUIController goCtrl = _1 as CommonItemIconUIController;
		if (goCtrl == null)
		{
			return;
		}
		bool _2 = false;
		int itemIndex = goCtrl.ScrollItemCtrl.ItemIndex;
		if (itemIndex < m_bagItems.Count)
		{
			goCtrl.SetItemInfo(m_bagItems.get_Item(itemIndex), m_bagItems.get_Item(itemIndex).m_type != ItemType.ItemType_Soul);
			if (m_bagItems.get_Item(itemIndex).m_type != ItemType.ItemType_Soul)
			{
				BagItem bagItem = m_expItems.Find((BagItem bagItem2) => bagItem2.InstanceId == goCtrl.BagItem.InstanceId);
				if (bagItem != null)
				{
					SetExpItemCount(goCtrl, bagItem.m_count);
				}
			}
			else
			{
				m_bagItems.get_Item(itemIndex);
				if (m_playerContext.GamePlayer._0024zCD(goCtrl.BagItem.InstanceId))
				{
					goCtrl.SetDark(_1: true);
				}
				else
				{
					goCtrl.SetDark(_1: false);
				}
				if (m_matItems.Contains(goCtrl.BagItem))
				{
					goCtrl.ShowCheckFrame(_1: true);
				}
				else
				{
					goCtrl.ShowCheckFrame(_1: false);
				}
			}
			int num = CurMaxDesLv(ref _2);
			if (m_soulItemInfo.Level >= num)
			{
				goCtrl.SetDark(_1: true);
			}
		}
		else
		{
			goCtrl.SetNoItemInfo();
			goCtrl.SetNoItemState(_1: true);
		}
	}

	public static bool IsCommonMat(SoulItemInfo _1, BagItem _1)
	{
		if (_1.Config.CommonMaterialIds.Contains(_1.m_itemId))
		{
			return true;
		}
		return ConfigDataLoader.Instance.GetSoulTypeInfo(_1.Config.SoulType).MaterialIds.Contains(_1.m_itemId);
	}

	private void ShowItemLstInfo()
	{
		m_bagItems.Clear();
		IEnumerable<BagItem> enumerable = m_playerContext.GamePlayer._0024NOd<BagItem>(ItemType.ItemType_Material);
		commonItem.Clear();
		foreach (BagItem item in enumerable)
		{
			if (IsCommonMat(m_soulItemInfo, item))
			{
				commonItem.Add(item);
			}
		}
		commonItem.Sort(CommonMatItemCompare);
		matItem.Clear();
		foreach (BagItem item2 in m_playerContext.GamePlayer._0024NOd<BagItem>(ItemType.ItemType_Soul))
		{
			if ((m_FilterRarity == Rarity.Rarity_None || ConfigDataLoader.Instance.GetConfigDataItemInfo(item2.m_itemId).Rarity == m_FilterRarity) && item2 is SoulItemInfo soulItemInfo)
			{
				if (soulItemInfo.Config == null)
				{
					Debug.LogError("Missing SoulID:" + soulItemInfo.m_itemId);
				}
				else if (soulItemInfo != null && m_soulItemInfo.InstanceId != soulItemInfo.InstanceId && SoulFilterPlanFilterUIUtil.MatchSoulFilterPlan(soulItemInfo, m_sortAndFilterCtrl.FilterPlanData.DicFilterValues))
				{
					matItem.Add(soulItemInfo);
				}
			}
		}
		matItem.Sort((BagItem bagItem, BagItem bagItem2) =>
		{
			byte sortType = SoulFilterPlanFilterUIUtil.GetSortType(m_sortAndFilterCtrl.FilterPlanData);
			if (sortType == 1)
			{
				SoulItemInfo soulItemInfo2 = bagItem as SoulItemInfo;
				SoulItemInfo soulItemInfo3 = bagItem2 as SoulItemInfo;
				int num2 = SoulInsertUIController.CompareBool(soulItemInfo3.PreDiscard, soulItemInfo2.PreDiscard);
				if (num2 != 0)
				{
					return m_isAscend * num2;
				}
				bool flag = soulItemInfo2.Config.SuitGroupId == m_soulItemInfo.Config.SuitGroupId;
				int num3 = SoulInsertUIController.CompareBool(soulItemInfo3.Config.SuitGroupId == m_soulItemInfo.Config.SuitGroupId, flag);
				if (num3 != 0)
				{
					return m_isAscend * num3;
				}
				int num4 = soulItemInfo3.Level - soulItemInfo2.Level;
				int num5 = soulItemInfo3.ItemConfig.Rarity - soulItemInfo2.ItemConfig.Rarity;
				long num6 = soulItemInfo3.InstanceId - soulItemInfo2.InstanceId;
				int num7 = ((num6 != 0L) ? ((num6 > 0) ? 1 : (-1)) : 0);
				ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulItemInfo2.Config.SoulNameId);
				ConfigDataSoulSuitInfo configDataSoulSuitInfo2 = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(soulItemInfo3.Config.SoulNameId);
				int num8 = configDataSoulSuitInfo?.SortPriority ?? 0;
				int num9 = configDataSoulSuitInfo2?.SortPriority ?? 0;
				int num10 = num8 - num9;
				if (num4 != 0)
				{
					return m_isAscend * num4;
				}
				if (num5 != 0)
				{
					return m_isAscend * num5;
				}
				if (num10 != 0)
				{
					return m_isAscend * num10;
				}
				if (num8 != num9)
				{
					return m_isAscend * (num8 - num9);
				}
				int num11 = soulItemInfo2.m_itemId - soulItemInfo3.m_itemId;
				if (num11 != 0)
				{
					return num11;
				}
				return m_isAscend * num7;
			}
			return SoulFilterPlanFilterUIUtil.SoulListItemCompare(bagItem as SoulItemInfo, bagItem2 as SoulItemInfo, sortType, m_isAscend);
		});
		m_bagItems.AddRange(commonItem);
		m_bagItems.AddRange(matItem);
		int num = 20;
		int totalCount = ((m_bagItems.Count > num) ? m_bagItems.Count : num);
		m_loopScrollView.totalCount = totalCount;
		m_loopScrollView.RefillCells(0, _1: false);
		if (m_bagItems.Count > 0)
		{
			m_emptyDesc.SetActiveSafely(_1: false);
		}
		else
		{
			m_emptyDesc.SetActiveSafely(_1: true);
		}
		UpdateSortInfo();
	}

	public void SetExpItemCount(CommonItemIconUIController _1, int _1)
	{
		if (_1 > 0)
		{
			_1.SetItemCountStr($"{_1}/{_1.BagItem.m_count}");
		}
		else
		{
			_1.SetItemCountStr(_1.BagItem.m_count.ToString(), _1.BagItem.m_count > 0);
		}
	}

	private void OnItemInputConfirm(BagItem _1, int _1)
	{
		if (_1 > 0 && !CanUpgrade())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LevelFull);
			return;
		}
		SetExpItemCount(m_curInputExpItemCtrl, _1);
		bool flag = false;
		for (int i = 0; i < m_expItems.Count; i++)
		{
			if (m_expItems.get_Item(i).InstanceId == _1.InstanceId)
			{
				m_expItems.get_Item(i).m_count = _1;
				flag = true;
				break;
			}
		}
		if (!flag && _1 > 0)
		{
			BagItem bagItem = new BagItem();
			bagItem = _1._0024bCd();
			bagItem.m_count = _1;
			m_expItems.Add(bagItem);
		}
		UpdateUpgradeProgress();
		m_ItemInputCtrl.m_remianexp = m_lackExpToNextLv;
		ShowCostMat();
		ShowSoulLevelUpResult();
	}

	private int CommonMatItemCompare(BagItem _1, BagItem _1)
	{
		int num = 0;
		int num2 = _1.ItemConfig.Rarity - _1.ItemConfig.Rarity;
		num = ((num2 == 0) ? (_1.m_itemId - _1.m_itemId) : num2);
		return m_isAscend * num;
	}

	private void ShowIntensityInfo()
	{
		m_curItemCtrl.ShowSoul(m_soulItemInfo);
		m_curItemCtrl.SetActiveSafely(_1: true);
		UpdateLockState();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_soulItemInfo.m_itemId);
		m_txtItemDesc.text = ConfigDataUtils._0024kGb(configDataItemInfo.ItemDescStrKey);
		m_txtItemName.text = ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey);
		UpdateUpgradeProgress();
		ShowSoulLevelUpResult();
	}

	public void OnDiscard()
	{
		ItemDiscardNetTask itemDiscardNetTask = new ItemDiscardNetTask(m_soulItemInfo.InstanceId, !m_soulItemInfo.PreDiscard);
		itemDiscardNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemDiscardNetTask { IsNetworkError: false } itemDiscardNetTask2)
			{
				if (itemDiscardNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState();
					}
					bool flag = false;
					if (itemDiscardNetTask2.m_isDiscard)
					{
						List<SoulPlanInfo> list = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024bvD(m_soulItemInfo.InstanceId);
						if (list != null && list.Count > 0)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulSetTip8), list.get_Item(0).m_name));
							flag = true;
						}
					}
					if (!flag)
					{
						TipWindowUITask.ShowTipWindow(itemDiscardNetTask2.m_isDiscard ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_BagDisCardTip1) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_BagDisCardTip2));
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemDiscardNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("OnDiscardSwith error!");
			}
		};
		itemDiscardNetTask.Start();
	}

	public void OnLock()
	{
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(m_soulItemInfo.InstanceId, !m_soulItemInfo.IsLocked);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				if (itemLockNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState();
					}
					if (m_soulItemInfo.IsLocked)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLock);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulUnlock);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLockNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("OnLockSwith error!");
			}
		};
		itemLockNetTask.Start();
	}

	public void UpdateLockState()
	{
		if (!m_playerContext.GamePlayer._0024zCD(m_soulItemInfo.InstanceId) && !m_soulItemInfo.IsLocked)
		{
			m_stateDiscard.SetToUIStateExtra(m_soulItemInfo.PreDiscard ? "Lock" : "Unlock");
		}
		else
		{
			m_stateDiscard.SetActiveSafely(_1: false);
		}
		m_stateLock.SetToUIStateExtra(m_soulItemInfo.IsLocked ? "Lock" : "Unlock");
	}

	private void ShowCostMat()
	{
		int num = m_playerContext.GamePlayer._0024TCD(GetMatListIds());
		num += m_playerContext.GamePlayer._0024uCD(m_expItems);
		long num2 = m_playerContext.GamePlayer._0024BeD(CurrencyType.CurrencyType_Gold);
		string text = num.ToString();
		m_bGoldLack = false;
		if (num2 < num)
		{
			text = UIUtility.AddColorTag(text, Color.red);
			m_bGoldLack = true;
		}
		m_costValueText.text = text;
		BagItem bagItem = m_expItems.FirstOrDefault((BagItem bagItem2) => bagItem2.m_count > 0);
		if (m_matItems.Count > 0 || bagItem != null)
		{
			m_soulIntensifyButtonUIState.SetToUIStateExtra("Normal");
			m_progressBar.SetActiveSafely(_1: false);
			m_progressBarAdd.SetActiveSafely(_1: true);
		}
		else
		{
			m_soulIntensifyButtonUIState.SetToUIStateExtra("Grey");
			m_progressBar.SetActiveSafely(_1: true);
			m_progressBarAdd.SetActiveSafely(_1: false);
		}
	}

	private void ShowSoulLevelUpResult()
	{
		m_resPropItemUps.ClearItem();
		Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(m_soulItemInfo.Config.BaseGrowGroupId);
		foreach (CommonPropertyInfo baseProperty in m_soulItemInfo.Config.BaseProperties)
		{
			SoulPropItemRes soulPropItemRes = m_resPropItemUps.CreateItem();
			int num = 0;
			if (dictionary.ContainsKey(m_soulItemInfo.Level))
			{
				ConfigDataSoulPropertyGrowInfo configDataSoulPropertyGrowInfo = dictionary.get_Item(m_curLevel);
				num = (int)(long)((Fix64)baseProperty.Value * (Fix64)configDataSoulPropertyGrowInfo.GrowCoefficient / Formula.Fix64_100);
			}
			if (m_desLevel != m_soulItemInfo.Level)
			{
				int num2 = 0;
				if (dictionary.ContainsKey(m_desLevel))
				{
					ConfigDataSoulPropertyGrowInfo configDataSoulPropertyGrowInfo2 = dictionary.get_Item(m_desLevel);
					num2 = (int)(long)((Fix64)baseProperty.Value * (Fix64)configDataSoulPropertyGrowInfo2.GrowCoefficient / Formula.Fix64_100);
				}
				soulPropItemRes.ShowProp(baseProperty.Id, num, num2);
			}
			else
			{
				soulPropItemRes.ShowProp(baseProperty.Id, num, num);
			}
		}
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(m_soulItemInfo.Level);
		ConfigDataSoulLevelInfo configDataSoulLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(m_desLevel);
		Dictionary<int, ConfigDataSoulLevelInfo> allConfigDataSoulLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo();
		int iprop = 0;
		foreach (CommonPropertyInfo advanceProperty in m_soulItemInfo.AdvanceProperties)
		{
			SoulPropItemRes soulPropItemRes2 = m_resPropItemUps.CreateItem();
			if (configDataSoulLevelInfo.UnlockCount > iprop)
			{
				soulPropItemRes2.ShowRandomProp(advanceProperty.Id, advanceProperty.Value, -1, false);
			}
			else
			{
				KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Key).First((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Value.UnlockCount > iprop);
				if (keyValuePair.Value == null)
				{
					soulPropItemRes2.ShowRandomProp(advanceProperty.Id, advanceProperty.Value, 0, false);
				}
				else if (configDataSoulLevelInfo2 != null && configDataSoulLevelInfo2.UnlockCount > iprop)
				{
					int _2;
					int  = (_2 = 0);
					if (SoulUIUtil.GetRandomPropScope(m_soulItemInfo.Config.BaseTemplateId, advanceProperty.Id, ref , ref _2))
					{
						soulPropItemRes2.ShowRandomProp(advanceProperty.Id, advanceProperty.Value, keyValuePair.Key, _1: true, , _2);
					}
					else
					{
						soulPropItemRes2.ShowRandomProp(advanceProperty.Id, advanceProperty.Value, keyValuePair.Key, true);
					}
				}
				else
				{
					soulPropItemRes2.ShowRandomProp(advanceProperty.Id, advanceProperty.Value, keyValuePair.Key, false);
				}
			}
			iprop++;
		}
	}

	private void OnDesClose(PointerEventData _1)
	{
		m_curLongpressCtrl = null;
		if (UpdateItemCtrlLockState())
		{
			UpdateUpgradeProgress();
			ShowCostMat();
			ShowSoulLevelUpResult();
		}
		if (_1 != null && _1.pointerCurrentRaycast.gameObject != null)
		{
			StartCoroutine(DelayAutoClick(_1));
		}
	}

	private IEnumerator DelayAutoClick(PointerEventData _1)
	{
		yield return 1;
		if (_1 == null || !(_1.pointerCurrentRaycast.gameObject != null))
		{
			yield break;
		}
		mRCastResults.Clear();
		EventSystem.current.RaycastAll(_1, mRCastResults);
		for (int i = 0; i < mRCastResults.Count; i++)
		{
			if (mRCastResults.get_Item(i).gameObject != null)
			{
				AutoClickComponent.Click(mRCastResults.get_Item(i).gameObject, _1);
				break;
			}
		}
	}

	private void OnDesDrag(PointerEventData _1, int _1)
	{
		if (_1 == null || !(_1.pointerCurrentRaycast.gameObject != null))
		{
			return;
		}
		mRCastResults.Clear();
		if (EventSystem.current != null)
		{
			EventSystem.current.RaycastAll(_1, mRCastResults);
			for (int i = 0; i < mRCastResults.Count; i++)
			{
				if (mRCastResults.get_Item(i).gameObject == m_loopScrollView.gameObject)
				{
					switch (_1)
					{
					case -1:
						ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, _1, ExecuteEvents.beginDragHandler);
						break;
					case 0:
						ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, _1, ExecuteEvents.dragHandler);
						break;
					case 1:
						ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, _1, ExecuteEvents.endDragHandler);
						break;
					}
				}
			}
		}
		else if (_1 == 1)
		{
			ExecuteEvents.ExecuteHierarchy(m_loopScrollView.gameObject, _1, ExecuteEvents.endDragHandler);
		}
	}

	private void SoulItemLongPress(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (!(commonItemIconUIController == null) && commonItemIconUIController.BagItem != null && commonItemIconUIController.ItemType != ItemType.ItemType_Material && !m_matItems.Contains(commonItemIconUIController.BagItem))
		{
			m_curLongpressCtrl = commonItemIconUIController;
			if (commonItemIconUIController.BagItem is SoulItemInfo soulItemInfo)
			{
				SoulStoneDesTask soulStoneDesTask = SoulStoneDesTask.StartTask(soulItemInfo, _1.gameObject);
				soulStoneDesTask.OnCloseUI = OnDesClose;
				soulStoneDesTask.OnDragStep = OnDesDrag;
			}
		}
	}

	private void SoulItemClick(UIControllerBase _1)
	{
		CommonItemIconUIController commonItemIconUIController = _1 as CommonItemIconUIController;
		if (commonItemIconUIController == null || commonItemIconUIController.BagItem == null)
		{
			return;
		}
		bool _2 = false;
		int num = CurMaxDesLv(ref _2);
		if (m_soulItemInfo.Level >= num)
		{
			if (_2)
			{
				ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num + 1);
				if (configDataSoulLevelInfo != null)
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulStoneUpLevelLimit), configDataSoulLevelInfo.NeedPlayerLevel));
				}
				else
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLevelFull);
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLevelFull);
			}
		}
		else if (commonItemIconUIController.ItemType == ItemType.ItemType_Material)
		{
			int num2 = 0;
			for (int i = 0; i < m_expItems.Count; i++)
			{
				if (m_expItems.get_Item(i).InstanceId == commonItemIconUIController.BagItem.InstanceId)
				{
					num2 = m_expItems.get_Item(i).m_count;
				}
			}
			int num3 = 0;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(commonItemIconUIController.ItemId);
			if (configDataItemInfo.FunType == ItemFunType.ItemFunType_AddSoulExp)
			{
				num3 = ((configDataItemInfo.FunParams.Count > 0) ? configDataItemInfo.FunParams.get_Item(0) : 0);
			}
			m_curInputExpItemCtrl = commonItemIconUIController;
			int num4 = (int)Math.Ceiling((float)m_lackExp / (float)num3);
			m_ItemInputCtrl.Show(commonItemIconUIController.BagItem, num2, num3, num4 + num2);
			m_ItemInputCtrl.m_remianexp = m_lackExpToNextLv;
		}
		else
		{
			if (m_curLongpressCtrl != null || !(commonItemIconUIController.BagItem is SoulItemInfo soulItemInfo))
			{
				return;
			}
			if (m_playerContext.GamePlayer._0024zCD(soulItemInfo.InstanceId))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_Soul_insert_tip1);
				return;
			}
			if (soulItemInfo.IsLocked)
			{
				SoulStoneDesTask soulStoneDesTask = SoulStoneDesTask.StartTask(soulItemInfo, _1.gameObject);
				soulStoneDesTask.OnCloseUI = OnDesClose;
				soulStoneDesTask.OnDragStep = OnDesDrag;
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulNeedUnLock);
				return;
			}
			if (m_matItems.Contains(commonItemIconUIController.BagItem))
			{
				m_matItems.Remove(commonItemIconUIController.BagItem);
				commonItemIconUIController.ShowCheckFrame(_1: false);
				SetChooseAllState(_1: true);
			}
			else
			{
				if (!CanUpgrade())
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LevelFull);
					return;
				}
				if (m_lackExp <= 0 && m_bexpOverFill)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLimitFull);
					return;
				}
				int soulExp = GetSoulExp(soulItemInfo);
				if (m_lackExp < soulExp - 10)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulStoneUpWarning1);
				}
				m_matItems.Add(commonItemIconUIController.BagItem);
				if (soulItemInfo.Level > SoulIntensifyUITask.LossExpLv)
				{
					m_txtTip.SetActiveSafely(_1: true);
				}
				commonItemIconUIController.ShowCheckFrame(_1: true);
				CheckSoulInSet(commonItemIconUIController.BagItem.InstanceId);
				SoulStoneDesTask soulStoneDesTask2 = SoulStoneDesTask.StartTask(soulItemInfo, _1.gameObject);
				soulStoneDesTask2.OnCloseUI = OnDesClose;
				soulStoneDesTask2.OnDragStep = OnDesDrag;
			}
			UpdateUpgradeProgress();
			ShowCostMat();
			ShowSoulLevelUpResult();
		}
	}

	public bool CheckSoulInSet(long _1)
	{
		List<SoulPlanInfo> list = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024bvD(_1);
		if (list != null && list.Count > 0)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulSetTip8), list.get_Item(0).m_name));
			return true;
		}
		return false;
	}

	public bool CanUpgrade()
	{
		bool  = false;
		if (m_soulItemInfo.Level >= CurMaxDesLv(ref ))
		{
			return false;
		}
		ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(m_soulItemInfo.Level);
		if (ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(m_soulItemInfo.Level + 1) != null)
		{
			return true;
		}
		return false;
	}

	private List<long> GetMatListIds()
	{
		List<long> list = new List<long>();
		foreach (BagItem matItem in m_matItems)
		{
			list.Add(matItem.InstanceId);
		}
		return list;
	}

	public void RefreshState()
	{
	}

	private int CaculateTotalExp()
	{
		int num = 0;
		for (int i = 0; i < m_expItems.Count; i++)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_expItems.get_Item(i).m_itemId);
			if (configDataItemInfo != null && configDataItemInfo.FunType == ItemFunType.ItemFunType_AddSoulExp)
			{
				num += ((configDataItemInfo.FunParams.Count > 0) ? configDataItemInfo.FunParams.get_Item(0) : 0) * m_expItems.get_Item(i).m_count;
			}
		}
		IEnumerable<long> source = m_matItems.Select((BagItem bagItem) => bagItem.InstanceId);
		return num + m_playerContext.GamePlayer._0024vCD(source.ToList());
	}

	public int CurMaxDesLv(ref bool _1)
	{
		return SoulIntensifyUITask.MaxLv(m_soulItemInfo, ref _1);
	}

	private void OnShowEndCb()
	{
		m_showEndButton.SetActiveSafely(_1: false);
		if (m_coroutine != null)
		{
			StopCoroutine(m_coroutine);
		}
		UpdateAftMerge();
	}

	public void UpdateUpgradeProgress()
	{
		m_totalMatExp = CaculateTotalExp();
		m_bexpOverFill = false;
		int num = m_soulItemInfo.Level;
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num);
		if (configDataSoulLevelInfo == null)
		{
			return;
		}
		bool  = false;
		int num2 = CurMaxDesLv(ref );
		int num3 = m_totalMatExp + m_soulItemInfo.Exp;
		int num4 = configDataSoulLevelInfo.Exp;
		m_progressBar.fillAmount = (((float)configDataSoulLevelInfo.Exp <= 0f) ? 1f : ((float)m_soulItemInfo.Exp / (float)configDataSoulLevelInfo.Exp));
		if (num == num2)
		{
			if (!)
			{
				num4 = 0;
				m_progressBar.fillAmount = 1f;
			}
			else
			{
				m_progressBar.fillAmount = (float)m_soulItemInfo.Exp / (float)configDataSoulLevelInfo.Exp;
			}
		}
		else
		{
			while (num3 >= num4 && num < num2)
			{
				ConfigDataSoulLevelInfo configDataSoulLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num + 1);
				if (configDataSoulLevelInfo2 == null)
				{
					break;
				}
				num++;
				num3 -= num4;
				configDataSoulLevelInfo = configDataSoulLevelInfo2;
				num4 = configDataSoulLevelInfo.Exp;
			}
		}
		if (num >= num2)
		{
			m_bexpOverFill = num3 >= 0;
			if (!)
			{
				num4 = 0;
				num3 = 0;
			}
		}
		m_txtLevelCur.text = m_soulItemInfo.Level.ToString();
		m_txtLevelNext.text = num.ToString();
		m_txtExp.text = $"{num3}/{num4}";
		if (num > m_soulItemInfo.Level)
		{
			m_progressBarAdd.fillAmount = 1f;
		}
		else if (num4 != 0)
		{
			m_progressBarAdd.fillAmount = (float)num3 / (float)num4;
		}
		else
		{
			m_progressBarAdd.fillAmount = 1f;
		}
		m_desLevel = num;
		m_lackExpToNextLv = (m_lackExp = num4 - num3);
		if (num >= num2)
		{
			m_lackExpToNextLv = 0;
		}
		configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num + 1);
		while (configDataSoulLevelInfo != null && num + 1 <= num2)
		{
			if (num + 1 != num2 || )
			{
				m_lackExp += configDataSoulLevelInfo.Exp;
			}
			num++;
			configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num + 1);
		}
	}

	private void ShowSoulSuccessResult()
	{
		m_sucTxtLevelPre.text = m_curLevel.ToString();
		m_sucTxtLevelNext.text = m_soulItemInfo.Level.ToString();
		m_sucPropItemUps.ClearItem();
		Dictionary<int, ConfigDataSoulPropertyGrowInfo> dictionary = ConfigDataSoulPropertyGrowInfo.GroupLevel2Infos.get_Item(m_soulItemInfo.Config.BaseGrowGroupId);
		foreach (CommonPropertyInfo baseProperty in m_soulItemInfo.Config.BaseProperties)
		{
			SoulPropItemUp soulPropItemUp = m_sucPropItemUps.CreateItem();
			int num = 0;
			if (dictionary.ContainsKey(m_curLevel))
			{
				ConfigDataSoulPropertyGrowInfo configDataSoulPropertyGrowInfo = dictionary.get_Item(m_curLevel);
				num = (int)(long)((Fix64)baseProperty.Value * (Fix64)configDataSoulPropertyGrowInfo.GrowCoefficient / Formula.Fix64_100);
			}
			int num2 = 0;
			if (dictionary.ContainsKey(m_soulItemInfo.Level))
			{
				ConfigDataSoulPropertyGrowInfo configDataSoulPropertyGrowInfo2 = dictionary.get_Item(m_soulItemInfo.Level);
				num2 = (int)(long)((Fix64)baseProperty.Value * (Fix64)configDataSoulPropertyGrowInfo2.GrowCoefficient / Formula.Fix64_100);
			}
			soulPropItemUp.ShowProp(baseProperty.Id, num, num2);
		}
		ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(m_curLevel);
		ConfigDataSoulLevelInfo configDataSoulLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(m_soulItemInfo.Level);
		int num3 = 0;
		foreach (CommonPropertyInfo advanceProperty in m_soulItemInfo.AdvanceProperties)
		{
			if (configDataSoulLevelInfo.UnlockCount > num3)
			{
				m_sucPropItemUps.CreateItem().ShowProp(advanceProperty.Id, advanceProperty.Value, advanceProperty.Value);
			}
			else if (configDataSoulLevelInfo2 != null && configDataSoulLevelInfo2.UnlockCount > num3)
			{
				m_sucPropItemUps.CreateItem().ShowProp(advanceProperty.Id, 0, advanceProperty.Value);
			}
			num3++;
		}
	}

	private void OnBackCb()
	{
		if (EventOnBackCb != null)
		{
			EventOnBackCb();
		}
	}

	private void ClickButtonCb()
	{
		m_soulIntensifyPanelUIState.SetActiveSafely(_1: false);
	}

	private void QuestIntensify()
	{
		m_playerContext.GamePlayer._0024nCD(m_soulItemInfo, out var );
		if (m_soulItemInfo.Level >= )
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulStoneUpLevelLimit);
		}
		List<long> matListIds = GetMatListIds();
		if (EventOnMergeCb != null)
		{
			EventOnMergeCb(m_soulItemInfo.InstanceId, matListIds, m_expItems);
		}
	}

	private void SoulIntensifyBtnCb()
	{
		if (m_bGoldLack)
		{
			ItemGetApproachUITask.StartUITask(ItemType.ItemType_Currency, 1, BelongTask.CurrentIntent);
			return;
		}
		foreach (BagItem matItem in m_matItems)
		{
			if (matItem is SoulItemInfo soulItemInfo && (soulItemInfo.ItemConfig.Rarity == Rarity.Rarity_SSR || soulItemInfo.ItemConfig.Rarity > m_soulItemInfo.ItemConfig.Rarity))
			{
				MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulStoneUpWarning2), UIUtility.RarityName(soulItemInfo.ItemConfig.Rarity)), QuestIntensify, null);
				return;
			}
		}
		QuestIntensify();
	}

	private void OnSortBtnCb()
	{
		if (m_sortAndFilterCtrl.mbShow)
		{
			CloseSortTypesPanel(_1: false);
		}
		else
		{
			ShowSortGroupPanel();
		}
	}

	private void OnOrderBtnCb()
	{
		m_isAscend = -m_isAscend;
		if (m_isAscend == -1)
		{
			m_uiSortOrderState.SetToUIStateExtra("Up");
		}
		else
		{
			m_uiSortOrderState.SetToUIStateExtra("Down");
		}
		ShowItemLstInfo();
	}

	private int GetSoulExp(SoulItemInfo _1)
	{
		soulinstanceList.Clear();
		soulinstanceList.Add(_1.InstanceId);
		return m_playerContext.GamePlayer._0024vCD(soulinstanceList);
	}

	private void SetChooseAllState(bool _1)
	{
		if (_1)
		{
			m_chooseAllState.SetToUIStateExtra("ChooseAll");
		}
		else
		{
			m_chooseAllState.SetToUIStateExtra("CancelAll");
		}
		m_chooseallstate = _1;
	}

	private void OnChooseAllCb()
	{
		if (m_chooseallstate)
		{
			ChooseAllItems();
		}
		else
		{
			m_matItems.Clear();
			UpdateUpgradeProgress();
			SetChooseAllState(_1: true);
		}
		ShowCostMat();
		ShowSoulLevelUpResult();
		m_loopScrollView.RefillCells();
	}

	private void ShowNoUpgradeTip()
	{
		bool  = false;
		int num = CurMaxDesLv(ref );
		if (m_soulItemInfo.Level >= num)
		{
			if ()
			{
				ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(num + 1);
				if (configDataSoulLevelInfo != null)
				{
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulStoneUpLevelLimit), configDataSoulLevelInfo.NeedPlayerLevel));
				}
				else
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLevelFull);
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLevelFull);
			}
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LevelFull);
		}
	}

	private void ChooseAllItems()
	{
		if (!CanUpgrade())
		{
			ShowNoUpgradeTip();
			return;
		}
		int count = m_matItems.Count;
		for (int i = 0; i < m_bagItems.Count; i++)
		{
			if (m_lackExpToNextLv <= 0)
			{
				break;
			}
			if (m_bagItems.get_Item(i).m_type != ItemType.ItemType_Soul)
			{
				continue;
			}
			SoulItemInfo soulItemInfo = m_bagItems.get_Item(i) as SoulItemInfo;
			if (!CanBeSel(soulItemInfo) || m_matItems.Contains(m_bagItems.get_Item(i)))
			{
				continue;
			}
			GetSoulExp(soulItemInfo);
			if (m_lackExpToNextLv > 0)
			{
				if (soulItemInfo.Level > SoulIntensifyUITask.LossExpLv)
				{
					m_txtTip.SetActiveSafely(_1: true);
				}
				m_matItems.Add(m_bagItems.get_Item(i));
				UpdateUpgradeProgress();
			}
		}
		if (m_matItems.Count > 0)
		{
			SetChooseAllState(_1: false);
			if (m_lackExp <= 0 && m_bexpOverFill)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulExpFull);
				return;
			}
			for (int j = count; j < m_matItems.Count && !CheckSoulInSet(m_matItems.get_Item(j).InstanceId); j++)
			{
			}
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_NoMatchedSoul);
		}
	}

	private bool CanBeSel(SoulItemInfo _1)
	{
		if (!m_sortAndFilterCtrl.IsInFilter && _1.ItemConfig.Rarity >= m_soulItemInfo.ItemConfig.Rarity)
		{
			return false;
		}
		if (_1.IsLocked)
		{
			return false;
		}
		if (_1.Level > 1)
		{
			return false;
		}
		if (m_playerContext.GamePlayer._0024zCD(_1.InstanceId))
		{
			return false;
		}
		return true;
	}

	private void ShowSortGroupPanel()
	{
		m_returnSortBtn.SetActiveSafely(_1: true);
		m_sortAndFilterCtrl.Show();
	}

	private void OnFilterItemClose()
	{
		m_returnSortBtn.SetActiveSafely(_1: false);
		ShowItemLstInfo();
	}

	private void OnCloseSortItemfilter(UIControllerBase _1)
	{
		CloseSortTypesPanel(_1: false);
	}

	private void UpdateSortInfo()
	{
		_ = string.Empty;
		CharacterUIUtility.SetSortText(m_sortButton, m_sortAndFilterCtrl);
	}

	private void CloseSortTypesPanel(bool _1)
	{
		m_sortAndFilterCtrl.Close(_1);
		m_returnSortBtn.SetActiveSafely(_1: false);
	}
}
