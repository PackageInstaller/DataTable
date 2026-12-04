using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_StartPart : BaseBattleCommandView<BattleCommand_StartPart>
{
	private SkillPartConfig partConfig;

	protected override EBattleUpdateType commandType => EBattleUpdateType.StartPart;

	private BattleRenderContrller playCtrl => ctrl;

	public override uint MaxStore => 10u;

	private bool HasTimeline()
	{
		if (partConfig == null)
		{
			SkillConfig config = SkillFactory.GetConfig(command.skillID);
			for (int i = 0; i < config.parts.Count; i++)
			{
				if (config.parts.get_Item(i).guid == command.partGuid)
				{
					partConfig = config.parts.get_Item(i);
					break;
				}
			}
		}
		if (partConfig != null)
		{
			return !string.IsNullOrEmpty(partConfig.timeline);
		}
		return false;
	}

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		if (unit == null || !HasTimeline())
		{
			return;
		}
		BattleTimelineComponent rTimelineComp = unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		rTimelineComp.curPartTargetList = command.targetGuid;
		while (rTimelineComp.curState != BattleTimelineComponent.ETimelineState.Idle)
		{
			await UniTask.Yield();
			cancel.Token.ThrowIfCancellationRequested();
		}
		UILoadingTransition rLoading = null;
		if (unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent).TryGetSkill(command.skillID, out var skill) && skill.skillType == ESkillType.BigSkill && unit.unitType == EUnitType.Hero && !ctrl.data.skipCloseUp)
		{
			ManagerCenter.UI.ShowWindowSync<UILoadingTransition>();
			rLoading = ManagerCenter.UI.GetEntityUI<UILoadingTransition>();
		}
		rLoading?.ShowFadeInEfx(skipStartPhase: false);
		BattleTimelineComponent.TimelineInfo rTimelineInfo;
		try
		{
			rTimelineInfo = await rTimelineComp.PrepareTimelineWithCommand(partConfig.timeline, command);
			cancel.Token.ThrowIfCancellationRequested();
			if (rLoading != null)
			{
				while (rLoading.Phase == UITransition.Phase.Start)
				{
					await UniTask.Yield();
					cancel.Token.ThrowIfCancellationRequested();
				}
				await UniTask.Yield();
				cancel.Token.ThrowIfCancellationRequested();
				rLoading.TryHideFadeInEfx();
			}
		}
		catch (OperationCanceledException)
		{
			rTimelineComp.Stop();
			rLoading?.TryHideFadeInEfx();
			throw;
		}
		rTimelineComp.PlayTimelineWithTimelineInfo(rTimelineInfo, command).Forget();
		playCtrl.sceneCtrl.sceneExposureSkillId = command.skillID;
		List<UnitView> list = ListPool<UnitView>.Get();
		for (int i = 0; i < command.targetGuid.Length; i++)
		{
			for (int j = 0; j < command.targetGuid[i].Count; j++)
			{
				UnitView unit2 = playCtrl.data.GetUnit(command.targetGuid[i].get_Item(j));
				if (unit2 != null)
				{
					list.Add(unit2);
				}
			}
		}
		list.Add(unit);
		LVector2 zero = LVector2.zero;
		for (int k = 0; k < list.Count; k++)
		{
			zero += list.get_Item(k).pos;
		}
		LVector2 lVector = zero / list.Count;
		Vector3 pos = lVector.ToVector3XZ();
		LFloat lFloat = LFloat.zero;
		for (int l = 0; l < list.Count; l++)
		{
			LFloat sqrMagnitude = (lVector - list.get_Item(l).pos).sqrMagnitude;
			if (lFloat < sqrMagnitude)
			{
				lFloat = sqrMagnitude;
			}
		}
		if ((float)(long)lFloat > 30f)
		{
			float fov = Math.Clamp(lFloat.ToFloat() * 10f, 60f, 90f);
			playCtrl.cameraCtrl.SetCameraTargetMainPos(pos, fov);
		}
		ListPool<UnitView>.Put(list);
	}

	public override void OnReset()
	{
		base.OnReset();
		partConfig = null;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
