using System.Collections.Generic;

public class Skill10062ReadyState : SkillNeedTargetReadyState
{
	protected override void InitSelectUnit()
	{
		SkillBase skBase = _skill.skBase;
		if (!skBase.IsNeedTarget)
		{
			return;
		}
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		list.AddRange(SkillTargetsHelper.GetSkillTargets(_unit.model, skBase, _unit.model.pos));
		BaseUnitCtrl baseUnitCtrl = null;
		BaseUnitCtrl baseUnitCtrl2 = null;
		BaseUnitCtrl baseUnitCtrl3 = null;
		int num = int.MaxValue;
		BaseUnitCtrl baseUnitCtrl4 = null;
		GridVector pos = _unit.model.pos;
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl5 = list.get_Item(i);
			if (!MapCtrl.inst.IsGridVisible(baseUnitCtrl5.model) || baseUnitCtrl5.model.isBlock)
			{
				continue;
			}
			int num2 = _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl5.model.pos);
			if (num < num2)
			{
				continue;
			}
			num = num2;
			baseUnitCtrl4 = baseUnitCtrl5;
			GridVector pos2 = baseUnitCtrl5.model.pos;
			if (pos2.y == pos.y)
			{
				if ((_unit.view.GetVirtualFaceTo() == FaceTo.Right && pos2.x > pos.x) || (_unit.view.GetVirtualFaceTo() == FaceTo.Left && pos2.x < pos.x))
				{
					baseUnitCtrl = baseUnitCtrl5;
				}
				else
				{
					baseUnitCtrl2 = baseUnitCtrl5;
				}
			}
			else
			{
				baseUnitCtrl3 = baseUnitCtrl5;
			}
		}
		if (baseUnitCtrl != null && baseUnitCtrl.model.pos.ManhattanDistanceTo(pos) == num)
		{
			baseUnitCtrl4 = baseUnitCtrl;
		}
		else
		{
			baseUnitCtrl4 = ((!(baseUnitCtrl3 != null) || baseUnitCtrl3.model.pos.ManhattanDistanceTo(pos) != num) ? baseUnitCtrl2 : baseUnitCtrl3);
		}
		if (baseUnitCtrl4 != null)
		{
			OnSelectTarget(baseUnitCtrl4, baseUnitCtrl4.model.pos);
		}
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		switch (eventType)
		{
		case AIStateEventType.ConfirmIssue:
			if (_selectUnitTarget.Count > 0)
			{
				BaseUnitCtrl baseUnitCtrl = _selectUnitTarget.get_Item(0);
				if (baseUnitCtrl.model.ArmySpecify == ArmySpecify.Heavy)
				{
					ToIssuePerform();
					break;
				}
			}
			if (_selectUnitTarget.Count == 0)
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key81"));
			}
			else
			{
				ToIssuePerform();
			}
			break;
		case AIStateEventType.SelectUnit:
		{
			BaseUnitCtrl selectUnit = (param as SelectUnitEventParam).SelectUnit;
			if (!selectUnit.model.isBlock)
			{
				base.OnStateEvent(eventType, param);
			}
			break;
		}
		default:
			base.OnStateEvent(eventType, param);
			break;
		}
	}
}
