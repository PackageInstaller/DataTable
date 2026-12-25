using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HomeSceneController : UIControllerBase
{
	public UnitySceneLayer m_sceneLayer;

	public HomeCampCamera mCameraCtrl;

	public CampTimeLinePlayer mTimelinePlayer = new CampTimeLinePlayer();

	public GameObject mCameraCtrlObj;

	public BattleSceneOverlay m_sceneOverlay;

	public BuildingWrap m_buildingWrap = new BuildingWrap();

	private List<BuildingSlotSetting> m_buildSettings = new List<BuildingSlotSetting>();

	private List<HomeCustomizeSlotSetting> m_slotSettings = new List<HomeCustomizeSlotSetting>();

	public List<HomeCharActor> m_sceneActor = new List<HomeCharActor>();

	public HashSet<HomeDecorateActor> m_decorateActors = new HashSet<HomeDecorateActor>();

	private NewCharacterManager m_newCharacterManager;

	public Camera CampCamera { get; private set; }

	public void Init(UnitySceneLayer p1)
	{
		m_sceneLayer = p1;
		m_slotSettings.Clear();
		m_sceneActor.Clear();
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Clear();
		}
		InitObj();
		AddActors();
		m_buildingWrap.Init(m_buildSettings);
	}

	public void Tick()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.Tick(Time.deltaTime);
		}
		m_buildingWrap.Tick();
		foreach (HomeCharActor item in m_sceneActor)
		{
			item.Tick();
		}
		foreach (HomeDecorateActor decorateActor in m_decorateActors)
		{
			decorateActor.Tick();
		}
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}

	public void RemoveBuilding(HomeBuildingType p1)
	{
		m_buildingWrap.RemoveBuildingByType(p1);
	}

	public void AddBuilding(HomeBuildingType p1)
	{
		m_buildingWrap.AddBuilding(p1);
	}

	public HomeBuildingActorBase GetBuildingByType(HomeBuildingType p1)
	{
		return m_buildingWrap.GetBuildingByType(p1);
	}

	public void SetCameraEnable(bool p1)
	{
		if (CampCamera != null)
		{
			CampCamera.enabled = p1;
		}
	}

	public void LockCamera(bool p1)
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.ProcessLock4TouchMove(TouchLockType.Worldmap, p1);
		}
	}

	public void SetCameraLookAtPos(HomeSceneCustsomizePosType p1, Action p2 = null)
	{
		HomeCustomizeSlotSetting homeCustomizeSlotSetting = m_slotSettings.Find((HomeCustomizeSlotSetting homeCustomizeSlotSetting2) => homeCustomizeSlotSetting2.PosType == p1);
		if (homeCustomizeSlotSetting != null)
		{
			Vector3 p3 = homeCustomizeSlotSetting.transform.position + new Vector3(2.1f, -1f, 0f);
			SetCameraPosition(p3);
		}
	}

	public void SetCameraPosition(Vector3 p1, Action p2 = null, bool p3 = false)
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.SetCameraPosition(new Vector3(p1.x, 0f, p1.z), 0f, p3, p2);
		}
	}

	public void StopCameraTouchMoving()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.StopTouchMoving();
		}
	}

	public List<BuildingSlotSetting> GetSlotSetting()
	{
		return m_buildSettings;
	}

	public BuildingSlotSetting GetSlotSettingByType(HomeBuildingType p1)
	{
		return m_buildSettings.Find((BuildingSlotSetting buildingSlotSetting) => buildingSlotSetting.BuildType == p1);
	}

	public bool SetCameraToBuilding(HomeBuildingType p1, Action p2 = null)
	{
		BuildingSlotSetting slotSettingByType = GetSlotSettingByType(p1);
		if (slotSettingByType == null || mCameraCtrl == null)
		{
			return false;
		}
		Vector3 position = slotSettingByType.gameObject.transform.position;
		if (p1 == HomeBuildingType.HomeBuildingType_Travel)
		{
			position += new Vector3(4f, 0f, 3f);
		}
		SetCameraPosition(position, p2);
		return true;
	}

	public override void Clear()
	{
		base.Clear();
		m_buildingWrap.Clear();
		ClearActors();
	}

	protected void InitObj()
	{
		if (m_sceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in m_sceneLayer.UnitySceneRootObjs)
			{
				if (unitySceneRootObj.name.Equals("CampMapCinemachineCamera"))
				{
					mCameraCtrlObj = unitySceneRootObj;
					continue;
				}
				if (unitySceneRootObj.name == "MainCamera")
				{
					CampCamera = unitySceneRootObj.GetComponent<Camera>();
					m_sceneOverlay = unitySceneRootObj.GetComponent<BattleSceneOverlay>();
					SceneUtility.IgnoreCameraCullMask(CampCamera);
					continue;
				}
				HomeCustomizeSlotSetting[] componentsInChildren = unitySceneRootObj.GetComponentsInChildren<HomeCustomizeSlotSetting>(includeInactive: true);
				if (componentsInChildren != null)
				{
					HomeCustomizeSlotSetting[] array = componentsInChildren;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Init();
					}
					m_slotSettings.AddRange(componentsInChildren.ToList());
				}
				BuildingSlotSetting[] componentsInChildren2 = unitySceneRootObj.GetComponentsInChildren<BuildingSlotSetting>(includeInactive: true);
				if (componentsInChildren2 != null)
				{
					m_buildSettings.AddRange(componentsInChildren2.ToList());
				}
			}
		}
		if (mCameraCtrlObj != null)
		{
			mCameraCtrl = new HomeCampCamera(mCameraCtrlObj);
			mCameraCtrl.Initialize();
		}
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, CampCamera);
	}

	public void ClearActors()
	{
		foreach (HomeCharActor item in m_sceneActor)
		{
			item.Stop();
		}
		m_sceneActor.Clear();
		foreach (HomeDecorateActor decorateActor in m_decorateActors)
		{
			decorateActor.Stop();
		}
		m_decorateActors.Clear();
		m_newCharacterManager.RemoveAll();
	}

	public void RemoveActor(HomeSceneCustsomizePosType p1)
	{
		HomeSceneActorBase actorByPos = GetActorByPos(p1);
		if (!(actorByPos == null))
		{
			if (actorByPos is HomeCharActor)
			{
				HomeCharActor homeCharActor = actorByPos as HomeCharActor;
				m_sceneActor.Remove(homeCharActor);
				m_newCharacterManager.RemoveActor((int)homeCharActor.Id);
				homeCharActor.Stop();
				homeCharActor = null;
			}
			else if (actorByPos is HomeDecorateActor)
			{
				HomeDecorateActor homeDecorateActor = actorByPos as HomeDecorateActor;
				m_decorateActors.Remove(homeDecorateActor);
				homeDecorateActor.Stop();
				homeDecorateActor = null;
			}
			HomeCustomizeSlotSetting customizeSlotSettingByPos = GetCustomizeSlotSettingByPos(p1);
			if (customizeSlotSettingByPos != null)
			{
				customizeSlotSettingByPos.SetEffectActive(p1: true);
			}
		}
	}

	public void SetSettingsEffectVisible(bool p1)
	{
		foreach (HomeCustomizeSlotSetting slotSetting in m_slotSettings)
		{
			slotSetting.SetEffectActive(p1);
		}
	}

	public void ShowSettingEffectVisibleByType(HomeSceneCustsomizeObjectType p1)
	{
		foreach (HomeCustomizeSlotSetting slotSetting in m_slotSettings)
		{
			if (slotSetting.ObjectType == p1)
			{
				slotSetting.SetEffectActive(p1: true);
			}
			else
			{
				slotSetting.SetEffectActive(p1: false);
			}
		}
	}

	public void AddActors()
	{
		foreach (KeyValuePair<int, ConfigDataHomeSceneCustsomizePosInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeSceneCustsomizePosInfo())
		{
			HomeCustomizeSlotSetting customizeSlotSettingByPos = GetCustomizeSlotSettingByPos((HomeSceneCustsomizePosType)item.Key);
			AddActor(customizeSlotSettingByPos);
		}
	}

	public void AddActor(HomeSceneCustsomizePosType p1)
	{
		HomeCustomizeSlotSetting customizeSlotSettingByPos = GetCustomizeSlotSettingByPos(p1);
		AddActor(customizeSlotSettingByPos);
	}

	protected void AddActor(HomeCustomizeSlotSetting p1)
	{
		if (p1 == null)
		{
			Debug.LogError("In AddActor, setting is null !!!");
			return;
		}
		HomeSceneCustsomizeObjectInfo homeSceneCustsomizeObjectInfo = GameStaticVar.gamePlayer._0024Ece(p1.PosType);
		if (homeSceneCustsomizeObjectInfo == null)
		{
			return;
		}
		if (p1.ObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Character)
		{
			HomeCharActor homeCharActor = HomeCharActor.Create((int)homeSceneCustsomizeObjectInfo.CustomizeObjectId, p1);
			if (homeCharActor != null)
			{
				m_newCharacterManager.AddActor((int)homeSceneCustsomizeObjectInfo.CustomizeObjectId, homeCharActor.gameObject);
				m_sceneActor.Add(homeCharActor);
			}
		}
		else if (p1.ObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal || p1.ObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Fish || p1.ObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Decorate)
		{
			BagItem bagItem = GameStaticVar.gamePlayer._0024LiD<BagItem>(homeSceneCustsomizeObjectInfo.CustomizeObjectId);
			if (bagItem != null)
			{
				HomeDecorateActor homeDecorateActor = HomeDecorateActor.Create(bagItem, p1);
				if (homeDecorateActor != null)
				{
					m_decorateActors.Add(homeDecorateActor);
				}
			}
		}
		else if (p1.ObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
		{
			int num = (int)homeSceneCustsomizeObjectInfo.CustomizeObjectId;
			int ownerCharId = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(num).OwnCharShowInfo.OwnerCharId;
			HomeCharActor homeCharActor2 = HomeCharActor.Create(ownerCharId, p1, num);
			if (homeCharActor2 != null)
			{
				m_newCharacterManager.AddActor(ownerCharId, homeCharActor2.gameObject);
				m_sceneActor.Add(homeCharActor2);
			}
		}
	}

	public void RefreshActor()
	{
		foreach (HomeCharActor item in m_sceneActor)
		{
			if (item != null)
			{
				item.Refresh();
			}
		}
	}

	public HomeCustomizeSlotSetting GetCustomizeSlotSettingByPos(HomeSceneCustsomizePosType p1)
	{
		return m_slotSettings.Find((HomeCustomizeSlotSetting homeCustomizeSlotSetting) => homeCustomizeSlotSetting.PosType == p1);
	}

	public HomeSceneActorBase GetActorByPos(HomeSceneCustsomizePosType p1)
	{
		foreach (HomeCharActor item in m_sceneActor)
		{
			if (item.HomeCustomizeSlotSetting.PosType == p1)
			{
				return item;
			}
		}
		foreach (HomeDecorateActor decorateActor in m_decorateActors)
		{
			if (decorateActor.HomeCustomizeSlotSetting.PosType == p1)
			{
				return decorateActor;
			}
		}
		return null;
	}

	private Vector3 ScreenPosition2ViewPort(Vector2 p1)
	{
		Vector3 position = new Vector3(p1.x, p1.y, 0f);
		return CampCamera.ScreenToViewportPoint(position);
	}

	public void OnHomeCustomizeSlotSetting(HomeCustomizeSlotSetting p1)
	{
		HomeSceneActorBase actorByPos = GetActorByPos(p1.PosType);
		if (actorByPos != null)
		{
			actorByPos.PointClick();
		}
	}

	public bool GetPositionByScreenPosition(Vector2 p1, out Vector3 p2)
	{
		Vector3 position = ScreenPosition2ViewPort(p1);
		position.z = CampCamera.nearClipPlane;
		Vector3 normalized = (CampCamera.ViewportToWorldPoint(position) - CampCamera.transform.position).normalized;
		Ray ray = new Ray(CampCamera.transform.position, normalized);
		p2 = Vector3.zero;
		int num = LayerMask.NameToLayer("HomeActor");
		int num2 = LayerMask.NameToLayer("Character");
		if (Physics.Raycast(ray, out var hitInfo, 1000f, (1 << num) | (1 << num2)))
		{
			p2 = ((hitInfo.transform.gameObject.layer == num2) ? hitInfo.transform.parent.position : hitInfo.point);
			return true;
		}
		p2 = Vector3.zero * 10000f;
		return false;
	}

	public bool CheckIsFormationGrid(Vector3 p1, out HomeCustomizeSlotSetting p2)
	{
		p2 = null;
		foreach (HomeCustomizeSlotSetting slotSetting in m_slotSettings)
		{
			if (IsPosInSetting(p1, slotSetting))
			{
				p2 = slotSetting;
				return true;
			}
		}
		return false;
	}

	private bool IsPosInSetting(Vector3 p1, HomeCustomizeSlotSetting p2)
	{
		Vector3 position = p2.gameObject.transform.position;
		if (p1.x > position.x - 0.8f && p1.x < position.x + 0.8f && p1.z > position.z - 0.8f && p1.z < position.z + 0.8f)
		{
			return true;
		}
		return false;
	}
}
