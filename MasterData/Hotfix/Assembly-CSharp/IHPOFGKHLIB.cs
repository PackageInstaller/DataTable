using System.Collections.Generic;
using CommonFrameWork;

public class IHPOFGKHLIB : global::EDELCGCIDME<LDLDDKKCPLH>
{
	private bool JOOGCPECIOF;

	public string MOLMKCBPIAH => HOMJKCMHFCE.OEFJKLGKDEC(450082);

	public IHPOFGKHLIB()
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

	public void JDFJOKBIIHK(List<LDLDDKKCPLH> JPFCMHEDDEJ, bool JOOGCPECIOF)
	{
		this.JOOGCPECIOF = JOOGCPECIOF;
		JPFCMHEDDEJ.Sort(JDFJOKBIIHK);
	}

	private int JDFJOKBIIHK(LDLDDKKCPLH EPKAPFGDHLC, LDLDDKKCPLH JEOBKKJDPFE)
	{
		bool flag = Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(EPKAPFGDHLC);
		bool value = Singleton<OILGONAIODM>.Instance.JEAKDGJKIBP(JEOBKKJDPFE);
		int num = flag.CompareTo(value);
		if (num != 0)
		{
			return num;
		}
		int num2 = -EPKAPFGDHLC.LLHOLOLDGHL.CompareTo(JEOBKKJDPFE.LLHOLOLDGHL);
		if (num2 == 0)
		{
			num2 = -EPKAPFGDHLC.HDLBLNMJEIF.CompareTo(JEOBKKJDPFE.HDLBLNMJEIF);
		}
		if (num2 == 0)
		{
			num2 = EPKAPFGDHLC.IHCHOJFOAAJ.CompareTo(JEOBKKJDPFE.IHCHOJFOAAJ);
		}
		if (JOOGCPECIOF)
		{
			num2 = -num2;
		}
		return num2;
	}
}
