using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

[RequireComponent(typeof(Animator))]
public class WorldMapStageActorBaseController : PrefabControllerBase
{
	protected Animator m_animator;

	public WorldStageObjType WorldStageType { get; protected set; }

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected virtual void Initialize()
	{
		m_animator = GetComponentInChildren<Animator>();
	}

	public virtual void UnInitialize()
	{
	}

	public void SetIdleAnim()
	{
		if ((bool)m_animator && m_animator.gameObject.activeInHierarchy)
		{
			m_animator.CrossFade("NormalIdle", 0.2f, 0);
		}
	}

	public virtual NormalSceneActor SceneActor()
	{
		return null;
	}
}
