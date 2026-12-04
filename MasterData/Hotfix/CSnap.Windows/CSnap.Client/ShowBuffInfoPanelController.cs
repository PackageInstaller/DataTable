using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class ShowBuffInfoPanelController : APanelController
{
	private MonoShowBuffInfoPanelController monoData;

	private bool configInit;

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoShowBuffInfoPanelController>();
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		AddUpdate();
	}

	protected void TryInitConfigInfo(BuffShowControllerSingletonComponent component)
	{
		if (!configInit)
		{
			monoData.transMirrorCenter.localScale = (component.IsMirror ? new Vector3(-1f, 1f, 1f) : Vector3.one);
			monoData.transOffsetCenter.localPosition = component.Offset.ToVector2();
			monoData.transOffsetCenter.localScale = new Vector3(component.scale, component.scale, 1f);
		}
		configInit = true;
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		BuffShowControllerSingletonComponent singletonComponent = world.GetSingletonComponent<BuffShowControllerSingletonComponent>();
		if (singletonComponent.BuffID == 0)
		{
			return;
		}
		Entity currentRoleEntity = XSingleton<HudDataManager>.Instance.GetCurrentRoleEntity();
		if (currentRoleEntity != null)
		{
			PassiveSkillBase passiveSkill = PassiveSkillUtils.GetPassiveSkill(world, currentRoleEntity.ID, singletonComponent.BuffID);
			if (passiveSkill == null)
			{
				Hide();
				configInit = false;
			}
			else
			{
				TryInitConfigInfo(singletonComponent);
				Show();
				monoData.imgType0Fill.fillAmount = passiveSkill.GetPassiveSkillDuration() / passiveSkill.GetPassiveSkillMaxDuration();
			}
		}
	}
}
