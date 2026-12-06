using System.Collections.Generic;

public class EnemyBornPointBuff : BaseSkillStatus, IBlockTrigger
{
	private int _startRound;

	private int _roundInterval;

	private int _nextRound;

	private string _unitParams;

	private bool _preShow;

	private BlockUnitView _blockView;

	private bool _needCameraFocusWhenTrigger;

	private int _focusIndex;

	private List<int> _recordNextRound = new List<int>();

	public EnemyBornPointBuff(string param, MapGridItemCtrl gridTarget)
	{
		UndoCtrl.inst.Add(this);
		StatusId = 10034;
		GridTarget = gridTarget;
		Tags.Add(BuffTag.EnemyBornPoint);
		string[] array = param.Split(';');
		_startRound = int.Parse(array[0]);
		_roundInterval = int.Parse(array[1]);
		_unitParams = array[2];
		_nextRound = _startRound;
		if (array.Length > 3)
		{
			_preShow = array[3] == "1";
		}
		InitEventListenerInfo(0, OnBattleRound, this);
		InitEventListenerInfo(74, OnStoryTrigger, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		if (_preShow)
		{
			BlockUnitCtrl block = GridTarget.block;
			if (block != null)
			{
				_blockView = block.blockView;
				BlockUnitModel blockModel = block.blockModel;
				_focusIndex = blockModel.focusIndex;
				_needCameraFocusWhenTrigger = blockModel.needCameraFocusWhenTrigger;
			}
		}
		AddEventListener(performData, 0);
		AddEventListener(performData, 74);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 0);
		RemoveEventListener(performData, 74);
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (!(_unitParams == "0"))
		{
			ShowPreWarningEffect();
			if (RoundManager.inst.CurRound == _nextRound)
			{
				TriggerBorn(battleRoundEvtParam.PerformData);
			}
		}
	}

	private void ShowPreWarningEffect()
	{
		if (_preShow && RoundManager.inst.CurRound == _nextRound - 1)
		{
			MapPointUnitData mapPointUnitData = MapPointUnitData.DeSerialize(1000, _unitParams, '&');
			bool isMonster = Define.CardIdIsMonster(mapPointUnitData.cardId);
			if ((object)_blockView != null)
			{
				_blockView.PlayWarningEffect(show: true, isMonster);
			}
		}
	}

	public void TriggerBorn(PerformData performData)
	{
		if (!(_unitParams == "0"))
		{
			if (GridTarget.hasUnit)
			{
				UpdateNextRound();
			}
			else if (_needCameraFocusWhenTrigger)
			{
				DXWaitBuff.inst.ReadyToTrigger(this);
			}
			else
			{
				Trigger(performData);
			}
		}
	}

	private void OnStoryTrigger(int id, IParam param)
	{
		OnlyGridVectorParam onlyGridVectorParam = param as OnlyGridVectorParam;
		List<GridVector> pos = onlyGridVectorParam.pos;
		for (int i = 0; i < pos.Count; i++)
		{
			if (GridTarget.gridPos == pos.get_Item(i) && !GridTarget.hasUnit)
			{
				PerformData battleData = BattleDataPool.Inst.GetBattleData<PerformData>();
				RawSummonByGridParamCommand.CreateAndExcute(battleData, _unitParams, GridTarget.gridPos);
				UpdateNextRound();
				IReadOnlyList<BattlePerformData> performList = battleData.GetPerformList();
				for (int j = 0; j < performList.Count; j++)
				{
					BattlePerformData battlePerformData = performList.get_Item(j);
					battlePerformData.OnPerform();
				}
				battleData.Clear();
				BattleDataPool.Inst.ClearBattleData(battleData);
				break;
			}
		}
	}

	public void Trigger(PerformData performData)
	{
		RawSummonByGridParamCommand.CreateAndExcute(performData, _unitParams, GridTarget.gridPos);
		UpdateNextRound();
	}

	public int GetFocusIndex()
	{
		return _focusIndex;
	}

	public GridVector GetGridPos()
	{
		return GridTarget.gridPos;
	}

	private void UpdateNextRound()
	{
		if ((object)_blockView != null)
		{
			_blockView.PlayWarningEffect(show: false, isMonster: false);
		}
		if (_roundInterval <= 0)
		{
			_nextRound = -999;
			return;
		}
		if (RoundManager.inst.CurRound < _startRound)
		{
			_nextRound = _startRound + _roundInterval;
		}
		else
		{
			_nextRound += _roundInterval;
		}
		ShowPreWarningEffect();
	}

	public override void Record()
	{
		base.Record();
		_recordNextRound.Record(_nextRound);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _recordNextRound.Undo();
		if (num == -1)
		{
			this.RemoveUndo();
			return;
		}
		if ((object)_blockView != null)
		{
			_blockView.PlayWarningEffect(show: false, isMonster: false);
		}
		_nextRound = num;
		ShowPreWarningEffect();
	}
}
