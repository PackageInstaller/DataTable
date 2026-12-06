using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf.Collections;

public abstract class FOMOACPELIG
{
	public class FICJHHGHPOM
	{
		private Dictionary<PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF.BCFAMAOIBGO, FOMOACPELIG> EJONLELGCPD = new Dictionary<PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF.BCFAMAOIBGO, FOMOACPELIG>();

		public void HBADCEFODGB(FOMOACPELIG OIAPNLFMIFI)
		{
			EJONLELGCPD.Add(OIAPNLFMIFI.FPKOKNHAMMA(), OIAPNLFMIFI);
		}

		public void PJLDBJLAJKA(RepeatedField<PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF> GHKBODMCNCP)
		{
			if (GHKBODMCNCP == null)
			{
				return;
			}
			foreach (KeyValuePair<PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF.BCFAMAOIBGO, FOMOACPELIG> item in EJONLELGCPD)
			{
				item.Value.JDNDCPNFJNA();
			}
			for (int i = 0; i < GHKBODMCNCP.Count; i++)
			{
				PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF dJFICEOMFGF = GHKBODMCNCP[i];
				if (EJONLELGCPD.TryGetValue(dJFICEOMFGF.OCBKOKIHDOB, out var value))
				{
					value.GFPPFOLGFNI(dJFICEOMFGF);
				}
			}
			foreach (KeyValuePair<PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF.BCFAMAOIBGO, FOMOACPELIG> item2 in EJONLELGCPD)
			{
				item2.Value.JOHJGKBFNNJ();
			}
		}

		public void NIJCKENBIHJ()
		{
			EJONLELGCPD.Clear();
		}
	}

	private Stopwatch CFGLAAGNNLK = new Stopwatch();

	protected virtual void JOHJGKBFNNJ()
	{
	}

	private bool GFPPFOLGFNI(PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF GHKBODMCNCP)
	{
		if (FPKOKNHAMMA() != GHKBODMCNCP.OCBKOKIHDOB)
		{
			return false;
		}
		bool result = false;
		try
		{
			result = IAEAODFINFO(GHKBODMCNCP);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.ToString());
		}
		return result;
	}

	protected virtual void JDNDCPNFJNA()
	{
	}

	protected abstract bool IAEAODFINFO(PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF CBJNHMPKKCN);

	protected abstract PGIDJFMDDPH.IBFLKBGCOKM.DJFICEOMFGF.BCFAMAOIBGO FPKOKNHAMMA();
}
