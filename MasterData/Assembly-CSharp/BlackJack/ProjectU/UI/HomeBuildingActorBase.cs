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

	public static T Create<T>(HomeBuilding _1, BuildingSlotSetting _1) where T : HomeBuildingActorBase
	{
		if (_1 == null || _1 == null)
		{
			return null;
		}
		T val = GameObjectUtility.AddControllerToGameObject<T>(Create3DModel(Get3DModelByLevel(_1), _1));
		val.Init(_1, _1);
		return val;
	}

	public static T Create<T>(ConfigDataHomeBuildingInfo _1, string _1, BuildingSlotSetting _1) where T : HomeBuildingActorBase
	{
		if (_1 == null || _1 == null)
		{
			return null;
		}
		T val = GameObjectUtility.AddControllerToGameObject<T>(Create3DModel(_1, _1));
		val.Init(_1, _1);
		return val;
	}

	public static GameObject Create3DModel(string _1, BuildingSlotSetting _1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
		if (asset != null)
		{
			Debug.Log("Create3DModel " + _1);
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, _1.transform, _1: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.name = gameObject.name.Replace("(Clone)", "");
			return gameObject;
		}
		Debug.Log("Create3DModel failed! " + _1);
		GameObject gameObject2 = new GameObject();
		gameObject2.name = _1.GetType().Name;
		gameObject2.transform.SetParent(_1.transform, worldPositionStays: false);
		gameObject2.transform.localPosition = Vector3.zero;
		return gameObject2;
	}

	public override void Stop()
	{
		Object.Destroy(gameObject);
	}

	public static string Get3DModelByLevel(HomeBuilding _1)
	{
		ConfigDataHomeBuildingInfo config = _1.GetConfig();
		ConfigDataHomeBuildingLevelInfo levelConfInfo = config.GetLevelConfInfo(_1.Level);
		if (levelConfInfo == null)
		{
			Debug.LogError($"Create Building '{config.ID}' failed! not find level '{_1.Level}'");
			return null;
		}
		if (!_1.IsInLevelUp())
		{
			return levelConfInfo.Model;
		}
		return levelConfInfo.UpgradeModel;
	}

	public void Init(HomeBuilding _1, BuildingSlotSetting _1)
	{
		m_homeBuilding = _1;
		Init(_1.GetConfig(), _1);
	}

	public void Init(ConfigDataHomeBuildingInfo _1, BuildingSlotSetting _1)
	{
		m_buildingSlotSetting = _1;
		BuildingCfg = _1;
		BuildingType = _1.BuildingType;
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
			Singleton<ParticleManager>.Instance._0024zob(m_praticleTransform);
			m_praticleTransform = null;
		}
	}

	protected virtual void UpdateStatus()
	{
		DeSpawnEffect();
		if (m_homeBuilding != null && m_homeBuilding.IsInLevelUp())
		{
			m_praticleTransform = Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
			{
				EfxId = 880000006,
				Offset = new Vector3(0f, 2f, 0f),
				Parent = gameObject.transform
			});
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (m_canClick)
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.HomeBuilding_Click, BuildingType);
			m_canClick = false;
		}
	}

	public void OnPointerDown(PointerEventData _1)
	{
		m_canClick = true;
	}

	public void OnDrag(PointerEventData _1)
	{
		if (m_canClick)
		{
			m_canClick = false;
		}
	}
}
