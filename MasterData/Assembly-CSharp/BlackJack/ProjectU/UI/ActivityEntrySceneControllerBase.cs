using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ActivityEntrySceneControllerBase : UIControllerBase
{
	public UnitySceneLayer m_sceneLayer;

	protected List<ActivityCharActorBase> m_normalSceneActors = new List<ActivityCharActorBase>();

	protected List<ActivityEntryFunDesc> m_funList = new List<ActivityEntryFunDesc>();

	protected List<ActivityCharSlotSetting> m_charSlotSettings = new List<ActivityCharSlotSetting>();

	protected List<int> m_entryCharIds = new List<int>();

	public List<GameObject> m_dummysTra = new List<GameObject>();

	public CampCamera mCameraCtrl;

	public GameObject mCameraCtrlObj;

	public BattleSceneOverlay m_sceneOverlay;

	private NewCharacterManager m_newCharacterManager;

	public GameObject DummyParent { get; private set; }

	public Camera CampCamera { get; private set; }

	public void Init(UnitySceneLayer _1, List<int> _1)
	{
		m_funList.Clear();
		m_dummysTra.Clear();
		m_sceneLayer = _1;
		m_entryCharIds = _1;
		if (_1 != null)
		{
			foreach (GameObject unitySceneRootObj in _1.UnitySceneRootObjs)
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
				ActivityEntryFunDesc[] componentsInChildren = unitySceneRootObj.GetComponentsInChildren<ActivityEntryFunDesc>();
				if (componentsInChildren != null && componentsInChildren.Length != 0)
				{
					m_funList.AddRange(componentsInChildren);
				}
				ActivityCharSlotSetting[] componentsInChildren2 = unitySceneRootObj.GetComponentsInChildren<ActivityCharSlotSetting>();
				if (componentsInChildren2 != null && componentsInChildren2.Length != 0)
				{
					m_charSlotSettings.AddRange(componentsInChildren2);
				}
			}
		}
		if (mCameraCtrlObj != null)
		{
			mCameraCtrl = new CampCamera(mCameraCtrlObj);
			mCameraCtrl.Init();
		}
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, CampCamera);
		OnInit();
	}

	public void RefreshActor()
	{
		foreach (ActivityCharActorBase normalSceneActor in m_normalSceneActors)
		{
			if (normalSceneActor != null)
			{
				normalSceneActor.Refresh();
			}
		}
	}

	public virtual void OnInit()
	{
		InitCharSlot();
		UpdateCharacter();
	}

	public void Tick()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.Tick(Time.deltaTime);
		}
		foreach (ActivityCharActorBase normalSceneActor in m_normalSceneActors)
		{
			normalSceneActor.Tick();
		}
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}

	public List<ActivityEntryFunDesc> GetFunDesc()
	{
		return m_funList;
	}

	protected void InitCharSlot()
	{
		foreach (ActivityCharSlotSetting charSlotSetting in m_charSlotSettings)
		{
			ActivityEntryPosType slotType = charSlotSetting.SlotType;
			foreach (int entryCharId in m_entryCharIds)
			{
				ConfigDataActivitySceneEntryCharInfo configDataActivitySceneEntryCharInfo = ConfigDataLoader.Instance.GetConfigDataActivitySceneEntryCharInfo(entryCharId);
				if (configDataActivitySceneEntryCharInfo.PosType == (int)slotType)
				{
					charSlotSetting.Init(configDataActivitySceneEntryCharInfo);
				}
			}
		}
	}

	public void UpdateCharacter()
	{
		ClearActor();
		foreach (ActivityCharSlotSetting charSlotSetting in m_charSlotSettings)
		{
			int iD = charSlotSetting.ConfCharInfo.ID;
			if (GameStaticVar.gamePlayer._0024kkD(charSlotSetting.ConfCharInfo.Condition, out var ))
			{
				RepeatedField<ConditionInfo> disappearCondition = charSlotSetting.ConfCharInfo.DisappearCondition;
				if (disappearCondition.Count == 0 || !GameStaticVar.gamePlayer._0024kkD(disappearCondition, out ))
				{
					ActivityCharActorBase item = AddActor(iD, 0, 0, charSlotSetting.transform, charSlotSetting);
					m_normalSceneActors.Add(item);
				}
			}
		}
	}

	public bool IsCameraMove()
	{
		if (mCameraCtrl == null)
		{
			return false;
		}
		return mCameraCtrl.IsSmoothZooming();
	}

	private void ClearActor()
	{
		foreach (ActivityCharActorBase normalSceneActor in m_normalSceneActors)
		{
			normalSceneActor.Stop();
		}
		m_normalSceneActors.Clear();
		m_newCharacterManager.RemoveAll();
	}

	private ActivityCharActorBase AddActor(int _1, int _1, int _1, Transform _1, ActivityCharSlotSetting _1)
	{
		ActivityCharActorBase activityCharActorBase = ActivityCharActorBase.Create(_1, _1, _1);
		activityCharActorBase.transform.localPosition = Vector3.zero;
		activityCharActorBase.transform.localRotation = Quaternion.Euler(Vector3.zero);
		m_newCharacterManager.AddActor(_1, activityCharActorBase.gameObject);
		return activityCharActorBase;
	}
}
