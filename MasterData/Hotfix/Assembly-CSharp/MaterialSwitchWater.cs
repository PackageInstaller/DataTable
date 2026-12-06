using UnityEngine;

public class MaterialSwitchWater : MonoBehaviour
{
	private struct DEAAPBILJMA
	{
		public bool EAAIFCKKHMB;
	}

	private WaterSystem PEONMCMMPKO;

	private DEAAPBILJMA DKOFACNCNOM;

	private void OnDestroy()
	{
		if (!(PEONMCMMPKO == null))
		{
			PEONMCMMPKO.UseShorelineRendering = DKOFACNCNOM.EAAIFCKKHMB;
		}
	}

	public MaterialSwitchWater()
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

	public void LIDKPKDDMFC()
	{
		EKKEMPJHGOD(CEHMKNNKPME: false);
	}

	public void EKKEMPJHGOD(bool CEHMKNNKPME)
	{
		if (CEHMKNNKPME)
		{
			PEONMCMMPKO.UseShorelineRendering = DKOFACNCNOM.EAAIFCKKHMB;
		}
		else
		{
			PEONMCMMPKO.UseShorelineRendering = false;
		}
	}

	private void OnEnable()
	{
		PEONMCMMPKO = GetComponent<WaterSystem>();
		FJMACDDPOMC();
	}

	public void JGILBMMCOOD()
	{
		EKKEMPJHGOD(CEHMKNNKPME: true);
	}

	public void FJMACDDPOMC()
	{
		if (!(PEONMCMMPKO == null))
		{
			DKOFACNCNOM = default;
			DKOFACNCNOM.EAAIFCKKHMB = PEONMCMMPKO.UseShorelineRendering;
		}
	}
}
