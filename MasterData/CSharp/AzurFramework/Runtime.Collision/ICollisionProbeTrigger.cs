using System.Collections.Generic;

namespace Runtime.Collision;

public interface ICollisionProbeTrigger : ICollisionTrigger, ICollisionProbe, ICollisionComponent
{
	HashSet<ICollisionField> m_TriggeredFields { get; set; }

	void OnCollisionFieldEnter(ICollisionField _field)
	{
	}

	void OnCollisionFieldExit(ICollisionField _field)
	{
	}
}
