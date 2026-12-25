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

public class ULRCollectMainSceneController : UIControllerBase
{
	private ULRBoxInfo m_boxInfo;

	private List<ULRCollectSlotSetting> m_slotList = new List<ULRCollectSlotSetting>();

	private List<ULRCollectActorBase> m_refineActors = new List<ULRCollectActorBase>();

	public UnitySceneLayer m_sceneLayer;

	public CampCamera mCameraCtrl;

	public GameObject mCameraCtrlObj;

	public BattleSceneOverlay m_sceneOverlay;

	public GameObject m_environment;

	public List<ULRCollectSlotSetting> SlotSettings => m_slotList;

	public bool CameTickEnable { get; set; }

	public List<ULRCollectActorBase> SlotActors => m_refineActors;

	public Camera CampCamera { get; private set; }

	public void Init(UnitySceneLayer p1, ULRBoxInfo p2)
	{
		m_sceneLayer = p1;
		m_boxInfo = p2;
		if (p1 != null)
		{
			foreach (GameObject unitySceneRootObj in p1.UnitySceneRootObjs)
			{
				if (unitySceneRootObj.name.Equals("CampMapCinemachineCamera"))
				{
					mCameraCtrlObj = unitySceneRootObj;
				}
				else if (unitySceneRootObj.name == "MainCamera")
				{
					CampCamera = unitySceneRootObj.GetComponent<Camera>();
					m_sceneOverlay = unitySceneRootObj.GetComponent<BattleSceneOverlay>();
					SceneUtility.IgnoreCameraCullMask(CampCamera);
				}
				else if (unitySceneRootObj.name.Equals("CampConfig"))
				{
					ULRCollectSlotSetting[] componentsInChildren = unitySceneRootObj.GetComponentsInChildren<ULRCollectSlotSetting>();
					if (componentsInChildren != null && componentsInChildren.Length != 0)
					{
						m_slotList.AddRange(componentsInChildren);
					}
				}
				else if (unitySceneRootObj.name.Equals("Environment"))
				{
					m_environment = unitySceneRootObj;
				}
			}
		}
		if (mCameraCtrlObj != null)
		{
			mCameraCtrl = new CampCamera(mCameraCtrlObj);
			mCameraCtrl.Init();
		}
		if (m_boxInfo == null || m_boxInfo._0024aNb() == null)
		{
			Debug.LogError("in ULRCollectMainSceneController, get conf error !! " + ((m_boxInfo == null) ? "boxInfo is null" : " other info is nul"));
		}
		else
		{
			OnInit();
		}
	}

	public void Tick()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.Tick(Time.deltaTime);
		}
	}

	public void SetSlotVirtualCameraEnable(bool p1, ULRBoxPosIndex p2, int p3 = 0)
	{
		ULRCollectActorBase slotActor = GetSlotActor(p2, p3);
		if ((bool)slotActor)
		{
			slotActor.EnableVirtualCamera(p1);
		}
	}

	public void ProcessLock4TouchMove(bool p1)
	{
		mCameraCtrl.ProcessLock4TouchMove(TouchLockType.CutScene, p1);
	}

	public ULRCollectSlotSetting GetSlotSetting(ULRBoxPosIndex p1, string p2)
	{
		if (p1 == ULRBoxPosIndex.ULRBoxPosIndex_HeroCard)
		{
			return m_slotList.Find((ULRCollectSlotSetting uLRCollectSlotSetting) => uLRCollectSlotSetting.m_type == p1 && p2 == uLRCollectSlotSetting.name);
		}
		return m_slotList.Find((ULRCollectSlotSetting uLRCollectSlotSetting) => uLRCollectSlotSetting.m_type == p1);
	}

	public ULRCollectActorBase GetSlotActor(ULRBoxPosIndex p1, int p2 = 0)
	{
		if (p1 == ULRBoxPosIndex.ULRBoxPosIndex_HeroCard)
		{
			return m_refineActors.Find((ULRCollectActorBase uLRCollectActorBase) => uLRCollectActorBase.m_slotSetting.m_type == p1 && uLRCollectActorBase.m_slotSetting.P1 == p2);
		}
		return m_refineActors.Find((ULRCollectActorBase uLRCollectActorBase) => uLRCollectActorBase.m_slotSetting.m_type == p1);
	}

	private void OnInit()
	{
		InitChars();
	}

	private void InitChars()
	{
		ClearActor();
		RepeatedField<int> boxCardId = m_boxInfo.BoxConf.BoxCardId;
		for (int i = 0; i < boxCardId.Count; i++)
		{
			ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(boxCardId.get_Item(i));
			ULRCollectSlotSetting slotSetting = GetSlotSetting(ULRBoxPosIndex.ULRBoxPosIndex_HeroCard, configDataULRBoxCardInfo.SlotDummyName);
			if (!(slotSetting == null))
			{
				slotSetting.SetParam(boxCardId.get_Item(i));
				ULRCollectCharActor uLRCollectCharActor = ULRCollectCharActor.CreateActor(slotSetting, configDataULRBoxCardInfo);
				if (uLRCollectCharActor != null)
				{
					m_refineActors.Add(uLRCollectCharActor);
				}
			}
		}
		List<ULRBoxPosIndex> list = new List<ULRBoxPosIndex>
		{
			ULRBoxPosIndex.ULRBoxPosIndex_HeroDisplay,
			ULRBoxPosIndex.ULRBoxPosIndex_Sound,
			ULRBoxPosIndex.ULRBoxPosIndex_Clay,
			ULRBoxPosIndex.ULRBoxPosIndex_HangSet,
			ULRBoxPosIndex.ULRBoxPosIndex_HangPicture,
			ULRBoxPosIndex.ULRBoxPosIndex_HeadPorite,
			ULRBoxPosIndex.ULRBoxPosIndex_EntryBox
		};
		for (int j = 0; j < list.Count; j++)
		{
			ULRCollectSlotSetting slotSetting2 = GetSlotSetting(list.get_Item(j), string.Empty);
			string assetByType = ULRCollectUtils.GetAssetByType(list.get_Item(j), m_boxInfo._0024aNb());
			if (!(slotSetting2 == null) && !string.IsNullOrEmpty(assetByType))
			{
				ULRCollectActorBase uLRCollectActorBase = ULRCollectActorBase.CreateActor(slotSetting2, assetByType, m_boxInfo._0024aNb(), m_boxInfo.BoxConf);
				if (uLRCollectActorBase != null)
				{
					m_refineActors.Add(uLRCollectActorBase);
				}
			}
		}
	}

	private void ClearActor()
	{
		foreach (ULRCollectActorBase refineActor in m_refineActors)
		{
			refineActor.Stop();
		}
		m_refineActors.Clear();
	}

	public void SetAllActorVis(bool p1)
	{
		foreach (ULRCollectActorBase refineActor in m_refineActors)
		{
			refineActor.SetActiveSafely(p1);
		}
	}

	public ULRCollectActorBase GetActor(ULRBoxPosIndex p1)
	{
		foreach (ULRCollectActorBase refineActor in m_refineActors)
		{
			if (refineActor.m_slotSetting.m_type == p1)
			{
				return refineActor;
			}
		}
		return null;
	}
}
