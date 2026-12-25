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

	public static WorldMapEventSignController CreatEventSign(WorldMapWayPointBaseController p1, ConfigDataWayPointEventInfo p2)
	{
		WorldMapEventSignController worldMapEventSignController = null;
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(p2.MapIcon);
		if ((bool)resource)
		{
			worldMapEventSignController = GameObjectUtility.AddControllerToGameObject<WorldMapEventSignController>(GameObjectInstanteUtil.Instantiate(resource));
			worldMapEventSignController.transform.localScale = Vector3.one;
			worldMapEventSignController.transform.localRotation = Quaternion.identity;
			worldMapEventSignController.transform.localPosition = new Vector3(0f, p2.MapIconY, 0f);
			worldMapEventSignController.transform.SetParent(p1.transform, worldPositionStays: true);
			worldMapEventSignController.InitializeEvent(p2);
		}
		return worldMapEventSignController;
	}

	private void InitializeEvent(ConfigDataWayPointEventInfo p1)
	{
		m_animator = GetComponentInChildren<Animator>();
		if ((bool)m_animator)
		{
			m_animator.applyRootMotion = true;
		}
		SetEnergy(p1.EnergySuccess);
	}

	public void OnPointerClick(PointerEventData p1)
	{
	}

	private void SetEnergy(int p1)
	{
		if (p1 <= 0)
		{
			return;
		}
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(base.gameObject, "EngryNum");
		if (gameObject != null)
		{
			TextMesh component = gameObject.GetComponent<TextMesh>();
			if (component != null)
			{
				component.text = p1.ToString();
			}
		}
	}
}
