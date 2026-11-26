using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldElapse;

public abstract class ElapseSlotBase : IElapseSlot
{
	protected ETimePauseTypeFlag m_Flag;

	protected EWorldElapseState m_State;

	protected readonly Dictionary<EWorldElapseState, ETimePauseFlag> m_TimePauseFlag = new Dictionary<EWorldElapseState, ETimePauseFlag>
	{
		[EWorldElapseState.Pause] = ETimePauseFlag.All,
		[EWorldElapseState.Scale] = ETimePauseFlag.All
	};

	protected ElapseBox m_Box;

	protected TimeManager m_TimeManager;

	protected float m_Scale = 1f;

	protected float m_MemberScale = 1f;

	protected bool m_IsPaused;

	protected bool m_IsScale;

	protected WorldElapseManager m_ElapseMgr => AzurWorld.WorldElapseMgr;

	public void Create(ETimePauseTypeFlag flag)
	{
		m_State = EWorldElapseState.None;
		m_Flag = flag;
		OnCreate();
	}

	public void Init(ElapseBox box, TimeManager timeManager)
	{
		m_Box = box;
		m_TimeManager = timeManager;
	}

	public void Destroy()
	{
		m_State = EWorldElapseState.None;
		m_Flag = ETimePauseTypeFlag.None;
		m_Scale = 1f;
		m_Box = null;
		m_MemberScale = m_Scale;
		m_IsScale = false;
		m_IsPaused = false;
		m_TimeManager = null;
		OnDestroy();
	}

	public void Pause()
	{
		long num = (long)TimeUtility.NowMillisecond;
		m_IsPaused = true;
		ChangeSuspendState(EWorldElapseState.Pause);
		VarList varList = VarList.Get() < num < (int)m_State < GameTime.DeltaTime;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EPauseWorld, varList);
		OnPause();
	}

	public void Resume()
	{
		long num = (long)TimeUtility.NowMillisecond;
		m_IsPaused = false;
		ChangeSuspendState(m_IsScale ? EWorldElapseState.Scale : EWorldElapseState.Running);
		VarList varList = VarList.Get() < num < (int)m_State < GameTime.DeltaTime;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EResumeWorld, varList);
		OnResume();
	}

	public void InScale(float scale)
	{
		m_MemberScale = scale;
		m_Scale = scale;
		m_IsScale = true;
		ChangeSuspendState(EWorldElapseState.Scale);
		SendScaleEvent(scale, isScale: true);
		OnInScale();
	}

	public void OutScale(float scale = 1f)
	{
		m_Scale = scale;
		m_IsScale = false;
		ChangeSuspendState(m_IsPaused ? EWorldElapseState.Pause : EWorldElapseState.Running);
		SendScaleEvent(scale, isScale: false);
		OnOutScale();
	}

	public void InRemScale()
	{
		InScale(m_MemberScale);
	}

	public void RestoreDefault()
	{
		OnRestoreDefault();
		if (m_IsScale)
		{
			OutScale();
		}
		if (m_IsPaused)
		{
			Resume();
		}
	}

	public EWorldElapseState GetState()
	{
		return m_State;
	}

	public float GetScaleNumber()
	{
		return m_Scale;
	}

	public ETimePauseFlag GetTimeStateFlag(EWorldElapseState type = EWorldElapseState.Pause)
	{
		if (m_TimePauseFlag.ContainsKey(type))
		{
			return m_TimePauseFlag.get_Item(type);
		}
		return ETimePauseFlag.None;
	}

	protected abstract void OnCreate();

	protected abstract void OnDestroy();

	protected abstract void OnPause();

	protected abstract void OnResume();

	protected abstract void OnInScale();

	protected abstract void OnOutScale();

	protected abstract void OnRestoreDefault();

	private void ChangeSuspendState(EWorldElapseState state)
	{
		m_State = state;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EWorldElapseStateChange);
	}

	private void SendScaleEvent(float scale, bool isScale)
	{
		long num = (long)TimeUtility.NowMillisecond;
		VarList varList = VarList.Get() < num < (int)m_State < scale < GameTime.DeltaTime;
		m_ElapseMgr.Dispatch(WorldElapseEvent.EElapseScaleEvent, VarList.Get() < scale);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETimeScaleChange, varList);
	}
}
