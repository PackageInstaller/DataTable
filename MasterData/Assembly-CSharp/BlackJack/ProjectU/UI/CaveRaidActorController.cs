using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidActorController : MonoBehaviour
{
	private enum EState
	{
		StartMove,
		StopMove,
		PickDown,
		PickUp,
		Idle
	}

	private NormalSceneActor m_sceneActor;

	private Animator m_anim;

	private int m_actorId;

	private float m_fadeTime;

	private float m_waitTime;

	private bool m_isPlaying;

	private bool m_isEmpty;

	private const string m_moveAnimName = "WalkAndRun";

	private const string m_idleAnimName = "NormalIdle";

	private const string m_pickUpAnimName = "PickUp";

	private const string m_pickDownAnimName = "PickDown";

	private const float m_pickUpAnimLength = 0.967f;

	private const float m_pickDownAnimLength = 0.533f;

	private Action m_actionOnEnd;

	private List<EState> m_cmdList = new List<EState>();

	private NewCharacterManager m_newCharacterManager;

	public bool isEmpty => m_isEmpty;

	public void Init(int _1, NewCharacterManager _1)
	{
		m_actorId = _1;
		m_newCharacterManager = _1;
		Empty();
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(_1);
		m_sceneActor = SceneActorUtility.CreateNormalSceneActor(staticActor._0024QeC(), staticActor._0024wDC(), staticActor._0024ReC(), transform);
		if (m_sceneActor != null)
		{
			m_sceneActor.gameObject.SetLayer(LayerMask.NameToLayer("Character"));
			m_anim = m_sceneActor.GetComponentInChildren<Animator>();
			m_isEmpty = false;
			m_newCharacterManager.AddActor(staticActor._0024QeC(), m_sceneActor);
		}
		else
		{
			m_isEmpty = true;
			m_anim = null;
		}
	}

	public void ResetState()
	{
		m_isPlaying = false;
		m_actionOnEnd = null;
	}

	public void Empty()
	{
		m_isEmpty = true;
		if (m_sceneActor != null)
		{
			m_newCharacterManager.RemoveActor(m_sceneActor.CharacterId);
			m_sceneActor.UnInitialize();
			SceneActorUtility.DespawnTransform(m_sceneActor.transform);
		}
		m_sceneActor = null;
		m_anim = null;
	}

	public void PlayPickDown(float _1, Action _1)
	{
		m_cmdList.Add(EState.PickDown);
		m_fadeTime = _1;
		m_waitTime = 0.533f;
		m_actionOnEnd = _1;
		m_isPlaying = true;
	}

	public void PlayPickUp(float _1, Action _1)
	{
		m_cmdList.Add(EState.PickUp);
		m_fadeTime = _1;
		m_waitTime = 0.967f;
		m_actionOnEnd = _1;
		m_isPlaying = true;
	}

	public void StartMove(float _1)
	{
		if (m_anim != null)
		{
			m_anim.SetFloat("Direction", 1f);
		}
		m_cmdList.Add(EState.StartMove);
		m_fadeTime = _1;
		m_isPlaying = true;
	}

	public void StopMove(float _1)
	{
		m_cmdList.Add(EState.StopMove);
		m_fadeTime = _1;
		m_isPlaying = true;
	}

	private void PlayAnimInternal(string _1)
	{
		if (m_anim != null && !m_anim.GetCurrentAnimatorStateInfo(0).IsName(_1))
		{
			if (m_fadeTime > 0f)
			{
				m_anim.CrossFadeInFixedTime(_1, m_fadeTime);
			}
			else
			{
				m_anim.Play(_1);
			}
		}
	}

	public void Tick(float _1)
	{
		if (m_cmdList.Count > 0)
		{
			switch (m_cmdList.get_Item(m_cmdList.Count - 1))
			{
			case EState.PickDown:
				PlayAnimInternal("PickDown");
				break;
			case EState.PickUp:
				PlayAnimInternal("PickUp");
				break;
			case EState.StartMove:
				PlayAnimInternal("WalkAndRun");
				break;
			case EState.StopMove:
				PlayAnimInternal("NormalIdle");
				break;
			}
			m_cmdList.Clear();
		}
		if (!m_isPlaying)
		{
			return;
		}
		m_waitTime -= _1;
		if (m_waitTime < 0f)
		{
			m_isPlaying = false;
			if (m_actionOnEnd != null)
			{
				Action actionOnEnd = m_actionOnEnd;
				m_actionOnEnd = null;
				actionOnEnd();
			}
		}
	}
}
