using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;

public abstract class FCLKCDJPPHF : IComparable<FCLKCDJPPHF>
{
	[CompilerGenerated]
	private int EEHILFMHHOH__BackingField;

	protected LLLAEFENGBB DOOKDDOEPED;

	protected AFNMFPNNDPL DOICEOFMLPP;

	private NHBONKELLDN OMHKNCEOJCI;

	private bool PNPKGJGDIMB;

	private Queue<FCLKCDJPPHF> OAFOCFDGDMA;

	private FCLKCDJPPHF AAFEICPPBHN;

	private int PIBHGJKIHIO;

	public int BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public int GMMDDKGEFAI => OMHKNCEOJCI?.OPPJLAANDMD ?? 0;

	public void GCOIBHGFMOC()
	{
		PPKNAEJKNGH();
		MHEEICBDOEE();
		DOOKDDOEPED = null;
		PNPKGJGDIMB = false;
		PIBHGJKIHIO = 0;
	}

	protected abstract void LFKEJNDEGJI(NHBONKELLDN DMLAAAJAFLL);

	public bool KELAGKMBLLE()
	{
		if (PNPKGJGDIMB)
		{
			return !EOJIPODNELM();
		}
		return false;
	}

	private bool AHELADKLKPE()
	{
		if (OAFOCFDGDMA == null || OAFOCFDGDMA.Count <= 0)
		{
			return false;
		}
		AAFEICPPBHN = OAFOCFDGDMA.Dequeue();
		try
		{
			AAFEICPPBHN.DGFCIHCNDKP();
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
			HPGJCBDMGDJ(AAFEICPPBHN);
			AAFEICPPBHN = null;
			return AHELADKLKPE();
		}
		return true;
	}

	protected FCLKCDJPPHF()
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

	public void PKBKGFGNFBL(NHBONKELLDN DMLAAAJAFLL)
	{
		OMHKNCEOJCI = DMLAAAJAFLL;
		LFKEJNDEGJI(DMLAAAJAFLL);
	}

	internal void OLJACLNGNHB(float PHLIBECGKMO)
	{
		if (MODBCLJOAEF(PHLIBECGKMO))
		{
			if (!PNPKGJGDIMB)
			{
				Update(PHLIBECGKMO);
			}
			MODBCLJOAEF(PHLIBECGKMO);
		}
	}

	private bool EOJIPODNELM()
	{
		if (AAFEICPPBHN != null)
		{
			return true;
		}
		if (OAFOCFDGDMA != null)
		{
			return OAFOCFDGDMA.Count > 0;
		}
		return false;
	}

	private bool MODBCLJOAEF(float PHLIBECGKMO)
	{
		if (AAFEICPPBHN != null)
		{
			AAFEICPPBHN.OLJACLNGNHB(PHLIBECGKMO);
			if (!AAFEICPPBHN.KELAGKMBLLE())
			{
				return false;
			}
			HPGJCBDMGDJ(AAFEICPPBHN);
			AAFEICPPBHN = null;
		}
		while (AHELADKLKPE())
		{
			AAFEICPPBHN.OLJACLNGNHB(PHLIBECGKMO);
			if (!AAFEICPPBHN.KELAGKMBLLE())
			{
				return false;
			}
			HPGJCBDMGDJ(AAFEICPPBHN);
			AAFEICPPBHN = null;
		}
		return true;
	}

	private void HPGJCBDMGDJ(FCLKCDJPPHF CALAGKJPPDG)
	{
		DOICEOFMLPP.JFLHDOOOPHJ().NDJJMMKBONO(CALAGKJPPDG);
	}

	public override string ToString()
	{
		if (OMHKNCEOJCI != null)
		{
			return OMHKNCEOJCI.ToString();
		}
		return GetType().Name + "没有任务执行数据！！！";
	}

	public abstract void Update(float PHLIBECGKMO);

	public void LPGHBBNLIFA(LLLAEFENGBB DOOKDDOEPED, AFNMFPNNDPL DOICEOFMLPP, int HNPMAKOFEGO)
	{
		BJHIGAPDGBP = HNPMAKOFEGO;
		this.DOOKDDOEPED = DOOKDDOEPED;
		this.DOICEOFMLPP = DOICEOFMLPP;
		PNPKGJGDIMB = false;
		PIBHGJKIHIO = 0;
		AAFEICPPBHN = null;
		OAFOCFDGDMA?.Clear();
		FAGHHFMMNLH();
	}

	public abstract void MHEEICBDOEE();

	protected virtual void FAGHHFMMNLH()
	{
	}

	public int CompareTo(FCLKCDJPPHF FAGMGGJEEDO)
	{
		if (this == FAGMGGJEEDO)
		{
			return 0;
		}
		if (FAGMGGJEEDO == null)
		{
			return 1;
		}
		int num = -GMMDDKGEFAI.CompareTo(FAGMGGJEEDO.GMMDDKGEFAI);
		if (num == 0)
		{
			num = BJHIGAPDGBP.CompareTo(FAGMGGJEEDO.BJHIGAPDGBP);
		}
		return num;
	}

	public void KIOIBELLMGP(NHBONKELLDN OMHKNCEOJCI)
	{
		if (OMHKNCEOJCI == null || DOICEOFMLPP == null)
		{
			return;
		}
		FCLKCDJPPHF fCLKCDJPPHF = DOICEOFMLPP.JFLHDOOOPHJ().IKMNEAFHKNE(OMHKNCEOJCI);
		if (fCLKCDJPPHF != null)
		{
			fCLKCDJPPHF.LPGHBBNLIFA(DOOKDDOEPED, DOICEOFMLPP, PIBHGJKIHIO++);
			fCLKCDJPPHF.PKBKGFGNFBL(OMHKNCEOJCI);
			if (OAFOCFDGDMA == null)
			{
				OAFOCFDGDMA = new Queue<FCLKCDJPPHF>();
			}
			OAFOCFDGDMA.Enqueue(fCLKCDJPPHF);
		}
	}

	public abstract void DGFCIHCNDKP();

	private void PPKNAEJKNGH()
	{
		if (AAFEICPPBHN != null)
		{
			HPGJCBDMGDJ(AAFEICPPBHN);
			AAFEICPPBHN = null;
		}
		if (OAFOCFDGDMA != null)
		{
			while (OAFOCFDGDMA.Count > 0)
			{
				HPGJCBDMGDJ(OAFOCFDGDMA.Dequeue());
			}
		}
	}

	public void HHJFKIFEALP()
	{
		PNPKGJGDIMB = true;
	}
}
