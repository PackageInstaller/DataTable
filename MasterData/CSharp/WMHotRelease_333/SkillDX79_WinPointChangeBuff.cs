using System.Collections.Generic;

public class SkillDX79_WinPointChangeBuff : BaseSkillStatus
{
	private List<int> _cardIds = new List<int>();

	private int _winPoint;

	private int _index;

	private bool _enable;

	private BlockUnitCtrl _block;

	public SkillDX79_WinPointChangeBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10079;
		GridTarget = gridTarget;
		InitParamInfo(param);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		_block = GridTarget.block;
	}

	private void InitParamInfo(string param)
	{
		string[] array = param.Split(';');
		_winPoint = int.Parse(array[0]);
		_index = int.Parse(array[1]);
		string[] array2 = array[2].Split('#');
		for (int i = 0; i < array2.Length; i++)
		{
			_cardIds.Add(int.Parse(array2[i]));
		}
	}

	public void EnableSelf()
	{
		_enable = true;
		_block.OnEnterBattle(null);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	public override void Destroy()
	{
		base.Destroy();
		_cardIds.Clear();
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		if (!_enable)
		{
			return;
		}
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.isChangePos && !(battleReachGridEvtParam.toPos != GridTarget.gridPos) && GridTarget.hasUnit)
		{
			BaseUnitModel curUnit = GridTarget.curUnit;
			if (_cardIds.Contains(curUnit.cardId) || _cardIds.Contains(0))
			{
				WinPointChangeData battleData = BattleDataPool.Inst.GetBattleData<WinPointChangeData>();
				battleData.Init(_winPoint, GridTarget.gridPos);
				battleData.PreExcute();
				battleReachGridEvtParam.PerformData.AppendPerform(battleData);
				RawUnitDeadCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, GridTarget.block, -1, DamageType.None, forceDead: true);
			}
		}
	}
}
