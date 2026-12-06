using System;
using System.Runtime.CompilerServices;
using LogEngine;

public abstract class FFKENNGPGKI : EAGONPKPDJM
{
	protected HNPDBOFHFHA JPOCADNPBHI;

	[CompilerGenerated]
	private LICEBHBMGND OJCDEKEIBJH__BackingField;

	private Action<bool> NBMEINEPCOJ;

	private Action IMBKIJDAKPD;

	protected LICEBHBMGND FGCLOMIKALL
	{
		[CompilerGenerated]
		get
		{
			return OJCDEKEIBJH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OJCDEKEIBJH__BackingField = value;
		}
	}

	public abstract LGAFFKLLECD PGCPEMEDFHF { get; }

	public virtual float FHGIFFCLNHN
	{
		get
		{
			/*Error: stloc 48 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	protected void PEFMBBAICOH(bool PLDNADKNAIA)
	{
		Action<bool> nBMEINEPCOJ = NBMEINEPCOJ;
		NBMEINEPCOJ = null;
		nBMEINEPCOJ?.Invoke(PLDNADKNAIA);
	}

	public void GCOIBHGFMOC()
	{
		NBMEINEPCOJ = null;
		IMBKIJDAKPD = null;
		MHEEICBDOEE();
		JPOCADNPBHI = null;
	}

	protected abstract void HPEMFOAJBLD();

	public void IBFNLPOKECA(Action<bool> NBMEINEPCOJ, Action IMBKIJDAKPD = null)
	{
		this.NBMEINEPCOJ = NBMEINEPCOJ;
		this.IMBKIJDAKPD = IMBKIJDAKPD;
		HPEMFOAJBLD();
	}

	protected abstract void MHEEICBDOEE();

	public void LPGHBBNLIFA(HNPDBOFHFHA DMLAAAJAFLL, LICEBHBMGND PHCODAGHAGI)
	{
		JPOCADNPBHI = DMLAAAJAFLL;
		FGCLOMIKALL = PHCODAGHAGI;
		LoggerHelper.Info($"[LobbyTutorial][Action] 创建 type={PGCPEMEDFHF}, page={JPOCADNPBHI.IHCHOJFOAAJ}");
		FAGHHFMMNLH();
	}

	protected FFKENNGPGKI()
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

	protected abstract void FAGHHFMMNLH();

	protected void HEFLDBKJEJB()
	{
		Action iMBKIJDAKPD = IMBKIJDAKPD;
		IMBKIJDAKPD = null;
		iMBKIJDAKPD?.Invoke();
	}

	public abstract void OFCHJEBIIKP();
}
