using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.TeamCamp;

public class TeamCampSceneTask : MapSceneTaskBase
{
	private class TeamCampPlayerSlot
	{
		public GameObject rootObj;

		public GameObject actorObj;

		public GameObject attachRoot;

		public GameObject selectEfxObj;

		public GameObject colliderObj;

		public ActiveTriggerController joinCtrl;

		public ActiveTriggerController leaveCtrl;

		private bool m_isJoined;

		public void Reset()
		{
			m_isJoined = false;
			joinCtrl.SetActiveSafely(p2: false);
			leaveCtrl.SetActiveSafely(p2: true);
			leaveCtrl.Play(null, null);
		}

		public void PlayJoin()
		{
			if (!m_isJoined)
			{
				m_isJoined = true;
				leaveCtrl.SetActiveSafely(p2: false);
				joinCtrl.SetActiveSafely(p2: true);
				joinCtrl.Play(null, null);
			}
		}

		public void PlayLeave()
		{
			if (m_isJoined)
			{
				m_isJoined = false;
				joinCtrl.SetActiveSafely(p2: false);
				leaveCtrl.SetActiveSafely(p2: true);
				leaveCtrl.Play(null, null);
			}
		}
	}

	private enum EObj
	{
		Camera,
		ActorRoot
	}

	private LayerDesc[] m_layerDes = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TeamCamp_layer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LandScape01Series/Maps/TeamCamp_ABS/TeamCampScene.unity",
			m_isUILayer = false
		}
	};

	private List<ISectionTeamMember> m_memberList = new List<ISectionTeamMember>();

	private Dictionary<int, GameObjectPool> m_poolMap = new Dictionary<int, GameObjectPool>();

	private List<TeamCampPlayerSlot> m_slotList = new List<TeamCampPlayerSlot>();

	private Camera m_mainCamera;

	private GameObject m_rootObj;

	private UnityEngine.SceneManagement.Scene m_scene;

	private bool m_isLoadComplete;

	private ISectionTeam m_team;

	private bool m_needResetInviteList;

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public bool isLoadComplete => m_isLoadComplete;

	public static void StopTask()
	{
		TaskManager.Instance.StopTaskWithTaskName(typeof(TeamCampSceneTask).Name);
	}

	public TeamCampSceneTask(string p1)
		: base(p1)
	{
		Singleton<EventManager>.Instance._0024xob<int, int>(EventID.TeamCamp_ShowHighlight, OnShowHighlight);
		Singleton<EventManager>.Instance._0024wob(EventID.TeamCamp_HideHighlight, OnHideHighlight);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024Zob<int, int>(EventID.TeamCamp_ShowHighlight, OnShowHighlight);
		Singleton<EventManager>.Instance._0024Yob(EventID.TeamCamp_HideHighlight, OnHideHighlight);
	}

	private void OnShowHighlight(int p1, int p2)
	{
		for (int i = 0; i < m_slotList.Count; i++)
		{
			m_slotList.get_Item(i).selectEfxObj.SetActiveSafely(i == p1 || i == p2);
		}
	}

	private void OnHideHighlight()
	{
		for (int i = 0; i < m_slotList.Count; i++)
		{
			m_slotList.get_Item(i).selectEfxObj.SetActiveSafely(p2: false);
		}
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (unitySceneLayer == null)
		{
			return;
		}
		m_scene = unitySceneLayer.Scene;
		m_rootObj = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "Root");
		if (m_rootObj == null)
		{
			return;
		}
		GameObjectInventory component = m_rootObj.GetComponent<GameObjectInventory>();
		m_mainCamera = component.GetComponent<Camera>(0);
		GameObject gameObject = component.Get(1);
		if (m_slotList.Count == 0 && gameObject != null)
		{
			for (int num = 0; num < gameObject.transform.childCount; num++)
			{
				TeamCampPlayerSlot teamCampPlayerSlot = new TeamCampPlayerSlot();
				GameObject p2 = (teamCampPlayerSlot.rootObj = gameObject.transform.GetChild(num).gameObject);
				teamCampPlayerSlot.selectEfxObj = p2.FindChild("SelectEfx");
				teamCampPlayerSlot.attachRoot = p2.FindChild("AttachRoot");
				teamCampPlayerSlot.joinCtrl = p2.FindChild("Join").GetComponent<ActiveTriggerController>();
				teamCampPlayerSlot.leaveCtrl = p2.FindChild("Leave").GetComponent<ActiveTriggerController>();
				EventTriggerListener.Get(teamCampPlayerSlot.colliderObj = p2.FindChild("Collider")).onClick = OnColliderClick;
				teamCampPlayerSlot.selectEfxObj.SetActiveSafely(p2: false);
				m_slotList.Add(teamCampPlayerSlot);
			}
		}
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, m_mainCamera);
		m_isLoadComplete = true;
		base.OnLoadStaticResCompleted(p1);
	}

	public void ResetAllSlots()
	{
		for (int i = 0; i < m_slotList.Count; i++)
		{
			m_slotList.get_Item(i).Reset();
		}
	}

	public void SetTeam(ISectionTeam p1)
	{
		if (m_team != p1)
		{
			m_needResetInviteList = true;
		}
		m_team = p1;
		m_memberList.Clear();
		if (p1 != null)
		{
			m_memberList.AddRange(p1._0024Djd());
		}
		for (int i = 0; i < m_slotList.Count; i++)
		{
			TeamCampPlayerSlot teamCampPlayerSlot = m_slotList.get_Item(i);
			if (IsSlotEmpty(i))
			{
				teamCampPlayerSlot.PlayLeave();
			}
			else
			{
				teamCampPlayerSlot.PlayJoin();
			}
		}
		StartUpdatePipeLine();
	}

	public void AddPlayer(ISectionTeamMember p1)
	{
		SetTeam(m_team);
	}

	public void RemovePlayer(ISectionTeamMember p1)
	{
		SetTeam(m_team);
	}

	public void SetActive(bool p1)
	{
		if (p1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_scene);
		}
		else
		{
			RemoveSlotPlayer();
			ResourceManager.Instance.UnloadUnusedAssets();
		}
		m_rootObj.SetActiveSafely(p1);
	}

	public int GetSlotIndex(Vector2 p1)
	{
		if (m_mainCamera != null)
		{
			Vector2 vector = m_mainCamera.WorldToScreenPoint(m_slotList.get_Item(0).rootObj.transform.position);
			Vector2 vector2 = m_mainCamera.WorldToScreenPoint(m_slotList.get_Item(m_slotList.Count - 1).rootObj.transform.position);
			float num = Mathf.Abs(vector.x - vector2.x) / (float)(m_slotList.Count - 1);
			for (int i = 0; i < m_slotList.Count; i++)
			{
				Vector2 vector3 = m_mainCamera.WorldToScreenPoint(m_slotList.get_Item(i).rootObj.transform.position);
				if (Mathf.Abs(p1.x - vector3.x) < num / 2f)
				{
					return i;
				}
			}
		}
		return -1;
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		base.UpdateView(p1);
		RemoveSlotPlayer();
		for (int i = 0; i < m_memberList.Count; i++)
		{
			ISectionTeamMember sectionTeamMember = m_memberList.get_Item(i);
			TeamCampPlayerSlot teamCampPlayerSlot = m_slotList.get_Item(sectionTeamMember.Position);
			int p2 = 0;
			int p3 = 0;
			ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(sectionTeamMember.Summary.Sumamry.HeadIcon, sectionTeamMember.Summary.Sumamry.BattleShowIcon);
			if (characterShowInfoByHeadIcon != null)
			{
				p3 = characterShowInfoByHeadIcon.ID;
				p2 = characterShowInfoByHeadIcon.OwnerCharId;
			}
			int weaponGrade = sectionTeamMember.Summary.WeaponGrade;
			NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(p2, weaponGrade, p3, teamCampPlayerSlot.attachRoot.transform);
			teamCampPlayerSlot.actorObj = normalSceneActor.gameObject;
			m_newCharacterManager.AddActor(p2, normalSceneActor);
		}
	}

	protected override void OnStop()
	{
		RemoveSlotPlayer();
		ResourceManager.Instance.UnloadUnusedAssets();
		base.OnStop();
	}

	private void RemoveSlotPlayer()
	{
		foreach (TeamCampPlayerSlot slot in m_slotList)
		{
			if (slot.actorObj != null)
			{
				NormalSceneActor component = slot.actorObj.GetComponent<NormalSceneActor>();
				component.UnInitialize();
				SceneActorUtility.DespawnTransform(component.transform);
				slot.actorObj = null;
			}
		}
		m_newCharacterManager.RemoveAll();
	}

	private void OnColliderClick(GameObject p1)
	{
		for (int i = 0; i < m_slotList.Count; i++)
		{
			TeamCampPlayerSlot teamCampPlayerSlot = m_slotList.get_Item(i);
			if (IsSlotEmpty(i) && teamCampPlayerSlot.colliderObj == p1)
			{
				TeamInviteListUITask.StartTask(m_needResetInviteList);
				m_needResetInviteList = false;
				break;
			}
		}
	}

	private bool IsSlotEmpty(int p1)
	{
		foreach (ISectionTeamMember member in m_memberList)
		{
			if (member.Position == p1)
			{
				return false;
			}
		}
		return true;
	}
}
