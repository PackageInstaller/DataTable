using System.Collections.Generic;

public class SkillDX74_ActionAgainBuff : BaseSkillStatus
{
	private List<ArmyType> _armyTypes = new List<ArmyType>();

	private List<int> _corps = new List<int>();

	public SkillDX74_ActionAgainBuff(string param, MapGridItemCtrl gridTarget)
	{
		StatusId = 10074;
		GridTarget = gridTarget;
		string[] array = param.Split(';');
		int num = 0;
		string text = array[num++];
		if (text != "-1")
		{
			string[] array2 = text.Split(',');
			for (int i = 0; i < array2.Length; i++)
			{
				_armyTypes.Add((ArmyType)int.Parse(array2[i]));
			}
		}
		string text2 = array[num++];
		if (text2 != "-1")
		{
			string[] array3 = text2.Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				_corps.Add(int.Parse(array3[j]));
			}
		}
		InitEventListenerInfo(15, OnUnitActEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 15);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 15);
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (!GridTarget.hasUnit)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitActEndEvtParam.dynamicId);
		if (IsTargetValide(unitCtrl))
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = unitCtrl;
			if (battleUnitActEndEvtParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam))
			{
				RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, null, GridTarget, StatusId);
			}
		}
	}

	private bool IsTargetValide(BaseUnitCtrl target)
	{
		if (_armyTypes.Count > 0)
		{
			bool flag = false;
			List<ArmyType> armyTypes = target.model.ArmyTypes;
			for (int i = 0; i < _armyTypes.Count; i++)
			{
				for (int j = 0; j < armyTypes.Count; j++)
				{
					if (_armyTypes.get_Item(i) == armyTypes.get_Item(j))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				return false;
			}
		}
		if (_corps.Count > 0 && !_corps.Contains(target.model.unitForcesData.corpsIndex))
		{
			return false;
		}
		return true;
	}
}
