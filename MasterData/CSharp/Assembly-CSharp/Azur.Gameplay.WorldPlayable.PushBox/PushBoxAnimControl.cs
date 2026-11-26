using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World;

namespace Azur.Gameplay.WorldPlayable.PushBox;

public class PushBoxAnimControl
{
	private class CallbackWrapper
	{
		private readonly int m_ObjectIndex;

		private readonly EPbObjectType m_ObjectType;

		private readonly PushBoxAnimControl m_Owner;

		public CallbackWrapper(int objectIndex, EPbObjectType objectType, PushBoxAnimControl owner)
		{
			m_ObjectIndex = objectIndex;
			m_ObjectType = objectType;
			m_Owner = owner;
		}

		public void OnPlayEnd(string controllerName, string stateName)
		{
			m_Owner.OnVirtualStatePlaybackEnded(m_ObjectIndex, m_ObjectType, stateName);
		}

		public void OnPlayCancel(string controllerName, string stateName)
		{
			m_Owner.OnVirtualStatePlaybackEnded(m_ObjectIndex, m_ObjectType, stateName);
		}
	}

	private struct StateTransition<T>(T current, T next)
	{
		public readonly T currentState = current;

		public readonly T nextState = next;
	}

	private readonly List<WorldUnitVirtualStateComponent> m_PoBoxAnim = new List<WorldUnitVirtualStateComponent>();

	private readonly List<WorldUnitVirtualStateComponent> m_PoObstacleAnim = new List<WorldUnitVirtualStateComponent>();

	private readonly List<WorldUnitVirtualStateComponent> m_PoDestinationAnim = new List<WorldUnitVirtualStateComponent>();

	private PushBoxStateData m_StateData;

	private EBoxAnimState[] m_BoxCurrentStates;

	private EObstacleAnimState[] m_ObstacleCurrentStates;

	private StateTransition<EBoxAnimState>[] m_BoxTransitionTable;

	public Action<int, EPbObjectType, int> onAnimPlaybackEnded;

	public void Init(List<PlayableObjectBase> box, List<PlayableObjectBase> obstacle, List<PlayableObjectBase> destination, PushBoxStateData stateData)
	{
		foreach (PlayableObjectBase item in box)
		{
			ProcessObjectComponent(item, EPbObjectType.Box);
		}
		foreach (PlayableObjectBase item2 in obstacle)
		{
			ProcessObjectComponent(item2, EPbObjectType.Obstacle);
		}
		foreach (PlayableObjectBase item3 in destination)
		{
			ProcessObjectComponent(item3, EPbObjectType.Destination);
		}
		m_StateData = stateData;
		m_BoxCurrentStates = new EBoxAnimState[m_PoBoxAnim?.Count ?? 0];
		m_ObstacleCurrentStates = new EObstacleAnimState[m_PoObstacleAnim?.Count ?? 0];
		InitAutoSwitchMaps();
		InitBoxStateCb();
		InitObstacleStateCb();
		InitDestinationStateCb();
	}

	private void ProcessObjectComponent(PlayableObjectBase playableObjectBase, EPbObjectType objectType)
	{
		WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = GetWorldUnitVirtualStateComponent(playableObjectBase);
		switch (objectType)
		{
		case EPbObjectType.Box:
			if (worldUnitVirtualStateComponent != null)
			{
				m_PoBoxAnim.Add(worldUnitVirtualStateComponent);
			}
			else
			{
				MJLog.LogError("【推箱子】箱子找不到虚拟状态组件,子对象id:{0}", playableObjectBase.id, ELogModule.Playable);
			}
			break;
		case EPbObjectType.Obstacle:
			if (worldUnitVirtualStateComponent != null)
			{
				m_PoObstacleAnim.Add(worldUnitVirtualStateComponent);
			}
			else
			{
				MJLog.LogError("【推箱子】按压板找不到虚拟状态组件,子对象id:{0}", playableObjectBase.id, ELogModule.Playable);
			}
			break;
		case EPbObjectType.Destination:
			if (worldUnitVirtualStateComponent != null)
			{
				m_PoDestinationAnim.Add(worldUnitVirtualStateComponent);
			}
			else
			{
				MJLog.LogError("【推箱子】终点找不到虚拟状态组件,子对象id:{0}", playableObjectBase.id, ELogModule.Playable);
			}
			break;
		}
	}

	private WorldUnitVirtualStateComponent GetWorldUnitVirtualStateComponent(PlayableObjectBase playableObjectBase)
	{
		if (playableObjectBase is PlayableObjectSpawner { sealedUnit: WorldUnit sealedUnit })
		{
			return sealedUnit.GetComponent<WorldUnitVirtualStateComponent>();
		}
		MJLog.LogError("【推箱子】 找不到的玩法子对象的WorldUnit,请检查配置,子对象id:{1}", playableObjectBase.id, ELogModule.Playable);
		return null;
	}

	private void InitAutoSwitchMaps()
	{
		int length = Enum.GetValues(typeof(EBoxAnimState)).Length;
		m_BoxTransitionTable = new StateTransition<EBoxAnimState>[length];
		for (int i = 0; i < length; i++)
		{
			m_BoxTransitionTable[i] = new StateTransition<EBoxAnimState>((EBoxAnimState)i, EBoxAnimState.None);
		}
		SetBoxTransition(EBoxAnimState.Rise, EBoxAnimState.Float);
		SetBoxTransition(EBoxAnimState.Stop, EBoxAnimState.Float);
		SetBoxTransition(EBoxAnimState.Hit, EBoxAnimState.Float);
	}

	private void SetBoxTransition(EBoxAnimState current, EBoxAnimState next)
	{
		if (current >= EBoxAnimState.None && (int)current < m_BoxTransitionTable.Length)
		{
			m_BoxTransitionTable[(int)current] = new StateTransition<EBoxAnimState>(current, next);
		}
	}

	public void ResetAll()
	{
		for (int i = 0; i < m_PoBoxAnim.Count; i++)
		{
			PlayBoxAnim(i, EBoxAnimState.None);
		}
		for (int j = 0; j < m_PoDestinationAnim.Count; j++)
		{
			PlayDestinationAnim(j, EDestinationAnimState.None);
		}
		m_PoBoxAnim.Clear();
		m_PoObstacleAnim.Clear();
		m_PoDestinationAnim.Clear();
	}

	public void PlayBoxAnim(int boxIndex, EBoxAnimState state)
	{
		SetBoxAnimState(boxIndex, m_StateData.GetStateName(state), state);
	}

	private void SetBoxAnimState(int boxIndex, string stateName, EBoxAnimState animState)
	{
		if (boxIndex >= 0 && boxIndex < m_PoBoxAnim.Count)
		{
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = m_PoBoxAnim.get_Item(boxIndex);
			if (worldUnitVirtualStateComponent != null)
			{
				worldUnitVirtualStateComponent.SetVirtualState(stateName, forcePlay: true);
				m_BoxCurrentStates[boxIndex] = animState;
			}
			else
			{
				MJLog.LogError("【推箱子动画】箱子 {0} 未配置虚拟状态控制器", boxIndex, ELogModule.Playable);
			}
		}
	}

	public void PlayObstacleAnim(int obstacleIndex, EObstacleAnimState state)
	{
		SetObstacleAnimState(obstacleIndex, m_StateData.GetStateName(state), state);
	}

	private void SetObstacleAnimState(int obstacleIndex, string stateName, EObstacleAnimState animState)
	{
		if (obstacleIndex >= 0 && obstacleIndex < m_PoObstacleAnim.Count)
		{
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = m_PoObstacleAnim.get_Item(obstacleIndex);
			if (worldUnitVirtualStateComponent != null)
			{
				worldUnitVirtualStateComponent.SetVirtualState(stateName, forcePlay: true);
				m_ObstacleCurrentStates[obstacleIndex] = animState;
			}
			else
			{
				MJLog.LogError("【推箱子动画】按压板 {0} 未配置虚拟状态控制器", obstacleIndex, ELogModule.Playable);
			}
		}
	}

	public void PlayDestinationAnim(int destinationIndex, EDestinationAnimState state)
	{
		SetDestinationAnimState(destinationIndex, m_StateData.GetStateName(state));
	}

	private void SetDestinationAnimState(int destinationIndex, string stateName)
	{
		if (m_PoDestinationAnim != null && destinationIndex >= 0 && destinationIndex < m_PoDestinationAnim.Count)
		{
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = m_PoDestinationAnim.get_Item(destinationIndex);
			if (worldUnitVirtualStateComponent != null)
			{
				worldUnitVirtualStateComponent.SetVirtualState(stateName, forcePlay: true);
			}
			else
			{
				MJLog.LogError("【推箱子动画】终点 {0} 未配置虚拟状态控制器", destinationIndex, ELogModule.Playable);
			}
		}
	}

	private void InitBoxStateCb()
	{
		if (m_PoBoxAnim == null)
		{
			return;
		}
		for (int i = 0; i < m_PoBoxAnim.Count; i++)
		{
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = m_PoBoxAnim.get_Item(i);
			if (worldUnitVirtualStateComponent != null)
			{
				CallbackWrapper callbackWrapper = new CallbackWrapper(i, EPbObjectType.Box, this);
				worldUnitVirtualStateComponent.RegisterCallbacks(callbackWrapper.OnPlayEnd, callbackWrapper.OnPlayCancel);
			}
		}
	}

	private void InitObstacleStateCb()
	{
		if (m_PoObstacleAnim == null)
		{
			return;
		}
		for (int i = 0; i < m_PoObstacleAnim.Count; i++)
		{
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = m_PoObstacleAnim.get_Item(i);
			if (worldUnitVirtualStateComponent != null)
			{
				CallbackWrapper callbackWrapper = new CallbackWrapper(i, EPbObjectType.Obstacle, this);
				worldUnitVirtualStateComponent.RegisterCallbacks(callbackWrapper.OnPlayEnd, callbackWrapper.OnPlayCancel);
			}
		}
	}

	private void InitDestinationStateCb()
	{
		if (m_PoDestinationAnim == null)
		{
			return;
		}
		for (int i = 0; i < m_PoDestinationAnim.Count; i++)
		{
			WorldUnitVirtualStateComponent worldUnitVirtualStateComponent = m_PoDestinationAnim.get_Item(i);
			if (worldUnitVirtualStateComponent != null)
			{
				CallbackWrapper callbackWrapper = new CallbackWrapper(i, EPbObjectType.Destination, this);
				worldUnitVirtualStateComponent.RegisterCallbacks(callbackWrapper.OnPlayEnd, callbackWrapper.OnPlayCancel);
			}
		}
	}

	private void OnVirtualStatePlaybackEnded(int objectIndex, EPbObjectType objectType, string endedStateName)
	{
		switch (objectType)
		{
		case EPbObjectType.Box:
			TryAutoSwitchBox(objectIndex);
			break;
		case EPbObjectType.Obstacle:
		{
			EObstacleAnimState arg = m_ObstacleCurrentStates[objectIndex];
			onAnimPlaybackEnded?.Invoke(objectIndex, objectType, (int)arg);
			break;
		}
		}
	}

	private bool TryAutoSwitchBox(int boxIndex)
	{
		if (boxIndex < 0 || boxIndex >= m_BoxCurrentStates.Length)
		{
			return false;
		}
		int num = (int)m_BoxCurrentStates[boxIndex];
		if (num < 0 || num >= m_BoxTransitionTable.Length)
		{
			return false;
		}
		StateTransition<EBoxAnimState> stateTransition = m_BoxTransitionTable[num];
		if (stateTransition.nextState == EBoxAnimState.None)
		{
			return false;
		}
		PlayBoxAnim(boxIndex, stateTransition.nextState);
		return true;
	}
}
