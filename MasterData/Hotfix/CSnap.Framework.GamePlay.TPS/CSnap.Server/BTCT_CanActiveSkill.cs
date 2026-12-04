using CSnap.Client;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;
using cfg;

namespace CSnap.Server;

[Name("判定技能能否激活", 0)]
[Category("行为树/技能")]
public class BTCT_CanActiveSkill : BT_ConditionTask
{
	[Name("技能Id", 0)]
	public BBParameter<int> SkillId;

	[Name("开启距离检测", 0)]
	public BBParameter<bool> EnableDistanceCheck = true;

	[Name("开启执行成功率检测", 0)]
	public BBParameter<bool> EnableExecuteRateCheck = true;

	[Name("开启射线检测", 0)]
	public BBParameter<bool> EnableRayCheck = true;

	[Name("最小距离", 0)]
	public BBParameter<float> MinDistance;

	[Name("最大距离", 0)]
	public BBParameter<float> MaxDistance;

	[Name("执行成功率", 0)]
	public BBParameter<float> ExecuteRate;

	[Name("射线距离检测", 0)]
	public BBParameter<float> RayDistance;

	[Name("当前目标Id", 0)]
	public BBParameter<int> CurrentTargetId;

	private int m_SkillId;

	protected override string OnInit()
	{
		string result = base.OnInit();
		Refresh();
		return result;
	}

	protected override bool OnCheck()
	{
		if (EnableExecuteRateCheck.value && RandomUtil.worldRandomFloat(0f, 1f) > ExecuteRate.value)
		{
			return false;
		}
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)CurrentTargetId.value);
		if (entity == null)
		{
			return false;
		}
		if (entity != null)
		{
			if (PawnUtil.IsDead(entity))
			{
				return false;
			}
			if (EnableDistanceCheck.value)
			{
				float distance = AIViewUtility.GetDistance(Context.OwnerEntity, entity);
				if (distance < MinDistance.value || distance > MaxDistance.value)
				{
					return false;
				}
			}
			if (EnableRayCheck.value)
			{
				float3 center = AIViewUtility.GetCenter(Context.OwnerEntity);
				float3 center2 = AIViewUtility.GetCenter(entity);
				IPhysicsService service = Context.AttachedEntityWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
				ImpactInfo impactInfo = new ImpactInfo();
				if (service.SingleLineCheck(direction: math.normalize(center2 - center), world: Context.AttachedEntityWorld, startTrace: center, distance: RayDistance.value, traceFlag: PhysicsLayerDefine.GetEnvironmentCheckAllFlag(), impactInfo: ref impactInfo))
				{
					float num = math.length(center - center2);
					if (impactInfo.Distance < num)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public void Refresh()
	{
		if (SkillId.value == 0)
		{
			return;
		}
		Tables tables = null;
		if (Application.isPlaying)
		{
			tables = Context.AttachedEntityWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		}
		else
		{
			tables = PbConfigManager.GetTables();
			if (tables == null)
			{
				return;
			}
		}
		if (tables.TbMonsterActiveSkillConfig.DataMap.TryGetValue(SkillId.value, out var value))
		{
			MinDistance = value.MinDistance;
			MaxDistance = value.MaxDistance;
			ExecuteRate = value.ExecuteRate;
		}
	}
}
