using UnityEngine;

namespace com.csnap.framework.Vehicle;

public interface IAboard
{
	void InitAboard();

	void OnAboardTriggerStay(Collider collider);

	uint AboardCheck();
}
