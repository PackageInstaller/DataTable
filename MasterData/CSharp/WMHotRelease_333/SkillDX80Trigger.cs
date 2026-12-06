using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class SkillDX80Trigger : IUndo
{
	private List<SkillDX80_BornPointBuff> _dx80Buffs = new List<SkillDX80_BornPointBuff>();

	private int _triggerTimes;

	private List<int> _record = new List<int>();

	public static SkillDX80Trigger inst
	{
		[CompilerGenerated]
		get
		{
			return MapGridLayout.inst.skillDX80Trigger;
		}
	}

	public SkillDX80Trigger()
	{
		if (BattleEventSystem.Inst != null)
		{
			UndoCtrl.inst.Add(this);
			BattleEventSystem.Inst.AddEventListener(47, OnProcessEnd, this);
		}
	}

	public void DestroySelf()
	{
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.RemoveEventListener(47, OnProcessEnd, this);
		}
	}

	public void AddDX80Grid(SkillDX80_BornPointBuff buff)
	{
		_dx80Buffs.Add(buff);
	}

	private void OnProcessEnd(int id, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		TryTrigger(battleProcessEndParam.PerformData);
	}

	private void TryTrigger(PerformData performData)
	{
		List<SkillDX80_BornPointBuff> list = new List<SkillDX80_BornPointBuff>();
		int count = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.enemyUnitForces, exceptBlock: true).Count;
		if (count <= 1)
		{
			_triggerTimes++;
			for (int i = 0; i < _dx80Buffs.Count; i++)
			{
				if (_dx80Buffs.get_Item(i).CanTrigger(_triggerTimes))
				{
					list.Add(_dx80Buffs.get_Item(i));
				}
			}
		}
		if (list.Count > 0)
		{
			WaitPerformData.Create(performData, 2.5f);
			CameraFocusData battleData = BattleDataPool.Inst.GetBattleData<CameraFocusData>();
			battleData.focusPos = GetGridsCenter(list);
			performData.AppendPerform(battleData);
			for (int j = 0; j < list.Count; j++)
			{
				list.get_Item(j).Trigger(performData);
			}
		}
	}

	private GridVector GetGridsCenter(List<SkillDX80_BornPointBuff> triggerBuffs)
	{
		GridVector zero = GridVector.zero;
		int count = triggerBuffs.Count;
		for (int i = 0; i < count; i++)
		{
			zero += triggerBuffs.get_Item(i).GridTarget.gridPos;
		}
		zero.x /= count;
		zero.y /= count;
		return zero;
	}

	public void Undo(PerformData performData)
	{
		int num = _record.Undo();
		if (num == -1)
		{
			this.RemoveUndo();
		}
		else
		{
			_triggerTimes = num;
		}
	}

	public void Record()
	{
		_record.Record(_triggerTimes);
	}
}
