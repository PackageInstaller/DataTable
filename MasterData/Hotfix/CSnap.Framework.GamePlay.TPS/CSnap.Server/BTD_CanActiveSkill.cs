using System.Collections;
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using cfg;

namespace CSnap.Server;

[Name("技能激活装饰器", 0)]
[Category("行为树")]
public class BTD_CanActiveSkill : BT_Decorator
{
	public enum RepeaterMode
	{
		RepeatTimes,
		RepeatUntil,
		RepeatForever
	}

	public enum RepeatUntilStatus
	{
		Failure,
		Success
	}

	[Name("技能Id", 0)]
	public BBParameter<int> SkillId;

	[Name("开启重复执行", 0)]
	public BBParameter<bool> EnableRandomExecutionCount = true;

	[Name("开启执行时间限制", 0)]
	public BBParameter<bool> EnableTimeLimit = true;

	[Name("开启执行冷却时间", 0)]
	public BBParameter<bool> EnableCooldown = true;

	[Name("随机重复执行下限", 0)]
	public int MinExecutionCount;

	[Name("随机重复执行上限", 0)]
	public int MaxExecutionCount;

	[Name("执行时间限制", 0)]
	public float TimeLimit;

	[Name("初始化冷却时间", 0)]
	public float InitCooldown;

	[Name("冷却时间", 0)]
	public float Cooldown;

	[Name("在图结束时清理数据", 0)]
	public BBParameter<bool> ClearWhenGraphStopped = false;

	[Name("失败也计算冷却时间", 0)]
	public BBParameter<bool> CooldownWhenFail = true;

	private int m_CurrentExecutionCount = 1;

	private int m_CurrentExecutionNum;

	private float m_CurrentCooldown;

	private float m_CurrentCooldownLimit;

	private int m_SkillId;

	private bool m_FirstExecution = true;

	private float aiCoolDownReduceRate;

	private RepeaterMode m_RepeaterMode;

	private RepeatUntilStatus repeatUntilStatus;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (m_FirstExecution)
		{
			Refresh();
			m_FirstExecution = false;
			m_CurrentCooldown = InitCooldown;
			StartCoroutine(CoCooldown());
		}
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		if (decoratedConnection.status != Status.Running)
		{
			decoratedConnection.Reset();
		}
		if (EnableCooldown.value && m_CurrentCooldown > 0f)
		{
			return Status.Failure;
		}
		status = decoratedConnection.Execute(agent, blackboard);
		if (EnableTimeLimit.value && status == Status.Running && elapsedTime >= TimeLimit)
		{
			decoratedConnection.Reset();
			return Status.Failure;
		}
		if (EnableCooldown.value && (status == Status.Success || (status == Status.Failure && CooldownWhenFail.value)) && (!EnableRandomExecutionCount.value || m_CurrentExecutionCount >= m_CurrentExecutionNum))
		{
			StartCoroutine(CoCooldown());
		}
		if (EnableRandomExecutionCount.value)
		{
			switch (status)
			{
			case Status.Resting:
				return Status.Running;
			case Status.Running:
				return Status.Running;
			default:
				switch (m_RepeaterMode)
				{
				case RepeaterMode.RepeatTimes:
					if (m_CurrentExecutionCount >= m_CurrentExecutionNum)
					{
						m_CurrentExecutionCount = 1;
						return status;
					}
					m_CurrentExecutionCount++;
					break;
				case RepeaterMode.RepeatUntil:
					if (status == (Status)repeatUntilStatus)
					{
						return status;
					}
					break;
				}
				return Status.Running;
			}
		}
		return status;
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
	}

	public override void OnGraphStoped()
	{
		if (ClearWhenGraphStopped.value)
		{
			m_CurrentCooldown = 0f;
			m_CurrentCooldownLimit = Cooldown;
			m_CurrentExecutionCount = 1;
		}
	}

	private IEnumerator CoCooldown()
	{
		for (m_CurrentCooldown = m_CurrentCooldownLimit; m_CurrentCooldown > 0f; m_CurrentCooldown -= Time.deltaTime)
		{
			yield return null;
		}
		m_CurrentCooldownLimit = Cooldown;
	}

	protected override void OnReset()
	{
		m_CurrentExecutionNum = RandomUtil.worldRandomInt(MinExecutionCount, MaxExecutionCount);
	}

	public void Refresh()
	{
		if (SkillId.value == 0)
		{
			return;
		}
		Tables tables = null;
		if (Application.isPlaying)
		{
			tables = Context.AttachedEntityWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		}
		else
		{
			tables = PbConfigManager.GetTables();
			if (tables == null)
			{
				return;
			}
		}
		if (tables.TbMonsterActiveSkillConfig.DataMap.TryGetValue(SkillId.value, out var value))
		{
			InitCooldown = value.InitCooldown;
			Variable<float> variable = (Variable<float>)Context.Brain.GetVariable<object>("aiCoolDownReduceRate");
			aiCoolDownReduceRate = ((variable.value == 0f) ? 1f : variable.value);
			Cooldown = value.Cooldown * aiCoolDownReduceRate;
			MinExecutionCount = value.MinExecutionCount;
			MaxExecutionCount = value.MaxExecutionCount;
			TimeLimit = value.TimeLimit;
			m_CurrentCooldown = InitCooldown;
			m_CurrentCooldownLimit = InitCooldown;
		}
	}
}
