using System.Collections.Generic;

public class CheckHadBuffLogic : BaseSkillLogic
{
	private bool _checkAttacker;

	private List<int> _buffId = new List<int>();

	private List<BuffTag> _buffTag = new List<BuffTag>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("check_attacker"))
		{
			_checkAttacker = data.SkillParamDic.get_Item("check_attacker").ToString() == "1";
		}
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
				_buffTag.Add((BuffTag)int.Parse(array2[j]));
			}
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseBuffContainer buffContainer;
		if (_checkAttacker)
		{
			BaseUnitCtrl attacker = inputData.Attacker;
			MapGridItemCtrl gridAttacker = inputData.GridAttacker;
			buffContainer = ((!(attacker == null)) ? attacker.BuffContainer : gridAttacker.BuffContainer);
		}
		else
		{
			BaseUnitCtrl target = inputData.Target;
			MapGridItemCtrl gridTarget = inputData.GridTarget;
			buffContainer = ((!(target == null)) ? target.BuffContainer : gridTarget.BuffContainer);
		}
		if (CheckHad(buffContainer))
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}

	private bool CheckHad(BaseBuffContainer buffContainer)
	{
		for (int i = 0; i < _buffId.Count; i++)
		{
			if (buffContainer.CheckHadBuff(_buffId.get_Item(i)))
			{
				return true;
			}
		}
		for (int j = 0; j < _buffTag.Count; j++)
		{
			if (buffContainer.CheckHadBuffTag(_buffTag.get_Item(j)))
			{
				return true;
			}
		}
		return false;
	}

	public override void Clear()
	{
		base.Clear();
		_buffId.Clear();
		_buffTag.Clear();
	}
}
