using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class ConfigurableFSM : IReusableClass
{
	private Dictionary<int, CFSMCondition> _conditions = new Dictionary<int, CFSMCondition>();

	private Dictionary<int, BaseCFSMState> _states = new Dictionary<int, BaseCFSMState>();

	private BaseCFSMState entryState;

	public int currentStateId { get; protected set; }

	public BaseCFSMState currentState { get; protected set; }

	public bool isStarted => currentState != null;

	public bool isActive { get; protected set; }

	public int Count => _states.Count;

	public uint MaxStore => 50u;

	public ICFSMEntity entity { get; private set; }

	public CFSMData data { get; private set; }

	public HashSet<string> triggerData { get; private set; } = new HashSet<string>();

	public void Init(CFSMConfig config, ICFSMEntity entity)
	{
		this.entity = entity;
		foreach (CFSMConditionCfg condition in config.conditions)
		{
			CFSMCondition cFSMCondition = ClassPool.Get<CFSMCondition>();
			cFSMCondition.Init(this, config.name, condition);
			if (_conditions.ContainsKey(cFSMCondition.id))
			{
				LogGame.LogError("重复添加条件:" + cFSMCondition.id);
				ClassPool.Put(cFSMCondition);
			}
			else
			{
				_conditions.Add(cFSMCondition.id, cFSMCondition);
			}
		}
		for (int i = 0; i < config.states.Count; i++)
		{
			CFSMStateCfg cFSMStateCfg = config.states.get_Item(i);
			BaseCFSMState baseCFSMState = Singleton<CFStateMachineManager>.Instance.blackboard.CreateState(config.name, cFSMStateCfg.name);
			baseCFSMState.Init(this, cFSMStateCfg);
			if (_states.ContainsKey(baseCFSMState.id))
			{
				LogGame.LogError("重复添加状态:" + baseCFSMState.id);
				continue;
			}
			_states.Add(baseCFSMState.id, baseCFSMState);
			if (i == 0)
			{
				entryState = baseCFSMState;
			}
		}
	}

	public void Start()
	{
		if (entryState == null)
		{
			LogGame.LogError("找不到初始状态。");
		}
		else if (currentState == null)
		{
			isActive = true;
			ChangeState(entryState.id);
		}
	}

	public void Restart()
	{
		if (isActive)
		{
			data?.Clear();
			triggerData.Clear();
			ChangeState(entryState.id);
		}
	}

	public BaseCFSMState GetState(int id)
	{
		if (_states.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public CFSMCondition GetCondition(int id)
	{
		if (_conditions.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public void Stop()
	{
		if (currentState != null)
		{
			currentState.active = false;
			currentState.OnExit();
			currentStateId = 0;
			currentState = null;
			isActive = false;
		}
	}

	public void ChangeState(int stateId)
	{
		if (!isActive)
		{
			LogGame.LogError("[FSMSystem|ChangeState] fsm not start or not active");
		}
		else
		{
			if (stateId == currentStateId)
			{
				return;
			}
			if (!_states.TryGetValue(stateId, out var value))
			{
				LogGame.LogError("找不到状态：" + stateId);
				return;
			}
			BaseCFSMState baseCFSMState = currentState;
			if (baseCFSMState != null)
			{
				baseCFSMState.active = false;
				baseCFSMState.OnExit();
			}
			triggerData.Clear();
			currentState = value;
			currentStateId = stateId;
			currentState.active = true;
			currentState.OnEnter(baseCFSMState?.id ?? (-1));
		}
	}

	public virtual void Update(float deltaTime)
	{
		if (isActive && entity.isFsmAvailable)
		{
			currentState?.Update(deltaTime);
		}
	}

	public virtual bool TryGetState<T>(int stateId, out T result) where T : BaseCFSMState
	{
		if (_states.TryGetValue(stateId, out var value))
		{
			result = value as T;
			return result != null;
		}
		result = null;
		return false;
	}

	public void SetData(CFSMData data)
	{
		this.data = data;
	}

	public void SetTrigger(string key)
	{
		triggerData.Add(key);
	}

	public void OnReset()
	{
		Stop();
		foreach (KeyValuePair<int, BaseCFSMState> state in _states)
		{
			ClassPool.PutAutoType(state.Value);
		}
		_states.Clear();
		foreach (KeyValuePair<int, CFSMCondition> condition in _conditions)
		{
			ClassPool.PutAutoType(condition.Value);
		}
		_conditions.Clear();
		triggerData.Clear();
		entity = null;
		data = null;
		entryState = null;
		isActive = false;
	}
}
