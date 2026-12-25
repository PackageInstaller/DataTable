using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GDTribulationMainType4SceneController : UIControllerBase
{
	private NormalSceneActor m_leaderActor;

	private int m_currLeaderId;

	private int m_currCharId;

	private Action<Camera, Transform> m_onLeaderHudRootReady;

	private ThreeDSceneLayer m_sceneLayer;

	[AutoBind("./PlatformRoot/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leaderRoot;

	public int CurrentLeaderId => m_currLeaderId;

	public int CurrentCharId => m_currCharId;

	public void ShowLeader(int p1)
	{
		if (p1 <= 0)
		{
			ClearLeader();
			return;
		}
		int leaderCharId = GetLeaderCharId(p1);
		if (leaderCharId <= 0)
		{
			ClearLeader();
		}
		else if (!(m_leaderActor != null) || m_currLeaderId != p1 || m_currCharId != leaderCharId)
		{
			ChangeLeader(p1, leaderCharId);
			NotifyLeaderHudRootReady();
		}
	}

	public void Init(Action<Camera, Transform> p1, ThreeDSceneLayer p2)
	{
		m_onLeaderHudRootReady = p1;
		m_sceneLayer = p2;
	}

	public void RotateLeader(float p1)
	{
		if (m_leaderActor != null)
		{
			m_leaderActor.transform.Rotate(Vector3.up, p1, Space.World);
		}
	}

	public override void Clear()
	{
		ClearLeader();
		m_onLeaderHudRootReady = null;
		m_leaderRoot = null;
		base.Clear();
	}

	private void ChangeLeader(int p1, int p2)
	{
		m_currLeaderId = p1;
		m_currCharId = p2;
		ClearLeaderActor();
		m_leaderActor = AddActor(p2, (m_leaderRoot != null) ? m_leaderRoot.transform : transform);
	}

	private NormalSceneActor AddActor(int p1, Transform p2)
	{
		int p3 = 0;
		int p4 = 0;
		IStaticActor staticActor = ((GameStaticVar.gamePlayer != null) ? GameStaticVar.gamePlayer._0024snD(p1) : null);
		if (staticActor != null)
		{
			p3 = staticActor._0024NjC();
			p4 = staticActor._0024JJC();
		}
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(p1, p3, p4, p2);
		normalSceneActor.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		normalSceneActor.transform.localScale = Vector3.one;
		normalSceneActor.SetStandByEnable(p1: true);
		UIUtility.SetColliderEnable(normalSceneActor.gameObject, p2: false);
		return normalSceneActor;
	}

	private void ClearLeader()
	{
		ClearLeaderActor();
		m_currLeaderId = 0;
		m_currCharId = 0;
	}

	private void ClearLeaderActor()
	{
		if (!(m_leaderActor == null))
		{
			m_leaderActor.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
			m_leaderActor.UnInitialize();
			SceneActorUtility.DespawnTransform(m_leaderActor.transform);
			m_leaderActor = null;
		}
	}

	private int GetLeaderCharId(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1) != null)
		{
			return p1;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(p1);
		if (configDataGDTribulationLeaderInfo != null && configDataGDTribulationLeaderInfo.CharId > 0)
		{
			return configDataGDTribulationLeaderInfo.CharId;
		}
		return p1;
	}

	private void NotifyLeaderHudRootReady()
	{
		if (m_onLeaderHudRootReady != null && !(m_leaderActor == null) && !(m_sceneLayer == null) && !(m_sceneLayer.LayerCamera == null))
		{
			Transform transform = FindLeaderHudRoot(m_leaderActor);
			if (transform == null)
			{
				Debug.LogError($"[GDTribulationMainType4SceneController] leader HudRoot missing, leaderId={m_currLeaderId}, charId={m_currCharId}");
			}
			else
			{
				m_onLeaderHudRootReady(m_sceneLayer.LayerCamera, transform);
			}
		}
	}

	private Transform FindLeaderHudRoot(NormalSceneActor p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return p1.transform.Find("HudRoot");
	}
}
