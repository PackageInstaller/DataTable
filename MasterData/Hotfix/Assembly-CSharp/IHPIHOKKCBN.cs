using System;
using System.Collections.Generic;
using LogEngine;

public class IHPIHOKKCBN
{
	private Queue<CDLDCDKPEIL> LEJEBCPFLGF;

	private readonly Queue<CDLDCDKPEIL> CBAJDGDPBAH;

	public int PJIBIGHAIAM()
	{
		return CBAJDGDPBAH.Count;
	}

	public bool PEEBHPDKCGB(BINMPMKIDCG CIKJEHLNBCI)
	{
		while (CBAJDGDPBAH.Count > 0 && !CBAJDGDPBAH.Peek().OJOJMGFBPDA(CIKJEHLNBCI))
		{
			CBAJDGDPBAH.Dequeue().GCOIBHGFMOC();
		}
		return CBAJDGDPBAH.Count > 0;
	}

	public void HHIAEDMDLCC()
	{
		while (CBAJDGDPBAH.Count > 0)
		{
			CBAJDGDPBAH.Dequeue().CGOEIOGJKDK();
		}
	}

	public void NIJCKENBIHJ()
	{
		LEJEBCPFLGF.Clear();
		DHNEKGOPOCE();
	}

	public void NLIBNJNPNKI(CDLDCDKPEIL MEOJCIHJJNN)
	{
		LEJEBCPFLGF.Enqueue(MEOJCIHJJNN);
	}

	public IHPIHOKKCBN(int HGBFLAPDKOG)
	{
		CBAJDGDPBAH = new Queue<CDLDCDKPEIL>(HGBFLAPDKOG);
		LEJEBCPFLGF = new Queue<CDLDCDKPEIL>(HGBFLAPDKOG);
	}

	public bool DIOPNNGLKMP()
	{
		return CBAJDGDPBAH.Count <= 0;
	}

	public void LIMIJNKDFCD()
	{
		CDLDCDKPEIL item = LEJEBCPFLGF.Dequeue();
		try
		{
			CBAJDGDPBAH.Enqueue(item);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	public bool CFIPEDABKJA(out CDLDCDKPEIL FEEFMPNHIOM)
	{
		if (DIOPNNGLKMP())
		{
			FEEFMPNHIOM = null;
			return false;
		}
		FEEFMPNHIOM = CBAJDGDPBAH.Dequeue();
		return true;
	}

	public void DHNEKGOPOCE()
	{
		while (CBAJDGDPBAH.Count > 0)
		{
			CBAJDGDPBAH.Dequeue().GCOIBHGFMOC();
		}
		CBAJDGDPBAH.Clear();
	}

	public (LFJEPIOIMDJ, CDLDCDKPEIL) JJBJDMMGIPC(PMHMCBAEMPA MEOJCIHJJNN)
	{
		if (CBAJDGDPBAH.Count <= 0)
		{
			return (LFJEPIOIMDJ.MergeConflict, null);
		}
		CDLDCDKPEIL cDLDCDKPEIL = CBAJDGDPBAH.Dequeue();
		return (cDLDCDKPEIL.AGCGJPFCLFL(MEOJCIHJJNN), cDLDCDKPEIL);
	}
}
