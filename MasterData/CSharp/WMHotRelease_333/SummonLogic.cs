public class SummonLogic : BaseSkillLogic
{
	private int _cardId;

	private bool _isMonster;

	private int _elite;

	private int _lv = 1;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_cardId = int.Parse(data.SkillParamDic.get_Item("card_id").ToString());
		_isMonster = data.SkillParamDic.get_Item("is_monster").ToString() == "1";
		if (_isMonster)
		{
			_elite = int.Parse(data.SkillParamDic.get_Item("monster_elite").ToString());
			_lv = int.Parse(data.SkillParamDic.get_Item("monster_lv").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		MapGridItemCtrl gridTarget = inputData.GridTarget;
		RawSummonCommand.CreateAndExcute(data, _unit, gridTarget.gridPos, PerformData.SkillId, _cardId, _isMonster, _elite, _lv);
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_cardId = -1;
		_isMonster = false;
		_elite = 0;
		_lv = 1;
	}
}
