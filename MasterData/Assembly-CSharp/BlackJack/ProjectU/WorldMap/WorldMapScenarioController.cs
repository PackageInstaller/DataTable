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

	public static WorldMapScenarioController CreateScenario(Transform _1)
	{
		WorldMapScenarioController worldMapScenarioController = null;
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(WorldMapUtil.GetScenarioResByType(WorldMapUtil.GetCurMapInfo()));
		if ((bool)resource && (bool)_1)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(resource);
			gameObject.name = gameObject.name.Replace("(Clone)", "");
			worldMapScenarioController = GameObjectUtility.AddControllerToGameObject<WorldMapScenarioController>(gameObject);
			gameObject.AddComponent<WorldMapBiliboard>();
			worldMapScenarioController.transform.SetParent(_1, worldPositionStays: false);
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

	public void SetVisible(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (m_wayPointId != 0 && GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			WayPointInfo wayPointInfo = projectUPlayerContext.GamePlayer._0024cWD(m_wayPointId);
			Singleton<EventManager>.Instance._0024VNb(EventID.WolrdMap_OnRoadPointClick, wayPointInfo);
		}
	}

	public void SetParentAndOffet(Transform _1, Vector3 _1)
	{
		transform.parent = _1;
		transform.localPosition = _1;
	}

	public void SetWayPointId(int _1)
	{
		m_wayPointId = _1;
	}
}
