using UnityEngine;

public sealed class GPOEIGMBKID
{
	private float JIOMLGDEHIO;

	private float PGFPFCAHPJF;

	private float DCDGDHECCAH;

	private int FLIPKDHDJBM;

	private int NKEHEPCKPOP;

	public int CIBBNOEGKFJ => NKEHEPCKPOP;

	public float EEPGMBAHLID => JIOMLGDEHIO;

	public float GIEFCEBIPEH => PGFPFCAHPJF;

	public int IFBPONLCFLK => FLIPKDHDJBM;

	private IBGFNPCIFKD ABBBFHPLNFL(float MDIJHOFAPFM)
	{
		if (ADKLCKAGMEH())
		{
			JIOMLGDEHIO += MDIJHOFAPFM;
			if (JIOMLGDEHIO >= 1.5f)
			{
				JIOMLGDEHIO = 0f;
				return IBGFNPCIFKD.KeyCombo;
			}
		}
		else
		{
			JIOMLGDEHIO = 0f;
		}
		if (Input.touchCount >= 4)
		{
			PGFPFCAHPJF += MDIJHOFAPFM;
			if (PGFPFCAHPJF >= 1.5f)
			{
				PGFPFCAHPJF = 0f;
				return IBGFNPCIFKD.MultiTouch;
			}
		}
		else
		{
			PGFPFCAHPJF = 0f;
		}
		return IBGFNPCIFKD.None;
	}

	private IBGFNPCIFKD CPKODPHDAJM(float MDIJHOFAPFM, float PPNDCONPOFJ)
	{
		if (PPNDCONPOFJ < 10f)
		{
			FLIPKDHDJBM = 0;
			DCDGDHECCAH = 0f;
			return IBGFNPCIFKD.None;
		}
		if (FLIPKDHDJBM > 0)
		{
			DCDGDHECCAH += MDIJHOFAPFM;
			if (DCDGDHECCAH > 3f)
			{
				FLIPKDHDJBM = 0;
				DCDGDHECCAH = 0f;
			}
		}
		if (!PJCKBLPCDGL())
		{
			return IBGFNPCIFKD.None;
		}
		FLIPKDHDJBM++;
		if (FLIPKDHDJBM < 8)
		{
			return IBGFNPCIFKD.None;
		}
		FLIPKDHDJBM = 0;
		DCDGDHECCAH = 0f;
		return IBGFNPCIFKD.RageTap;
	}

	public IBGFNPCIFKD EHGMILFHLOA(float MDIJHOFAPFM, float PPNDCONPOFJ)
	{
		IBGFNPCIFKD iBGFNPCIFKD = ABBBFHPLNFL(MDIJHOFAPFM);
		if (iBGFNPCIFKD == IBGFNPCIFKD.None)
		{
			iBGFNPCIFKD = CPKODPHDAJM(MDIJHOFAPFM, PPNDCONPOFJ);
		}
		if (iBGFNPCIFKD != IBGFNPCIFKD.None)
		{
			NKEHEPCKPOP++;
		}
		return iBGFNPCIFKD;
	}

	public GPOEIGMBKID()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private static bool PJCKBLPCDGL()
	{
		if (Input.GetMouseButtonDown(0))
		{
			return true;
		}
		int touchCount = Input.touchCount;
		for (int i = 0; i < touchCount; i++)
		{
			if (Input.GetTouch(i).phase == TouchPhase.Began)
			{
				return true;
			}
		}
		return false;
	}

	private static bool ADKLCKAGMEH()
	{
		if (!Input.GetKey(KeyCode.LeftAlt))
		{
			return false;
		}
		return Input.GetKey(KeyCode.F10);
	}

	public void GGMBBFPLMHH()
	{
		JIOMLGDEHIO = 0f;
		PGFPFCAHPJF = 0f;
		DCDGDHECCAH = 0f;
		FLIPKDHDJBM = 0;
	}
}
