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

public class TianDiJourneyUIController : UIControllerBase
{
	private int m_firstYear;

	private int m_selectYear;

	private int m_selectMonth;

	private int m_monthGap;

	private uint m_typeMask = uint.MaxValue;

	private float m_itemWidth;

	private float m_lineWidth;

	private List<TianDiJourneyMilestoneItem> m_showLst = new List<TianDiJourneyMilestoneItem>();

	private bool m_isDirty;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./BadgeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_trophyBtn;

	[AutoBind("./FullButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeSelectBtn;

	[AutoBind("./BottomGroup/ButtonGroup/Button01", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_yearBtn;

	[AutoBind("./BottomGroup/ButtonGroup/Button02", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_monthBtn;

	[AutoBind("./BottomGroup/ButtonGroup/Button03", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_typeBtn;

	[AutoBind("./BottomGroup/SelectBox1", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_yearBox;

	[AutoBind("./BottomGroup/SelectBox1/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yearItemParent;

	[AutoBind("./BottomGroup/SelectBox2", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_monthBox;

	[AutoBind("./BottomGroup/SelectBox2/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monthItemParent;

	[AutoBind("./BottomGroup/SelectBox3", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_typeBox;

	[AutoBind("./BottomGroup/SelectBox3/ItemGroup/ItemPlay", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_typePlay;

	[AutoBind("./BottomGroup/SelectBox3/ItemGroup/Itemactivity", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_typeActivity;

	[AutoBind("./BottomGroup/SelectBox3/ItemGroup/ItemGather", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_typeGather;

	[AutoBind("./BottomGroup/SelectBox3/ItemGroup/ItemGrow", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_typeGrow;

	[AutoBind("./BottomGroup/SelectBox3/ItemGroup/ItemMainLine", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_typeMainline;

	[AutoBind("./RaidScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_pool;

	[AutoBind("./RaidScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_scroll;

	[AutoBind("./RaidLineScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollLine;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefabParent;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.CreatePools();
		m_pool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_yearBtn.OnClick.AddListener(OnYearBtnClick);
		m_monthBtn.OnClick.AddListener(OnMonthBtnClick);
		m_typeBtn.OnClick.AddListener(OnTypeBtnClick);
		m_closeSelectBtn.OnClick.AddListener(OnCloseSelectBox);
		m_typePlay.gameObject.AddComponent<TianDiJourneySelectBoxItem>();
		m_typeActivity.gameObject.AddComponent<TianDiJourneySelectBoxItem>();
		m_typeGather.gameObject.AddComponent<TianDiJourneySelectBoxItem>();
		m_typeGrow.gameObject.AddComponent<TianDiJourneySelectBoxItem>();
		m_typeMainline.gameObject.AddComponent<TianDiJourneySelectBoxItem>();
		m_scroll.onValueChanged.AddListener(OnScrollValueChange);
		float spacing = m_scroll.content.GetComponent<HorizontalLayoutGroup>().spacing;
		m_itemWidth = m_pool.GetPoolInfoByName("Item").prefab.GetComponent<LayoutElement>().preferredWidth;
		m_itemWidth += spacing;
		float spacing2 = m_scrollLine.content.GetComponent<HorizontalLayoutGroup>().spacing;
		m_lineWidth = m_scrollLine.content.GetChild(0).GetComponent<LayoutElement>().preferredWidth;
		m_lineWidth += spacing2;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_scrollLine.content);
		m_monthGap = TianDiJourneyTrophyUITask.GetTrophyConfigInfo().MonthGap;
	}

	public UIProcess CreateEffect(string p1)
	{
		return new CommonUIStateEffectProcess(new UIPlayingEffectInfo(m_stateCtrl, p1), UIProcess.ProcessExecMode.Parallel);
	}

	public void UpdateView(bool p1)
	{
		if (p1)
		{
			InitData();
		}
		UpdateLstData();
		UpdateViewImp(p1);
	}

	private void InitData()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
			m_firstYear = projectUPlayerContext.GamePlayer._0024eJD().Year;
			m_typeMask = uint.MaxValue;
			m_selectMonth = EndOfMonthGap(currServerTime.Month);
			m_selectYear = currServerTime.Year;
			if (m_yearBox.gameObject.activeInHierarchy)
			{
				m_yearBox.SetToUIStateExtra("Close", p2: true, p3: false);
			}
			if (m_monthBox.gameObject.activeInHierarchy)
			{
				m_monthBox.SetToUIStateExtra("Close", p2: true, p3: false);
			}
			if (m_typeBox.gameObject.activeInHierarchy)
			{
				m_typeBox.SetToUIStateExtra("Close", p2: true, p3: false);
			}
		}
	}

	private void UpdateLstData()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		DateTime dateTime = projectUPlayerContext.GamePlayer._0024eJD();
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		DateTime dateTime2 = new DateTime(m_selectYear, StartOfMonthGap(m_selectMonth), 1);
		DateTime dateTime3 = new DateTime(m_selectYear, m_selectMonth, DateTime.DaysInMonth(m_selectYear, m_selectMonth), 23, 59, 59);
		if (dateTime3 > currServerTime)
		{
			dateTime3 = currServerTime;
		}
		if (dateTime2 < dateTime)
		{
			dateTime2 = dateTime;
		}
		List<TianDiJourneyMilestoneItem> list = projectUPlayerContext.GamePlayer._0024Ade(dateTime2, dateTime3);
		m_showLst.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = list.get_Item(i);
			ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)tianDiJourneyMilestoneItem.MilestoneItemType);
			int filterType = (int)configDataTianDiJourneyMilestoneTypeInfo.FilterType;
			if (((m_typeMask & (uint)(1 << filterType)) != 0) & (configDataTianDiJourneyMilestoneTypeInfo.UIHide != 1))
			{
				TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem2 = ((m_showLst.Count > 0) ? m_showLst.get_Item(m_showLst.Count - 1) : null);
				ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo2 = ((tianDiJourneyMilestoneItem2 != null) ? ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)tianDiJourneyMilestoneItem2.MilestoneItemType) : null);
				if (configDataTianDiJourneyMilestoneTypeInfo2 != null && configDataTianDiJourneyMilestoneTypeInfo2.UILocation == configDataTianDiJourneyMilestoneTypeInfo.UILocation)
				{
					m_showLst.Add(null);
				}
				m_showLst.Add(tianDiJourneyMilestoneItem);
			}
		}
		Debug.Log("TianDiJourney UpdateLstData begin=" + dateTime2.ToString() + " end=" + dateTime3.ToString() + " filter=" + m_typeMask + " count=" + m_showLst.Count);
	}

	private void UpdateViewImp(bool p1)
	{
		int num = StartOfMonthGap(m_selectMonth);
		m_yearBtn.transform.Find("Text").GetComponent<Text>().text = string.Format(StringTableId.StringTableId_XFormat_X_Year.GetString(), m_selectYear);
		m_monthBtn.transform.Find("Text").GetComponent<Text>().text = string.Format(StringTableId.StringTableId_XFormat_X_Month.GetString(), num) + "-" + string.Format(StringTableId.StringTableId_XFormat_X_Month.GetString(), m_selectMonth);
		RectOffset padding = m_scroll.content.GetComponent<HorizontalLayoutGroup>().padding;
		int count = m_showLst.Count;
		float num2 = (float)count * m_itemWidth + (float)padding.left + (float)padding.right;
		if (m_scrollLine.content.rect.width < num2)
		{
			int num3 = Mathf.CeilToInt((num2 - m_scrollLine.content.rect.width) / m_lineWidth);
			for (int i = 0; i <= num3; i++)
			{
				GameObjectUtility.CloneGameObject(m_scrollLine.content.GetChild(0).gameObject, m_scrollLine.content);
			}
		}
		m_scroll.totalCount = count;
		m_scroll.content.anchoredPosition = new Vector2(0f, m_scroll.content.anchoredPosition.y);
		m_scrollLine.content.anchoredPosition = new Vector2(0f, m_scrollLine.content.anchoredPosition.y);
		int right = m_scroll.content.GetComponent<HorizontalLayoutGroup>().padding.right;
		int num4 = Mathf.FloorToInt((m_scroll.viewport.rect.width - (float)right) / m_itemWidth);
		int p2 = Mathf.Max(count - num4, 0);
		m_scroll.RefillCells(p2);
		for (int j = 0; j <= num4 + 5; j++)
		{
			m_scroll.horizontalNormalizedPosition = 1f;
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (string.Compare(p1, "Item") == 0)
		{
			TianDiJourneyUIItem tianDiJourneyUIItem = GameObjectUtility.AddControllerToGameObject<TianDiJourneyUIItem>(p2);
			tianDiJourneyUIItem.Init(m_pool);
			tianDiJourneyUIItem.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(tianDiJourneyUIItem.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnItemFill));
		}
	}

	private void OnItemFill(UIControllerBase p1)
	{
		TianDiJourneyUIItem tianDiJourneyUIItem = p1 as TianDiJourneyUIItem;
		tianDiJourneyUIItem.UpdateView(m_showLst.get_Item(tianDiJourneyUIItem.ItemIndex));
	}

	private void OnScrollValueChange(Vector2 p1)
	{
		float num = (float)m_scroll.StartItemIndex * m_itemWidth - m_scroll.content.anchoredPosition.x;
		m_scrollLine.content.anchoredPosition = new Vector2(0f - num, m_scrollLine.content.anchoredPosition.y);
	}

	private void OnYearBtnClick()
	{
		UpdateSelectBoxVisible(1);
	}

	private void OnMonthBtnClick()
	{
		UpdateSelectBoxVisible(2);
	}

	private void OnTypeBtnClick()
	{
		UpdateSelectBoxVisible(3);
	}

	private void OnCloseSelectBox()
	{
		UpdateSelectBoxVisible(0);
	}

	private void UpdateSelectBoxVisible(int p1)
	{
		bool flag = p1 == 1 && !m_yearBox.gameObject.activeInHierarchy;
		bool flag2 = p1 == 2 && !m_monthBox.gameObject.activeInHierarchy;
		bool flag3 = p1 == 3 && !m_typeBox.gameObject.activeInHierarchy;
		bool num = !flag && m_yearBox.gameObject.activeInHierarchy;
		bool flag4 = !flag2 && m_monthBox.gameObject.activeInHierarchy;
		bool flag5 = !flag3 && m_typeBox.gameObject.activeInHierarchy;
		if (num)
		{
			m_yearBox.SetToUIStateExtra("Close", p2: true);
		}
		if (flag4)
		{
			m_monthBox.SetToUIStateExtra("Close", p2: true);
		}
		if (flag5)
		{
			m_typeBox.SetToUIStateExtra("Close", p2: true);
		}
		if (flag)
		{
			m_yearBox.SetToUIStateExtra("Show");
		}
		if (flag2)
		{
			m_monthBox.SetToUIStateExtra("Show");
		}
		if (flag3)
		{
			m_typeBox.SetToUIStateExtra("Show");
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		DateTime dateTime = projectUPlayerContext.GamePlayer._0024eJD();
		if (flag)
		{
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_yearItemParent, 0);
			int num2 = currServerTime.Year - m_firstYear + 1;
			for (int i = 1; i <= num2; i++)
			{
				if (m_yearItemParent.transform.childCount <= i)
				{
					GameObjectInstanteUtil.Instantiate(m_yearItemParent.transform.GetChild(0)).SetParent(m_yearItemParent.transform, worldPositionStays: false);
				}
				TianDiJourneySelectBoxItem orAddComponent = m_yearItemParent.transform.GetChild(i).gameObject.GetOrAddComponent<TianDiJourneySelectBoxItem>();
				orAddComponent.gameObject.SetActiveSafely(p2: true);
				orAddComponent.UpdateYear(m_firstYear + i - 1, m_selectYear, OnYearItemBtnClick);
			}
		}
		if (flag2)
		{
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_monthItemParent, 0);
			int num3 = Mathf.CeilToInt((float)((m_selectYear < currServerTime.Year) ? 12 : currServerTime.Month) / ((float)m_monthGap * 1f));
			int num4 = 1;
			for (int j = 0; j < num3; j++)
			{
				int num5 = j * m_monthGap + 1;
				int num6 = Mathf.Min(num5 + m_monthGap - 1, 12);
				if (m_selectYear != dateTime.Year || num6 >= dateTime.Month)
				{
					num4++;
					if (m_monthItemParent.transform.childCount <= num4)
					{
						GameObjectInstanteUtil.Instantiate(m_monthItemParent.transform.GetChild(0)).SetParent(m_monthItemParent.transform, worldPositionStays: false);
					}
					TianDiJourneySelectBoxItem orAddComponent2 = m_monthItemParent.transform.GetChild(num4).gameObject.GetOrAddComponent<TianDiJourneySelectBoxItem>();
					orAddComponent2.gameObject.SetActiveSafely(p2: true);
					orAddComponent2.UpdateMonth(num5, num6, m_selectMonth, OnMonthItemBtnClick);
				}
			}
		}
		if (flag3)
		{
			m_typePlay.GetComponent<TianDiJourneySelectBoxItem>().UpdateType(3, m_typeMask, OnTypeItemBtnClick);
			m_typeActivity.GetComponent<TianDiJourneySelectBoxItem>().UpdateType(5, m_typeMask, OnTypeItemBtnClick);
			m_typeGather.GetComponent<TianDiJourneySelectBoxItem>().UpdateType(4, m_typeMask, OnTypeItemBtnClick);
			m_typeGrow.GetComponent<TianDiJourneySelectBoxItem>().UpdateType(1, m_typeMask, OnTypeItemBtnClick);
			m_typeMainline.GetComponent<TianDiJourneySelectBoxItem>().UpdateType(2, m_typeMask, OnTypeItemBtnClick);
		}
	}

	private void OnYearItemBtnClick(int p1)
	{
		UpdateSelectBoxVisible(0);
		if (m_selectYear == p1)
		{
			return;
		}
		m_isDirty = true;
		m_selectYear = p1;
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		DateTime dateTime = projectUPlayerContext.GamePlayer._0024eJD();
		if (m_selectYear > dateTime.Year)
		{
			m_selectMonth = EndOfMonthGap(1);
		}
		else
		{
			int num = 12 / m_monthGap + 1;
			for (int i = 1; i <= num; i++)
			{
				m_selectMonth = EndOfMonthGap(i * m_monthGap);
				if (m_selectMonth >= dateTime.Month)
				{
					break;
				}
			}
		}
		UpdateLstData();
		UpdateViewImp(p1: true);
	}

	private void OnMonthItemBtnClick(int p1)
	{
		UpdateSelectBoxVisible(0);
		if (m_selectMonth != p1)
		{
			m_isDirty = true;
			m_selectMonth = p1;
			UpdateLstData();
			UpdateViewImp(p1: true);
		}
	}

	private void OnTypeItemBtnClick(int p1)
	{
		if ((m_typeMask & (uint)(1 << p1)) != 0)
		{
			m_typeMask &= (uint)(~(1 << p1));
		}
		else
		{
			m_typeMask |= (uint)(1 << p1);
		}
		m_isDirty = true;
		UpdateLstData();
		UpdateViewImp(p1: true);
	}

	private int StartOfMonthGap(int p1)
	{
		int num = EndOfMonthGap(p1);
		return EndOfMonthGap(num - m_monthGap) + 1;
	}

	private int EndOfMonthGap(int p1)
	{
		return Mathf.Min(Mathf.CeilToInt((float)p1 / ((float)m_monthGap * 1f)) * m_monthGap, 12);
	}
}
