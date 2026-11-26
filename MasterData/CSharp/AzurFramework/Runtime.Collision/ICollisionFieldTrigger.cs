using System.Collections.Generic;
using Runtime.Geometry;

namespace Runtime.Collision;

public interface ICollisionFieldTrigger : ICollisionTrigger, ICollisionField, ICollisionComponent, IHandles
{
	HashSet<ICollisionProbe> m_TriggeredProbes { get; set; }

	void OnCollisionProbeEnter(ICollisionProbe _probe)
	{
	}

	void OnCollisionProbeExit(ICollisionProbe _probe)
	{
	}
}
