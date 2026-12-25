using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapScenarioController : PrefabControllerBase, IPointerClickHandler, IEventSystemHandler
{
	public int m_wayPointId;

	protected CommonUIStateController m_stateCtrl;

	public static WorldMapScenarioController CreateScenario(Transform p1)
	{
		WorldMapScenarioController worldMapScenarioController = null;
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(WorldMapUtil.GetScenarioResByType(WorldMapUtil.GetCurMapInfo()));
		if ((bool)resource && (bool)p1)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(resource);
			gameObject.name = gameObject.name.Replace("(Clone)", "");
			worldMapScenarioController = GameObjectUtility.AddControllerToGameObject<WorldMapScenarioController>(gameObject);
			gameObject.AddComponent<WorldMapBiliboard>();
			worldMapScenarioController.transform.SetParent(p1, worldPositionStays: false);
			worldMapScenarioController.transform.localPosition = Vector3.zero;
			worldMapScenarioController.transform.localRotation = Quaternion.identity;
			worldMapScenarioController.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
			worldMapScenarioController.BindFields();
			worldMapScenarioController.Initialize();
		}
		return worldMapScenarioController;
	}

	public void Initialize()
	{
		m_stateCtrl = GetComponent<CommonUIStateController>();
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
		}
		UIUtility.SetSortingOrder(gameObject, 0);
	}

	public void SetVisible(bool p1)
	{
		gameObject.SetActiveSafely(p1);
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (m_wayPointId != 0 && GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			WayPointInfo p2 = projectUPlayerContext.GamePlayer._0024eXD(m_wayPointId);
			Singleton<EventManager>.Instance._0024BOb(EventID.WolrdMap_OnRoadPointClick, p2);
		}
	}

	public void SetParentAndOffet(Transform p1, Vector3 p2)
	{
		transform.parent = p1;
		transform.localPosition = p2;
	}

	public void SetWayPointId(int p1)
	{
		m_wayPointId = p1;
	}
}
