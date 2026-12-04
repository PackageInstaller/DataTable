using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class Skill : ISkill, IFormulaSkill
{
	public int skillID;

	public int lv = 1;

	public CfgSkill config;

	public SkillPart mainPart;

	public SkillPart enablePart;

	public SkillPart disablePart;

	public SkillPart[] parts;

	public SkillTrigger[] triggers;

	public bool canIgnoreExecuteAspect;

	public Skill baseSkill;

	public readonly Dictionary<long, SkillPart> partsDict = new Dictionary<long, SkillPart>();

	public int aiTargetGroup;

	public IReadOnlyList<IReadOnlyList<int>> aiTargetSort;

	public Unit executor;

	private bool _active;

	private bool _disabling;

	private readonly Predicate<IUnit> _checkJibeMaker = (IUnit x) =>
	{
		CustomPropertyComponent component = ((Unit)x).GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		return component != null && component.GetProperty<int>(ECustomProperty.JibeMaker) > 0;
	};

	private int _executionDepth;

	private const int MaxExecutionDepth = 30;

	private bool _pendingRemove;

	private bool _disposed;

	public int cost;

	private int _curCd;

	public int initCd;

	private int _norCd;

	public List<LFloat> lvParam = new List<LFloat>();

	private ESkillType _realSkillType;

	private int _executeCountInBattle;

	public ESkillType tempType;

	int IFormulaSkill.skillId => skillID;

	int IFormulaSkill.level => lv;

	public bool activeSkill => mainPart != null;

	public bool forceInput
	{
		get
		{
			if (activeSkill && mainPart.effectives.Count > 0)
			{
				return mainPart.effectives.get_Item(0).select.inputSelect;
			}
			return false;
		}
	}

	private TargetSelect mainSelect => mainPart?.effectives.get_Item(0).select;

	public bool IsExecuting => _executionDepth > 0;

	public int curCd
	{
		get
		{
			return baseSkill?.curCd ?? _curCd;
		}
		set
		{
			if (baseSkill != null)
			{
				baseSkill.curCd = value;
			}
			else
			{
				_curCd = value;
			}
		}
	}

	public int norCd
	{
		get
		{
			return baseSkill?.norCd ?? _norCd;
		}
		set
		{
			if (baseSkill != null)
			{
				baseSkill.norCd = value;
			}
			else
			{
				_norCd = value;
			}
		}
	}

	public ESkillType skillType
	{
		get
		{
			return (executor.GetComponent<BuffComponent>(ETComponentType.BuffComponent)?.GetSkillAsType(_realSkillType) ?? ESkillType.None) | _realSkillType | tempType;
		}
		set
		{
			_realSkillType = value;
		}
	}

	public TargetSelect GetMainTargetSelect()
	{
		List<SkillEffectiveData> list = mainPart?.effectives;
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		return list.get_Item(0)?.select;
	}

	public void OnRoundStart()
	{
		if (curCd > 0 && baseSkill == null)
		{
			curCd--;
		}
	}

	public void Execute(SelectParam input, bool callByAi)
	{
		if (!CanUsed() || mainPart == null || !CheckJibe(input) || !SkillCost())
		{
			return;
		}
		if (norCd > 0)
		{
			curCd = norCd;
		}
		_executeCountInBattle++;
		if (!TryEnterExecution())
		{
			return;
		}
		try
		{
			executor.OnExecuteSkill(skillID);
			executor.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateSkillExecute(executor, skillID, _executeCountInBattle, isTrigger: false));
			executor.battle.playCtrl.triggerCtrl.Broadcast<SkillPart, SelectParam, object, bool>(EBattleTriggerType.Battle_ExecuteSkill, mainPart, input, null, arg4: false);
			ExecutePart(mainPart, input, null, callByAi);
			executor.battle.playCtrl.triggerCtrl.Broadcast<SkillPart, SelectParam, object, bool>(EBattleTriggerType.Battle_ExecuteSkillComplete, mainPart, input, null, arg4: false);
			if (executor != null)
			{
				executor.battle.playCtrl.condCtrl.TryCheckCondition(EBattleCheckType.CastSkill, executor, this);
			}
		}
		finally
		{
			ExitExecution();
		}
	}

	private bool CheckJibe(SelectParam input)
	{
		if (executor.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).GetProperty<int>(ECustomProperty.Jibe) > 0)
		{
			if (input.unit != null && input.unit.GetCustomProperty<int>(ECustomProperty.JibeMaker) > 0)
			{
				return true;
			}
			if (activeSkill && mainPart.effectives.Count > 0)
			{
				TargetSelect targetSelect = mainPart?.effectives.get_Item(0).select;
				if (targetSelect != null && targetSelect.targetRelation == ETargetRelation.Enemy)
				{
					List<IUnit> list = ListPool<IUnit>.Get();
					targetSelect.TrySelect(input, executor.pos, list);
					if (!list.Exists(_checkJibeMaker))
					{
						list.Clear();
						TargetSelectUtil.GetAllTargetsByRelation(executor, ETargetRelation.Enemy, list);
						if (list.Exists(_checkJibeMaker))
						{
							ListPool<IUnit>.Put(list);
							return false;
						}
					}
					ListPool<IUnit>.Put(list);
				}
			}
		}
		return true;
	}

	public void Trigger(SkillTrigger trigger, SelectParam input, object param = null)
	{
		if (_pendingRemove)
		{
			return;
		}
		SkillPart triggerPart = trigger.GetTriggerPart(input);
		if (triggerPart != null)
		{
			if (!executor.GetComponent<SkillComponent>(ETComponentType.SkillComponent).TryTrigger(skillID))
			{
				return;
			}
			_executeCountInBattle++;
			if (TryEnterExecution())
			{
				try
				{
					executor.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateSkillExecute(executor, skillID, _executeCountInBattle, isTrigger: true));
					executor.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_ExecuteSkill, triggerPart, input, param, arg4: true);
					ExecutePart(triggerPart, input, param, callByAi: false, triggeredExecution: true);
					executor.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_ExecuteSkillComplete, triggerPart, input, param, arg4: true);
				}
				finally
				{
					ExitExecution();
				}
			}
		}
		else
		{
			LogicLog.LogError($"需要检查配置错误, 只配置了触发器, 没有配置触发效果, skillid = {skillID}");
		}
	}

	public void Enable()
	{
		if (_active)
		{
			return;
		}
		_active = true;
		for (int i = 0; i < parts.Length; i++)
		{
			parts[i]?.OnEnable();
		}
		for (int j = 0; j < triggers.Length; j++)
		{
			triggers[j]?.Enable();
		}
		if (enablePart == null || !TryEnterExecution())
		{
			return;
		}
		SelectParam selectParam = ClassPool.Get<SelectParam>();
		selectParam.unit = executor;
		selectParam.pos = selectParam.unit.pos;
		try
		{
			ExecutePart(enablePart, selectParam);
		}
		finally
		{
			ClassPool.Put(selectParam);
			ExitExecution();
		}
	}

	public void Disable()
	{
		if (!_active)
		{
			return;
		}
		_disabling = true;
		_active = false;
		try
		{
			for (int i = 0; i < triggers.Length; i++)
			{
				triggers[i]?.Disable();
			}
			if (executor != null && !executor.removed && executor.battle != null && !executor.battle.isDisposed && disablePart != null && TryEnterExecution())
			{
				SelectParam selectParam = ClassPool.Get<SelectParam>();
				selectParam.unit = executor;
				selectParam.pos = selectParam.unit.pos;
				try
				{
					ExecutePart(disablePart, selectParam);
				}
				finally
				{
					ClassPool.Put(selectParam);
					ExitExecution();
				}
			}
			for (int j = 0; j < parts.Length; j++)
			{
				if (parts[j] != null)
				{
					parts[j].OnDisable();
				}
			}
		}
		finally
		{
			_disabling = false;
			TryFinalizeRemove();
		}
	}

	public bool CanUsed()
	{
		if (!_active)
		{
			return false;
		}
		if (curCd > 0)
		{
			return false;
		}
		if ((skillType & (ESkillType.Skill | ESkillType.BigSkill | ESkillType.PetSkill | ESkillType.ComboSkill)) > ESkillType.None && executor.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).GetProperty<int>(ECustomProperty.ForbidSkill) > 0)
		{
			return false;
		}
		if (cost > 0 && (executor.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent)?.Get(EAttributeType.SP).ToInt() ?? 0) < cost)
		{
			return false;
		}
		if (config.CostLimit > 0 && !Formula.Calculate<bool>(config.CostLimit, executor, null, this))
		{
			return false;
		}
		if (config.BattleSkillCount > 0 && _executeCountInBattle >= config.BattleSkillCount)
		{
			return false;
		}
		return executor.CheckSkillExecuteLimit(skillID);
	}

	private bool SkillCost()
	{
		if (cost <= 0)
		{
			return true;
		}
		AttributeComponent component = executor.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
		if (component == null)
		{
			return true;
		}
		if (component.Get(EAttributeType.SP).ToInt() < cost)
		{
			return false;
		}
		component.Add(EAttributeType.SP, -cost);
		return true;
	}

	private void ExecutePart(SkillPart rPart, SelectParam rSelectParam, object param = null, bool callByAi = false, bool triggeredExecution = false)
	{
		if (rPart != null)
		{
			SkillResponse rSkillResp = ClassPool.Get<SkillResponse>();
			rSkillResp.curPart = rPart;
			rSkillResp.triggeredExecution = triggeredExecution;
			int num = 0;
			while (rSkillResp.curPart != null && num++ < 500)
			{
				rSkillResp.curPart.Execute(ref rSkillResp, rSelectParam, param, callByAi);
				rSkillResp.curPart = rSkillResp.nextPart;
			}
			ClassPool.Put(rSkillResp);
		}
	}

	private bool TryEnterExecution()
	{
		if (_executionDepth >= 30)
		{
			LogicLog.LogWarning($"技能{skillID}执行嵌套超过{30}层，可能存在死循环");
			return false;
		}
		_executionDepth++;
		return true;
	}

	private void ExitExecution()
	{
		if (_executionDepth <= 0)
		{
			LogicLog.LogError($"技能{skillID}执行深度异常");
			_executionDepth = 0;
		}
		else
		{
			_executionDepth--;
			TryFinalizeRemove();
		}
	}

	private void TryFinalizeRemove()
	{
		if (_pendingRemove && _executionDepth <= 0 && !_disabling && !_disposed)
		{
			DisposeInternal();
		}
	}

	private void DisposeInternal()
	{
		if (!_disposed)
		{
			_disposed = true;
			_pendingRemove = false;
			Disable();
			for (int i = 0; i < parts.Length; i++)
			{
				ClassPool.Put(parts[i]);
			}
			parts = null;
			partsDict.Clear();
			for (int j = 0; j < triggers.Length; j++)
			{
				triggers[j].Dispose();
				triggers[j].Free();
			}
			triggers = null;
			mainPart = null;
			enablePart = null;
			disablePart = null;
			executor = null;
		}
	}

	public void Dispose()
	{
		_pendingRemove = true;
		TryFinalizeRemove();
	}
}
