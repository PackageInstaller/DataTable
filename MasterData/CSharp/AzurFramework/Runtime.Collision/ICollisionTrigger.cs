using System.Collections.Generic;

namespace Runtime.Collision;

public interface ICollisionTrigger
{
	bool m_Triggered { get; set; }

	HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	bool IsUnregistered => m_TriggerComparision == null;

	void OnCollisionEnter()
	{
	}

	void OnCollisionExit()
	{
	}
}
