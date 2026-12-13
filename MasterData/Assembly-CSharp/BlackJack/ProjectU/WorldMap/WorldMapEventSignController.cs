using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.WorldMap;

public class WorldMapEventSignController : PrefabControllerBase, IPointerClickHandler, IEventSystemHandler
{
	private Animator m_animator;

	public event Action EventOnClick;

	public static WorldMapEventSignController CreatEventSign(WorldMapWayPointBaseController _1, ConfigDataWayPointEventInfo _1)
	{
		WorldMapEventSignController worldMapEventSignController = null;
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(_1.MapIcon);
		if ((bool)resource)
		{
			worldMapEventSignController = GameObjectUtility.AddControllerToGameObject<WorldMapEventSignController>(GameObjectInstanteUtil.Instantiate(resource));
			worldMapEventSignController.transform.localScale = Vector3.one;
			worldMapEventSignController.transform.localRotation = Quaternion.identity;
			worldMapEventSignController.transform.localPosition = new Vector3(0f, _1.MapIconY, 0f);
			worldMapEventSignController.transform.SetParent(_1.transform, worldPositionStays: true);
			worldMapEventSignController.InitializeEvent(_1);
		}
		return worldMapEventSignController;
	}

	private void InitializeEvent(ConfigDataWayPointEventInfo _1)
	{
		m_animator = GetComponentInChildren<Animator>();
		if ((bool)m_animator)
		{
			m_animator.applyRootMotion = true;
		}
		SetEnergy(_1.EnergySuccess);
	}

	public void OnPointerClick(PointerEventData _1)
	{
	}

	private void SetEnergy(int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "EngryNum");
		if (gameObject != null)
		{
			TextMesh component = gameObject.GetComponent<TextMesh>();
			if (component != null)
			{
				component.text = _1.ToString();
			}
		}
	}
}
