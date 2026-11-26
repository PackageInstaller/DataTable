using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.CommonAction;

public class CommonActionExecutor
{
	private ICommonBlackBoard m_CommonBlackBoard;

	private List<ICommonAction> m_CommonActionList;

	private bool m_IsRunning;

	private int m_RunningIndex;

	private bool m_IsParentBlackBoard;

	public void Init(List<ICommonActionData> data, ICommonBlackBoard blackBoard = null)
	{
		if (data == null)
		{
			return;
		}
		if (blackBoard != null)
		{
			m_IsParentBlackBoard = true;
			m_CommonBlackBoard = blackBoard;
		}
		else if (m_CommonBlackBoard == null)
		{
			m_CommonBlackBoard = ClassManager.Get<CommonBlackBoard>();
		}
		m_CommonActionList = AzurCollectionPool<List<ICommonAction>, ICommonAction>.Get();
		for (int i = 0; i < data.Count; i++)
		{
			if (AzurWorld.CommonActionFactory.CreateAction(data.get_Item(i), out var action, m_CommonBlackBoard))
			{
				m_CommonActionList.Add(action);
			}
		}
		m_RunningIndex = 0;
	}

	public void Init(List<CommonActionDataBase> data, ICommonBlackBoard blackBoard = null)
	{
		if (data == null)
		{
			return;
		}
		if (blackBoard != null)
		{
			m_IsParentBlackBoard = true;
			m_CommonBlackBoard = blackBoard;
		}
		else if (m_CommonBlackBoard == null)
		{
			m_CommonBlackBoard = ClassManager.Get<CommonBlackBoard>();
		}
		m_CommonActionList = AzurCollectionPool<List<ICommonAction>, ICommonAction>.Get();
		for (int i = 0; i < data.Count; i++)
		{
			if (AzurWorld.CommonActionFactory.CreateAction(data.get_Item(i), out var action, m_CommonBlackBoard))
			{
				m_CommonActionList.Add(action);
			}
		}
		m_RunningIndex = 0;
	}

	public void Init(ICommonActionData data, ICommonBlackBoard blackBoard = null)
	{
		if (data != null)
		{
			if (blackBoard != null)
			{
				m_IsParentBlackBoard = true;
				m_CommonBlackBoard = blackBoard;
			}
			else if (m_CommonBlackBoard == null)
			{
				m_CommonBlackBoard = ClassManager.Get<CommonBlackBoard>();
			}
			if (m_CommonActionList == null)
			{
				m_CommonActionList = AzurCollectionPool<List<ICommonAction>, ICommonAction>.Get();
			}
			if (AzurWorld.CommonActionFactory.CreateAction(data, out var action, m_CommonBlackBoard))
			{
				m_CommonActionList.Add(action);
				m_RunningIndex = 0;
			}
		}
	}

	public void SetBlackBoard<T>(string name, T value)
	{
		if (m_CommonBlackBoard == null)
		{
			m_CommonBlackBoard = ClassManager.Get<CommonBlackBoard>();
		}
		m_CommonBlackBoard.SetValue(name, value);
	}

	public bool GetBlackBoard<T>(string name, out T value)
	{
		if (m_CommonBlackBoard == null)
		{
			value = default;
			return false;
		}
		return m_CommonBlackBoard.GetValue<T>(name, out value);
	}

	public void SetBlackBoardValues(params (string name, object value)[] values)
	{
		if (m_CommonBlackBoard == null)
		{
			m_CommonBlackBoard = ClassManager.Get<CommonBlackBoard>();
		}
		for (int i = 0; i < values.Length; i++)
		{
			var (name, obj) = values[i];
			if (obj != null)
			{
				SetBlackBoardByType(name, obj);
			}
		}
	}

	private void SetBlackBoardByType(string name, object value)
	{
		Type type = value.GetType();
		typeof(ICommonBlackBoard).GetMethod("SetValue").MakeGenericMethod(type).Invoke(m_CommonBlackBoard, new object[2] { name, value });
	}

	public void SetBlackBoardInstance(ICommonBlackBoard blackBoard)
	{
		if (blackBoard != null)
		{
			m_CommonBlackBoard = blackBoard;
		}
	}

	public ICommonBlackBoard GetBlackBoardInstance()
	{
		return m_CommonBlackBoard;
	}

	public void Preload()
	{
		foreach (ICommonAction commonAction in m_CommonActionList)
		{
			if (commonAction != null && commonAction.IsInInitializedState())
			{
				commonAction.Preload();
			}
		}
	}

	public void Start()
	{
		StartExecution();
		Play();
	}

	public void StartExecution()
	{
		m_RunningIndex = 0;
		ICommonAction currentAction = GetCurrentAction();
		if (currentAction != null && currentAction.IsInInitializedState())
		{
			currentAction.Execute();
		}
	}

	public void Play()
	{
		if (m_CommonActionList != null)
		{
			RefreshState();
		}
	}

	public void Update(float deltaTime)
	{
		if (m_CommonActionList != null && m_RunningIndex < m_CommonActionList.Count)
		{
			ICommonAction currentAction = GetCurrentAction();
			if (currentAction.IsRunning())
			{
				currentAction.Update(deltaTime);
			}
			RefreshState();
		}
	}

	private void RefreshState()
	{
		ICommonAction currentAction = GetCurrentAction();
		while (currentAction.IsFinished())
		{
			if (currentAction.NeedFailOuter())
			{
				currentAction.Stop();
				break;
			}
			currentAction.Stop();
			m_RunningIndex++;
			currentAction = GetCurrentAction();
			if (currentAction == null)
			{
				break;
			}
			if (currentAction.IsInInitializedState())
			{
				currentAction.Execute();
			}
		}
		m_IsRunning = CheckIsRunning();
	}

	private ICommonAction GetCurrentAction()
	{
		if (m_RunningIndex < 0 || m_RunningIndex >= m_CommonActionList.Count)
		{
			return null;
		}
		return m_CommonActionList.get_Item(m_RunningIndex);
	}

	private bool CheckIsEndByIndex(int index)
	{
		return m_CommonActionList.get_Item(index).IsFinished();
	}

	private bool CheckIsRunning()
	{
		if (m_CommonActionList == null)
		{
			return false;
		}
		for (int i = 0; i < m_CommonActionList.Count; i++)
		{
			if (m_CommonActionList.get_Item(i).IsRunning())
			{
				return true;
			}
		}
		return false;
	}

	public void Stop()
	{
		m_IsRunning = false;
		if (m_CommonActionList != null)
		{
			for (int i = 0; i < m_CommonActionList.Count; i++)
			{
				m_CommonActionList.get_Item(i).Stop();
				AzurWorld.CommonActionFactory.Free(m_CommonActionList.get_Item(i));
			}
			m_CommonActionList.Clear();
			AzurCollectionPool<List<ICommonAction>, ICommonAction>.Release(m_CommonActionList);
			m_CommonActionList = null;
			if (m_CommonBlackBoard != null && !m_IsParentBlackBoard)
			{
				ClassManager.Free(m_CommonBlackBoard);
				m_CommonBlackBoard = null;
			}
			m_RunningIndex = 0;
		}
	}

	public void Dispose()
	{
		m_IsRunning = false;
		if (m_CommonActionList != null)
		{
			for (int i = 0; i < m_CommonActionList.Count; i++)
			{
				m_CommonActionList.get_Item(i).Stop();
				ClassManager.Free(m_CommonActionList.get_Item(i));
			}
			m_CommonActionList.Clear();
			AzurCollectionPool<List<ICommonAction>, ICommonAction>.Release(m_CommonActionList);
			m_CommonActionList = null;
		}
		if (m_CommonBlackBoard != null && !m_IsParentBlackBoard)
		{
			ClassManager.Free(m_CommonBlackBoard);
			m_CommonBlackBoard = null;
		}
		m_RunningIndex = 0;
	}

	public bool IsRunning()
	{
		return m_IsRunning;
	}
}
