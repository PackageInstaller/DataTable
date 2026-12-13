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
			joinCtrl.SetActiveSafely(_1: false);
			leaveCtrl.SetActiveSafely(_1: true);
			leaveCtrl.Play(null, null);
		}

		public void PlayJoin()
		{
			if (!m_isJoined)
			{
				m_isJoined = true;
				leaveCtrl.SetActiveSafely(_1: false);
				joinCtrl.SetActiveSafely(_1: true);
				joinCtrl.Play(null, null);
			}
		}

		public void PlayLeave()
		{
			if (m_isJoined)
			{
				m_isJoined = false;
				joinCtrl.SetActiveSafely(_1: false);
				leaveCtrl.SetActiveSafely(_1: true);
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

	public TeamCampSceneTask(string _1)
		: base(_1)
	{
		Singleton<EventManager>.Instance._0024rNb<int, int>(EventID.TeamCamp_ShowHighlight, OnShowHighlight);
		Singleton<EventManager>.Instance._0024qNb(EventID.TeamCamp_HideHighlight, OnHideHighlight);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024TNb<int, int>(EventID.TeamCamp_ShowHighlight, OnShowHighlight);
		Singleton<EventManager>.Instance._0024SNb(EventID.TeamCamp_HideHighlight, OnHideHighlight);
	}

	private void OnShowHighlight(int _1, int _1)
	{
		for (int i = 0; i < m_slotList.Count; i++)
		{
			m_slotList.get_Item(i).selectEfxObj.SetActiveSafely(i == _1 || i == _1);
		}
	}

	private void OnHideHighlight()
	{
		for (int i = 0; i < m_slotList.Count; i++)
		{
			m_slotList.get_Item(i).selectEfxObj.SetActiveSafely(_1: false);
		}
	}

	protected override void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase _1)
	{
		UnitySceneLayer unitySceneLayer = m_layerArray[0] as UnitySceneLayer;
		if (unitySceneLayer == null)
		{
			return;
		}
		m_scene = unitySceneLayer.Scene;
		m_rootObj = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject3) => gameObject3.name == "Root");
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
				GameObject gameObject2 = (teamCampPlayerSlot.rootObj = gameObject.transform.GetChild(num).gameObject);
				teamCampPlayerSlot.selectEfxObj = gameObject2.FindChild("SelectEfx");
				teamCampPlayerSlot.attachRoot = gameObject2.FindChild("AttachRoot");
				teamCampPlayerSlot.joinCtrl = gameObject2.FindChild("Join").GetComponent<ActiveTriggerController>();
				teamCampPlayerSlot.leaveCtrl = gameObject2.FindChild("Leave").GetComponent<ActiveTriggerController>();
				EventTriggerListener.Get(teamCampPlayerSlot.colliderObj = gameObject2.FindChild("Collider")).onClick = OnColliderClick;
				teamCampPlayerSlot.selectEfxObj.SetActiveSafely(_1: false);
				m_slotList.Add(teamCampPlayerSlot);
			}
		}
		m_newCharacterManager = new NewCharacterManager();
		m_newCharacterManager.Init(null, m_mainCamera);
		m_isLoadComplete = true;
		base.OnLoadStaticResCompleted(_1);
	}

	public void ResetAllSlots()
	{
		for (int i = 0; i < m_slotList.Count; i++)
		{
			m_slotList.get_Item(i).Reset();
		}
	}

	public void SetTeam(ISectionTeam _1)
	{
		if (m_team != _1)
		{
			m_needResetInviteList = true;
		}
		m_team = _1;
		m_memberList.Clear();
		if (_1 != null)
		{
			m_memberList.AddRange(_1._0024Bid());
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

	public void AddPlayer(ISectionTeamMember _1)
	{
		SetTeam(m_team);
	}

	public void RemovePlayer(ISectionTeamMember _1)
	{
		SetTeam(m_team);
	}

	public void SetActive(bool _1)
	{
		if (_1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_scene);
		}
		else
		{
			RemoveSlotPlayer();
			ResourceManager.Instance.UnloadUnusedAssets();
		}
		m_rootObj.SetActiveSafely(_1);
	}

	public int GetSlotIndex(Vector2 _1)
	{
		if (m_mainCamera != null)
		{
			Vector2 vector = m_mainCamera.WorldToScreenPoint(m_slotList.get_Item(0).rootObj.transform.position);
			Vector2 vector2 = m_mainCamera.WorldToScreenPoint(m_slotList.get_Item(m_slotList.Count - 1).rootObj.transform.position);
			float num = Mathf.Abs(vector.x - vector2.x) / (float)(m_slotList.Count - 1);
			for (int i = 0; i < m_slotList.Count; i++)
			{
				Vector2 vector3 = m_mainCamera.WorldToScreenPoint(m_slotList.get_Item(i).rootObj.transform.position);
				if (Mathf.Abs(_1.x - vector3.x) < num / 2f)
				{
					return i;
				}
			}
		}
		return -1;
	}

	protected override void UpdateView(MapSceneUpdatePipeLineCtxBase _1)
	{
		base.UpdateView(_1);
		RemoveSlotPlayer();
		for (int i = 0; i < m_memberList.Count; i++)
		{
			ISectionTeamMember sectionTeamMember = m_memberList.get_Item(i);
			TeamCampPlayerSlot teamCampPlayerSlot = m_slotList.get_Item(sectionTeamMember.Position);
			int num = 0;
			int num2 = 0;
			ConfigDataCharacterShowInfo characterShowInfoByHeadIcon = UIUtility.GetCharacterShowInfoByHeadIcon(sectionTeamMember.Summary.Sumamry.HeadIcon, sectionTeamMember.Summary.Sumamry.BattleShowIcon);
			if (characterShowInfoByHeadIcon != null)
			{
				num2 = characterShowInfoByHeadIcon.ID;
				num = characterShowInfoByHeadIcon.OwnerCharId;
			}
			int weaponGrade = sectionTeamMember.Summary.WeaponGrade;
			NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(num, weaponGrade, num2, teamCampPlayerSlot.attachRoot.transform);
			teamCampPlayerSlot.actorObj = normalSceneActor.gameObject;
			m_newCharacterManager.AddActor(num, normalSceneActor);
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

	private void OnColliderClick(GameObject _1)
	{
		for (int i = 0; i < m_slotList.Count; i++)
		{
			TeamCampPlayerSlot teamCampPlayerSlot = m_slotList.get_Item(i);
			if (IsSlotEmpty(i) && teamCampPlayerSlot.colliderObj == _1)
			{
				TeamInviteListUITask.StartTask(m_needResetInviteList);
				m_needResetInviteList = false;
				break;
			}
		}
	}

	private bool IsSlotEmpty(int _1)
	{
		foreach (ISectionTeamMember member in m_memberList)
		{
			if (member.Position == _1)
			{
				return false;
			}
		}
		return true;
	}
}
