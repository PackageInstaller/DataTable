using System;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.World.Units.World.DestroyShow;

public class TreasureExecute : IWorldDestroyShowExecute
{
	private enum ExecuteStatus
	{
		None,
		PlayAnim,
		Status1,
		Status2,
		End
	}

	private WorldUnit m_WorldUnit;

	private Action<int, bool> m_FinishCallback;

	private int m_Uid;

	private float m_CurrentTime;

	private string m_EffectName;

	private float m_Wait1 = 0.05f;

	private float m_Wait2 = 1.2f;

	private EntityHandle m_WorldEntity;

	private ExecuteStatus m_ExecuteStatus;

	public void Play(ExecuteData data)
	{
		if (!(data is TreasureExecuteData treasureExecuteData))
		{
			OnStop(isForce: false);
			return;
		}
		m_EffectName = treasureExecuteData.effectName;
		m_WorldUnit = data.worldUnit;
		m_FinishCallback = data.finishCallback;
		m_Uid = data.uid;
		m_WorldEntity = m_WorldUnit.GetInstance<WorldEntity>()?.BindHandle;
		if (m_WorldUnit == null)
		{
			OnStop(isForce: false);
		}
		else if (!OnPlayAnim("open"))
		{
			OnStop(isForce: false);
		}
		else if (!PlayVoice())
		{
			OnStop(isForce: false);
		}
		else if (!SetGameObjectActive("particle/close", active: false))
		{
			OnStop(isForce: false);
		}
		else
		{
			m_ExecuteStatus = ExecuteStatus.PlayAnim;
		}
	}

	public void Update(float deltaTime)
	{
		switch (m_ExecuteStatus)
		{
		case ExecuteStatus.PlayAnim:
			if (m_CurrentTime >= 0.05f)
			{
				m_ExecuteStatus = ExecuteStatus.Status1;
				m_CurrentTime = 0f;
				PlayEffect(m_EffectName, 5f);
				if (!SetGameObjectActive("particle/open", active: true))
				{
					OnStop(isForce: false);
					return;
				}
			}
			break;
		case ExecuteStatus.Status1:
			if (m_CurrentTime >= 1.2f)
			{
				PlayDissolve();
				m_ExecuteStatus = ExecuteStatus.Status2;
				m_CurrentTime = 0f;
			}
			break;
		}
		m_CurrentTime += deltaTime;
	}

	public void Stop()
	{
		OnStop(isForce: false);
	}

	private void OnStop(bool isForce)
	{
		m_FinishCallback?.Invoke(m_Uid, isForce);
		Clear();
	}

	private void Clear()
	{
		m_CurrentTime = 0f;
		m_WorldUnit = null;
		m_Uid = 0;
		m_FinishCallback = null;
		m_WorldEntity = null;
	}

	private bool OnPlayAnim(string name)
	{
		if (m_WorldEntity == null || !m_WorldEntity.IsValid())
		{
			return false;
		}
		GameObject gameObject = (m_WorldEntity.entity as WorldEntity).model.gameObject;
		if (!gameObject)
		{
			return false;
		}
		Animator animator = gameObject.GetComponent<Animator>();
		if (!animator)
		{
			animator = gameObject.GetComponentInChildren<Animator>(includeInactive: true);
		}
		if (!animator)
		{
			return false;
		}
		animator.CrossFade(name, 0f);
		return true;
	}

	private bool PlayVoice()
	{
		EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceTreasureGet);
		return true;
	}

	private bool SetGameObjectActive(string name, bool active)
	{
		Transform transform = (m_WorldEntity.entity as WorldEntity).model.Get(name);
		if (!transform)
		{
			return false;
		}
		transform.gameObject.SetActive(active);
		return true;
	}

	private bool PlayEffect(string name, float time)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		Vector3 pos = m_WorldEntity.entity.data.transform.rotation * Vector3.zero;
		MediaPackUtility.MediaPackPlay(name, m_WorldEntity, time, EEffectBindType.World, "", pos);
		return true;
	}

	private bool PlayDissolve()
	{
		RenderersEffectComponent renderersEffectComponent = m_WorldUnit.GetComponent<RenderersEffectComponent>();
		if (renderersEffectComponent == null)
		{
			renderersEffectComponent = m_WorldUnit.AddComponent<RenderersEffectComponent>();
		}
		renderersEffectComponent.PlayDissolve(0.8f, isShow: false, 0f, ShowCallback, out var _);
		return true;
	}

	private void ShowCallback(bool isFinish)
	{
		m_ExecuteStatus = ExecuteStatus.End;
		OnStop(isForce: true);
	}
}
