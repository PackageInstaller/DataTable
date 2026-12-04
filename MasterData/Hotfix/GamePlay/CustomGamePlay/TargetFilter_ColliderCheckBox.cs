#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.ColliderBind_CheckBox)]
public class TargetFilter_ColliderCheckBox : TargetFilter_ColliderBindBase
{
	private BoxTargetFilterParams mBoxFilterParams;

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		mBoxFilterParams = default;
		mBoxFilterParams.ColliderCheckType = filterConfig.ColliderCheckType;
		if (filterConfig.ParamA == null || filterConfig.ParamA.Count < 1)
		{
			mBoxFilterParams.LayerMask = 0;
		}
		else
		{
			mBoxFilterParams.LayerMask = filterConfig.ParamA[0];
		}
		if (filterConfig.ParamB == null || filterConfig.ParamB.Count < 3)
		{
			mBoxFilterParams.startPos = float3.zero;
		}
		else
		{
			mBoxFilterParams.startPos = new float3((float)filterConfig.ParamB[0] * 0.001f, (float)filterConfig.ParamB[1] * 0.001f, (float)filterConfig.ParamB[2] * 0.001f);
		}
		List<int> paramC = filterConfig.ParamC;
		if (paramC == null || paramC.Count < 3)
		{
			mBoxFilterParams.halfExtents = new float3(1f, 1f, 1f);
		}
		else
		{
			mBoxFilterParams.halfExtents = new float3((float)paramC[0] * 0.001f, (float)paramC[1] * 0.001f, (float)paramC[2] * 0.001f);
		}
		if (filterConfig.ParamD == null || filterConfig.ParamD.Count < 3)
		{
			mBoxFilterParams.extendDir = float3.forward;
		}
		else
		{
			mBoxFilterParams.extendDir = new float3((float)filterConfig.ParamD[0] * 0.001f, (float)filterConfig.ParamD[1] * 0.001f, (float)filterConfig.ParamD[2] * 0.001f);
		}
		List<int> paramE = filterConfig.ParamE;
		if (paramE == null || paramE.Count < 1)
		{
			mBoxFilterParams.extendLen = 0f;
		}
		else
		{
			mBoxFilterParams.extendLen = (float)paramE[0] * 0.001f;
		}
		IsCheckBlock = filterConfig.ParamF.Count > 0 && filterConfig.ParamF[0] > 0;
	}

	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
		ResultList.Clear();
		int aoeCheckAllFlag = PhysicsLayerDefine.GetAoeCheckAllFlag((ETeam)TeamUtils.GetTeamGroupId(world, context.ConditionEntityID));
		bool bIsIgnoreDetailCheck = true;
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		if (mPhysicsService == null)
		{
			Log.Error($"[TargetFilter]: {ConfigId} TargetFilter_ColliderCheckBox Init Error");
			return;
		}
		ColliderBindFilterParamsExtend colliderBindParamsExtend = context.ColliderBindParamsExtend;
		float3 startCheckPosition = colliderBindParamsExtend.StartCheckPosition;
		float3 float5 = mBoxFilterParams.halfExtents;
		if (context.IsOverrideRadius)
		{
			float5 = new float3(context.OverrideRadius, context.OverrideRadius, context.OverrideRadius);
		}
		quaternion quaternion2 = quaternion.LookRotationSafe(math.normalizesafe(colliderBindParamsExtend.StartCheckDirNormal, float3.forward), float3.up);
		if (!mBoxFilterParams.startPos.Equals(float3.zero))
		{
			startCheckPosition += math.mul(quaternion2, mBoxFilterParams.startPos);
		}
		if ((float)mBoxFilterParams.maxDistance < 0.001f)
		{
			mBoxFilterParams.maxDistance = math.clamp((int)math.length(float5) / 2, 1, 99);
		}
		_ = TargetFilterContext.isDebugTargetFilter;
		if (mPhysicsService.OverlapBoxNonAlloc(world, startCheckPosition, float5, quaternion2, aoeCheckAllFlag, ref impactList, CoarseFilterCount, bIsIgnoreDetailCheck, isDrawDebug: true, DebugColor.kColorMagenta, 1f) > 0)
		{
			CollectHitEntities(world, impactList, ref ResultList);
		}
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
		if (ResultList.Count > CoarseFilterCount)
		{
			ResultList.RemoveRange(CoarseFilterCount, ResultList.Count - CoarseFilterCount);
		}
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
		OnFilterTarget(world, context);
		for (int num = ResultList.Count - 1; num >= 0; num--)
		{
			if (!entities.Contains(ResultList[num]))
			{
				ResultList.RemoveAt(num);
			}
		}
	}

	protected override void OnFilterTargetFromList(World world, Entity[] entities, TargetFilterContext context)
	{
		OnFilterTarget(world, context);
		for (int num = ResultList.Count - 1; num >= 0; num--)
		{
			if (!Enumerable.Contains(entities, ResultList[num]))
			{
				ResultList.RemoveAt(num);
			}
		}
	}

	public override void OnReset()
	{
	}
}
