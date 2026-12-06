using System;
using System.Collections.Generic;

public class HHALNMCNFFP
{
	private Stack<IFAGNBBCIOJ> NJCPAAGCFIA = new Stack<IFAGNBBCIOJ>();

	private Type NKECNLPMOGD;

	public HHALNMCNFFP(Type GIANBBJADPH)
	{
		NKECNLPMOGD = GIANBBJADPH;
	}

	public void GBCNPCHKCBF(IFAGNBBCIOJ GIANBBJADPH)
	{
		GIANBBJADPH.GGMBBFPLMHH();
		NJCPAAGCFIA.Push(GIANBBJADPH);
	}

	public object GMBACJEEACH()
	{
		if (NJCPAAGCFIA.Count > 0)
		{
			return NJCPAAGCFIA.Pop();
		}
		return Activator.CreateInstance(NKECNLPMOGD);
	}

	public void KGMHJINBNED()
	{
		while (NJCPAAGCFIA.Count > 0)
		{
			NJCPAAGCFIA.Pop().GGMBBFPLMHH();
		}
	}
}
