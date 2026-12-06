using System.Collections.Generic;
using UnityEngine;

public class SkillDX35_OnBuildDestroyBuff : BaseSkillStatus, ITrigger
{
	private List<MapGridItemCtrl> _bornPointCtrls = new List<MapGridItemCtrl>();

	private List<BaseUnitCtrl> _relationBlocks = new List<BaseUnitCtrl>();

	private GridVector _depotPos;

	private bool _initFailed;

	public SkillDX35_OnBuildDestroyBuff(string param, MapGridItemCtrl gridTarget)
	{
		UndoCtrl.inst.Add(this);
		StatusId = 10035;
		GridTarget = gridTarget;
		_depotPos = gridTarget.gridPos;
		if (string.IsNullOrEmpty(param) || param == "0")
		{
			Debug.LogError("兵站没有配置关联的刷兵点,所在位置:" + _depotPos);
			base.Destroy();
			_initFailed = true;
			return;
		}
		string[] array = param.Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			GridVector pos = GridVector.FromString(array[i]);
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
			if (byPos != null)
			{
				_bornPointCtrls.Add(byPos);
				BaseUnitCtrl block = byPos.block;
				if (block != null)
				{
					_relationBlocks.Add(block);
				}
			}
		}
		InitEventListenerInfo(4, OnUnitDead, this);
		InitEventListenerInfo(75, OnBlockSelect, this);
		InitEventListenerInfo(76, OnBlockDeselect, this);
	}

	public bool InitFailed()
	{
		return _initFailed;
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 4);
		AddEventListener(performData, 75);
		AddEventListener(performData, 76);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 4);
		RemoveEventListener(performData, 75);
		RemoveEventListener(performData, 76);
	}

	private void OnBlockSelect(int id, IParam param)
	{
		BattleClickUnitEventParam battleClickUnitEventParam = param as BattleClickUnitEventParam;
		if (_depotPos == battleClickUnitEventParam.unitPos)
		{
			SetBlocksHighlightState(highlight: true);
		}
	}

	private void OnBlockDeselect(int id, IParam param)
	{
		BattleClickUnitEventParam battleClickUnitEventParam = param as BattleClickUnitEventParam;
		if (_depotPos == battleClickUnitEventParam.unitPos)
		{
			SetBlocksHighlightState(highlight: false);
		}
	}

	private void SetBlocksHighlightState(bool highlight)
	{
		for (int i = 0; i < _relationBlocks.Count; i++)
		{
			((BlockUnitView)_relationBlocks.get_Item(i).view).PlayHighlightEffect(highlight);
		}
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		int victimDynamicId = battleUnitDeadEvtParam.victimDynamicId;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(victimDynamicId);
		if (!(unitCtrl.model.pos == _depotPos))
		{
			return;
		}
		List<BlockUnitView> list = new List<BlockUnitView>();
		for (int i = 0; i < _bornPointCtrls.Count; i++)
		{
			List<BaseSkillStatus> hadTagBuff = _bornPointCtrls.get_Item(i).BuffContainer.GetHadTagBuff(BuffTag.EnemyBornPoint);
			for (int j = 0; j < hadTagBuff.Count; j++)
			{
				RawRemoveBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, _bornPointCtrls.get_Item(i), hadTagBuff.get_Item(j).StatusId);
			}
			list.Add(_bornPointCtrls.get_Item(i).block.blockView);
		}
		ShowBlockDisapearEffectData battleData = BattleDataPool.Inst.GetBattleData<ShowBlockDisapearEffectData>();
		battleData.Init(list, 3f);
		battleUnitDeadEvtParam.PerformData.AppendPerform(battleData);
		WaitPerformData.Create(battleUnitDeadEvtParam.PerformData, 1f);
		for (int k = 0; k < _bornPointCtrls.Count; k++)
		{
			BaseUnitCtrl block = _bornPointCtrls.get_Item(k).block;
			RawUnitDeadCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, block, -1, DamageType.None, forceDead: true);
		}
		RawRemoveBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, GridTarget, StatusId);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
