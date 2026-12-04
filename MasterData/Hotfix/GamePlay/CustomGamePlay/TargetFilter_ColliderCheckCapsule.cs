using System;
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[TargetFilter(EFilterType.ColliderBind_CheckCapsule)]
public class TargetFilter_ColliderCheckCapsule : TargetFilter_ColliderBindBase
{
	protected override void OnFilterTarget(World world, TargetFilterContext context)
	{
		throw new NotImplementedException();
	}

	public override void OnReset()
	{
		throw new NotImplementedException();
	}

	protected override void OnFilterTargetFromList(World world, List<Entity> entities, TargetFilterContext context)
	{
		throw new NotImplementedException();
	}
}
