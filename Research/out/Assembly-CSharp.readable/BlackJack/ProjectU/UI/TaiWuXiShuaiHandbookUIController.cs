using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiHandbookUIController : UIControllerBase
{
	internal Action<TaiWuXiShuaiHandbookDisplayItem, GameObject> ActionOnHandbookItemClick;

	internal Action<TaiWuXSHandBookInfo, GameObject> ActionOnRewardClick;

	private const string ItemPoolName = "item";

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	private const string EmptyPropertyValue = "-";

	private int m_entryId;

	private TaiWuXiShuaiHandbookKey m_selectedKey;

	private TaiWuXiShuaiCricketItemUIController m_detailCricketItemCtrl;

	private readonly List<TaiWuXiShuaiHandbookDisplayItem> m_items = new List<TaiWuXiShuaiHandbookDisplayItem>();

	private readonly List<TaiWuXSHandBookInfo> m_rewardInfos = new List<TaiWuXSHandBookInfo>();

	private readonly List<TaiWuXiShuaiHandbookItemUIController> m_itemCtrls = new List<TaiWuXiShuaiHandbookItemUIController>();

	private readonly List<TaiWuXiShuaiHandbookRewardItemUIController> m_rewardItemCtrls = new List<TaiWuXiShuaiHandbookRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_rootState;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./GMRoot", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_gmRoot;

	[AutoBind("./GMRoot/SwitchButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_gmSwitchButton;

	[AutoBind("./GMRoot/AddButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_gmAddButton;

	[AutoBind("./Root/Item", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_itemTemplate;

	[AutoBind("./Root/Detail/Mask/ItemList", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Root/Detail/Mask/ItemList", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Root/Detail/Mask/InfoGroup/NameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_nameText;

	[AutoBind("./Root/Detail/Mask/InfoGroup/QualityNameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_qualityText;

	[AutoBind("./Root/Detail/Mask/InfoGroup/Item", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_detailItemRoot;

	[AutoBind("./Root/Detail/Mask/InfoGroup/ScrollView/Viewport/Content/NameText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_storyText;

	[AutoBind("./Root/Detail/Mask/InfoGroup/PropertyGroup/Property1/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_hpText;

	[AutoBind("./Root/Detail/Mask/InfoGroup/PropertyGroup/Property2/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_spText;

	[AutoBind("./Root/Detail/Mask/InfoGroup/PropertyGroup/Property3/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_biteText;

	[AutoBind("./Root/Detail/Mask/InfoGroup/PropertyGroup/Property4/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_vigorText;

	[AutoBind("./Root/Detail/Mask/InfoGroup/PropertyGroup/Property5/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_strengthText;

	[AutoBind("./Root/Detail/Mask/BottomGroup/LeftPart/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_progressText;

	[AutoBind("./Root/Detail/Mask/BottomGroup/RewardGroup/Item1", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardItem1Root;

	[AutoBind("./Root/Detail/Mask/BottomGroup/RewardGroup/Item2", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardItem2Root;

	[AutoBind("./Root/Detail/Mask/BottomGroup/RewardGroup/Item3", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardItem3Root;

	[AutoBind("./Root/Detail/Mask/BottomGroup/RewardGroup/Item4", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardItem4Root;

	[AutoBind("./Root/Detail/Mask/BottomGroup/RewardGroup/Item5", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardItem5Root;

	internal void UpdatePanel(int p1, IReadOnlyList<TaiWuXiShuaiHandbookDisplayItem> p2, IReadOnlyList<TaiWuXSHandBookInfo> p3, TaiWuXiShuaiHandbookKey p4, bool p5)
	{
		m_entryId = p1;
		m_selectedKey = p4;
		ResetList(m_items, p2);
		ResetList(m_rewardInfos, p3);
		RefreshProgress();
		RefreshSelectedDetail();
		RefreshRewards();
		RefreshScrollItems(p5);
		m_gmRoot.SetActiveSafely(p2: false);
	}

	internal UIProcess CreateShowPanelState(bool p1)
	{
		string p2 = (p1 ? "Show" : "Close");
		if (!HasState(m_rootState, p2))
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_rootState, p2, p3: false, p4: true));
	}

	public override void Clear()
	{
		ClearItemPool();
		ClearRewardItems();
		ClearDetailItem();
		ClearViewCache();
		ActionOnHandbookItemClick = null;
		ActionOnRewardClick = null;
		base.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitDetailItem();
		InitRewardItems();
		InitItemPool();
		SetState(m_rootState, "Show");
	}

	private void InitDetailItem()
	{
		if (!(m_detailItemRoot == null))
		{
			m_detailCricketItemCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiCricketItemUIController>(m_detailItemRoot);
		}
	}

	private void InitRewardItems()
	{
		m_rewardItemCtrls.Clear();
		AddRewardItem(m_rewardItem1Root);
		AddRewardItem(m_rewardItem2Root);
		AddRewardItem(m_rewardItem3Root);
		AddRewardItem(m_rewardItem4Root);
		AddRewardItem(m_rewardItem5Root);
	}

	private void AddRewardItem(GameObject p1)
	{
		if (!(p1 == null))
		{
			TaiWuXiShuaiHandbookRewardItemUIController taiWuXiShuaiHandbookRewardItemUIController = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiHandbookRewardItemUIController>(p1);
			if (!(taiWuXiShuaiHandbookRewardItemUIController == null))
			{
				taiWuXiShuaiHandbookRewardItemUIController.ActionOnClick = OnRewardItemClick;
				m_rewardItemCtrls.Add(taiWuXiShuaiHandbookRewardItemUIController);
			}
		}
	}

	private void InitItemPool()
	{
		if (!(m_easyObjectPool == null))
		{
			m_easyObjectPool.EventOnPoolObjectCreated -= OnPoolObjectCreated;
			m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_easyObjectPool.CreatePools();
			if (m_itemTemplate != null)
			{
				m_itemTemplate.SetActiveSafely(p2: false);
			}
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!(p1 != "item") && !(p2 == null))
		{
			TaiWuXiShuaiHandbookItemUIController taiWuXiShuaiHandbookItemUIController = p2.GetComponent<TaiWuXiShuaiHandbookItemUIController>();
			if (taiWuXiShuaiHandbookItemUIController == null)
			{
				taiWuXiShuaiHandbookItemUIController = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiHandbookItemUIController>(p2);
			}
			if (!(taiWuXiShuaiHandbookItemUIController == null))
			{
				taiWuXiShuaiHandbookItemUIController.Init(taiWuXiShuaiHandbookItemUIController, p2: false);
				TaiWuXiShuaiHandbookItemUIController taiWuXiShuaiHandbookItemUIController2 = taiWuXiShuaiHandbookItemUIController;
				taiWuXiShuaiHandbookItemUIController2.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Remove(taiWuXiShuaiHandbookItemUIController2.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
				TaiWuXiShuaiHandbookItemUIController taiWuXiShuaiHandbookItemUIController3 = taiWuXiShuaiHandbookItemUIController;
				taiWuXiShuaiHandbookItemUIController3.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(taiWuXiShuaiHandbookItemUIController3.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
				taiWuXiShuaiHandbookItemUIController.ActionOnClick = OnHandbookItemClick;
				m_itemCtrls.Add(taiWuXiShuaiHandbookItemUIController);
			}
		}
	}

	private void OnItemNeedFill(UIControllerBase p1)
	{
		TaiWuXiShuaiHandbookItemUIController taiWuXiShuaiHandbookItemUIController = p1 as TaiWuXiShuaiHandbookItemUIController;
		if (!(taiWuXiShuaiHandbookItemUIController == null))
		{
			int itemIndex = taiWuXiShuaiHandbookItemUIController.ItemIndex;
			if (itemIndex < 0 || itemIndex >= m_items.Count)
			{
				taiWuXiShuaiHandbookItemUIController.UpdateView(m_entryId, null, p3: false);
				return;
			}
			TaiWuXiShuaiHandbookDisplayItem taiWuXiShuaiHandbookDisplayItem = m_items.get_Item(itemIndex);
			taiWuXiShuaiHandbookItemUIController.UpdateView(m_entryId, taiWuXiShuaiHandbookDisplayItem, taiWuXiShuaiHandbookDisplayItem.Key.Equals(m_selectedKey));
		}
	}

	private void RefreshScrollItems(bool p1)
	{
		if (!(m_scrollRect == null))
		{
			m_scrollRect.totalCount = m_items.Count;
			if (m_items.Count <= 0)
			{
				m_scrollRect.RefillCells();
				return;
			}
			int p2 = ((!p1) ? Mathf.Clamp(m_scrollRect.StartItemIndex, 0, m_items.Count - 1) : 0);
			m_scrollRect.RefillCells(p2, p1);
		}
	}

	private void RefreshProgress()
	{
		int collectedHandbookCount = TaiWuXiShuaiViewDataUtility.GetCollectedHandbookCount(m_entryId);
		if (m_progressText != null)
		{
			m_progressText.text = collectedHandbookCount.ToString();
		}
	}

	private void RefreshSelectedDetail()
	{
		TaiWuXiShuaiHandbookDisplayItem taiWuXiShuaiHandbookDisplayItem = FindSelectedItem();
		TaiWuXiShuaiCricketInfo p = TaiWuXiShuaiViewDataUtility.BuildHandbookDisplayCricketInfo(taiWuXiShuaiHandbookDisplayItem);
		if (m_nameText != null)
		{
			m_nameText.text = ((taiWuXiShuaiHandbookDisplayItem == null) ? string.Empty : taiWuXiShuaiHandbookDisplayItem.GetName());
		}
		RefreshQualityState(taiWuXiShuaiHandbookDisplayItem);
		if (m_storyText != null)
		{
			m_storyText.text = BuildStoryText(taiWuXiShuaiHandbookDisplayItem);
		}
		RefreshDetailCricketItem(p);
		RefreshPropertyValues(p);
	}

	private void RefreshDetailCricketItem(TaiWuXiShuaiCricketInfo p1)
	{
		if (!(m_detailCricketItemCtrl == null))
		{
			m_detailCricketItemCtrl.Refresh(p1);
			m_detailCricketItemCtrl.SetInteractable(p1: false);
		}
	}

	private void RefreshPropertyValues(TaiWuXiShuaiCricketInfo p1)
	{
		TaiWuXiShuaiBattleCore p2 = default;
		if (p1 != null && TaiWuXiShuaiViewDataUtility.TryBuildDisplayBattleCore(p1, out p2))
		{
			SetPropertyValues(p2);
		}
		else
		{
			SetPropertyValues(null);
		}
	}

	private void SetPropertyValues(TaiWuXiShuaiBattleCore? p1)
	{
		SetText(m_hpText, p1.HasValue ? p1.Value.Hp.ToString() : "-");
		SetText(m_spText, p1.HasValue ? p1.Value.Sp.ToString() : "-");
		SetText(m_biteText, p1.HasValue ? p1.Value.Bite.ToString() : "-");
		SetText(m_vigorText, p1.HasValue ? p1.Value.Vigor.ToString() : "-");
		SetText(m_strengthText, p1.HasValue ? p1.Value.Strength.ToString() : "-");
	}

	private void RefreshQualityState(TaiWuXiShuaiHandbookDisplayItem p1)
	{
		if (!(m_qualityText == null))
		{
			bool flag = p1 != null;
			m_qualityText.SetActiveSafely(flag);
			if (!flag)
			{
				m_qualityText.text = string.Empty;
				m_qualityText.color = Color.white;
			}
			else
			{
				ConfigDataTaiWuXiShuaiIGradeInfo configDataTaiWuXiShuaiIGradeInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiIGradeInfo(p1.GetGrade());
				m_qualityText.text = ((configDataTaiWuXiShuaiIGradeInfo == null) ? p1.GetGrade().ToString() : configDataTaiWuXiShuaiIGradeInfo.GradeName);
				m_qualityText.color = (TryParseColor((configDataTaiWuXiShuaiIGradeInfo == null) ? string.Empty : configDataTaiWuXiShuaiIGradeInfo.DisplayColor, out var p2) ? p2 : Color.white);
			}
		}
	}

	private void RefreshRewards()
	{
		int collectedHandbookCount = TaiWuXiShuaiViewDataUtility.GetCollectedHandbookCount(m_entryId);
		int p = 0;
		for (int i = 0; i < m_rewardItemCtrls.Count; i++)
		{
			TaiWuXSHandBookInfo taiWuXSHandBookInfo = ((i < m_rewardInfos.Count) ? m_rewardInfos.get_Item(i) : null);
			TaiWuXiShuaiHandbookRewardState p2 = ((taiWuXSHandBookInfo != null) ? TaiWuXiShuaiViewDataUtility.GetHandbookRewardState(m_entryId, taiWuXSHandBookInfo) : TaiWuXiShuaiHandbookRewardState.Normal);
			m_rewardItemCtrls.get_Item(i).Refresh(taiWuXSHandBookInfo, p2, collectedHandbookCount, p);
			if (taiWuXSHandBookInfo != null)
			{
				p = taiWuXSHandBookInfo.XiShuaiNum;
			}
		}
	}

	private TaiWuXiShuaiHandbookDisplayItem FindSelectedItem()
	{
		for (int i = 0; i < m_items.Count; i++)
		{
			if (m_items.get_Item(i).Key.Equals(m_selectedKey))
			{
				return m_items.get_Item(i);
			}
		}
		if (m_items.Count <= 0)
		{
			return null;
		}
		return m_items.get_Item(0);
	}

	private static string BuildStoryText(TaiWuXiShuaiHandbookDisplayItem p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		return p1.GetPoemText();
	}

	private void OnHandbookItemClick(TaiWuXiShuaiHandbookDisplayItem p1, GameObject p2)
	{
		ActionOnHandbookItemClick?.Invoke(p1, p2);
	}

	private void OnRewardItemClick(TaiWuXSHandBookInfo p1, GameObject p2)
	{
		ActionOnRewardClick?.Invoke(p1, p2);
	}

	private void ClearItemPool()
	{
		foreach (TaiWuXiShuaiHandbookItemUIController itemCtrl in m_itemCtrls)
		{
			if (!(itemCtrl == null))
			{
				itemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Remove(itemCtrl.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemNeedFill));
				itemCtrl.ActionOnClick = null;
			}
		}
		if (m_easyObjectPool != null)
		{
			m_easyObjectPool.EventOnPoolObjectCreated -= OnPoolObjectCreated;
		}
		m_itemCtrls.Clear();
	}

	private void ClearRewardItems()
	{
		foreach (TaiWuXiShuaiHandbookRewardItemUIController rewardItemCtrl in m_rewardItemCtrls)
		{
			if (!(rewardItemCtrl == null))
			{
				rewardItemCtrl.ActionOnClick = null;
				rewardItemCtrl.Clear();
			}
		}
		m_rewardItemCtrls.Clear();
	}

	private void ClearDetailItem()
	{
		if (!(m_detailCricketItemCtrl == null))
		{
			m_detailCricketItemCtrl.ActionOnClick = null;
			m_detailCricketItemCtrl.Clear();
			m_detailCricketItemCtrl = null;
		}
	}

	private void ClearViewCache()
	{
		m_items.Clear();
		m_rewardInfos.Clear();
		m_selectedKey = default;
		m_entryId = 0;
	}

	private static void ResetList<T>(List<T> p1, IReadOnlyList<T> p2)
	{
		p1.Clear();
		if (p2 != null)
		{
			for (int i = 0; i < p2.Count; i++)
			{
				p1.Add(p2.get_Item(i));
			}
		}
	}

	private static void SetText(Text p1, string p2)
	{
		if (p1 != null)
		{
			p1.text = p2 ?? string.Empty;
		}
	}

	private static void SetState(CommonUIStateController p1, string p2)
	{
		if (HasState(p1, p2))
		{
			p1.SetToUIStateExtra(p2);
		}
	}

	private static bool HasState(CommonUIStateController p1, string p2)
	{
		if (p1 != null && !string.IsNullOrEmpty(p2))
		{
			return p1.GetUIStateDescByName(p2) != null;
		}
		return false;
	}

	private static bool TryParseColor(string p1, out Color p2)
	{
		p2 = Color.white;
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		return ColorUtility.TryParseHtmlString((p1.get_Chars(0) == '#') ? p1 : ("#" + p1), out p2);
	}
}
