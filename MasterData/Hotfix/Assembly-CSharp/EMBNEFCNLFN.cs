using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;

public class EMBNEFCNLFN : FGICJGNGFLB
{
	public int NKFEIJOOEBF;

	public UIRichText JANNNGIKIHD;

	public NavigableGridLoopMethod CKFJNDLBDCO;

	public NDLPBGGFIIO.BMIKAFKBLKO ALFGDGMLONM;

	public ScrollRect PKFAILNKDKH;

	public void NMMJGBLBMCC()
	{
		JANNNGIKIHD.DBINALOGIDH();
		JANNNGIKIHD.MCLGCBHPCCE.DOPNDNCHIAB = false;
		JANNNGIKIHD.MCLGCBHPCCE.PPJAOBFGOMO = 0;
	}

	public bool NNOKGGENEOD(Vector3 HIBJHKBGELE)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool NDHADJJPAMN(int JINOKPDFADM, int HIHDCPBDGDB)
	{
		bool result = false;
		switch (JINOKPDFADM)
		{
		case -1:
			result = NPDKJJLIDJM();
			break;
		case 1:
			result = BABDJPIMKML();
			break;
		case 0:
			switch (HIHDCPBDGDB)
			{
			case -1:
				result = NPDKJJLIDJM();
				break;
			case 1:
				result = BABDJPIMKML();
				break;
			}
			break;
		}
		return result;
	}

	public void CBFEHLMNHLO()
	{
		JANNNGIKIHD.MCLGCBHPCCE.DOPNDNCHIAB = true;
		JANNNGIKIHD.MCLGCBHPCCE.PPJAOBFGOMO = 0;
		if (ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
		{
			DIAOCBNCOLB();
		}
	}

	public bool FEDNPAPIMFJ()
	{
		return true;
	}

	public bool NPDKJJLIDJM()
	{
		int nKFEIJOOEBF = NKFEIJOOEBF;
		int num = JANNNGIKIHD.LGPAJACHNAB;
		NKFEIJOOEBF = ((CKFJNDLBDCO == NavigableGridLoopMethod.NotLoop) ? Mathf.Clamp(NKFEIJOOEBF - 1, 0, num - 1) : ((NKFEIJOOEBF - 1 + num) % num));
		JANNNGIKIHD.MCLGCBHPCCE.DOPNDNCHIAB = true;
		JANNNGIKIHD.MCLGCBHPCCE.PPJAOBFGOMO = NKFEIJOOEBF;
		if (nKFEIJOOEBF != NKFEIJOOEBF && ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
		{
			DIAOCBNCOLB();
		}
		return nKFEIJOOEBF != NKFEIJOOEBF;
	}

	public bool DEOOHCJODFP()
	{
		return JANNNGIKIHD.MCLGCBHPCCE.DOPNDNCHIAB;
	}

	public EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Read out of bounds.*/;
	}

	public void HAPEFBNPIIL()
	{
	}

	public void LPGHBBNLIFA(UIRichText BBLLPDPGICL, NavigableGridLoopMethod GBOIGONNJND, NDLPBGGFIIO.BMIKAFKBLKO GOGBKHFJKGH, ScrollRect LLDLOFBONIN = null)
	{
		CKFJNDLBDCO = GBOIGONNJND;
		JANNNGIKIHD = BBLLPDPGICL;
		ALFGDGMLONM = GOGBKHFJKGH;
		PKFAILNKDKH = LLDLOFBONIN;
		NKFEIJOOEBF = 0;
	}

	public void GGMBBFPLMHH()
	{
		JANNNGIKIHD = null;
		NKFEIJOOEBF = 0;
		CKFJNDLBDCO = NavigableGridLoopMethod.NotLoop;
		ALFGDGMLONM = NDLPBGGFIIO.BMIKAFKBLKO.Hover;
	}

	public void DIAOCBNCOLB()
	{
		JANNNGIKIHD.INJMMEAGMBA();
	}

	public EMBNEFCNLFN()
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

	public bool BABDJPIMKML()
	{
		int nKFEIJOOEBF = NKFEIJOOEBF;
		int num = JANNNGIKIHD.LGPAJACHNAB;
		NKFEIJOOEBF = ((CKFJNDLBDCO == NavigableGridLoopMethod.NotLoop) ? Mathf.Clamp(NKFEIJOOEBF + 1, 0, num - 1) : ((NKFEIJOOEBF + 1) % num));
		JANNNGIKIHD.MCLGCBHPCCE.DOPNDNCHIAB = true;
		JANNNGIKIHD.MCLGCBHPCCE.PPJAOBFGOMO = NKFEIJOOEBF;
		if (nKFEIJOOEBF != NKFEIJOOEBF && ALFGDGMLONM == NDLPBGGFIIO.BMIKAFKBLKO.Click)
		{
			DIAOCBNCOLB();
		}
		return nKFEIJOOEBF != NKFEIJOOEBF;
	}
}
