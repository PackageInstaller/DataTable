using System.Collections.Generic;

public class SkillDX60_AmbushPointBuff : BaseSkillStatus
{
	private int _range;

	private List<int> _corpsIndex;

	private List<int> _cardId;

	private List<GridVector> _birthPos = new List<GridVector>();

	private List<EnemyBornPointBuff> _bornPointBuffs = new List<EnemyBornPointBuff>();

	private List<GridVector> _ranges;

	private SkillFlag _disable;

	private new List<int> _record = new List<int>();

	public SkillDX60_AmbushPointBuff(string param, MapGridItemCtrl gridTarget)
	{
		UndoCtrl.inst.Add(this);
		StatusId = 10060;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		_corpsIndex = Common.StringToListInt(array[0], '#');
		_cardId = Common.StringToListInt(array[1], '#');
		_range = int.Parse(array[2]);
		string[] array2 = array[3].Split('#');
		for (int i = 0; i < array2.Length; i++)
		{
			_birthPos.Add(GridVector.FromString(array2[i]));
		}
		_disable = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		InitEventListenerInfo(15, OnUnitActEnd, this);
		InitEventListenerInfo(0, OnBattleRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 15);
		AddEventListener(performData, 0);
		_ranges = GridVectorHelper.GetSudokuGrids(_range, GridTarget.gridPos);
		_ranges.Add(GridTarget.gridPos);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 15);
		RemoveEventListener(performData, 0);
	}

	public override void Destroy()
	{
		base.Destroy();
		_bornPointBuffs.Clear();
	}

	private void OnBattleRound(int id, IParam param)
	{
		if (RoundManager.inst.CurRound != 1)
		{
			return;
		}
		_bornPointBuffs.Clear();
		for (int i = 0; i < _birthPos.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_birthPos.get_Item(i));
			if (byPos == null)
			{
				continue;
			}
			List<BaseSkillStatus> byTag = byPos.BuffContainer.GetByTag(BuffTag.EnemyBornPoint);
			for (int j = 0; j < byTag.Count; j++)
			{
				if (byTag.get_Item(j) is EnemyBornPointBuff)
				{
					_bornPointBuffs.Add(byTag.get_Item(j) as EnemyBornPointBuff);
				}
			}
		}
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		if (_disable.GetFlag())
		{
			return;
		}
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitActEndEvtParam.dynamicId);
		BaseUnitModel model = unitCtrl.model;
		if ((_cardId.Contains(0) || _cardId.Contains(model.cardId)) && (_corpsIndex.Contains(-1) || _corpsIndex.Contains(model.unitForcesData.corpsIndex)) && model.GetOccupyGrids().HasIntersection(_ranges) && !model.Info.IsSummoned)
		{
			for (int i = 0; i < _bornPointBuffs.Count; i++)
			{
				_bornPointBuffs.get_Item(i).TriggerBorn(battleUnitActEndEvtParam.PerformData);
			}
			_disable.RawSetFlag(battleUnitActEndEvtParam.PerformData, value: true);
		}
	}

	public override void Undo(PerformData performData)
	{
		switch (_record.Undo())
		{
		case -1:
			this.RemoveUndo();
			return;
		case 1:
			return;
		}
		if (_disable.GetFlag())
		{
			_disable.RawSetFlag(performData, value: false);
		}
	}

	public override void Record()
	{
		_record.Record(_disable.GetFlag() ? 1 : 0);
	}
}
