using System;
using System.Text;
using CSnap.Core;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using cfg.common;

namespace CSnap.Client;

public class DebugUIPanelController : APanelController
{
	private MonoDebugUIPanelController monoData;

	private StringBuilder sb = new StringBuilder();

	protected override void OnOpen()
	{
		base.OnOpen();
		AddUpdate(4);
	}

	protected override void OnClose()
	{
		base.OnClose();
		RemoveUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		if (entity == null)
		{
			return;
		}
		uint currentRoleEntityId = entity.GetComponent<PlayerCurrentRoleComponent, Game>().CurrentRoleEntityId;
		Entity entity2 = world.GetEntity(currentRoleEntityId);
		if (entity2 == null)
		{
			return;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, currentRoleEntityId, EPropertyEnum.Health);
		float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(world, currentRoleEntityId, EPropertyEnum.Armor);
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(entity2, world);
		float num = 0f;
		float num2 = 0f;
		if (currentWeaponEntity != null)
		{
			num = WeaponUtil.GetFinalFireInterval(world, entity2, currentWeaponEntity);
			num2 = WeaponUtil.GetDebugWeaponReloadTime(world, currentWeaponEntity);
		}
		float desiredMaxSpeed = entity2.GetComponent<VelocityComponent, Game>().DesiredMaxSpeed;
		float finalPropertyValue3 = GamePlayStaticUtils.GetFinalPropertyValue(world, currentRoleEntityId, EPropertyEnum.MoveSpeedRate);
		float num3 = 0f;
		if (entity2.GetComponent<VelocityComponent, Game>() != null)
		{
			num3 = math.length(entity2.GetComponent<VelocityComponent, Game>().ActualVelocity);
		}
		string text = $"Hp:{finalPropertyValue} 甲:{finalPropertyValue2} 射速:{num:F3} 换弹:{num2:F3} 移速:{num3:F3} 移速上限:{desiredMaxSpeed:F3}*(1+{finalPropertyValue3:F3})\n";
		for (int i = 0; i < PropertyGmInfo.PropertyList.Count; i++)
		{
			if (Enum.IsDefined(typeof(EPropertyEnum), PropertyGmInfo.PropertyList.get_Item(i)))
			{
				EPropertyEnum propertyEnum = (EPropertyEnum)PropertyGmInfo.PropertyList.get_Item(i);
				string text2 = propertyEnum.ToString();
				float finalPropertyValue4 = GamePlayStaticUtils.GetFinalPropertyValue(world, currentRoleEntityId, propertyEnum);
				text = text + text2 + ":" + finalPropertyValue4.ToString("F3") + " ";
			}
		}
		monoData.txtPlayerState.text = text;
		PrintPassive(entity2);
		PrintBuff(entity2);
	}

	private void PrintPassive(Entity roleEntity)
	{
		PassiveSkillComponent component = roleEntity.GetComponent<PassiveSkillComponent>();
		if (component == null)
		{
			monoData.txtPassive.SetText(string.Empty);
			return;
		}
		sb.Clear();
		sb.Append("Passive:\n");
		foreach (PassiveSkillBase allSkill in component.PassiveSkillComp.AllSkillList)
		{
			if (allSkill.IsRunning)
			{
				sb.Append(allSkill.SkillID).Append(" : ").Append(allSkill.RankFactor.Modify(1).ToString("F2"))
					.Append(" ")
					.Append(allSkill.GetPassiveSkillStack())
					.Append("\n");
			}
		}
		monoData.txtPassive.SetText(sb.ToString());
	}

	private void PrintBuff(Entity roleEntity)
	{
		BuffComponent component = roleEntity.GetComponent<BuffComponent>();
		if (component == null)
		{
			monoData.txtBuff.SetText(string.Empty);
			return;
		}
		sb.Clear();
		sb.Append("Buff:\n");
		foreach (BuffBase buffInstance in component.AppendBuffData.buffInstanceList)
		{
			if (buffInstance.bIsActive)
			{
				sb.Append(buffInstance.buffID).Append(" : ").Append(buffInstance.RankFactor.Modify(1).ToString("F2"))
					.Append(" ")
					.Append(buffInstance.stack);
				if (buffInstance is PropertyChangeBuff propertyChangeBuff)
				{
					sb.Append(" ").Append((EPropertyEnum)buffInstance.buffModel.buffCfg.LogicParamA.GetByIndex(0));
					sb.Append("\n       修改属性量:").Append(propertyChangeBuff.GetDebugModifyNum().ToString("F3"));
				}
				sb.Append("\n");
			}
		}
		monoData.txtBuff.SetText(sb.ToString());
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoDebugUIPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
