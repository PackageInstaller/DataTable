using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.PreDownload;

public class StatePreDownloadMachine
{
	private Dictionary<EStateType, StatePreDownloadBase> m_states;

	private StatePreDownloadBase curState;

	public PreDownloadData _preDownloadData;

	public EStateType prevStateType { get; private set; }

	public EStateType curStateType { get; private set; }

	public StatePreDownloadMachine()
	{
		m_states = new Dictionary<EStateType, StatePreDownloadBase>();
	}

	public void AddState<T>(EStateType type) where T : StatePreDownloadBase, new()
	{
		if (!m_states.ContainsKey(type))
		{
			m_states.Add(type, new T());
		}
		m_states.get_Item(type).OnCreate(this);
	}

	public void ChangeState(EStateType type)
	{
		if (type != curStateType && m_states.TryGetValue(type, out var value))
		{
			curState?.OnExit();
			prevStateType = curStateType;
			curStateType = type;
			curState = value;
			curState.OnEnter();
		}
	}

	public void Destroy()
	{
		curState?.OnExit();
		curState = null;
		m_states.Clear();
		_preDownloadData = null;
	}

	public void RequestEnd()
	{
		if (!m_states.ContainsKey(EStateType.PreDownloadEnd))
		{
			MJLog.LogError("结束状态未空");
		}
		else
		{
			ChangeState(EStateType.PreDownloadEnd);
		}
	}

	public void SetPreDownloadValue(PreDownloadData data)
	{
		_preDownloadData = data;
	}
}
