using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public abstract class GameModeSystemBase
{
	protected World _world;

	protected BaseGameFace _gameFace;

	protected SystemGroup _shareSystemGroup = new SystemGroup();

	protected Dictionary<EGameMatchPhase, SystemGroup> _matchPhaseSystemGroups = new Dictionary<EGameMatchPhase, SystemGroup>();

	protected MatchPhaseBaseComponent _matchPhaseComp;

	private bool mIsOnInited;

	public bool IsOnInited
	{
		get
		{
			return mIsOnInited;
		}
		set
		{
			mIsOnInited = value;
		}
	}

	public void initialization(World world, BaseGameFace gameFace)
	{
		_world = world;
		_gameFace = gameFace;
	}

	protected void AddMatchPhaseSystem(SystemBase system, EGameMatchPhase phase = EGameMatchPhase.kInvaidMathPhase)
	{
		if (phase == EGameMatchPhase.kInvaidMathPhase)
		{
			_shareSystemGroup.Add(system);
			return;
		}
		if (!_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value = new SystemGroup();
			if (_world != null)
			{
				value.SetWorld(_world);
			}
			_matchPhaseSystemGroups.Add(phase, value);
		}
		value.Add(system);
	}

	public void SetMatchPhaseSystemEnable<T>(bool value, EGameMatchPhase phase = EGameMatchPhase.kInvaidMathPhase) where T : SystemBase
	{
		if (phase == EGameMatchPhase.kInvaidMathPhase)
		{
			SystemUtil.SetSystemEnable<T>(_shareSystemGroup, value);
			{
				foreach (SystemGroup value3 in _matchPhaseSystemGroups.Values)
				{
					SystemUtil.SetSystemEnable<T>(value3, value);
				}
				return;
			}
		}
		SystemGroup value2 = null;
		if (_matchPhaseSystemGroups.TryGetValue(phase, out value2))
		{
			SystemUtil.SetSystemEnable<T>(value2, value);
		}
	}

	private void RegisterMatchPhaseSystems()
	{
		if (_world.IsRunningClient())
		{
			OnRegisterClientShareSystemsCommon();
		}
		else
		{
			OnRegisterServerShareSystemsCommon();
		}
		OnRegisterMatchPhaseSystems();
	}

	private void OnRegisterMatchPhaseSystems()
	{
		AddMatchPhaseSystem(new BuffManagerSystem());
		AddMatchPhaseSystem(new PassiveSkillManagerSystem());
	}

	protected virtual void OnRegisterClientShareSystemsCommon()
	{
		AddMatchPhaseSystem(new LeaveMatchSendOperationInfoSystem(), EGameMatchPhase.kMatchPhaseGameShutdown);
	}

	protected virtual void OnRegisterServerShareSystemsCommon()
	{
	}

	public virtual void OnMatchPhaseChanged(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		if (_world.IsRunningClient())
		{
			LeaveMatchPhase(oldValue);
			EnterMatchPhase(newValue);
		}
	}

	public virtual void SetMatchPhase(EGameMatchPhase oldValue, EGameMatchPhase newValue)
	{
		if (_world.IsRunningDedicatedServer())
		{
			_matchPhaseComp.LastMatchPhase = newValue;
			_matchPhaseComp.CurrentMatchPhase = newValue;
			LeaveMatchPhase(oldValue);
			EnterMatchPhase(newValue);
		}
	}

	public void PostExecute()
	{
		PostExecuteMatchPhase(_matchPhaseComp.CurrentMatchPhase);
		OnPostExecute();
	}

	protected virtual void OnPostExecute()
	{
	}

	public void PreExecute()
	{
		PreExecuteMatchPhase(_matchPhaseComp.CurrentMatchPhase);
		OnPreExecute();
	}

	protected virtual void OnPreExecute()
	{
	}

	public void MonoUpdate(float deltaTime)
	{
		OnMonoUpdate(deltaTime);
	}

	protected virtual void OnMonoUpdate(float deltaTime)
	{
		MonoUpdateMatchPhase(_matchPhaseComp.CurrentMatchPhase, deltaTime);
	}

	public void Execute()
	{
		OnExecute();
	}

	protected virtual void OnExecute()
	{
		if (IsOnInited)
		{
			ExecuteMatchPhase(_matchPhaseComp.CurrentMatchPhase);
		}
	}

	protected void ExecuteMatchPhase(EGameMatchPhase phase)
	{
		if (IsOnInited)
		{
			_shareSystemGroup.Execute();
			if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
			{
				value.Execute();
			}
		}
	}

	private void MonoUpdateMatchPhase(EGameMatchPhase phase, float deltaTime)
	{
		_shareSystemGroup.MonoUpdate(deltaTime);
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.MonoUpdate(deltaTime);
		}
	}

	protected void PreExecuteMatchPhase(EGameMatchPhase phase)
	{
		_shareSystemGroup.PreExecute();
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.PreExecute();
		}
	}

	protected void PostExecuteMatchPhase(EGameMatchPhase phase)
	{
		_shareSystemGroup.PostExecute();
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.PostExecute();
		}
	}

	protected void EnterMatchPhase(EGameMatchPhase phase)
	{
		_world.GetSingletonComponent<GameStateComponent>().EnterMatchPhaseFrameHistory[phase] = _world.CommandFrame;
		_world.GetSingletonEntity().ModifyComponent<GameStateComponent, Singleton>(1);
		_shareSystemGroup.EnterState();
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.DeactivateReactiveSystems();
			value.ActivateReactiveSystems();
			value.EnterState();
		}
	}

	protected void LeaveMatchPhase(EGameMatchPhase phase)
	{
		_shareSystemGroup.LeaveState();
		if (_matchPhaseSystemGroups.TryGetValue(phase, out SystemGroup value))
		{
			value.DeactivateReactiveSystems();
			value.LeaveState();
		}
	}
}
