using System.Collections.Generic;
using UnityEngine;

public class Skill20114 : ActiveSkillCtrl
{
	private float _attriPercent = 0.9f;

	private int _cardId = 1996;

	private VirtualMoveComponent _virtualMoveComponent;

	private Dictionary<AttributeType, int> _setAttribute = new Dictionary<AttributeType, int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_virtualMoveComponent = new VirtualMoveComponent();
		_virtualMoveComponent.Init(_unit, skill.ID, () =>
		{
			InActive();
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		}, () =>
		{
			Active();
			BattleUI.inst.SelectUnitUIAnim.UpdateSelfAppendSkillState(_unit, SkillInfo);
		});
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		base.GetSkillPerform(data, targets);
		EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
		enterExtraActionParam.Attacker = _unit;
		enterExtraActionParam.TeleportState = AIState.Gun88mmExtraActionTeleportState;
		data.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
		MapGridItemCtrl mapGridItemCtrl = targets.get_Item(0);
		BaseUnitModel model = _unit.model;
		int value = Mathf.FloorToInt((float)(int)model.MaxHp * _attriPercent);
		int value2 = Mathf.FloorToInt((float)model.GetOrigin(AttributeType.WeaponForce) * 0.5f);
		int value3 = Mathf.FloorToInt((float)model.GetOrigin(AttributeType.Defense) * 0.5f);
		int value4 = Mathf.FloorToInt((float)model.GetOrigin(AttributeType.Destroy) * 0.5f);
		int value5 = Mathf.FloorToInt((float)model.GetOrigin(AttributeType.FireCtrl) * 0.5f);
		int value6 = Mathf.FloorToInt((float)model.GetOrigin(AttributeType.MotorValue) * 0.5f);
		_setAttribute.Add(AttributeType.Hp, value);
		_setAttribute.Add(AttributeType.WeaponForce, value2);
		_setAttribute.Add(AttributeType.Defense, value3);
		_setAttribute.Add(AttributeType.Destroy, value4);
		_setAttribute.Add(AttributeType.FireCtrl, value5);
		_setAttribute.Add(AttributeType.MotorValue, value6);
		int elite = model.Info.Elite;
		int level = model.Info.level;
		int skinId = ((model.Info.SkinId != 3) ? 1 : 2);
		BaseUnitCtrl target = RawSummonCommand.CreateAndExcute(data, _unit, mapGridItemCtrl.gridPos, SkillInfo.ID, _cardId, isMonster: false, elite, level, skinId, _setAttribute);
		RawAddBuffCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.BuffData.get_Item(0));
		_setAttribute.Clear();
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	protected override void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
		_virtualMoveComponent.End();
	}
}
