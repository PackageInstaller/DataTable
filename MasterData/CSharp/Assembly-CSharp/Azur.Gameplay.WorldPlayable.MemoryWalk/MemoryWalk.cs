using System;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable.MemoryWalk;

public class MemoryWalk : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private PlayableUnit m_PlayableUnit;

	private MemoryWalkCfgData m_InitData;

	private PlayableObjectBase m_StartObj;

	private PlayableObjectBase m_EndObj;

	public EMemoryWalkState CurState { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public bool isUnique => false;

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void Init(MemoryWalkCfgData initData)
	{
		if (m_PlayableUnit?.node == null)
		{
			MJLog.LogError("【回忆步行】初始化失败,所属玩法unit node还未创建", ELogModule.Playable);
			return;
		}
		m_InitData = initData;
		SetState(EMemoryWalkState.Idle);
		InitStartObj(m_PlayableUnit);
		InitEndObj(m_PlayableUnit);
		m_InitData?.onInit?.Invoke();
	}

	public void Start()
	{
		if (CurState == EMemoryWalkState.Idle)
		{
			MoveToStart();
			SetState(EMemoryWalkState.Start);
			m_OnStartEvent?.Invoke(this);
			m_InitData?.onStart?.Invoke();
		}
	}

	private void UpdateCheckFinish()
	{
		if (CurState != EMemoryWalkState.Start)
		{
			return;
		}
		Transform playObjTransform = GetPlayObjTransform(m_EndObj);
		if (!playObjTransform)
		{
			return;
		}
		Vector3 position = playObjTransform.position;
		Entity entity = EntityManager.ControllingEntity.entity;
		if (entity is AliveEntity)
		{
			Vector3 position2 = entity.data.GetPosition();
			if ((position - position2).sqrMagnitude < m_InitData.endRangeSqr)
			{
				Finish();
			}
		}
	}

	private void MoveToStart()
	{
		Transform playObjTransform = GetPlayObjTransform(m_StartObj);
		if ((bool)playObjTransform)
		{
			Vector3 position = playObjTransform.position;
			if (EntityManager.ControllingEntity.entity is AliveEntity aliveEntity)
			{
				aliveEntity.characterMovement.SetPosition(position);
			}
		}
		else
		{
			MJLog.LogError("【回忆步行】移动到起始点 找不到起点对象transform", ELogModule.Playable);
		}
	}

	private Transform GetPlayObjTransform(PlayableObjectBase playableObjectBase)
	{
		if (playableObjectBase.TryGetWorldEntity(out var entityHandle))
		{
			Transform transform = entityHandle?.entity?.transform?.GetRawTransform();
			if ((bool)transform)
			{
				return transform;
			}
		}
		return null;
	}

	public void Stop()
	{
		if (CurState == EMemoryWalkState.Start)
		{
			SetState(EMemoryWalkState.None);
			m_OnStopEvent?.Invoke(this, arg2: false);
			m_InitData?.onStop?.Invoke();
		}
	}

	public void Finish()
	{
		if (CurState == EMemoryWalkState.Start)
		{
			SetState(EMemoryWalkState.Finished);
			m_InitData?.onFinish?.Invoke();
		}
	}

	private void SetState(EMemoryWalkState nextState)
	{
		if (nextState != CurState)
		{
			CurState = nextState;
		}
	}

	private void ResetAll()
	{
		SetState(EMemoryWalkState.None);
	}

	private void InitStartObj(PlayableUnit unit)
	{
		string tagStart = m_InitData.tagStart;
		unit.TryGetFirstPlayableObject(tagStart, out m_StartObj);
		if (m_StartObj == null)
		{
			MJLog.LogError("【回忆步行】初始化找不到起点,请检查配置,tag:{0}", tagStart, ELogModule.Playable);
		}
	}

	private void InitEndObj(PlayableUnit unit)
	{
		string tagEnd = m_InitData.tagEnd;
		unit.TryGetFirstPlayableObject(tagEnd, out m_EndObj);
		if (m_EndObj == null)
		{
			MJLog.LogError("【回忆步行】初始化找不到终点,请检查配置,tag:{0}", tagEnd, ELogModule.Playable);
		}
	}

	public void OnReset()
	{
		ResetAll();
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		Start();
	}

	public void OnPlayableStop()
	{
		Stop();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void OnUpdate(float deltaTime)
	{
		UpdateCheckFinish();
	}

	public void OnWorldUpdate(float deltaTime)
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}
}
