using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HallSceneController : UIControllerBase
{
	private ConfigDataSouShenConstInfo m_shenConstInfo;

	private SouShenGuildHallInfo m_souShenGuildHallInfo;

	public UnitySceneLayer m_sceneLayer;

	public List<HallCharSlotSetting> m_charSlotSettings = new List<HallCharSlotSetting>();

	private List<HallCharActor> m_refineActors = new List<HallCharActor>();

	private List<HallNpcCharActor> m_npcActors = new List<HallNpcCharActor>();

	private HallNorCharActor m_bossActor;

	public CampCamera mCameraCtrl;

	public GameObject mCameraCtrlObj;

	public BattleSceneOverlay m_sceneOverlay;

	private NewCharacterManager m_newCharacterManager;

	public List<HallCharActor> RefineActors => m_refineActors;

	public List<HallNpcCharActor> NpcActors => m_npcActors;

	public HallNorCharActor BossActor => m_bossActor;

	public HallCharSlotSetting RestSlotSetting { get; private set; }

	public HallCharSlotSetting BossSlotSetting { get; private set; }

	public HallCharSlotSetting DrawCardSlotSetting { get; private set; }

	public Camera CampCamera { get; private set; }

	public void UpdateGuildInfo(SouShenGuildHallInfo p1)
	{
		m_souShenGuildHallInfo = p1;
	}

	public void Init(UnitySceneLayer p1, SouShenGuildHallInfo p2)
	{
		m_shenConstInfo = ConfigDataLoader.Instance.GetConfigDataSouShenConstInfo(1);
		m_sceneLayer = p1;
		m_souShenGuildHallInfo = p2;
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
					HallCharSlotSetting[] componentsInChildren = unitySceneRootObj.GetComponentsInChildren<HallCharSlotSetting>();
					if (componentsInChildren != null && componentsInChildren.Length != 0)
					{
						m_charSlotSettings.AddRange(componentsInChildren);
					}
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
		foreach (HallCharSlotSetting charSlotSetting in m_charSlotSettings)
		{
			charSlotSetting.Refresh();
		}
		foreach (HallCharActor refineActor in m_refineActors)
		{
			if (refineActor != null)
			{
				refineActor.Refresh();
			}
		}
	}

	public virtual void OnInit()
	{
		RestSlotSetting = m_charSlotSettings.Find((HallCharSlotSetting p1) => p1.SlotType == E_HallCharPosType.Rest);
		BossSlotSetting = m_charSlotSettings.Find((HallCharSlotSetting p1) => p1.SlotType == E_HallCharPosType.BossChallenge);
		DrawCardSlotSetting = m_charSlotSettings.Find((HallCharSlotSetting p1) => p1.SlotType == E_HallCharPosType.DrawCard);
		UpdateCharacter();
	}

	public void Tick()
	{
		if (mCameraCtrl != null)
		{
			mCameraCtrl.Tick(Time.deltaTime);
		}
		foreach (HallCharActor refineActor in m_refineActors)
		{
			refineActor.Tick();
		}
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}

	public void UpdateCharacter()
	{
		ClearActor();
		if (m_souShenGuildHallInfo == null)
		{
			Debug.LogError("in UpdateCharacter,m_souShenGuildHallInfo is null ~~ ");
			return;
		}
		Debug.LogWarning(" m_souShenGuildHallInfo.OnlinedMonsterRefiners count is " + m_souShenGuildHallInfo.OnlinedMonsterRefiners.Count + "    npccount is " + m_souShenGuildHallInfo.MissionNPCs.Count);
		List<KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo>> p = m_souShenGuildHallInfo.OnlinedMonsterRefiners.ToList();
		List<KeyValuePair<int, SouShenMissionNPCInfo>> p2 = m_souShenGuildHallInfo.MissionNPCs.ToList();
		int num = 0;
		int num2 = 0;
		foreach (HallCharSlotSetting charSlotSetting in m_charSlotSettings)
		{
			if (charSlotSetting.SlotType == E_HallCharPosType.FengYaoLu)
			{
				KeyValuePair<int, SouShenGuildHallMonsterRefinerInfo> valueSafely = p.GetValueSafely(num);
				num++;
				if (valueSafely.Value != null)
				{
					HallCharActor hallCharActor = AddActor(valueSafely.Value, charSlotSetting);
					if ((bool)hallCharActor)
					{
						m_refineActors.Add(hallCharActor);
						m_newCharacterManager.AddActor(hallCharActor.CharId, hallCharActor.gameObject);
					}
				}
			}
			else if (charSlotSetting.SlotType == E_HallCharPosType.NPC)
			{
				KeyValuePair<int, SouShenMissionNPCInfo> valueSafely2 = p2.GetValueSafely(num2);
				num2++;
				if (valueSafely2.Value != null && !valueSafely2.Value.Completed)
				{
					HallNpcCharActor hallNpcCharActor = AddNpcActor(valueSafely2.Value, charSlotSetting);
					if ((bool)hallNpcCharActor)
					{
						m_npcActors.Add(hallNpcCharActor);
						m_newCharacterManager.AddActor(hallNpcCharActor.CharId, hallNpcCharActor.gameObject);
					}
				}
			}
			else if (charSlotSetting.SlotType == E_HallCharPosType.BossChallenge && HallBossUITask.IsHallBossOpen())
			{
				m_bossActor = AddBossActor(m_shenConstInfo.BossChallengeCharId, charSlotSetting);
				m_newCharacterManager.AddActor(m_bossActor.CharId, m_bossActor.gameObject);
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

	public HallCharSlotSetting GetHallSlot(E_HallCharPosType p1, int p2)
	{
		switch (p1)
		{
		case E_HallCharPosType.FengYaoLu:
			foreach (HallCharActor refineActor in m_refineActors)
			{
				if (refineActor.m_confMonsterRefineInfo.ID == p2)
				{
					return refineActor.HallCharSlotSetting;
				}
			}
			if (p2 == 0)
			{
				if (m_refineActors.Count <= 0)
				{
					return null;
				}
				return m_refineActors.get_Item(0).HallCharSlotSetting;
			}
			return null;
		case E_HallCharPosType.NPC:
			foreach (HallNpcCharActor npcActor in m_npcActors)
			{
				if (npcActor.m_npcInfo.ID == p2)
				{
					return npcActor.HallCharSlotSetting;
				}
			}
			if (p2 == 0)
			{
				if (m_npcActors.Count <= 0)
				{
					return null;
				}
				return m_npcActors.get_Item(0).HallCharSlotSetting;
			}
			return null;
		case E_HallCharPosType.BossChallenge:
			return m_bossActor.HallCharSlotSetting;
		case E_HallCharPosType.Rest:
			return RestSlotSetting;
		case E_HallCharPosType.DrawCard:
			return DrawCardSlotSetting;
		default:
			return null;
		}
	}

	private void ClearActor()
	{
		foreach (HallCharActor refineActor in m_refineActors)
		{
			refineActor.Stop();
		}
		m_refineActors.Clear();
		foreach (HallNpcCharActor npcActor in m_npcActors)
		{
			npcActor.Stop();
		}
		m_npcActors.Clear();
		if (m_bossActor != null)
		{
			m_bossActor.Stop();
		}
		m_bossActor = null;
		m_newCharacterManager.RemoveAll();
	}

	private HallCharActor AddActor(SouShenGuildHallMonsterRefinerInfo p1, HallCharSlotSetting p2)
	{
		return HallCharActor.CreateActor(p1, p2);
	}

	private HallNpcCharActor AddNpcActor(SouShenMissionNPCInfo p1, HallCharSlotSetting p2)
	{
		return HallNpcCharActor.CreateActor(p1, p2);
	}

	private HallNorCharActor AddBossActor(int p1, HallCharSlotSetting p2)
	{
		return HallNorCharActor.CreateActor(p1, 0, p2);
	}
}
