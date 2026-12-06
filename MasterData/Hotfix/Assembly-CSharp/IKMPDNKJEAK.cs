using System.Collections.Generic;
using CommonFrameWork;

public abstract class IKMPDNKJEAK<T> : Singleton<KILCFJOMFKF>, GODHPAIFJMC where T : class, new()
{
	protected Dictionary<uint, GMAINPIBOAF> ELIHPHOFEHD = new Dictionary<uint, GMAINPIBOAF>();

	protected abstract void PGGIPMNNIKI(uint OAENJCJJELG);

	public bool NDHBJJADCAP(uint OAENJCJJELG)
	{
		return ELIHPHOFEHD.ContainsKey(OAENJCJJELG);
	}

	protected abstract void CPAJDIOGDLI(GMAINPIBOAF KNPGPGKIGOM, uint PFNPEEJGDCC);

	public void FJLBKIHCDBA(JNDFKOPLJAE GLJCEGGBFHC)
	{
		if (!ELIHPHOFEHD.TryGetValue(GLJCEGGBFHC.GLKDHFFBLPE, out var value))
		{
			value = new GMAINPIBOAF();
			ELIHPHOFEHD.Add(GLJCEGGBFHC.GLKDHFFBLPE, value);
			value.DGHOOJPNBPD(GLJCEGGBFHC);
			PGGIPMNNIKI(GLJCEGGBFHC.GLKDHFFBLPE);
		}
		else
		{
			value.DGHOOJPNBPD(GLJCEGGBFHC);
		}
		for (int i = 0; i < GLJCEGGBFHC.NAFMLNDGLNP.Count; i++)
		{
			HDPDJDOBKMG hDPDJDOBKMG = GLJCEGGBFHC.NAFMLNDGLNP[i];
			HDPDJDOBKMG.DALJMFMALNK.HBBCNLFPDNJ hBBCNLFPDNJ = value.GPOPFEKPNML(hDPDJDOBKMG.BNFMIPDHKBK);
			value.MCJNLPJANPB(hDPDJDOBKMG);
			if (hBBCNLFPDNJ != hDPDJDOBKMG.OFCHBADIANN)
			{
				CPAJDIOGDLI(value, hDPDJDOBKMG.BNFMIPDHKBK);
			}
		}
	}

	public void DHANMJGGAFN()
	{
		IECBCPMIKEC();
	}

	protected abstract void ENGADFKMDHK(uint OAENJCJJELG);

	public void HIEEPMPIBJD()
	{
		BBHGNMEKMED();
		ELIHPHOFEHD.Clear();
	}

	protected abstract void IECBCPMIKEC();

	public void LPGHBBNLIFA()
	{
		FAGHHFMMNLH();
	}

	protected abstract void BBHGNMEKMED();

	protected abstract void FAGHHFMMNLH();

	public void BKKPODDFFJA(uint OAENJCJJELG)
	{
		if (ELIHPHOFEHD.ContainsKey(OAENJCJJELG))
		{
			ENGADFKMDHK(OAENJCJJELG);
			ELIHPHOFEHD.Remove(OAENJCJJELG);
		}
	}
}
