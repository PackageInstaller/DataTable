using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueMapManagerUIController : UIControllerBase
{
	private GameObjectPoolIns m_linePool = new GameObjectPoolIns();

	private List<XiYouRogueDynamicLineController> m_dynamicLineList = new List<XiYouRogueDynamicLineController>();

	private GameObjectPool<XiYouRogueLayerItemUIController> m_layerItemPool = new GameObjectPool<XiYouRogueLayerItemUIController>();

	private List<XiYouRogueLayerItemUIController> m_layerItemList = new List<XiYouRogueLayerItemUIController>();

	private List<int> m_canReachPointIdList = new List<int>();

	private XiyouGameInfo m_gameInfo;

	private XiyouMapInfo m_mapInfo;

	[AutoBind("./Root/MiddleScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_scrollView;

	[AutoBind("./Root/MiddleScrollView/ViewPort/ItemContent", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layerRoot;

	[AutoBind("./Root/MiddleScrollView/ViewPort/ItemContent/ItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layerItemObj;

	[AutoBind("./Root/MiddleScrollView/PrefabGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noteItemObj;

	[AutoBind("./Root/MiddleScrollView/PrefabGroup/LineObj", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineObj;

	[AutoBind("./Root/MiddleScrollView/PrefabGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public XiYouRogueMapParam m_mapParam;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public LayerParamComp m_moveParam;

	private float ContentTopPosY
	{
		get
		{
			RectTransform component = m_layerRoot.GetComponent<RectTransform>();
			return -1f * component.sizeDelta.y;
		}
	}

	public event Action<int, int, GameObject> EventOnWayPointClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<XiYouRogueLayerItemUIController>(m_layerItemObj);
		GameObjectUtility.AddControllerToGameObject<XiYouRogueWayPointItemUIController>(m_noteItemObj);
		m_linePool.Setup(m_lineObj, m_layerRoot);
		m_layerItemPool.Setup(m_layerItemObj, m_layerRoot);
		m_prefabRoot.SetActiveSafely(p2: false);
		if (m_mapParam == null)
		{
			m_mapParam = new XiYouRogueMapParam();
		}
		if (m_moveParam == null)
		{
			m_moveParam = new LayerParamComp();
		}
	}

	public void CreateMap(XiyouGameInfo p1)
	{
		m_gameInfo = p1;
		m_mapInfo = p1.MapInfo;
		m_layerItemPool.Deactive();
		m_layerItemList.Clear();
		for (int i = 0; i < m_mapInfo.WayPointGroupConfIdList.Count; i++)
		{
			List<int> p2 = m_mapInfo.WayPointGroupConfIdList.get_Item(i);
			List<int> p3 = ((i - 1 >= 0) ? m_mapInfo.LinkInfoList.get_Item(i - 1) : new List<int>());
			XiYouRogueLayerItemUIController xiYouRogueLayerItemUIController = m_layerItemPool.Allocate(out var p4);
			if (p4)
			{
				xiYouRogueLayerItemUIController.Init(m_noteItemObj);
				xiYouRogueLayerItemUIController.EventOnWayPointClick += OnWayPointItemClick;
			}
			xiYouRogueLayerItemUIController.CreateLayer(p2, p3, i, m_mapParam);
			xiYouRogueLayerItemUIController.transform.SetAsFirstSibling();
			m_layerItemList.Add(xiYouRogueLayerItemUIController);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_layerRoot.transform as RectTransform);
		CreateLines();
	}

	public void UpdateMap(XiyouGameInfo p1, List<int> p2, bool p3 = false)
	{
		m_gameInfo = p1;
		if (p3)
		{
			m_layerRoot.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, ContentTopPosY);
		}
		foreach (XiYouRogueLayerItemUIController layerItem in m_layerItemList)
		{
			layerItem.UpdateLayer(p1, p2);
		}
		UpdateLines(p2);
	}

	public void CreateLines()
	{
		System.Random p = new System.Random(m_gameInfo.RandomSeed);
		m_dynamicLineList.Clear();
		m_linePool.Deactive();
		for (int i = 0; i < m_mapInfo.LinkInfoList.Count; i++)
		{
			Vector2 p2 = Vector2.zero;
			foreach (int item in m_mapInfo.LinkInfoList.get_Item(i))
			{
				int num = item >> 16;
				int num2 = item & 0xFFFF;
				int p3 = i * 100 + num;
				int p4 = (i + 1) * 100 + num2;
				Vector2 wayPointPos = m_layerItemList.get_Item(i).GetWayPointPos(num);
				Vector2 wayPointPos2 = m_layerItemList.get_Item(i + 1).GetWayPointPos(num2);
				XiYouRogueDynamicLineController component = m_linePool.Allocate(out var _).GetComponent<XiYouRogueDynamicLineController>();
				p2 = component.UpdateLine(p3, p4, wayPointPos, wayPointPos2, p, m_mapParam, p2);
				component.transform.SetAsFirstSibling();
				m_dynamicLineList.Add(component);
			}
		}
	}

	private void UpdateLines(List<int> p1)
	{
		m_canReachPointIdList = p1;
		List<int> list = new List<int>();
		for (int i = 0; i < m_gameInfo.SelectedWayPointIdxList.Count; i++)
		{
			list.Add(m_gameInfo.SelectedWayPointIdxList.get_Item(i) + i * 100);
		}
		foreach (XiYouRogueDynamicLineController dynamicLine in m_dynamicLineList)
		{
			int num = dynamicLine.StartWayPointId / 100;
			bool p2 = p1.Contains(dynamicLine.EndWayPointId) && p1.Contains(dynamicLine.StartWayPointId);
			bool p3 = list.Contains(dynamicLine.EndWayPointId) && list.Contains(dynamicLine.StartWayPointId);
			bool p4 = ((m_gameInfo.SelectedWayPointIdxList.Count != m_gameInfo.CompletedWayPointIdList.Count) ? (m_gameInfo.Level == num) : (m_gameInfo.Level - 1 == num)) && !XiYouRogueUIUtil.IsGamePass();
			dynamicLine.RefreshLine(p2, p3, p4);
			dynamicLine.SetActiveSafely(m_mapParam.ShowDynamicLine);
		}
	}

	public void SetMapPos(int p1)
	{
		if (m_layerItemList.Count != 0)
		{
			XiYouRogueLayerItemUIController xiYouRogueLayerItemUIController = m_layerItemList.Find((XiYouRogueLayerItemUIController xiYouRogueLayerItemUIController4) => xiYouRogueLayerItemUIController4.Level == p1);
			XiYouRogueLayerItemUIController xiYouRogueLayerItemUIController2 = m_layerItemList.get_Item(0);
			XiYouRogueLayerItemUIController xiYouRogueLayerItemUIController3 = m_layerItemList.get_Item(m_layerItemList.Count - 1);
			if (xiYouRogueLayerItemUIController == null)
			{
				xiYouRogueLayerItemUIController = ((p1 > xiYouRogueLayerItemUIController3.Level) ? xiYouRogueLayerItemUIController3 : xiYouRogueLayerItemUIController2);
			}
			RectTransform component = m_layerRoot.GetComponent<RectTransform>();
			float layerItemCenterPosY = GetLayerItemCenterPosY(xiYouRogueLayerItemUIController.gameObject);
			component.anchoredPosition = new Vector2(0f, layerItemCenterPosY);
		}
	}

	public void PlayFirstEnterMapPreviewAni(int p1, int p2, Action p3)
	{
		StartCoroutine(PlayMoveCoroutine(p1, p2, p3));
	}

	private IEnumerator PlayMoveCoroutine(int p1, int p2, Action p3)
	{
		float time = 0f;
		RectTransform contentRect = m_layerRoot.GetComponent<RectTransform>();
		XiYouRogueLayerItemUIController xiYouRogueLayerItemUIController = m_layerItemList.Find((XiYouRogueLayerItemUIController xiYouRogueLayerItemUIController3) => xiYouRogueLayerItemUIController3.Level == p1);
		XiYouRogueLayerItemUIController xiYouRogueLayerItemUIController2 = m_layerItemList.Find((XiYouRogueLayerItemUIController xiYouRogueLayerItemUIController3) => xiYouRogueLayerItemUIController3.Level == p2);
		if (xiYouRogueLayerItemUIController2 == null)
		{
			p3?.Invoke();
			yield break;
		}
		float startY = ((xiYouRogueLayerItemUIController == null) ? contentRect.anchoredPosition.y : GetLayerItemCenterPosY(xiYouRogueLayerItemUIController.gameObject));
		float endY = GetLayerItemCenterPosY(xiYouRogueLayerItemUIController2.gameObject);
		contentRect.anchoredPosition = new Vector2(0f, startY);
		yield return null;
		if (Math.Abs(startY - endY) < 0.01f)
		{
			p3?.Invoke();
			yield break;
		}
		float totalTime = Mathf.Max(1f, Mathf.Abs((startY - endY) / ContentTopPosY) * m_moveParam.Time);
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float time2 = Mathf.Clamp01(time / totalTime);
			float t = m_moveParam.functionCurve.Evaluate(time2);
			Vector2 anchoredPosition = new Vector2(0f, Mathf.Lerp(startY, endY, t));
			contentRect.anchoredPosition = anchoredPosition;
			yield return null;
		}
		contentRect.anchoredPosition = new Vector2(0f, endY);
		yield return null;
		p3?.Invoke();
	}

	private float GetLayerItemCenterPosY(GameObject p1)
	{
		RectTransform rectTransform = p1.transform as RectTransform;
		RectTransform rectTransform2 = m_layerRoot.transform as RectTransform;
		if (rectTransform == null || rectTransform2 == null)
		{
			return 0f;
		}
		return Mathf.Clamp(Mathf.Abs(rectTransform.anchoredPosition.y) - rectTransform2.rect.height + m_scrollView.rect.height / 2f, ContentTopPosY, 0f);
	}

	private void OnWayPointItemClick(int p1, int p2, GameObject p3)
	{
		if (EventOnWayPointClick != null)
		{
			EventOnWayPointClick(p1, p2, p3);
		}
	}
}
