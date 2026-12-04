using System.Collections.Generic;
using CustomGamePlay.Math;

namespace CustomGamePlay;

public interface IDispatchSystem
{
	bool RequestFire(IDispatchRole dispatchRole);

	void RemoveFire(IDispatchRole dispatchRole);

	bool FindWaypointWithBox(MathBounds bounds, EWaypointType waypointType, out List<FWaypointDataHandle> results);
}
