using System;
using System.Collections.Generic;
using GF2.UI;
using SuperScrollView;

public class HNJIOCHGLFH
{
	private SuperGridScrollerController HEJDAABBFHH;

	private List<LoopGridViewItem> FJCKKPPFOEF = new List<LoopGridViewItem>();

	private int NNCCABNHDEN;

	private Action<int, MJHJCPICCOD> FMHMBPLFBOJ;

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		MJHJCPICCOD iMBDBDFDNLH = new MJHJCPICCOD(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
		FJCKKPPFOEF.Add(OIAPNLFMIFI);
	}

	private HNJIOCHGLFH()
	{
	}

	public void FHFAPLPACHG(int CCFNJIAIHMB, bool MOEHOCDECKG = true)
	{
		HEJDAABBFHH.FHFAPLPACHG(CCFNJIAIHMB);
		HEJDAABBFHH.OOBMAFNFHCM();
		if ((NNCCABNHDEN != CCFNJIAIHMB) | MOEHOCDECKG)
		{
			HEJDAABBFHH.HCGEOCMKBIB();
		}
		NNCCABNHDEN = CCFNJIAIHMB;
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE)
	{
		HEJDAABBFHH.CHMBEHKCGJE(JFDBEBMJNEE);
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MJHJCPICCOD arg)
		{
			FMHMBPLFBOJ?.Invoke(JFDBEBMJNEE, arg);
		}
	}

	private void PEFEECLIDJG()
	{
		HEJDAABBFHH.FNDPOPNPFMI = GMEFNBIMCGK;
		HEJDAABBFHH.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	public static HNJIOCHGLFH CPHAJOBJLKL(SuperGridScrollerController HEJDAABBFHH)
	{
		if (HEJDAABBFHH == null)
		{
			return null;
		}
		HNJIOCHGLFH hNJIOCHGLFH = new HNJIOCHGLFH();
		hNJIOCHGLFH.HEJDAABBFHH = HEJDAABBFHH;
		hNJIOCHGLFH.PEFEECLIDJG();
		return hNJIOCHGLFH;
	}

	public void OOBMAFNFHCM()
	{
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			LoopGridViewItem loopGridViewItem = FJCKKPPFOEF.get_Item(i);
			if (loopGridViewItem.GHBBPPICJHA)
			{
				LHHHPBKIBJF(loopGridViewItem.CKBCDPFIMLH, loopGridViewItem);
			}
		}
	}

	public void CAPEJFELBFA(Action<int, MJHJCPICCOD> NEJHCHLEMOH)
	{
		FMHMBPLFBOJ = NEJHCHLEMOH;
	}

	public void GCOIBHGFMOC()
	{
		AJADEGGCNOK();
	}

	private void AJADEGGCNOK()
	{
		HEJDAABBFHH.FNDPOPNPFMI = null;
		HEJDAABBFHH.PLPAJEHLGFB = null;
	}

	public void PPMCEJNKMAK()
	{
		HEJDAABBFHH.FHFAPLPACHG(0);
		NNCCABNHDEN = 0;
	}
}
