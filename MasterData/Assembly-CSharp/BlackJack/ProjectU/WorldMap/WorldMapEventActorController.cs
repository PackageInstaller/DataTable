using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapEventActorController : PrefabControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private RandomEvent m_randEvtInfo;

	private ConfigDataWayPointEventInfo m_eventConfInfo;

	private ConfigDataWayPointInfo m_wayPointConfInfo;

	private CommonUIStateController m_uiState;

	private ConfigDataWayPointEventLogicFuncInfo m_logicEventInfo;

	private Animator m_animator;

	public ConfigDataWayPointEventInfo EventConfig => m_eventConfInfo;

	public ConfigDataWayPointInfo WayPointConfig => m_wayPointConfInfo;

	public RandomEvent RandomEvtInfo => m_randEvtInfo;

	public ConfigDataWayPointEventLogicFuncInfo EventLogicFuncInfo => m_logicEventInfo;

	public static WorldMapEventActorController CreateEventActor(WorldMapWayPointBaseController p1, Vector3 p2, ConfigDataWayPointEventInfo p3, RandomEvent p4 = null)
	{
		WorldMapEventActorController worldMapEventActorController = null;
		string tipIcon = p3.TipIcon;
		if (string.IsNullOrEmpty(tipIcon))
		{
			Debug.Log("in CreateEventActor, model is null !");
			return null;
		}
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(tipIcon);
		if ((bool)resource)
		{
			worldMapEventActorController = GameObjectUtility.AddControllerToGameObject<WorldMapEventActorController>(GameObjectInstanteUtil.Instantiate(resource));
			worldMapEventActorController.transform.SetParent(p1.transform, worldPositionStays: true);
			worldMapEventActorController.transform.localScale = Vector3.one;
			worldMapEventActorController.transform.position = p2 + new Vector3(0f, p3.TipIconY, 0f);
			worldMapEventActorController.Initialize(p3, p1, p4);
		}
		else
		{
			Debug.LogError("in CreateEventActor error , no asset, eventId  is  ", p3.ID);
		}
		return worldMapEventActorController;
	}

	public void Initialize(ConfigDataWayPointEventInfo p1, WorldMapWayPointBaseController p2, RandomEvent p3)
	{
		m_eventConfInfo = p1;
		m_wayPointConfInfo = p2.WayPointConfig;
		m_randEvtInfo = p3;
		m_logicEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(p1.ID);
		m_uiState = gameObject.GetComponent<CommonUIStateController>();
		m_animator = GetComponent<Animator>();
		gameObject.AddComponent<WorldMapBiliboard>();
		UIUtility.SetSortingOrder(gameObject, 0);
		SetIdleAnim();
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			WayPointInfo p2 = projectUPlayerContext.GamePlayer._0024eXD(m_wayPointConfInfo.ID);
			Singleton<EventManager>.Instance._0024BOb(EventID.WolrdMap_OnRoadPointClick, p2);
		}
	}

	private void SetIdleAnim()
	{
		if ((bool)m_uiState && m_uiState.GetUIStateDescByName("Show") != null)
		{
			m_uiState.SetToUIStateExtra("Show");
		}
	}
}
