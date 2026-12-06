using UnityEngine;
using XLua.LuaUiBind;

public class PDDJIJKCCFF : AKKFPAFPIJA
{
	public ScrollListChild LHLNCHAFPJL;

	public ScrollListChild DLHFGLEOBDF;

	public ScrollListChild BLJBJDAPCOL;

	public ScrollListChild IGODNKCADMI;

	private Transform AAIIOOCIGLJ;

	private PLEIEDINPAO HDJPAKGODJK;

	private Transform KGBFJHNOGCF;

	private LOPEGPKMKFA MEOBMEALJNJ;

	private Transform JGGPKEJJFIL;

	private MICGMECMLPF PBAGOOELGGD;

	private Transform BEDHAIIODJF;

	private EKGBBIDHOOK OLMHLIKNIMH;

	public void HMGNGDNKAJI(bool LFPOKKAEMHH)
	{
		HDJPAKGODJK?.CHBLGEFAGEE(LFPOKKAEMHH);
	}

	public void FLEFDHEIKOO(string EFAOABPGIJN, string NJFJAFGJMBC, float MKLGCENPBKL)
	{
		if (PBAGOOELGGD == null)
		{
			JGGPKEJJFIL = BLJBJDAPCOL?.JBJILGPFMHJ();
			if (JGGPKEJJFIL == null)
			{
				return;
			}
			PBAGOOELGGD = new MICGMECMLPF(JGGPKEJJFIL);
		}
		PBAGOOELGGD.PADJHECFOCO(EFAOABPGIJN, NJFJAFGJMBC, MKLGCENPBKL);
	}

	public void KIJFAGKJHCG()
	{
		MEOBMEALJNJ?.KIJFAGKJHCG();
	}

	public void FBJLJLEOMFB()
	{
		if (HDJPAKGODJK != null)
		{
			HDJPAKGODJK.MHEEICBDOEE();
			HDJPAKGODJK = null;
		}
		if (AAIIOOCIGLJ != null)
		{
			LHLNCHAFPJL?.HPHCNHJIOMP(AAIIOOCIGLJ);
			AAIIOOCIGLJ = null;
		}
	}

	public void JHFEEBBFFAK(float GOOLHNKABCB)
	{
		JPEDINMKFBD()?.JHFEEBBFFAK(GOOLHNKABCB);
	}

	private void GIJNELIKPBC()
	{
		if (PBAGOOELGGD != null)
		{
			PBAGOOELGGD.MHEEICBDOEE();
			PBAGOOELGGD = null;
		}
		if (JGGPKEJJFIL != null)
		{
			BLJBJDAPCOL?.HPHCNHJIOMP(JGGPKEJJFIL);
			JGGPKEJJFIL = null;
		}
	}

	public void JEOHCNPFOCF(string EFAOABPGIJN)
	{
		JPEDINMKFBD()?.JEOHCNPFOCF(EFAOABPGIJN);
	}

	public void HMNPJGGCJKO(bool MJJCIBJFGCH)
	{
		PBAGOOELGGD?.BNMIMODLHDJ(MJJCIBJFGCH);
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_PuzzleTimeStart", out LHLNCHAFPJL);
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_PuzzleTime", out DLHFGLEOBDF);
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_PuzzleTimeTip", out BLJBJDAPCOL);
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_PuzzleTimeEnd", out IGODNKCADMI);
	}

	public void IGKMIJPMEIA(string EFAOABPGIJN)
	{
		JPEDINMKFBD()?.IGKMIJPMEIA(EFAOABPGIJN);
	}

	public void CAIFKEHNPMP(string EFAOABPGIJN, Sprite DAJLMFKMLJK, bool CFKCIDPIEGH)
	{
		FBJLJLEOMFB();
		AAIIOOCIGLJ = LHLNCHAFPJL?.JBJILGPFMHJ();
		if (!(AAIIOOCIGLJ == null))
		{
			HDJPAKGODJK = new PLEIEDINPAO(AAIIOOCIGLJ);
			HDJPAKGODJK.PADJHECFOCO(EFAOABPGIJN, DAJLMFKMLJK, CFKCIDPIEGH);
		}
	}

	public void OBIHKODLEMB()
	{
		MEOBMEALJNJ?.MGFJHNBEONN();
	}

	public void JONMCMPPKML(float NMGFDCHBKHL, string BFMLOLHOLPC, bool HOCFLLMOHIJ)
	{
		JPEDINMKFBD()?.JONMCMPPKML(NMGFDCHBKHL, BFMLOLHOLPC, HOCFLLMOHIJ);
	}

	private LOPEGPKMKFA JPEDINMKFBD()
	{
		if (MEOBMEALJNJ != null)
		{
			return MEOBMEALJNJ;
		}
		KGBFJHNOGCF = DLHFGLEOBDF?.JBJILGPFMHJ();
		if (KGBFJHNOGCF == null)
		{
			return null;
		}
		MEOBMEALJNJ = new LOPEGPKMKFA(KGBFJHNOGCF);
		return MEOBMEALJNJ;
	}

	public float IPPNAJHGFFG()
	{
		return HDJPAKGODJK?.AKPGFBCHOBE() ?? 0f;
	}

	public void NPJHIOGNEFB(string FGEANDDHBBM, Sprite DAJLMFKMLJK, string PLDNADKNAIA, bool OENNHHMNBJE)
	{
		MDPFHMLFFCA();
		BEDHAIIODJF = IGODNKCADMI?.JBJILGPFMHJ();
		if (!(BEDHAIIODJF == null))
		{
			OLMHLIKNIMH = new EKGBBIDHOOK(BEDHAIIODJF);
			OLMHLIKNIMH.PADJHECFOCO(FGEANDDHBBM, DAJLMFKMLJK, PLDNADKNAIA, OENNHHMNBJE);
		}
	}

	public void MDPFHMLFFCA()
	{
		if (OLMHLIKNIMH != null)
		{
			OLMHLIKNIMH.MHEEICBDOEE();
			OLMHLIKNIMH = null;
		}
		if (BEDHAIIODJF != null)
		{
			IGODNKCADMI?.HPHCNHJIOMP(BEDHAIIODJF);
			BEDHAIIODJF = null;
		}
	}

	public unsafe PDDJIJKCCFF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void MGFJHNBEONN()
	{
		if (MEOBMEALJNJ != null)
		{
			MEOBMEALJNJ.MHEEICBDOEE();
			MEOBMEALJNJ = null;
		}
		if (KGBFJHNOGCF != null)
		{
			DLHFGLEOBDF?.HPHCNHJIOMP(KGBFJHNOGCF);
			KGBFJHNOGCF = null;
		}
	}

	public void HDOHIOILNED()
	{
		FBJLJLEOMFB();
		MGFJHNBEONN();
		GIJNELIKPBC();
		MDPFHMLFFCA();
	}
}
