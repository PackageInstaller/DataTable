using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.FunctionJump;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableFunctionJumpComponent : PlayableUnitComponent
{
	private int m_FuncJumpId;

	private static List<int> m_OpenedPlayableIds = new List<int>();

	private OnTimer m_OnRefocusTimeUp;

	private int m_RefocusTimerId;

	public event Action<int> PlayableReFocusEvent;

	protected override void OnCreate()
	{
		m_OnRefocusTimeUp = OnRefocusTimeUp;
	}

	protected override void OnDispose()
	{
		CloseFunctionJump();
		RemoveOpenedPlayableId();
	}

	public override void OnPlayableStart()
	{
		if (m_FuncJumpId != 0)
		{
			MJLog.LogError("玩法开始时发现互斥handler id不为0,id:{0},playableId:{1}", m_FuncJumpId, playableUnit.id, ELogModule.Playable);
			CloseFunctionJump();
		}
		OpenFunctionJump();
	}

	public override void OnPlayableStop()
	{
		CloseFunctionJump();
	}

	private void OpenFunctionJump()
	{
		int functionMutexId = GetFunctionMutexId();
		if (functionMutexId != 0)
		{
			if (!FunctionJumpManager.Instance.Open(functionMutexId, OnJumpFunctionActionConfigure, null, shouldPreemptOpt: true))
			{
				MJLog.LogError("打开功能互斥handler失败,可能是前后端时序引起,互斥id:{0},playableId:{1}", functionMutexId, playableUnit.id, ELogModule.Playable);
			}
			else
			{
				AddOpenedPlayableId();
			}
		}
	}

	private void CloseFunctionJump()
	{
		if (m_FuncJumpId != 0)
		{
			FunctionJumpManager.Instance.CloseBySid(m_FuncJumpId);
			m_FuncJumpId = 0;
			RemoveOpenedPlayableId();
			RefocusPrePlayable();
		}
	}

	private int GetFunctionMutexId()
	{
		if (playableUnit == null || playableUnit.playableTypeConfig == null)
		{
			return 0;
		}
		return playableUnit.playableTypeConfig.functionMutexId;
	}

	private void OnJumpFunctionActionConfigure(FunctionJumpAction action)
	{
		if (m_FuncJumpId != 0)
		{
			MJLog.LogError("玩法开始时发现互斥handler id不为0,id:{0},playableId:{1}", m_FuncJumpId, playableUnit.id, ELogModule.Playable);
			CloseFunctionJump();
		}
		m_FuncJumpId = action.sId;
		action.OnInterrupted = OnInterruptedByJumpFunction;
	}

	private void OnInterruptedByJumpFunction()
	{
		if (playableUnit.isRunning)
		{
			PlayableUnitHelper.ResetPlayableUnit(playableUnit);
		}
	}

	private void AddOpenedPlayableId()
	{
		int num = playableUnit?.id ?? 0;
		if (num > 0)
		{
			int num2 = m_OpenedPlayableIds.IndexOf(num);
			if (num2 >= 0)
			{
				m_OpenedPlayableIds.RemoveAt(num2);
			}
			m_OpenedPlayableIds.Add(num);
		}
	}

	private void RemoveOpenedPlayableId()
	{
		int num = playableUnit?.id ?? 0;
		if (num > 0)
		{
			int num2 = m_OpenedPlayableIds.IndexOf(num);
			if (num2 >= 0)
			{
				m_OpenedPlayableIds.RemoveAt(num2);
			}
		}
	}

	private void RefocusPrePlayable()
	{
		if (m_OpenedPlayableIds.Count > 0)
		{
			List<int> openedPlayableIds = m_OpenedPlayableIds;
			int id = openedPlayableIds.get_Item(openedPlayableIds.Count - 1);
			AzurWorld.PlayableUnitMgr.GetUnit(id)?.GetComponent<PlayableFunctionJumpComponent>()?.WaitAndRefocus();
		}
	}

	internal void WaitAndRefocus()
	{
		if (playableUnit != null && playableUnit.isRunning)
		{
			if (m_RefocusTimerId > 0)
			{
				AzurWorld.Instance.worldTimer.Stop(m_RefocusTimerId);
			}
			m_RefocusTimerId = AzurWorld.Instance.worldTimer.Once(m_OnRefocusTimeUp, 0.1f);
		}
	}

	private void OnRefocusTimeUp(float deltaTime)
	{
		int num = playableUnit?.id ?? 0;
		if (num > 0)
		{
			PlayableReFocusEvent?.Invoke(num);
		}
	}
}
