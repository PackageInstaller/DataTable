using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[BuffType(EBuffTypeEnum.TickRecoverHealth)]
public class TickRecoverHealthBuff : BuffBase
{
	protected override void OnExecute()
	{
		if (AttchWorld != null && (AttchWorld.IsRunningDedicatedServer() || AttchWorld.IsStandalone))
		{
			int num = buffModel.buffCfg.LogicParamA[0];
			float num2 = (float)buffModel.buffCfg.EffectParamA[0] * 0.001f;
			if (num == 1)
			{
				num2 = GamePlayStaticUtils.GetFinalPropertyValue(AttchWorld, carrierEntity.ID, EPropertyEnum.MaxHealth) * num2;
			}
			ApplyHealInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealInfo>();
			oneObject.HealNum.ArmorNum = 0f;
			oneObject.HealNum.HealthNum = num2;
			oneObject.TargetEntityId = carrierEntity.ID;
			oneObject.CasterEntityId = casterEntityID;
			oneObject.OriginalSenderId = casterEntityID;
			oneObject.HealWay = EHealWay.Buff;
			oneObject.BDSource = BDSource;
			GamePlayStaticUtils.ApplyHealEffectTo(AttchWorld, oneObject);
		}
	}

	public override void OnTick()
	{
		OnExecute();
	}
}
