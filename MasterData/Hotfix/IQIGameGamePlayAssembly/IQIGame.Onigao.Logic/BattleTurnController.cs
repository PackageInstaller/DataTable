using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public sealed class BattleTurnController : TController
{
	private readonly FSMSystem<EBattleSkillState, int> _fsm = new FSMSystem<EBattleSkillState, int>();

	private readonly Queue<(Skill skill, bool skipWithoutTarget)> _skillQueue = new Queue<(Skill, bool)>();

	private BattlePlayController _playCtrl;

	private BattleTurnQueueController.TurnPart _current;

	private int _permitUnit;

	private int _permitSkill;

	private EBattleTurnFlowResult _result;

	public BattlePlayController playCtrl => _playCtrl;

	public BattleTurnQueueController.TurnPart current => _current;

	public EBattleSkillState currentStateId => _fsm.currentStateId;

	public bool isActive => _fsm.isActive;

	public bool hasPendingInsertSkill => _skillQueue.Count > 0;

	public void Initialize(BattlePlayController playCtrl)
	{
		_playCtrl = playCtrl;
		_fsm.AddState(new BattleSkillNone(this));
		_fsm.AddState(new BattlePermitCastingState(this));
		_fsm.AddState(new BattleSkillExecuteState(this));
	}

	public EBattleTurnFlowResult Start(BattleTurnQueueController.TurnPart turn)
	{
		_current = turn;
		_result = EBattleTurnFlowResult.Running;
		ClearPermit();
		_skillQueue.Clear();
		_fsm.Start(EBattleSkillState.None);
		_fsm.ChangeState(EBattleSkillState.PermitCast);
		return _result;
	}

	public void Stop()
	{
		ClearPermit();
		_skillQueue.Clear();
		_current = null;
		_result = EBattleTurnFlowResult.Running;
		if (_fsm.isActive)
		{
			_fsm.Stop();
		}
	}

	public void SetResult(EBattleTurnFlowResult result)
	{
		_result = result;
	}

	public void NotifyClientPermitCastSkill(int unitGuid, int skillId)
	{
		_permitUnit = unitGuid;
		_permitSkill = skillId;
		_result = EBattleTurnFlowResult.WaitingInput;
		_playCtrl.battle.NotifyPermitCast(unitGuid, skillId);
	}

	public EBattleTurnFlowResult CastSkillByClient(BattleSkillPOD battleSkillPod, List<LVector2Int> aiPath)
	{
		if (_result != EBattleTurnFlowResult.WaitingInput || _permitUnit != battleSkillPod.unitId || (_permitSkill != 0 && battleSkillPod.skillId != _permitSkill))
		{
			return _result;
		}
		ClearPermit();
		return CastSkill(battleSkillPod, aiPath, callByClient: true);
	}

	public EBattleTurnFlowResult CastSkill(BattleSkillPOD battleSkillPod, List<LVector2Int> aiPath, bool callByClient = false)
	{
		BattleTurnQueueController.TurnPart turnPart = _current;
		if (turnPart == null)
		{
			_result = EBattleTurnFlowResult.TurnComplete;
			return _result;
		}
		Skill skill = null;
		if (_playCtrl.unitCtrl.TryGetUnit(battleSkillPod.unitId, out var rUnit))
		{
			int num = battleSkillPod.skillId;
			if (rUnit.GetComponent<BuffComponent>(ETComponentType.BuffComponent).replaceSkill.TryGetValue(num, out var value))
			{
				num = value;
			}
			if (rUnit.GetComponent<SkillComponent>(ETComponentType.SkillComponent).TryGetSkill(num, out skill))
			{
				turnPart.SetDesignativeSkill(skill, !callByClient || turnPart.skipWithoutTarget);
			}
			else
			{
				if (num > 0)
				{
					LogicLog.LogError($"{rUnit.guid}未找到技能:{num}");
				}
				turnPart.ClearDesignativeSkill();
			}
			List<LVector2> list = ListPool<LVector2>.Get();
			_playCtrl.mapCtrl.MapPathToWorldPath(aiPath, list);
			LVector2 lVector = battleSkillPod.pos?.ToLV2() ?? rUnit.pos;
			LVector2 lVector2 = battleSkillPod.targetPos?.ToLV2() ?? LVector2.zero;
			LVector2 lVector3 = battleSkillPod.targetAspect?.ToLV2() ?? LVector2.zero;
			LVector2 lVector4 = battleSkillPod.forward?.ToLV2() ?? rUnit.forward;
			LVector2 lVector5 = ((skill == null || !skill.canIgnoreExecuteAspect || (battleSkillPod.targetId != rUnit.guid && battleSkillPod.targetId != 0) || (!(lVector2 == lVector) && !(lVector2 == LVector2.zero))) ? lVector3 : lVector4);
			rUnit.SetPos(lVector, lVector5.normalized, list);
			ListPool<LVector2>.Put(list);
		}
		else
		{
			turnPart.ClearDesignativeSkill();
		}
		turnPart.Input(battleSkillPod);
		turnPart.skillCastByClient = callByClient;
		_result = EBattleTurnFlowResult.Running;
		_fsm.ChangeState(EBattleSkillState.SkillExecute);
		return _result;
	}

	public void ExecuteCurrentSkill()
	{
		BattleTurnQueueController.TurnPart turnPart = _current;
		if (turnPart == null)
		{
			_result = EBattleTurnFlowResult.TurnComplete;
			return;
		}
		Skill curSkill = turnPart.curSkill;
		int skillId = curSkill?.skillID ?? 0;
		Unit executor = ((curSkill != null) ? curSkill.executor : turnPart.unit);
		_playCtrl.haloCtrl.FullRefresh();
		LVector2 targetPos = turnPart.Execute(!turnPart.skillCastByClient);
		_playCtrl.haloCtrl.FullRefresh();
		_playCtrl.battle.NotifySkillCast(executor, skillId, targetPos);
		if (_playCtrl.skiping)
		{
			ResolveNextSkill();
		}
		else
		{
			_result = EBattleTurnFlowResult.WaitingPresentation;
		}
	}

	public EBattleTurnFlowResult OnPresentationComplete()
	{
		if (_result != EBattleTurnFlowResult.WaitingPresentation)
		{
			return _result;
		}
		return ResolveNextSkill();
	}

	public EBattleTurnFlowResult ResolveNextSkill()
	{
		(Skill, bool) tuple = default;
		while (_skillQueue.TryDequeue(ref tuple))
		{
			var (skill, skipWithoutTarget) = tuple;
			if (skill == null || skill.executor == null)
			{
				continue;
			}
			SkillComponent component = skill.executor.GetComponent<SkillComponent>(ETComponentType.SkillComponent);
			if (component == null || component.TryGetSkill(skill.skillID, out var _))
			{
				_current.SetDesignativeSkill(skill, skipWithoutTarget);
				_result = EBattleTurnFlowResult.Running;
				if (_fsm.currentStateId == EBattleSkillState.PermitCast)
				{
					_fsm.ChangeState(EBattleSkillState.None);
				}
				_fsm.ChangeState(EBattleSkillState.PermitCast);
				return _result;
			}
		}
		_result = EBattleTurnFlowResult.TurnComplete;
		return _result;
	}

	public void InsertSkill(Skill skill, bool skipWithoutTarget)
	{
		_skillQueue.Enqueue((skill, skipWithoutTarget));
	}

	public void PathMove(Unit unit, LVector2 target, List<LVector2Int> mapPath)
	{
		List<LVector2> list = ListPool<LVector2>.Get();
		_playCtrl.mapCtrl.MapPathToWorldPath(mapPath, list);
		unit.SetPos(target, LVector2.zero, list);
		ListPool<LVector2>.Put(list);
	}

	public EBattleTurnFlowResult OnSkipEnabled()
	{
		if (!_fsm.isActive || _fsm.currentStateId != EBattleSkillState.PermitCast || _result != EBattleTurnFlowResult.WaitingInput || _current == null || !_playCtrl.unitCtrl.TryGetUnit(_permitUnit, out var rUnit))
		{
			return _result;
		}
		AIComponent component = rUnit.GetComponent<AIComponent>(ETComponentType.AIComponet);
		List<LVector2Int> list = ListPool<LVector2Int>.Get();
		BattleSkillPOD aIInput = component.GetAIInput(list, _permitSkill);
		ClearPermit();
		EBattleTurnFlowResult result = CastSkill(aIInput, list);
		ListPool<LVector2Int>.Put(list);
		return result;
	}

	public EBattleTurnFlowResult TryTakeOverPermitByAuto(BattleAutoPOD openPOD, List<Unit> playerUnits)
	{
		if (!_fsm.isActive || _fsm.currentStateId != EBattleSkillState.PermitCast || _result != EBattleTurnFlowResult.WaitingInput || !_playCtrl.unitCtrl.TryGetUnit(_permitUnit, out var rUnit) || !playerUnits.Contains(rUnit))
		{
			return _result;
		}
		LVector2 lVector = openPOD.curTempPos.ToLV2();
		LVector2 lVector2 = openPOD.curTempAspect.ToLV2();
		if (lVector != LVector2.zero && lVector2 != LVector2.zero)
		{
			rUnit.SetPos(lVector, lVector2);
		}
		AIComponent component = rUnit.GetComponent<AIComponent>(ETComponentType.AIComponet);
		List<LVector2Int> list = ListPool<LVector2Int>.Get();
		BattleSkillPOD aIInput = component.GetAIInput(list, _permitSkill);
		ClearPermit();
		EBattleTurnFlowResult result = CastSkill(aIInput, list);
		ListPool<LVector2Int>.Put(list);
		return result;
	}

	private void ClearPermit()
	{
		_permitUnit = 0;
		_permitSkill = 0;
	}

	protected override void OnDispose()
	{
		Stop();
		_fsm.Dispose();
		_playCtrl = null;
	}
}
