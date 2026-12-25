using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public abstract class HomeBuildingActorBase : HomeActorBase, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IDragHandler
{
	public Transform m_praticleTransform;

	protected BuildingSlotSetting m_buildingSlotSetting;

	protected HomeBuilding m_homeBuilding;

	private bool m_canClick;

	public HomeBuildingType BuildingType { get; protected set; }

	public ConfigDataHomeBuildingInfo BuildingCfg { get; protected set; }

	public static T Create<T>(HomeBuilding p1, BuildingSlotSetting p2) where T : HomeBuildingActorBase
	{
		if (p1 == null || p2 == null)
		{
			return null;
		}
		T val = GameObjectUtility.AddControllerToGameObject<T>(Create3DModel(Get3DModelByLevel(p1), p2));
		val.Init(p1, p2);
		return val;
	}

	public static T Create<T>(ConfigDataHomeBuildingInfo p1, string p2, BuildingSlotSetting p3) where T : HomeBuildingActorBase
	{
		if (p1 == null || p3 == null)
		{
			return null;
		}
		T val = GameObjectUtility.AddControllerToGameObject<T>(Create3DModel(p2, p3));
		val.Init(p1, p3);
		return val;
	}

	public static GameObject Create3DModel(string p1, BuildingSlotSetting p2)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(p1);
		if (asset != null)
		{
			Debug.Log("Create3DModel " + p1);
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, p2.transform, p3: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.name = gameObject.name.Replace("(Clone)", "");
			return gameObject;
		}
		Debug.Log("Create3DModel failed! " + p1);
		GameObject gameObject2 = new GameObject();
		gameObject2.name = p2.GetType().Name;
		gameObject2.transform.SetParent(p2.transform, worldPositionStays: false);
		gameObject2.transform.localPosition = Vector3.zero;
		return gameObject2;
	}

	public override void Stop()
	{
		Object.Destroy(gameObject);
	}

	public static string Get3DModelByLevel(HomeBuilding p1)
	{
		ConfigDataHomeBuildingInfo config = p1.GetConfig();
		ConfigDataHomeBuildingLevelInfo levelConfInfo = config.GetLevelConfInfo(p1.Level);
		if (levelConfInfo == null)
		{
			Debug.LogError($"Create Building '{config.ID}' failed! not find level '{p1.Level}'");
			return null;
		}
		if (!p1.IsInLevelUp())
		{
			return levelConfInfo.Model;
		}
		return levelConfInfo.UpgradeModel;
	}

	public void Init(HomeBuilding p1, BuildingSlotSetting p2)
	{
		m_homeBuilding = p1;
		Init(p1.GetConfig(), p2);
	}

	public void Init(ConfigDataHomeBuildingInfo p1, BuildingSlotSetting p2)
	{
		m_buildingSlotSetting = p2;
		BuildingCfg = p1;
		BuildingType = p1.BuildingType;
		OnInit();
	}

	protected override void OnUnIt()
	{
		DeSpawnEffect();
		base.OnUnIt();
	}

	public void DeSpawnEffect()
	{
		if (m_praticleTransform != null)
		{
			Singleton<ParticleManager>.Instance._0024Ipb(m_praticleTransform);
			m_praticleTransform = null;
		}
	}

	protected virtual void UpdateStatus()
	{
		DeSpawnEffect();
		if (m_homeBuilding != null && m_homeBuilding.IsInLevelUp())
		{
			m_praticleTransform = Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
			{
				EfxId = 880000006,
				Offset = new Vector3(0f, 2f, 0f),
				Parent = gameObject.transform
			});
		}
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (m_canClick)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.HomeBuilding_Click, BuildingType);
			m_canClick = false;
		}
	}

	public void OnPointerDown(PointerEventData p1)
	{
		m_canClick = true;
	}

	public void OnDrag(PointerEventData p1)
	{
		if (m_canClick)
		{
			m_canClick = false;
		}
	}
}
