using System.Collections.Generic;

public class RawSummonCommand : RawPerformCommand
{
	private GridVector _pos = GridVector.zero;

	private int _skillId;

	private int _cardId;

	private bool _isMonster;

	private int _elite;

	private int _lv;

	private int _skinId;

	private Dictionary<AttributeType, int> _setAttribute;

	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _tempUnit;

	private string _timelineEvent;

	public static BaseUnitCtrl CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, GridVector pos, int skillId, int cardId, bool isMonster, int elite, int lv, int skinId = 1, Dictionary<AttributeType, int> setAttribute = null, string timelineEvent = null)
	{
		RawSummonCommand battleData = BattleDataPool.Inst.GetBattleData<RawSummonCommand>();
		battleData.Init(attacker, pos, skillId, cardId, isMonster, elite, lv, skinId, setAttribute, timelineEvent);
		battleData.PreExcute(performData);
		BaseUnitCtrl tempUnit = battleData._tempUnit;
		BattleDataPool.Inst.ClearBattleData(battleData);
		return tempUnit;
	}

	private void Init(BaseUnitCtrl attacker, GridVector pos, int skillId, int cardId, bool isMonster, int elite, int lv, int skinId, Dictionary<AttributeType, int> setAttribute, string timelineEvent)
	{
		_attacker = attacker;
		_pos.x = pos.x;
		_pos.y = pos.y;
		_skillId = skillId;
		_cardId = cardId;
		_elite = elite;
		_lv = lv;
		_skinId = skinId;
		_isMonster = isMonster;
		_setAttribute = setAttribute;
		_timelineEvent = timelineEvent;
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_pos.x = 0;
		_pos.y = 0;
		_cardId = -1;
		_skillId = -1;
		_elite = 0;
		_lv = 1;
		_isMonster = false;
		_setAttribute = null;
		_tempUnit = null;
		_timelineEvent = null;
	}

	public override void PreExcute(PerformData performData)
	{
		BattleSummonData battleData = BattleDataPool.Inst.GetBattleData<BattleSummonData>();
		battleData.DataType = PerformDataType.Perform;
		battleData.Init(_pos, _cardId, _isMonster, _elite, _lv, _setAttribute, _skinId);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		if (!string.IsNullOrEmpty(_timelineEvent))
		{
			battleData.TimelineEvent = _timelineEvent;
		}
		_tempUnit = battleData.GetSummonUnit();
		_tempUnit.InitForBirthInFighting(performData);
		int casterDynamicId = ((!(_attacker == null)) ? _attacker.model.dynamicId : (-1));
		BattleEventParam.BattleRoleEnterParam.CasterDynamicId = casterDynamicId;
		BattleEventParam.BattleRoleEnterParam.DynamicId = _tempUnit.model.dynamicId;
		BattleEventParam.BattleRoleEnterParam.Force = _tempUnit.model.unitForce;
		BattleEventParam.BattleRoleEnterParam.CardId = _tempUnit.model.cardId;
		BattleEventParam.BattleRoleEnterParam.SkillId = _skillId;
		BattleEventParam.BattleRoleEnterParam.IsFromCardGroup = !_isMonster;
		BattleEventParam.BattleRoleEnterParam.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(8, BattleEventParam.BattleRoleEnterParam);
	}
}
