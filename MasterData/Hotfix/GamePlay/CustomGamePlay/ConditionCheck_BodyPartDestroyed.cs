using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckBodyPartDestroyed)]
public class ConditionCheck_BodyPartDestroyed : ConditionCheckBase
{
	private int condition_CheckLogic;

	private int valueA;

	private bool isAll;

	private List<int> parts;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		valueA = initParam.ParamA.GetByIndex(0);
		isAll = initParam.ParamB.Count == 0;
		parts = initParam.ParamB;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		int num = condition_CheckLogic;
		Entity entity = world.GetEntity(targetId);
		if (entity == null)
		{
			return false;
		}
		MonsterInfoComponent component = entity.GetComponent<MonsterInfoComponent, Game>();
		if (component == null)
		{
			return false;
		}
		int num2 = 0;
		if (isAll)
		{
			if (component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.LeftArmMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.LeftArmHealth), 0f))
			{
				num2++;
			}
			if (component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.RightArmMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.RightArmHealth), 0f))
			{
				num2++;
			}
			if (component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.LeftLegMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.LeftLegHealth), 0f))
			{
				num2++;
			}
			if (component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.RightLegMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.RightLegHealth), 0f))
			{
				num2++;
			}
			if (BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.ExtraMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.ExtraHealth), 0f))
			{
				num2++;
			}
			if (component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.HeadMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.HeadHealth), 0f))
			{
				num2++;
			}
		}
		else
		{
			foreach (int part in parts)
			{
				bool flag = false;
				switch (part)
				{
				case 1:
					flag = component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.LeftArmMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.LeftArmHealth), 0f);
					break;
				case 2:
					flag = component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.RightArmMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.RightArmHealth), 0f);
					break;
				case 3:
					flag = component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.LeftLegMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.LeftLegHealth), 0f);
					break;
				case 4:
					flag = component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.RightLegMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.RightLegHealth), 0f);
					break;
				case 5:
					flag = BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.ExtraMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.ExtraHealth), 0f);
					break;
				case 6:
					flag = component.IsCollapse && BDUtils.ApproximatelyGreater(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.HeadMaxHealth), 0f) && BDUtils.ApproximatelyLessEqual(GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.HeadHealth), 0f);
					break;
				}
				if (flag)
				{
					num2++;
				}
			}
		}
		return num switch
		{
			0 => num2 == valueA, 
			1 => num2 > valueA, 
			_ => num2 < valueA, 
		};
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		valueA = 0;
		isAll = false;
		parts = null;
	}
}
