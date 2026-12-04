#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[TargetFilter(EFilterType.ColliderBind_CheckSphere)]
public class TargetFilter_ColliderCheckSphere : TargetFilter_ColliderBindBase
{
	private SphereTargetFilterParams _sphereTargetFilterParams;

	public override void Init(World world, TargetFilterConfig filterConfig)
	{
		base.Init(world, filterConfig);
		_sphereTargetFilterParams = default;
		_sphereTargetFilterParams.ColliderCheckType = filterConfig.ColliderCheckType;
		List<int> paramA = filterConfig.ParamA;
		if (paramA == null || paramA.Count < 1)
		{
			_sphereTargetFilterParams.LayerMask = 0;
		}
		else
		{
			_sphereTargetFilterParams.LayerMask = paramA[0];
		}
		if (filterConfig.ParamB == null || filterConfig.ParamB.Count < 3)
		{
			_sphereTargetFilterParams.startPos = float3.zero;
		}
		else
		{
			_sphereTargetFilterParams.startPos = new float3((float)filterConfig.ParamB[0] * 0.001f, (float)filterConfig.ParamB[1] * 0.001f, (float)filterConfig.ParamB[2] * 0.001f);
		}
		if (filterConfig.ParamC == null || filterConfig.ParamC.Count < 0)
		{
			_sphereTargetFilterParams.radius = 1f;
			Log.Error($"[TargetFilter]: {ConfigId} ColliderBind_CheckCapsule filterConfigParamC 不符合配置类型，伤害半径默认还原为1");
		}
		else
		{
			_sphereTargetFilterParams.radius = (float)filterConfig.ParamC[0] * 0.001f;
		}
		if (filterConfig.ParamD == null || filterConfig.ParamD.Count < 3)
		{
			_sphereTargetFilterParams.extendDir = float3.forward;
		}
		else
		{
			_sphereTargetFilterParams.extendDir = new float3(filterConfig.ParamD[0], filterConfig.ParamD[1], filterConfig.ParamD[2]);
		}
		if (filterConfig.ParamE == null || filterConfig.ParamE.Count < 1)
		{
			_sphereTargetFilterParams.extendLen = 0f;
		}
		else
		{
			_sphereTargetFilterParams.extendLen = (float)filterConfig.ParamE[0] * 0.001f;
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
		float radius = _sphereTargetFilterParams.radius;
		if (context.IsOverrideRadius)
		{
			radius = context.OverrideRadius;
		}
		if (!_sphereTargetFilterParams.startPos.Equals(float3.zero))
		{
			float3 forward = math.normalize(colliderBindParamsExtend.StartCheckDirNormal);
			quaternion q = quaternion.LookRotation(forward, forward.Equals(float3.up) ? float3.forward : float3.up);
			startCheckPosition += math.mul(q, _sphereTargetFilterParams.startPos);
		}
		_ = TargetFilterContext.isDebugTargetFilter;
		if (mPhysicsService.OverlapSphereNonAlloc(world, startCheckPosition, radius, aoeCheckAllFlag, ref impactList, CoarseFilterCount, bIsIgnoreDetailCheck, isDrawDebug: true, DebugColor.kColorMagenta, 1f) > 0)
		{
			CollectHitEntities(world, impactList, ref ResultList);
			CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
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
