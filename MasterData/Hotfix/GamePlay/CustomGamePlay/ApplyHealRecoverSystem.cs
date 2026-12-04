using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class ApplyHealRecoverSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public ApplyHealRecoverSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	protected override void Execute(Entity entity)
	{
		World world = GetWorld();
		if (!world.IsRunningClient() || world.IsStandalone)
		{
			base.Execute(entity);
		}
	}

	public void Initialize()
	{
	}

	private void RealApplyHealEffect(World world, uint targetEntityId, uint entityId, uint senderId)
	{
		float num = 0f;
		float num2 = 0f;
		List<int> tags = new List<int>();
		float num3 = num;
		float num4 = num2;
		if (1 != 0)
		{
			num3 = GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, EPropertyEnum.MaxHealth) * num;
			num4 = GamePlayStaticUtils.GetFinalPropertyValue(world, entityId, EPropertyEnum.MaxArmor) * num2;
		}
		ApplyHealInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealInfo>();
		oneObject.HealNum.HealthNum = num3;
		oneObject.HealNum.ArmorNum = num4;
		oneObject.TargetEntityId = targetEntityId;
		oneObject.CasterEntityId = entityId;
		oneObject.HealWay = EHealWay.Auto;
		oneObject.SetGamePlayTagContainer(world, tags);
		GamePlayStaticUtils.ApplyHealEffectTo(world, oneObject);
	}
}
