using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEditEventHeroGroupCtrl : UIControllerBase
{
	private static readonly int s_maxIconCount = 3;

	private int m_displayLimit;

	private List<DelegateActorSlotUIController> m_allSlots = new List<DelegateActorSlotUIController>();

	private List<CommonUIStateController> m_dummyStates = new List<CommonUIStateController>();

	private List<Image> m_bgImageList = new List<Image>();

	private List<GameObject> m_heroRootList = new List<GameObject>();

	private List<JianghuStarNumUIController> m_allStarNumbers = new List<JianghuStarNumUIController>();

	private DelegateActorSlotUIController m_slot0;

	private DelegateActorSlotUIController m_slot1;

	private DelegateActorSlotUIController m_slot2;

	private JianghuStarNumUIController m_starNum0;

	private JianghuStarNumUIController m_starNum1;

	private JianghuStarNumUIController m_starNum2;

	[AutoBind("./Image (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_image0;

	[AutoBind("./Image (2)", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_image1;

	[AutoBind("./Image (3)", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_image2;

	[AutoBind("./Hero0", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_hero0;

	[AutoBind("./Hero1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_hero1;

	[AutoBind("./Hero2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_hero2;

	[AutoBind("./Hero0/HeroDummy0", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_heroDummy0;

	[AutoBind("./Hero1/HeroDummy0", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_heroDummy1;

	[AutoBind("./Hero2/HeroDummy0", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_heroDummy2;

	[AutoBind("./Hero0/UnLoadImage0", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_unLoadImage0;

	[AutoBind("./Hero1/UnLoadImage0", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_unLoadImage1;

	[AutoBind("./Hero2/UnLoadImage0", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_unLoadImage2;

	[AutoBind("./HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_heroItem;

	public event Func<EventEditState> EventOnGetCurEditState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_heroItem.gameObject, m_heroDummy0.gameObject.transform);
		GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(m_heroItem.gameObject, m_heroDummy1.gameObject.transform);
		GameObject gameObject3 = GameObjectInstanteUtil.Instantiate(m_heroItem.gameObject, m_heroDummy2.gameObject.transform);
		gameObject.transform.localPosition = new Vector3(0f, 0f, 0f);
		gameObject2.transform.localPosition = new Vector3(0f, 0f, 0f);
		gameObject3.transform.localPosition = new Vector3(0f, 0f, 0f);
		m_heroItem.SetActiveSafely(_1: false);
		m_slot0 = GameObjectUtility.AddControllerToGameObject<DelegateActorSlotUIController>(gameObject);
		m_slot0.AddClickCbToIcon(OnRightPanelEventActorIconClicked);
		m_slot1 = GameObjectUtility.AddControllerToGameObject<DelegateActorSlotUIController>(gameObject2);
		m_slot1.AddClickCbToIcon(OnRightPanelEventActorIconClicked);
		m_slot2 = GameObjectUtility.AddControllerToGameObject<DelegateActorSlotUIController>(gameObject3);
		m_slot2.AddClickCbToIcon(OnRightPanelEventActorIconClicked);
		m_unLoadImage0.onClick.AddListener(() =>
		{
			OnRightPanelEventActorUnloadImageClicked(0);
		});
		m_unLoadImage1.onClick.AddListener(() =>
		{
			OnRightPanelEventActorUnloadImageClicked(1);
		});
		m_unLoadImage2.onClick.AddListener(() =>
		{
			OnRightPanelEventActorUnloadImageClicked(2);
		});
		m_starNum0 = GameObjectUtility.AddControllerToGameObject<JianghuStarNumUIController>(m_hero0);
		m_starNum1 = GameObjectUtility.AddControllerToGameObject<JianghuStarNumUIController>(m_hero1);
		m_starNum2 = GameObjectUtility.AddControllerToGameObject<JianghuStarNumUIController>(m_hero2);
		m_allSlots.Add(m_slot0);
		m_allSlots.Add(m_slot1);
		m_allSlots.Add(m_slot2);
		m_dummyStates.Add(m_heroDummy0);
		m_dummyStates.Add(m_heroDummy1);
		m_dummyStates.Add(m_heroDummy2);
		m_bgImageList.Add(m_image0);
		m_bgImageList.Add(m_image1);
		m_bgImageList.Add(m_image2);
		m_allStarNumbers.Add(m_starNum0);
		m_allStarNumbers.Add(m_starNum1);
		m_allStarNumbers.Add(m_starNum2);
		m_heroRootList.Add(m_hero0);
		m_heroRootList.Add(m_hero1);
		m_heroRootList.Add(m_hero2);
	}

	public void InitSlots(List<int> _1, int _1)
	{
		m_displayLimit = _1;
		if (_1.Count > _1)
		{
			return;
		}
		for (int i = 0; i < _1; i++)
		{
			m_bgImageList.get_Item(i).SetActiveSafely(_1: true);
			m_heroRootList.get_Item(i).SetActiveSafely(_1: true);
		}
		for (int j = _1; j < m_allSlots.Count; j++)
		{
			m_bgImageList.get_Item(j).SetActiveSafely(_1: false);
			m_heroRootList.get_Item(j).SetActiveSafely(_1: false);
			m_allSlots.RemoveAt(j);
		}
		for (int k = 0; k < _1.Count; k++)
		{
			if (k < s_maxIconCount)
			{
				m_allSlots.get_Item(k).SetActorNormal(_1.get_Item(k));
				m_allStarNumbers.get_Item(k).SetStarNumber(_1.get_Item(k));
			}
		}
		for (int l = _1.Count; l < m_allSlots.Count; l++)
		{
			m_allSlots.get_Item(l).SetEmptyNormal();
			m_allStarNumbers.get_Item(l).SetActiveSafely(_1: false);
		}
		UpdateLoadStatus();
	}

	public void UpdateLoadStatus(bool _1 = false)
	{
		for (int i = 0; i < m_allSlots.Count; i++)
		{
			if (!m_allSlots.get_Item(i).isEmpty)
			{
				m_dummyStates.get_Item(i).SetToUIStateExtra(_1 ? "Load" : "Normal");
			}
			else
			{
				m_dummyStates.get_Item(i).SetToUIStateExtra("Normal");
			}
		}
	}

	public List<int> GetCurActorIdGroup()
	{
		List<int> list = new List<int>();
		foreach (DelegateActorSlotUIController allSlot in m_allSlots)
		{
			if (!allSlot.isEmpty)
			{
				list.Add(allSlot.actorId);
			}
		}
		return list;
	}

	public List<DelegateActorSlotUIController> GetAllSlots()
	{
		return m_allSlots;
	}

	public List<JianghuStarNumUIController> GetAllStarNums()
	{
		return m_allStarNumbers;
	}

	public bool IsDelegatedHeroNumMax()
	{
		int num = 0;
		foreach (DelegateActorSlotUIController allSlot in m_allSlots)
		{
			if (!allSlot.isEmpty)
			{
				num++;
			}
		}
		return num == m_displayLimit;
	}

	private void OnRightPanelEventActorIconClicked(int _1)
	{
		if (EventOnGetCurEditState != null && EventOnGetCurEditState() != EventEditState.ChangeButtonClicked)
		{
			return;
		}
		for (int i = 0; i < m_allSlots.Count; i++)
		{
			DelegateActorSlotUIController delegateActorSlotUIController = m_allSlots.get_Item(i);
			if (delegateActorSlotUIController.actorId == _1 && !delegateActorSlotUIController.isEmpty)
			{
				m_dummyStates.get_Item(i).SetToUIStateExtra("Normal");
				Singleton<EventManager>.Instance._0024SNb(EventID.JiangHuPracticeActorItemSlotClicked, _1, _1: true);
			}
		}
	}

	private void OnRightPanelEventActorUnloadImageClicked(int _1)
	{
		if (_1 >= 0 && _1 <= m_allSlots.Count)
		{
			DelegateActorSlotUIController delegateActorSlotUIController = m_allSlots.get_Item(_1);
			OnRightPanelEventActorIconClicked(delegateActorSlotUIController.actorId);
		}
	}
}
