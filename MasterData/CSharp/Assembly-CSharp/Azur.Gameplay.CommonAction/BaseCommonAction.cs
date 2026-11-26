using Lens.Framework;

namespace Azur.Gameplay.CommonAction;

public abstract class BaseCommonAction : ICommonAction, IClass
{
	protected ICommonActionData configData;

	protected ECommonActionStatus m_CurrentStatus;

	protected ICommonBlackBoard m_CommonBlackBoard;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Create(ICommonActionData data)
	{
		configData = data;
		if (configData == null)
		{
			m_CurrentStatus = ECommonActionStatus.Fail;
			return;
		}
		OnLoadConfig();
		OnCreate();
		m_CurrentStatus = ECommonActionStatus.Init;
	}

	public void Preload()
	{
		OnPreload();
	}

	protected T GetConfigData<T>() where T : CommonActionDataBase
	{
		if (configData is T result)
		{
			return result;
		}
		return null;
	}

	protected bool GetBlackBoardValue<T>(string name, out T value)
	{
		value = default;
		if (m_CommonBlackBoard == null)
		{
			return false;
		}
		return m_CommonBlackBoard.GetValue<T>(name, out value);
	}

	protected void SetBlackBoardValue<T>(string name, T value)
	{
		if (m_CommonBlackBoard != null)
		{
			m_CommonBlackBoard.SetValue(name, value);
		}
	}

	protected bool TryGetBlackBoardValue<T>(string name, out T value)
	{
		value = default;
		if (m_CommonBlackBoard == null)
		{
			return false;
		}
		return m_CommonBlackBoard.TryGetValue<T>(name, out value);
	}

	protected bool ContainsBlackBoardKey(string name)
	{
		if (m_CommonBlackBoard == null)
		{
			return false;
		}
		return m_CommonBlackBoard.ContainsKey(name);
	}

	protected bool ContainsBlackBoardKey<T>(string name)
	{
		if (m_CommonBlackBoard == null)
		{
			return false;
		}
		return m_CommonBlackBoard.ContainsKey<T>(name);
	}

	protected bool RemoveBlackBoardValue<T>(string name)
	{
		if (m_CommonBlackBoard == null)
		{
			return false;
		}
		return m_CommonBlackBoard.RemoveValue<T>(name);
	}

	protected ICommonBlackBoard GetBlackBoard()
	{
		return m_CommonBlackBoard;
	}

	public void SetBlackBoard(ICommonBlackBoard blackBoard)
	{
		m_CommonBlackBoard = blackBoard;
	}

	protected virtual void OnCreate()
	{
	}

	protected virtual void OnPreload()
	{
	}

	protected virtual void OnLoadConfig()
	{
	}

	public void Execute()
	{
		OnExecute();
	}

	protected virtual void OnExecute()
	{
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
	}

	protected virtual void OnUpdate(float deltaTime)
	{
	}

	public ECommonActionStatus GetStatus()
	{
		return m_CurrentStatus;
	}

	public bool IsInInitializedState()
	{
		return m_CurrentStatus == ECommonActionStatus.Init;
	}

	public bool IsRunning()
	{
		return m_CurrentStatus == ECommonActionStatus.Running;
	}

	public bool IsFinished()
	{
		if (m_CurrentStatus != ECommonActionStatus.Success && m_CurrentStatus != ECommonActionStatus.Fail)
		{
			return m_CurrentStatus == ECommonActionStatus.End;
		}
		return true;
	}

	public bool IsSucceeded()
	{
		return m_CurrentStatus == ECommonActionStatus.Success;
	}

	public bool IsFailed()
	{
		return m_CurrentStatus == ECommonActionStatus.Fail;
	}

	public void Stop()
	{
		m_CurrentStatus = ECommonActionStatus.Init;
		OnStop();
	}

	protected virtual void OnStop()
	{
	}

	protected virtual void OnDispose()
	{
		m_CurrentStatus = ECommonActionStatus.None;
		configData = null;
		m_CommonBlackBoard = null;
	}

	protected void SetStatus(ECommonActionStatus status)
	{
		m_CurrentStatus = status;
	}

	public void OnReset()
	{
		Stop();
		OnDispose();
	}

	public virtual bool NeedFailOuter()
	{
		return false;
	}

	protected bool CheckSubActionNeedFailOuterHelper(ICommonAction subAction)
	{
		if (subAction == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return true;
		}
		if (subAction.NeedFailOuter())
		{
			SetStatus(ECommonActionStatus.Fail);
			return true;
		}
		return false;
	}
}
