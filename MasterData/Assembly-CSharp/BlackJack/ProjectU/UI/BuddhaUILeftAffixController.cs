using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaUILeftAffixController : UIControllerBase
{
	private List<BuddhaLevelBtnUIController> m_levelBtns = new List<BuddhaLevelBtnUIController>();

	private ConfigDataBuddhaAffixLevelInfo m_leveInfo;

	private BuddhaParameterComp m_parameter;

	private List<int> m_tmpAffixIds = new List<int>();

	private int m_affixConstraintCount = 1;

	[AutoBind("./LeftPanel/BuffGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_btnGroupParent;

	[AutoBind("./LeftPanel/BuffGroup/ButtonGroup/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_btnParent;

	[AutoBind("./LeftPanel/BuffGroup/ButtonGroup/BGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_btnBgParent;

	[AutoBind("./LeftPanel/BuffGroup/BuffScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scroll;

	[AutoBind("./LeftPanel/BuffGroup/BuffScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objectPool;

	[AutoBind("./LeftPanel/BuffGroup/BuffBGScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_bgscroll;

	[AutoBind("./LeftPanel/BuffGroup/BuffBGScrollView/Viewport/Content/PatternLine", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_bgscrollItem;

	public event Action<ConfigDataBuddhaAffixLevelInfo> EventOnLevelBtnClick;

	public event Action<int, int> EventOnAffixItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objectPool.CreatePools();
		GameObjectUtility.AddControllerToGameObject<BuddhaAffixItemUIController>(m_objectPool.poolInfo[0].prefab);
		m_objectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_parameter = transform.GetComponent<BuddhaParameterComp>();
		m_scroll.onValueChanged.AddListener(OnAffixScrollValueChange);
		m_affixConstraintCount = m_scroll.content.GetComponent<GridLayoutGroup>().constraintCount;
	}

	public void ShowLevel(BuddhaLevelType _1, int _1, int _1)
	{
		m_btnGroupParent.SetActiveSafely(_1 == BuddhaLevelType.BuddhaLevelType_Challenge);
		InitPlayerLevelBtns(_1, _1, _1);
		UpdateBtnState(_1);
		InitLevelAffixs(_1);
	}

	public void UpdateAffixState()
	{
		BuddhaAffixItemUIController buddhaAffixItemUIController = null;
		for (int i = 0; i < m_scroll.content.childCount; i++)
		{
			buddhaAffixItemUIController = m_scroll.content.GetChild(i).GetComponent<BuddhaAffixItemUIController>();
			if (!(null == buddhaAffixItemUIController))
			{
				buddhaAffixItemUIController.UpdateState(m_parameter);
			}
		}
	}

	private void InitPlayerLevelBtns(BuddhaLevelType _1, int _1, int _1)
	{
		if (_1 != BuddhaLevelType.BuddhaLevelType_Daily)
		{
			m_levelBtns.Clear();
			List<ConfigDataBuddhaAffixLevelInfo> groupLevels = BuddhaUIUtil.GetGroupLevels(_1);
			int num = groupLevels?.Count ?? 0;
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_btnParent.gameObject, num);
			GameObjectUtility.SetGameObjectChildrenActiveCount(m_btnBgParent.gameObject, num);
			for (int i = 0; i < m_btnParent.transform.childCount && i < num; i++)
			{
				Text component = m_btnBgParent.transform.GetChild(i).Find("ValueText").GetComponent<Text>();
				BuddhaLevelBtnUIController orAddComponent = m_btnParent.transform.GetChild(i).gameObject.GetOrAddComponent<BuddhaLevelBtnUIController>();
				orAddComponent.SetBtnInfo(OnEventLevelBtnClick, groupLevels.get_Item(i), component);
				m_levelBtns.Add(orAddComponent);
			}
		}
	}

	public void InitLevelAffixs(int _1)
	{
		m_leveInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		if (m_leveInfo != null)
		{
			m_tmpAffixIds.Clear();
			m_tmpAffixIds.AddRange(m_leveInfo.OurAffixIds);
			m_tmpAffixIds.AddRange(m_leveInfo.EnemyAffixIds);
			m_tmpAffixIds.Sort(AffixSortFun);
			int totalCount = m_leveInfo.OurAffixIds.Count + m_leveInfo.EnemyAffixIds.Count;
			m_scroll.totalCount = totalCount;
			m_scroll.RefillCells();
		}
	}

	private void OnEventLevelBtnClick(ConfigDataBuddhaAffixLevelInfo _1)
	{
		if (EventOnLevelBtnClick != null)
		{
			EventOnLevelBtnClick(_1);
		}
	}

	private void UpdateBtnState(int _1)
	{
		for (int i = 0; i < m_levelBtns.Count; i++)
		{
			m_levelBtns.get_Item(i).SetSelect(m_levelBtns.get_Item(i).m_levelInfo.ID == _1);
		}
	}

	protected void OnPoolObjectCreated(string _1, GameObject _1)
	{
		BuddhaAffixItemUIController component = _1.GetComponent<BuddhaAffixItemUIController>();
		component.Init(component);
		ButtonEx component2 = component.gameObject.GetComponent<ButtonEx>();
		if (component2 != null)
		{
			component2.ProhibitAudio = true;
		}
		component.EventOnUIItemNeedFill = OnUIItemNeedFill;
		component.EventOnUIItemClick = OnUIItemClick;
	}

	protected void OnUIItemNeedFill(UIControllerBase _1)
	{
		BuddhaAffixItemUIController buddhaAffixItemUIController = _1 as BuddhaAffixItemUIController;
		int num = m_tmpAffixIds.get_Item(buddhaAffixItemUIController.ItemIndex);
		buddhaAffixItemUIController.SetAffixInfo(num, m_leveInfo.ID, m_parameter);
	}

	protected void OnUIItemClick(UIControllerBase _1)
	{
		BuddhaAffixItemUIController buddhaAffixItemUIController = _1 as BuddhaAffixItemUIController;
		if (buddhaAffixItemUIController != null)
		{
			AudioPlayUtility.PlaySoundIndependently(BuddhaUIUtil.isEnemyAffix(buddhaAffixItemUIController.m_levelId, buddhaAffixItemUIController.m_affixId) ? "UI_Common_FuTuCheng_DebuffAffix_Click" : "UI_Common_FuTuCheng_BuffAffix_Click");
		}
		if (EventOnAffixItemClick != null)
		{
			EventOnAffixItemClick(buddhaAffixItemUIController.m_levelId, buddhaAffixItemUIController.m_affixId);
		}
	}

	private int AffixSortFun(int _1, int _1)
	{
		int num = ((!m_leveInfo.OurAffixIds.Contains(_1)) ? 1 : 0);
		int num2 = ((!m_leveInfo.OurAffixIds.Contains(_1)) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo2 = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixInfo.Order != configDataBuddhaAffixInfo2.Order)
		{
			return configDataBuddhaAffixInfo.Order - configDataBuddhaAffixInfo2.Order;
		}
		return configDataBuddhaAffixInfo.ID - configDataBuddhaAffixInfo2.ID;
	}

	private void Update()
	{
		if (m_bgscroll.content.rect.size.y < m_scroll.content.rect.size.y - 1f)
		{
			OnAffixScrollValueChange(Vector2.zero);
		}
	}

	private void OnAffixScrollValueChange(Vector2 _1)
	{
		float y = m_scroll.content.rect.size.y;
		float num = m_bgscroll.content.rect.size.y;
		int num2 = m_scroll.content.childCount / m_affixConstraintCount + ((m_scroll.content.childCount % m_affixConstraintCount != 0) ? 1 : 0);
		while (num2 > m_bgscroll.content.childCount && num < y - 1f)
		{
			float spacing = m_bgscroll.content.GetComponent<VerticalLayoutGroup>().spacing;
			GameObjectInstanteUtil.Instantiate(m_bgscrollItem).transform.SetParent(m_bgscroll.content, worldPositionStays: false);
			num += m_bgscrollItem.rect.height - spacing;
		}
		for (int i = 0; i < m_bgscroll.content.childCount; i++)
		{
			m_bgscroll.content.GetChild(i).SetActiveSafely(num2 > i);
		}
		m_bgscroll.content.sizeDelta = m_scroll.content.sizeDelta;
		m_bgscroll.content.anchoredPosition = m_scroll.content.anchoredPosition;
	}
}
