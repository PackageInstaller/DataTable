using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public interface IPhysicsService : IService
{
	int GetLayerMask(int traceFlag);

	bool SphereCheck(World world, float3 startTrace, float3 endTrace, float radius, int traceFlag, ref float3 hitPosition);

	bool SphereCheck(World world, float3 startTrace, float3 endTrace, float radius, int traceFlag, ref float3 hitPosition, ref float3 hitNormal);

	bool SphereCheck(World world, float3 startTrace, float3 direction, float radius, float distance, int traceFlag, ref float3 hitPosition, ref float3 hitNormal);

	bool SphereCheck(World world, float3 startTrace, float3 direction, float radius, float distance, int traceFlag, ref ImpactInfo impactInfo);

	bool SingleLineCheck(World world, float3 startTrace, float3 endTrace, int traceFlag, ref ImpactInfo impactInfo);

	bool SingleLineCheck(World world, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo, bool bDrawLine = false, DebugColor color = DebugColor.kColorGreen, float duration = 5f);

	bool SingleLineCheckWithIgnore(World world, float3 startTrace, float3 endTrace, int traceFlag, ref ImpactInfo impactInfo, List<uint> entityIdsToIgnore);

	bool SingleLineCheckWithIgnore(World world, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo, List<uint> entityIdsToIgnore, bool bDrawLine = false, DebugColor color = DebugColor.kColorGreen, float duration = 5f);

	bool MultiLineCheck(World world, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList, bool blockByStaticActor = false);

	int OverlapSphereNonAlloc(World world, float3 startPos, float radius, int traceFlag, ref List<ImpactInfo> impactList, int maxCount, bool bIsIgnoreDetailCheck = false, bool isDrawDebug = false, DebugColor color = DebugColor.kColorBlue, float duration = 0f);

	int BoxCastNonAlloc(World world, float3 startPos, float3 halfExtents, float3 direction, quaternion orientation, float maxDistance, int traceFlag, ref List<ImpactInfo> impactList, int maxCount, bool bIsIgnoreDetailCheck = false, bool isDrawDebug = false, DebugColor color = DebugColor.kColorBlue, float duration = 0f);

	int OverlapBoxNonAlloc(World world, float3 startPos, float3 halfExtents, quaternion orientation, int traceFlag, ref List<ImpactInfo> impactList, int maxCount, bool bIsIgnoreDetailCheck = false, bool isDrawDebug = false, DebugColor color = DebugColor.kColorBlue, float duration = 0f);

	int SingleLineCheckNonAllocWithIgnore(World world, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList, int maxCheckCount, List<uint> entityIdsToIgnore, bool bDrawLine = false, DebugColor debugColor = DebugColor.kColorGreen, float duration = 5f);

	void DrawLine(float3 start, float3 end, DebugColor color, float duration = 0f);

	bool MultiLineCheckNoPhysics(World world, uint pawnEntityID, float3 startTrace, float3 direction, float distance, int obstacleFlag, ref List<ImpactInfo> impactList);

	void FilterCannotPenetrateColliders(World world, int bulletPenetrateLevel, ref List<ImpactInfo> impactList);

	bool SingleLineCheckNoPhysics(World world, uint pawnEntityID, float3 startTrace, float3 direction, float distance, int obstacleFlag, ref ImpactInfo impactInfo);

	bool SingleLineCheckNoPhysics(World world, uint pawnEntityID, float3 startTrace, float3 direction, float distance, int obstacleFlag, ref ImpactInfo impactInfo, bool bDrawLine = false, DebugColor color = DebugColor.kColorGray, float duration = 5f);

	bool LaunchProjectile(out float3 velocity, float3 start, float3 end, float pitchAngle = 45f, float gravityAbs = 9.81f)
	{
		float x = math.radians(pitchAngle);
		float3 x2 = end - start;
		x2.y = 0f;
		float num = math.length(x2);
		x2 = math.normalize(x2);
		x2.y = math.tan(x);
		x2 = (velocity = math.normalize(x2));
		float num2 = math.sin(x) * num - math.cos(x) * (end - start).y;
		if (num2 <= 0f)
		{
			num2 = math.sin(x) * num;
		}
		float num3 = math.cos(x);
		if (num3 != 0f)
		{
			float num4 = math.sqrt(2f * num2 / gravityAbs / num3);
			float num5 = num / num4 / num3;
			velocity = x2 * num5;
			return true;
		}
		return false;
	}

	bool ScreenDiskDetect(World world, float diameterRatio, float maxDistance, IMatcher matcher, ref List<Entity> entityList);
}
