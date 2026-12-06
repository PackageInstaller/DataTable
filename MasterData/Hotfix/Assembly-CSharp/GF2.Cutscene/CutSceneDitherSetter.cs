using UnityEngine;

namespace GF2.Cutscene;

public class CutSceneDitherSetter : MonoBehaviour
{
	private DitherSetting GPFJHIMAHKJ;

	private float DFDPANIDEHF;

	private void Start()
	{
		GPFJHIMAHKJ = gameObject.GetComponent<DitherSetting>();
		if (GPFJHIMAHKJ != null)
		{
			DFDPANIDEHF = GPFJHIMAHKJ.holographicIntensity;
			GPFJHIMAHKJ.shouldHolographic = true;
			GPFJHIMAHKJ.APNGOKOPEDD();
		}
	}

	private void Update()
	{
		if (GPFJHIMAHKJ != null && !Mathf.Approximately(DFDPANIDEHF, GPFJHIMAHKJ.holographicIntensity))
		{
			GPFJHIMAHKJ.APNGOKOPEDD();
		}
	}

	public CutSceneDitherSetter()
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
}
