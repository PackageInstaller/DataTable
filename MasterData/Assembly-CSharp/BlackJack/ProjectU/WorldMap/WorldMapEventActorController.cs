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

	public static WorldMapEventActorController CreateEventActor(WorldMapWayPointBaseController _1, Vector3 _1, ConfigDataWayPointEventInfo _1, RandomEvent _1 = null)
	{
		WorldMapEventActorController worldMapEventActorController = null;
		string tipIcon = _1.TipIcon;
		if (string.IsNullOrEmpty(tipIcon))
		{
			Debug.Log("in CreateEventActor, model is null !");
			return null;
		}
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(tipIcon);
		if ((bool)resource)
		{
			worldMapEventActorController = GameObjectUtility.AddControllerToGameObject<WorldMapEventActorController>(GameObjectInstanteUtil.Instantiate(resource));
			worldMapEventActorController.transform.SetParent(_1.transform, worldPositionStays: true);
			worldMapEventActorController.transform.localScale = Vector3.one;
			worldMapEventActorController.transform.position = _1 + new Vector3(0f, _1.TipIconY, 0f);
			worldMapEventActorController.Initialize(_1, _1, _1);
		}
		else
		{
			Debug.LogError("in CreateEventActor error , no asset, eventId  is  ", _1.ID);
		}
		return worldMapEventActorController;
	}

	public void Initialize(ConfigDataWayPointEventInfo _1, WorldMapWayPointBaseController _1, RandomEvent _1)
	{
		m_eventConfInfo = _1;
		m_wayPointConfInfo = _1.WayPointConfig;
		m_randEvtInfo = _1;
		m_logicEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(_1.ID);
		m_uiState = gameObject.GetComponent<CommonUIStateController>();
		m_animator = GetComponent<Animator>();
		gameObject.AddComponent<WorldMapBiliboard>();
		UIUtility.SetSortingOrder(gameObject, 0);
		SetIdleAnim();
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			WayPointInfo wayPointInfo = projectUPlayerContext.GamePlayer._0024KrD(m_wayPointConfInfo.ID);
			Singleton<EventManager>.Instance._0024sNb(EventID.WolrdMap_OnRoadPointClick, wayPointInfo);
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
