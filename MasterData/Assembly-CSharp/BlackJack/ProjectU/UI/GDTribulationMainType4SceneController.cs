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

	public void ShowLeader(int _1)
	{
		if (_1 <= 0)
		{
			ClearLeader();
			return;
		}
		int leaderCharId = GetLeaderCharId(_1);
		if (leaderCharId <= 0)
		{
			ClearLeader();
		}
		else if (!(m_leaderActor != null) || m_currLeaderId != _1 || m_currCharId != leaderCharId)
		{
			ChangeLeader(_1, leaderCharId);
			NotifyLeaderHudRootReady();
		}
	}

	public void Init(Action<Camera, Transform> _1, ThreeDSceneLayer _1)
	{
		m_onLeaderHudRootReady = _1;
		m_sceneLayer = _1;
	}

	public void RotateLeader(float _1)
	{
		if (m_leaderActor != null)
		{
			m_leaderActor.transform.Rotate(Vector3.up, _1, Space.World);
		}
	}

	public override void Clear()
	{
		ClearLeader();
		m_onLeaderHudRootReady = null;
		m_leaderRoot = null;
		base.Clear();
	}

	private void ChangeLeader(int _1, int _1)
	{
		m_currLeaderId = _1;
		m_currCharId = _1;
		ClearLeaderActor();
		m_leaderActor = AddActor(_1, (m_leaderRoot != null) ? m_leaderRoot.transform : transform);
	}

	private NormalSceneActor AddActor(int _1, Transform _1)
	{
		int num = 0;
		int num2 = 0;
		IStaticActor staticActor = ((GameStaticVar.gamePlayer != null) ? GameStaticVar.gamePlayer._0024ahD(_1) : null);
		if (staticActor != null)
		{
			num = staticActor._0024wDC();
			num2 = staticActor._0024ReC();
		}
		NormalSceneActor normalSceneActor = SceneActorUtility.CreateNormalSceneActor(_1, num, num2, _1);
		normalSceneActor.gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		normalSceneActor.transform.localPosition = Vector3.zero;
		normalSceneActor.transform.localRotation = Quaternion.Euler(Vector3.zero);
		normalSceneActor.transform.localScale = Vector3.one;
		normalSceneActor.SetStandByEnable(_1: true);
		UIUtility.SetColliderEnable(normalSceneActor.gameObject, _1: false);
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

	private int GetLeaderCharId(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1) != null)
		{
			return _1;
		}
		ConfigDataGDTribulationLeaderInfo configDataGDTribulationLeaderInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLeaderInfo(_1);
		if (configDataGDTribulationLeaderInfo != null && configDataGDTribulationLeaderInfo.CharId > 0)
		{
			return configDataGDTribulationLeaderInfo.CharId;
		}
		return _1;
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

	private Transform FindLeaderHudRoot(NormalSceneActor _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return _1.transform.Find("HudRoot");
	}
}
