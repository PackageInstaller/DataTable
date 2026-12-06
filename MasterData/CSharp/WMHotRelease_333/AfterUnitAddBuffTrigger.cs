using System.Collections.Generic;

public class AfterUnitAddBuffTrigger : BaseTrigger
{
	private List<int> _buffId = new List<int>();

	private Dictionary<BuffTag, int> _buffTag = new Dictionary<BuffTag, int>();

	private bool _needSelf;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("buff_id"))
		{
			string[] array = data.SkillParamDic.get_Item("buff_id").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_buffId.Add(int.Parse(array[i]));
			}
		}
		if (data.SkillParamDic.ContainsKey("buff_tag"))
		{
			string[] array2 = data.SkillParamDic.get_Item("buff_tag").ToString().Split(',');
			for (int j = 0; j < array2.Length; j++)
			{
				_buffTag.Add((BuffTag)int.Parse(array2[j]), 0);
			}
		}
		if (data.SkillParamDic.ContainsKey("need_self"))
		{
			_needSelf = data.SkillParamDic.get_Item("need_self").ToString() == "1";
		}
		InitEventListenerInfo(67, OnStatusAdd, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 67);
		return PerformData.NextPerform[0];
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (_buffId.Count > 0 && !_buffId.Contains(onStatusAddParam.StatusId))
		{
			return;
		}
		if (_buffTag.Count > 0)
		{
			bool flag = false;
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(onStatusAddParam.StatusId);
			for (int i = 0; i < skillStatusInfo.Tags.Count; i++)
			{
				BuffTag key = skillStatusInfo.Tags.get_Item(i);
				if (_buffTag.ContainsKey(key))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		if ((!_needSelf || onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId) && _skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = onStatusAddParam.Attacker;
			battleData.Target = onStatusAddParam.Target;
			_skillDriver.DriverExcute(onStatusAddParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 67);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
