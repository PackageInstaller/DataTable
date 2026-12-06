using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public abstract class CNIGJLLFHJL : JDLFPCJFJHK
{
	protected JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.BEPFMHLBBOM PDCPNCHGPCL;

	protected uint CCPBMMPLHCM;

	protected JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP LOLNHBBNLIL;

	private Action CFAILBKCLAI;

	private List<AJKNCHEJGEA> CODBJBELDJC;

	[CompilerGenerated]
	private bool MPGLEMIPMDJ__BackingField;

	public bool OGLKPEKPCIA
	{
		[CompilerGenerated]
		get
		{
			return MPGLEMIPMDJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MPGLEMIPMDJ__BackingField = value;
		}
	}

	protected CNIGJLLFHJL()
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

	public void GCOIBHGFMOC()
	{
		MHEEICBDOEE();
	}

	public void DGFCIHCNDKP(JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.BEPFMHLBBOM PLDNADKNAIA, uint MDLHFMFOMDH, Action NBMEINEPCOJ)
	{
		OGLKPEKPCIA = false;
		PDCPNCHGPCL = PLDNADKNAIA;
		CCPBMMPLHCM = MDLHFMFOMDH;
		CFAILBKCLAI = NBMEINEPCOJ;
		HPEMFOAJBLD(PDCPNCHGPCL);
	}

	protected abstract void HPEMFOAJBLD(JBMCOJOIJKO.FNFAPNNDOMG.HNAFMFPLIFC.NEGJIGMKIEN.BEPFMHLBBOM PLDNADKNAIA);

	protected abstract void EANFJGHKCNK();

	protected abstract void MHEEICBDOEE();

	public void NALMLFBHNBK()
	{
		EANFJGHKCNK();
		CFAILBKCLAI = null;
		LOLNHBBNLIL = JBMCOJOIJKO.FNFAPNNDOMG.PMBOGKDFDJP.None;
	}

	private void ENOAELMJGCG()
	{
		if (CODBJBELDJC == null)
		{
			return;
		}
		for (int i = 0; i < CODBJBELDJC.Count; i++)
		{
			AJKNCHEJGEA aJKNCHEJGEA = CODBJBELDJC.get_Item(i);
			if (!aJKNCHEJGEA.LLLONELJNAG)
			{
				aJKNCHEJGEA.OFCHJEBIIKP();
			}
		}
		CODBJBELDJC.Clear();
	}

	protected AJKNCHEJGEA IGEEDENCGJL(float PBJNMIALFIJ, Action<object> PLMHMFLBDJA)
	{
		if (CODBJBELDJC == null)
		{
			CODBJBELDJC = new List<AJKNCHEJGEA>();
		}
		AJKNCHEJGEA aJKNCHEJGEA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PBJNMIALFIJ, PLMHMFLBDJA);
		CODBJBELDJC.Add(aJKNCHEJGEA);
		return aJKNCHEJGEA;
	}

	public void HOBJOPKIAIN()
	{
		if (OGLKPEKPCIA)
		{
			return;
		}
		try
		{
			Action cFAILBKCLAI = CFAILBKCLAI;
			OGLKPEKPCIA = true;
			ENOAELMJGCG();
			NALMLFBHNBK();
			cFAILBKCLAI.OIGDDKFNLFK();
		}
		catch (Exception ex)
		{
			JPEAOPCAEDK.MLMGJKIELBH("执行SetFinish事件异常：" + ex);
		}
	}
}
