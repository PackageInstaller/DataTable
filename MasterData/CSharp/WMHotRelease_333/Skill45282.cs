using System.Collections.Generic;

public class Skill45282 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private int _restarterBuffId = 501;

	private List<int> _sisterIds = new List<int> { 60032, 60033, 60034, 60039, 60040, 60041 };

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(39, OnBeforeDead, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 39);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 39);
	}

	private void OnBeforeDead(int id, IParam param)
	{
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		if (beforeUnitDeadEvtParam.dynamicId != _dynamicId)
		{
			return;
		}
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<BaseUnitCtrl> allUnitByType = UnitManager.Inst.GetAllUnitByType(_unit.model.unitForce);
		for (int i = 0; i < allUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allUnitByType.get_Item(i);
			if (_sisterIds.Contains(baseUnitCtrl.model.cardId) && !baseUnitCtrl.model.IsDead)
			{
				list.Add(baseUnitCtrl);
			}
		}
		bool flag = true;
		for (int j = 0; j < list.Count; j++)
		{
			BaseUnitCtrl baseUnitCtrl2 = list.get_Item(j);
			if (baseUnitCtrl2.model.dynamicId != _unit.model.dynamicId && !baseUnitCtrl2.BuffContainer.CheckHadBuff(_restarterBuffId))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			for (int k = 0; k < list.Count; k++)
			{
				BaseUnitCtrl baseUnitCtrl3 = list.get_Item(k);
				if (baseUnitCtrl3.model.dynamicId != _unit.model.dynamicId)
				{
					RawUnitDeadCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, baseUnitCtrl3, -1, DamageType.None, forceDead: true);
				}
			}
		}
		else
		{
			RawSetAttributeCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _dynamicId, _unit, AttributeType.Hp, 1);
			RawAddBuffCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
