using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldStageActorSignController : PrefabControllerBase
{
	private Animator m_animator;

	public static WorldStageActorSignController CreatEventSign(WorldMapStageActorBaseController p1, ConfigDataWayPointEventInfo p2)
	{
		WorldStageActorSignController worldStageActorSignController = null;
		if (string.IsNullOrEmpty(p2.MapIcon))
		{
			return null;
		}
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>(p2.MapIcon);
		if ((bool)resource)
		{
			worldStageActorSignController = GameObjectUtility.AddControllerToGameObject<WorldStageActorSignController>(GameObjectInstanteUtil.Instantiate(resource));
			worldStageActorSignController.transform.SetParent(p1.transform, worldPositionStays: false);
			worldStageActorSignController.transform.localScale = Vector3.one;
			worldStageActorSignController.transform.rotation = Quaternion.identity;
			worldStageActorSignController.transform.localPosition = new Vector3(0f, p2.MapIconY, 0f);
			worldStageActorSignController.InitializeEvent(p2);
		}
		return worldStageActorSignController;
	}

	private void InitializeEvent(ConfigDataWayPointEventInfo p1)
	{
		m_animator = GetComponentInChildren<Animator>();
		SetEnergy(p1.EnergySuccess);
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
