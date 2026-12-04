using System;
using System.Collections.Generic;
using System.Linq;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class BattleTurnQueueController : TController
{
	public class TurnPart : IReusableClass
	{
		public Unit unit;

		public int executeRound = -1;

		public bool skillCastByClient;

		public int executeCount;

		public int maxExecuteCount = 1;

		public int extraExecuteCount;

		public Skill curSkill { get; private set; }

		public bool skipWithoutTarget { get; private set; }

		public SelectParam selectParam { get; set; }

		public bool isExtraTurn { get; private set; }

		public uint MaxStore => 10u;

		public void Input(BattleSkillPOD battleSkillPod)
		{
			FreeInput();
			unit.battle.playCtrl.unitCtrl.TryGetUnit(battleSkillPod.targetId, out var rUnit);
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.unit = rUnit;
			selectParam.pos = battleSkillPod.targetPos.ToLV2();
			selectParam.aspect = battleSkillPod.targetAspect.ToLV2();
			this.selectParam = selectParam;
		}

		public void Input(LVector2 pos, LVector2 aspect)
		{
			FreeInput();
			SelectParam selectParam = ClassPool.Get<SelectParam>();
			selectParam.pos = pos;
			selectParam.aspect = aspect;
			this.selectParam = selectParam;
		}

		public void SetDesignativeSkill(Skill skill, bool skipWithoutTarget)
		{
			curSkill = skill;
			this.skipWithoutTarget = skipWithoutTarget;
		}

		public void ClearDesignativeSkill()
		{
			curSkill = null;
			skipWithoutTarget = false;
		}

		private void FreeInput()
		{
			if (selectParam != null)
			{
				ClassPool.Put(selectParam);
				selectParam = null;
			}
		}

		public void OnReset()
		{
			FreeInput();
			unit = null;
			executeRound = -1;
			curSkill = null;
			executeCount = 0;
			maxExecuteCount = 1;
			extraExecuteCount = 0;
			selectParam = null;
			skillCastByClient = false;
			skipWithoutTarget = false;
			isExtraTurn = false;
		}

		public void OnTurnStart(int nRound)
		{
			executeRound = nRound;
			if (executeCount < maxExecuteCount)
			{
				isExtraTurn = false;
				executeCount++;
			}
			else if (extraExecuteCount > 0)
			{
				isExtraTurn = true;
				extraExecuteCount--;
			}
		}

		public LVector2 Execute(bool callByAi)
		{
			if (curSkill != null)
			{
				unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent).OnTurnSkillStart();
				LVector2 pos = selectParam.pos;
				curSkill.Execute(selectParam, callByAi);
				return pos;
			}
			return LVector2.zero;
		}

		public void OnTurnEnd()
		{
			curSkill = null;
			FreeInput();
			isExtraTurn = false;
		}
	}

	private BattlePlayController m_PlayCtrl;

	private List<TurnPart> _queue = new List<TurnPart>();

	private Dictionary<Unit, TurnPart> _queueDict = new Dictionary<Unit, TurnPart>();

	private TurnPart _current;

	private Predicate<TurnPart> turnPartCanUse;

	private int RealRound => m_PlayCtrl.realRound;

	public TurnPart current => _current;

	public void GetTurnQueue(List<int> result)
	{
		result.AddRange(from x in _queue.Where(TurnPartCanUse)
			select x.unit.guid);
	}

	public void Initialize(BattlePlayController playCtrl)
	{
		turnPartCanUse = TurnPartCanUse;
		m_PlayCtrl = playCtrl;
	}

	protected override void OnDispose()
	{
		ClearOldQueue();
		turnPartCanUse = null;
		m_PlayCtrl = null;
	}

	public void RefreshQueue()
	{
		ClearOldQueue();
		List<Unit> list = ListPool<Unit>.Get();
		try
		{
			for (int i = 0; i < m_PlayCtrl.unitCtrl.units.Count; i++)
			{
				Unit unit = m_PlayCtrl.unitCtrl.units.get_Item(i);
				if (!unit.IsDead() && !unit.IsTotem())
				{
					list.Add(unit);
				}
			}
			list.Sort((Unit x, Unit y) =>
			{
				AttributeComponent component = x.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
				AttributeComponent component2 = y.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent);
				return -component.Get(EAttributeType.Speed).CompareTo(component2.Get(EAttributeType.Speed));
			});
			for (int num = 0; num < list.Count; num++)
			{
				TurnPart turnPart = ClassPool.Get<TurnPart>();
				turnPart.unit = list.get_Item(num);
				turnPart.executeRound = m_PlayCtrl.realRound - 1;
				turnPart.ClearDesignativeSkill();
				_queue.Add(turnPart);
				_queueDict.TryAdd(turnPart.unit, turnPart);
			}
		}
		finally
		{
			ListPool<Unit>.Put(list);
		}
	}

	private void ClearOldQueue()
	{
		for (int i = 0; i < _queue.Count; i++)
		{
			ClassPool.Put(_queue.get_Item(i));
		}
		_queue.Clear();
		_queueDict.Clear();
		_current = null;
	}

	public bool TryNextTurn()
	{
		_current = GetNextTurn();
		return _current != null;
	}

	private TurnPart GetNextTurn()
	{
		_current = _queue.Find(turnPartCanUse);
		return _current;
	}

	public void RemoveExtraTurn(Unit rUnit, int nCount)
	{
		if (_queueDict.TryGetValue(rUnit, out var value))
		{
			if (nCount > 0)
			{
				value.extraExecuteCount = Math.Max(0, value.extraExecuteCount - nCount);
			}
			else
			{
				value.extraExecuteCount = 0;
			}
		}
	}

	public void AddExtraTurn(Unit rUnit, int nCount)
	{
		if (_queueDict.TryGetValue(rUnit, out var value) && nCount > 0)
		{
			value.extraExecuteCount += nCount;
		}
	}

	private bool TurnPartCanUse(TurnPart turn)
	{
		if (turn == null || turn.unit == null)
		{
			return false;
		}
		if (turn.unit.IsDead(waitDead: true))
		{
			return false;
		}
		if (turn.unit.removed)
		{
			return false;
		}
		if (m_PlayCtrl.realRound == 0 && turn.unit.teamIndex != m_PlayCtrl.strikeTeam)
		{
			return false;
		}
		if (turn.executeRound < RealRound)
		{
			turn.executeCount = 0;
		}
		if (turn.executeCount >= turn.maxExecuteCount && turn.extraExecuteCount <= 0)
		{
			return false;
		}
		CustomPropertyComponent component = turn.unit.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		if (component == null)
		{
			return false;
		}
		return component.GetProperty<int>(ECustomProperty.ForbidTurn) <= 0;
	}
}
