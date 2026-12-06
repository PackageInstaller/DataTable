using System.Collections.Generic;
using UnityEngine;

public class EnemyBaseAI : BaseAI, IUndo
{
	public enum AttackTendency
	{
		Attack,
		Defend
	}

	public class EscapeNode
	{
		public int idx;

		public int dis;

		public EscapeNode(int idx, int dis)
		{
			this.idx = idx;
			this.dis = dis;
		}
	}

	public UnitForcesData firstTargetForcesData;

	public AttackTendency attackTendency;

	public int delaySwitchToAttack;

	public bool isEscapeFirst;

	public List<GridVector> escapeGrids = new List<GridVector>();

	public bool isEnableCounter;

	public int counterGroupId;

	private List<Dictionary<string, object>> _records = new List<Dictionary<string, object>>();

	protected override void AddSpecialState()
	{
		AIAddState(AIState.AIIdleState);
		AIAddState(AIState.AIStaticSelectState);
	}

	public void EnableEscapeFirst(List<GridVector> grids, List<int[]> escapeParams)
	{
		int cardId = _unit.model.cardId;
		isEscapeFirst = false;
		for (int i = 0; i < escapeParams.Count; i++)
		{
			int[] array = escapeParams.get_Item(i);
			if (array == null)
			{
				isEscapeFirst = true;
				escapeGrids.Add(grids.get_Item(i));
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j] == 0 || array[j] == cardId)
				{
					isEscapeFirst = true;
					escapeGrids.Add(grids.get_Item(i));
					break;
				}
			}
		}
	}

	protected override void InitAI(BaseUnitCtrl unitCtrl)
	{
		base.InitAI(unitCtrl);
		UndoCtrl.inst.Add(this);
		BattleEventSystem.Inst.AddEventListener(0, OnNewRound, this);
		BattleEventSystem.Inst.AddEventListener(47, OnProcessEnd, this);
		BattleEventSystem.Inst.AddEventListener(77, OnCounterAISwitch, this);
	}

	public override void DestroyAI()
	{
		base.DestroyAI();
		UndoCtrl.inst.Remove(this);
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.RemoveEventListener(0, OnNewRound, this);
			BattleEventSystem.Inst.RemoveEventListener(47, OnProcessEnd, this);
			BattleEventSystem.Inst.RemoveEventListener(77, OnCounterAISwitch, this);
		}
	}

	private void OnNewRound(int id, IParam param)
	{
		if (attackTendency == AttackTendency.Defend && delaySwitchToAttack != 0 && delaySwitchToAttack + 1 == RoundManager.inst.CurRound)
		{
			Debug.LogWarning(_unit.gameObject.name + " 切换到进攻型", _unit.gameObject);
			attackTendency = AttackTendency.Attack;
			DispathCounterAISwitchEvent();
		}
	}

	private void OnProcessEnd(int id, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		if (!isEnableCounter || (battleProcessEndParam.Type != PerformProcessType.Attack && battleProcessEndParam.Type != PerformProcessType.Skill))
		{
			return;
		}
		if (battleProcessEndParam.Actor == _unit)
		{
			DispathCounterAISwitchEvent();
			return;
		}
		for (int i = 0; i < battleProcessEndParam.ProcessTargets.Count; i++)
		{
			if (battleProcessEndParam.ProcessTargets.get_Item(i) == _unit)
			{
				if (!_unit.model.IsDead)
				{
					DispathCounterAISwitchEvent();
				}
				break;
			}
		}
	}

	private void OnCounterAISwitch(int id, IParam param)
	{
		TwoIntNumberEvtParam twoIntNumberEvtParam = param as TwoIntNumberEvtParam;
		if (twoIntNumberEvtParam.param2 == _unit.model.dynamicId || (twoIntNumberEvtParam.param1 != 0 && twoIntNumberEvtParam.param1 == counterGroupId))
		{
			CounterAISwitch();
		}
	}

	private void CounterAISwitch()
	{
		isEnableCounter = false;
		attackTendency = AttackTendency.Attack;
	}

	private void DispathCounterAISwitchEvent()
	{
		TwoIntNumberEvtParam twoIntNumberEvtParam = new TwoIntNumberEvtParam();
		twoIntNumberEvtParam.param1 = counterGroupId;
		twoIntNumberEvtParam.param2 = _unit.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(77, twoIntNumberEvtParam);
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _records.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		isEnableCounter = dictionary.get_Item("isEnableCounter").ToString() == "1";
		attackTendency = (AttackTendency)int.Parse(dictionary.get_Item("attackTendency").ToString());
	}

	public void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("isEnableCounter", isEnableCounter ? 1 : 0);
		dictionary.Add("attackTendency", (int)attackTendency);
		Dictionary<string, object> data = dictionary;
		_records.Record(data);
	}
}
