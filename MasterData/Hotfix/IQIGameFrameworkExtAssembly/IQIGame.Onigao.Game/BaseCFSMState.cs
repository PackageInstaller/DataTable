using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public abstract class BaseCFSMState : IReusableClass
{
	private Dictionary<int, object> _customParams;

	private List<CFSMCondition> _conditions = new List<CFSMCondition>();

	public int id { get; protected set; }

	public ConfigurableFSM fsm { get; protected set; }

	public bool active { get; internal set; }

	public uint MaxStore => 50u;

	public void Init(ConfigurableFSM fsm, CFSMStateCfg stateCfg)
	{
		this.fsm = fsm;
		id = stateCfg.id;
		_customParams = new Dictionary<int, object>();
		foreach (CFSMStateCfg.NamedParam customParam in stateCfg.customParams)
		{
			_customParams.Add(customParam.nameType, customParam.value);
		}
		foreach (int condition2 in stateCfg.conditions)
		{
			CFSMCondition condition = fsm.GetCondition(condition2);
			if (condition == null)
			{
				LogGame.LogError($"条件不存在: {condition2}");
			}
			else
			{
				_conditions.Add(condition);
			}
		}
		OnInit();
	}

	public void Update(float deltaTime)
	{
		OnUpdate(deltaTime);
		if (!active)
		{
			return;
		}
		foreach (CFSMCondition condition in _conditions)
		{
			if (condition.Check())
			{
				fsm.ChangeState(condition.nextStateId);
				break;
			}
		}
	}

	public abstract void OnInit();

	public abstract void OnEnter(int prevStateId);

	public abstract void OnUpdate(float deltaTime);

	public abstract void OnExit();

	public virtual void OnReset()
	{
		_customParams = null;
		_conditions.Clear();
		id = 0;
		active = false;
		fsm = null;
	}
}
