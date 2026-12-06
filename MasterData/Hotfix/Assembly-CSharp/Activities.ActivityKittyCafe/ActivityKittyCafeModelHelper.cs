using UnityEngine;

namespace Activities.ActivityKittyCafe;

public class ActivityKittyCafeModelHelper : MonoBehaviour
{
	public Transform MoveZoneA;

	public Transform MoveZoneB;

	public ActivityKittyCafeModelHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool DKNADMDPEPM(Vector3 IGPEAMDAAAF)
	{
		Vector3 position = MoveZoneA.position;
		Vector3 position2 = MoveZoneB.position;
		if (IGPEAMDAAAF.x >= position.x && IGPEAMDAAAF.x <= position2.x && IGPEAMDAAAF.y >= position.y)
		{
			return IGPEAMDAAAF.y <= position2.y;
		}
		return false;
	}
}
