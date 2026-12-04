using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public interface IBeAttackAbleColliderDetailHandler
{
	bool SingleLineCheckDetails(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo);

	bool MultiLineCheckDetails(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList);
}
