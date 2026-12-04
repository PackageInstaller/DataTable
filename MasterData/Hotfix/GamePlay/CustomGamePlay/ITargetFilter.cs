using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface ITargetFilter
{
	List<Entity> FilterTarget(World world, TargetFilterContext context);

	List<Entity> FilterTargetFromList(World world, List<Entity> list, TargetFilterContext context);
}
