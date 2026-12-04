using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_SkillEffectiveStart : BaseBattleCommandView<BattleCommand_SkillEffectiveStart>
{
	private long partGUID;

	protected override EBattleUpdateType commandType => EBattleUpdateType.SkillEffectiveStart;

	public override uint MaxStore => 10u;

	protected override void OnInitialize(BattleCommand_SkillEffectiveStart command, int executor)
	{
		base.OnInitialize(command, executor);
		partGUID = command.part;
	}

	public override void OnReset()
	{
		base.OnReset();
		partGUID = 0L;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		CancellationTokenSource rCancel = cancel;
		if (unit == null)
		{
			return;
		}
		await base.OnPlayUpdate(unit);
		BattleTimelineComponent rTimelineComp = unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		if (rTimelineComp.curTimelinePart != partGUID)
		{
			return;
		}
		while (rTimelineComp.curState != BattleTimelineComponent.ETimelineState.Idle && rTimelineComp.curTimelineSignaleTrigger < command.index)
		{
			await UniTask.Yield();
			if (rCancel.IsCancellationRequested)
			{
				rCancel.Throw();
				return;
			}
		}
		if (rTimelineComp.curTimeline == null)
		{
			return;
		}
		rTimelineComp.curEffectiveIndex = command.index;
		rTimelineComp.curEffectiveDelay = 0;
		int curEffectiveIndex = rTimelineComp.curEffectiveIndex;
		List<ExSignalEmitterData> effectSignals = rTimelineComp.curTimeline.effectSignals;
		if (effectSignals == null || curEffectiveIndex < 0 || curEffectiveIndex >= effectSignals.Count)
		{
			return;
		}
		ExSignalEmitterData exSignalEmitterData = effectSignals.get_Item(curEffectiveIndex);
		int nCmdGuid = command.responseGuid;
		if (exSignalEmitterData == null || exSignalEmitterData.type != EExSignalType.SkillEffect)
		{
			return;
		}
		int[] paramInt = exSignalEmitterData.paramInt;
		ESignalSkillEffectType eSignalSkillEffectType = ((paramInt != null && paramInt.Length != 0) ? ((ESignalSkillEffectType)exSignalEmitterData.paramInt[0]) : ESignalSkillEffectType.Normal);
		string[] paramStr = exSignalEmitterData.paramStr;
		int[] paramInt2 = exSignalEmitterData.paramInt;
		_ = exSignalEmitterData.paramBool;
		if (paramInt2 != null && paramInt2.Length != 0 && (eSignalSkillEffectType == ESignalSkillEffectType.Normal || (eSignalSkillEffectType == ESignalSkillEffectType.Delay && paramInt2.Length > 2 && paramInt2[2] == 0)) && ctrl.queueCtrl.InWaitingQueue())
		{
			LogGame.LogWarning($"[{unit.roleName}-{unit.configID}]技能[Id:{command.skillId},Part:{command.part}]" + $"信号点[{command.index}]类型[{eSignalSkillEffectType}]为即时表现，但仍有 waiting 未播放完，请检查信号点配置。");
		}
		switch (eSignalSkillEffectType)
		{
		case ESignalSkillEffectType.Delay:
			if (paramInt2.Get(1) == -1)
			{
				string text = paramStr.Get(0);
				if (!string.IsNullOrEmpty(text))
				{
					unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent).AddTimelineEffect(text, rTimelineComp.curPartTargetPos.ToVector3XZ(), isLoop: false);
				}
			}
			break;
		case ESignalSkillEffectType.Bullet:
			if (paramInt2.Get(2) < 0)
			{
				BulletComponent component = unit.GetComponent<BulletComponent>(ETComponentType.BulletComponent);
				Vector3 startDeviation = new Vector3((float)paramInt2.Get(4) / 100f, (float)paramInt2.Get(5) / 100f, (float)paramInt2.Get(6) / 100f);
				Vector3 endDeviation = new Vector3((float)paramInt2.Get(7) / 100f, (float)paramInt2.Get(8) / 100f, (float)paramInt2.Get(9) / 100f);
				int num = paramInt2.Get(10);
				string effectName = paramStr.Get(0);
				if (num > 1)
				{
					int nIndex = ctrl.data.random.Range(0, num);
					effectName = paramStr.Get(nIndex);
				}
				BattleRenderContrller rCtrl = ctrl;
				component.AddBulletToPos(effectName, paramInt2.Get(1), startDeviation, endDeviation, rTimelineComp.curPartTargetPos.ToVector3XZ(), (float)paramInt2.Get(3) / 1000f, () =>
				{
					rCtrl.queueCtrl.OnWaitComplete(nCmdGuid);
				}, (float)paramInt2.Get(11) / 1000f);
				ctrl?.queueCtrl.RegisterWaitingQueue(nCmdGuid);
			}
			break;
		}
	}
}
