using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_SkillEffectiveResponseStart : BaseBattleCommandView<BattleCommand_SkillEffectiveResponseStart>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.SkillEffectiveResponseStart;

	public override uint MaxStore => 10u;

	public override void Free()
	{
		ClassPool.Put(this);
	}

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		await base.OnPlayUpdate(unit);
		BattleData data = ctrl.data;
		BattleTimelineComponent rTimelineComp = unit.GetComponent<BattleTimelineComponent>(ETComponentType.BattleTimelineComponent);
		if (rTimelineComp.curTimelinePart != command.part)
		{
			RegisterImmediateFallback();
			return;
		}
		BattleRenderQueueController rQueueCtrl = ctrl.queueCtrl;
		UnitView rDefender = data.GetUnit(command.targetID);
		ESignalSkillEffectType rSignalType = ESignalSkillEffectType.Normal;
		string[] rStrArr = null;
		int[] rIntArr = null;
		bool[] rBoolArr = null;
		CatapultSignalConfig config = null;
		int nCmdGuid = command.responseGuid;
		if (rTimelineComp.curTimeline != null)
		{
			int curEffectiveIndex = rTimelineComp.curEffectiveIndex;
			List<ExSignalEmitterData> effectSignals = rTimelineComp.curTimeline.effectSignals;
			if (effectSignals != null && curEffectiveIndex >= 0 && curEffectiveIndex < effectSignals.Count)
			{
				ExSignalEmitterData exSignalEmitterData = effectSignals.get_Item(curEffectiveIndex);
				if (exSignalEmitterData != null && exSignalEmitterData.type == EExSignalType.SkillEffect)
				{
					int[] paramInt = exSignalEmitterData.paramInt;
					rSignalType = ((paramInt != null && paramInt.Length != 0) ? ((ESignalSkillEffectType)exSignalEmitterData.paramInt[0]) : ESignalSkillEffectType.Normal);
					rStrArr = exSignalEmitterData.paramStr;
					rIntArr = exSignalEmitterData.paramInt;
					rBoolArr = exSignalEmitterData.paramBool;
					config = exSignalEmitterData.catapultSignalConfig;
				}
			}
		}
		if (rIntArr == null || rIntArr.Length == 0 || (rSignalType == ESignalSkillEffectType.Delay && rIntArr.Length <= 2))
		{
			RegisterImmediateFallback();
		}
		ISerializeCustomPOD serializeCustomPOD = command.data?.pod;
		if (!(serializeCustomPOD is ImpactResponse impactResponse))
		{
			if (!(serializeCustomPOD is TotemResponse totemResponse))
			{
				if (!(serializeCustomPOD is SummonResponse summonResponse))
				{
					if (serializeCustomPOD is CatapultResponse resp)
					{
						if (rSignalType == ESignalSkillEffectType.Catapult)
						{
							unit.GetComponent<BulletComponent>(ETComponentType.BulletComponent).AddCatapultBullet(resp, config, 0);
						}
						else
						{
							LogGame.LogError("弹射不支持的信号点类型:" + rSignalType);
						}
					}
				}
				else
				{
					UnitView rUnit = UnitViewFactory.CreateBattleUnitView(summonResponse.unit, unit.teamIndex);
					rUnit.summoner = summonResponse.summonerGuid;
					if (summonResponse.isTotem)
					{
						rUnit.unitType = EUnitType.Totem;
					}
					data.AddUnit(rUnit);
					await rUnit.InitializeView();
					rUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).Enable();
				}
			}
			else
			{
				UnitView unit2 = data.GetUnit(totemResponse.summonerGuid);
				TotemView totemView = UnitViewFactory.CreateBattleTotemView(totemResponse, unit.teamIndex, unit2);
				totemView.summoner = totemResponse.summonerGuid;
				totemView.InitializeView().Forget();
				data.AddUnit(totemView);
			}
		}
		else
		{
			unit.GetComponent<BattleImpactComponent>(ETComponentType.BattleImpactComponent).Impact(impactResponse.targetPos, impactResponse.speed, impactResponse.aspect).Forget();
		}
		switch (rSignalType)
		{
		case ESignalSkillEffectType.Bullet:
		{
			int num = rIntArr.Get(2);
			if (num >= 0)
			{
				BulletComponent component = unit.GetComponent<BulletComponent>(ETComponentType.BulletComponent);
				Vector3 startDeviation = new Vector3((float)rIntArr.Get(4) / 100f, (float)rIntArr.Get(5) / 100f, (float)rIntArr.Get(6) / 100f);
				Vector3 endDeviation = new Vector3((float)rIntArr.Get(7) / 100f, (float)rIntArr.Get(8) / 100f, (float)rIntArr.Get(9) / 100f);
				int num2 = rIntArr.Get(10);
				string effectName = rStrArr.Get(0);
				if (num2 > 1)
				{
					int nIndex = ctrl.data.random.Range(0, num2);
					effectName = rStrArr.Get(nIndex);
				}
				BattleRenderContrller rController = ctrl;
				component.AddBulletToTarget(effectName, rIntArr.Get(1), startDeviation, endDeviation, rDefender, num, (float)rIntArr.Get(3) / 1000f, () =>
				{
					rController.queueCtrl?.OnWaitComplete(nCmdGuid);
				}, (float)rIntArr.Get(11) / 1000f);
				rQueueCtrl.RegisterWaitingQueue(nCmdGuid);
			}
			break;
		}
		case ESignalSkillEffectType.Delay:
		{
			int num3 = rIntArr.Get(1);
			Vector3 shifting = new Vector3((float)rIntArr.Get(3) / 100f, (float)rIntArr.Get(4) / 100f, (float)rIntArr.Get(5) / 100f);
			if (num3 >= 0)
			{
				string text2 = rStrArr.Get(0);
				if (!string.IsNullOrEmpty(text2))
				{
					EffectComponent component2 = unit.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
					EffectComponent component3 = rDefender.GetComponent<EffectComponent>(ETComponentType.EffectComponent);
					string roleEffectPath = component2.GetRoleEffectPath(text2);
					BattleViewBindPointComponent component4 = rDefender.GetComponent<BattleViewBindPointComponent>(ETComponentType.BattleViewBindPointComponent);
					component3.AddTimelineEffectWithPath(roleEffectPath, num3, EVFXSpace.Local, isLoop: false, 0f, byTimelineTrack: false, component4, shifting);
				}
			}
			int num4 = rIntArr.Get(2);
			if (num4 > 0 && rBoolArr != null && rBoolArr.Length != 0 && rBoolArr[0])
			{
				rTimelineComp.curEffectiveDelay += num4;
				num4 = rTimelineComp.curEffectiveDelay;
			}
			if (num4 > 0)
			{
				BattleRenderContrller rRenderController = ctrl;
				rQueueCtrl.RegisterWaitingQueue(nCmdGuid);
				BattleClientUtil.DelayInvoke(num4, () =>
				{
					rRenderController.queueCtrl?.OnWaitComplete(nCmdGuid);
				}).Forget();
			}
			break;
		}
		case ESignalSkillEffectType.WaitCallback:
		{
			string text = rStrArr.Get(0);
			if (!string.IsNullOrEmpty(text))
			{
				rTimelineComp.AddWaitingQueue(text, command.responseGuid);
			}
			break;
		}
		case ESignalSkillEffectType.Normal:
			break;
		}
	}

	private void RegisterImmediateFallback()
	{
		if (!isPlayingByWait)
		{
			BattleRenderQueueController queueCtrl = ctrl.queueCtrl;
			int responseGuid = command.responseGuid;
			queueCtrl.RegisterWaitingQueue(responseGuid);
			queueCtrl.OnWaitComplete(responseGuid);
		}
	}
}
