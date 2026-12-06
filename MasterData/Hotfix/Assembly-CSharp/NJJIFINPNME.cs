using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;

public class NJJIFINPNME
{
	private uint PAPJDGEPNMB;

	private ODOGLAAOEFG OHOBGIGFMNL;

	private List<NJJIFINPNME> OHPHNEAEHCI = new List<NJJIFINPNME>();

	private List<NJJIFINPNME> PPKMGBNCAKP = new List<NJJIFINPNME>();

	private OPMNBKMCBHA DGHDJDBDGBP;

	private MIJGPIOECCC LEBGHLNENGK;

	private INPHGBFBBLC IOHGPCEDBGC;

	private GMKIIEDDCNG AGPJGJBJACB;

	[CompilerGenerated]
	private POCDCOEICMC PKOALFAJOGO__BackingField;

	[CompilerGenerated]
	private uint ENONMOEJMNL__BackingField;

	public uint OMLLHNECHED => OHOBGIGFMNL.NDOJOCLFNJM;

	public uint IHAAMANEKNM => PAPJDGEPNMB;

	public FNMJHICJPND DCAKPEBFNCN => DGHDJDBDGBP.IFNCGCIFGOP;

	public ODOGLAAOEFG AKFBPHIKGDJ => OHOBGIGFMNL;

	public uint PPJLBADPBMB => DGHDJDBDGBP.PPJLBADPBMB;

	public POCDCOEICMC JCMDCMCCMAA
	{
		[CompilerGenerated]
		get
		{
			return PKOALFAJOGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PKOALFAJOGO__BackingField = value;
		}
	}

	public MIJGPIOECCC DBDHBLGKOII => LEBGHLNENGK;

	public INPHGBFBBLC MDCLOOEMMDH => IOHGPCEDBGC;

	public bool GJNBKCNCJEN
	{
		get
		{
			if (LEBGHLNENGK == null)
			{
				return IOHGPCEDBGC != null;
			}
			return true;
		}
	}

	public uint LCCDCPHHLHO
	{
		[CompilerGenerated]
		get
		{
			return ENONMOEJMNL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENONMOEJMNL__BackingField = value;
		}
	}

	public bool HONJDIBGDND
	{
		get
		{
			if (JCMDCMCCMAA == POCDCOEICMC.EnemySide)
			{
				return LCCDCPHHLHO != 0;
			}
			return false;
		}
	}

	public void POPEDNNBEOG(uint OCNKHHCDION)
	{
		LCCDCPHHLHO = OCNKHHCDION;
	}

	public void PPIBCDEGEOC(MIJGPIOECCC FOKCCMBPPMC)
	{
		if (!FOKCCMBPPMC.IGIGMFBACPM || LEBGHLNENGK == FOKCCMBPPMC)
		{
			return;
		}
		EEHAHEKMKAH(LEBGHLNENGK);
		LEBGHLNENGK = FOKCCMBPPMC;
		for (int i = 0; i < OHPHNEAEHCI.Count; i++)
		{
			OHPHNEAEHCI.get_Item(i).MHPIFFAGENH(this);
		}
		if (JCMDCMCCMAA != POCDCOEICMC.PlayerSide)
		{
			return;
		}
		BJNEOGBAIPG bJNEOGBAIPG = PBHFMDPNICM<BJNEOGBAIPG>();
		if (bJNEOGBAIPG != null)
		{
			for (int j = 0; j < bJNEOGBAIPG.EGFOMHMALOC.Count; j++)
			{
				AGPJGJBJACB.BCNIAJHIGMK(bJNEOGBAIPG.EGFOMHMALOC.get_Item(j))?.MHPIFFAGENH(this);
			}
		}
	}

	private void DELKBGNBJPP()
	{
		DGHDJDBDGBP = GLOKEPEMBHI.CPHAJOBJLKL((FNMJHICJPND)IHAAMANEKNM);
		DGHDJDBDGBP.GPFBPJIDAJP(OHOBGIGFMNL);
	}

	public void MHPIFFAGENH(NJJIFINPNME PLBJLNMMDCI)
	{
		if (!PPKMGBNCAKP.Contains(PLBJLNMMDCI))
		{
			PPKMGBNCAKP.Add(PLBJLNMMDCI);
		}
	}

	public IReadOnlyList<NJJIFINPNME> NMBLFKFPPDF()
	{
		return PPKMGBNCAKP;
	}

	public List<NJJIFINPNME> PHEDMMFMNBP()
	{
		return OHPHNEAEHCI;
	}

	public void GOJGAENJFJK()
	{
		LCCDCPHHLHO = 0u;
	}

	public void GBNENJOCIDH(NJJIFINPNME DMLAAAJAFLL)
	{
		if (!OHPHNEAEHCI.Contains(DMLAAAJAFLL))
		{
			OHPHNEAEHCI.Add(DMLAAAJAFLL);
		}
	}

	public void JMIKMFGHCIJ(INPHGBFBBLC LMCLLHKLKJH)
	{
		if (LMCLLHKLKJH.IGIGMFBACPM)
		{
			IOHGPCEDBGC = LMCLLHKLKJH;
		}
	}

	private void KDIJFHKMJOH(POCDCOEICMC DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM == JCMDCMCCMAA)
		{
			return;
		}
		if (DBDHBLGKOII != null)
		{
			BJNEOGBAIPG bJNEOGBAIPG = PBHFMDPNICM<BJNEOGBAIPG>();
			if (bJNEOGBAIPG != null)
			{
				for (int i = 0; i < bJNEOGBAIPG.EGFOMHMALOC.Count; i++)
				{
					NJJIFINPNME nJJIFINPNME = AGPJGJBJACB.BCNIAJHIGMK(bJNEOGBAIPG.EGFOMHMALOC.get_Item(i));
					if (nJJIFINPNME != null)
					{
						if (DCNCKLOKFJM == POCDCOEICMC.PlayerSide)
						{
							nJJIFINPNME.MHPIFFAGENH(this);
						}
						else
						{
							nJJIFINPNME.CNOMPKBIGNN(this);
						}
					}
				}
			}
		}
		JCMDCMCCMAA = DCNCKLOKFJM;
	}

	public void CNOMPKBIGNN(NJJIFINPNME PLBJLNMMDCI)
	{
		PPKMGBNCAKP.Remove(PLBJLNMMDCI);
	}

	public T PBHFMDPNICM<T>() where T : OPMNBKMCBHA
	{
		OPMNBKMCBHA dGHDJDBDGBP;
		if ((dGHDJDBDGBP = DGHDJDBDGBP) is T)
		{
			return (T)dGHDJDBDGBP;
		}
		return default;
	}

	public void LPGHBBNLIFA(ODOGLAAOEFG OHOBGIGFMNL, GMKIIEDDCNG AGPJGJBJACB)
	{
		this.OHOBGIGFMNL = OHOBGIGFMNL;
		this.AGPJGJBJACB = AGPJGJBJACB;
	}

	public void GIBHPFNGLBD(MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC PMLEPEINAIJ)
	{
		if (PAPJDGEPNMB == 0)
		{
			PAPJDGEPNMB = PMLEPEINAIJ.NLCEOGLCJCH;
			DELKBGNBJPP();
		}
		else if (PAPJDGEPNMB != PMLEPEINAIJ.NLCEOGLCJCH)
		{
			LoggerHelper.Error($"[GuildWar]节点Id为{OMLLHNECHED}的节点类型，客户端({PAPJDGEPNMB})与服务器({PMLEPEINAIJ.NLCEOGLCJCH})不匹配，请检查数据");
			return;
		}
		if (!PMLEPEINAIJ.HGKGPMHDHIJ || !PMLEPEINAIJ.LMBCAOKEOEC)
		{
			if (PMLEPEINAIJ.HGKGPMHDHIJ)
			{
				KDIJFHKMJOH(POCDCOEICMC.PlayerSide);
			}
			else if (PMLEPEINAIJ.LMBCAOKEOEC)
			{
				KDIJFHKMJOH(POCDCOEICMC.EnemySide);
			}
			else
			{
				KDIJFHKMJOH(POCDCOEICMC.Neutral);
			}
		}
		DGHDJDBDGBP.CNOJEBGJKCK(PMLEPEINAIJ);
	}

	public bool NAAMGEAMAGJ(uint LCOENBNFJBE)
	{
		for (int i = 0; i < OHPHNEAEHCI.Count; i++)
		{
			if (OHPHNEAEHCI.get_Item(i).OMLLHNECHED == LCOENBNFJBE)
			{
				return true;
			}
		}
		return false;
	}

	public POCDCOEICMC HJKDIBKNOJJ()
	{
		if (IHAAMANEKNM == 30)
		{
			return POCDCOEICMC.Neutral;
		}
		POCDCOEICMC pOCDCOEICMC = POCDCOEICMC.Neutral;
		for (int i = 0; i < OHPHNEAEHCI.Count; i++)
		{
			POCDCOEICMC pOCDCOEICMC2 = OHPHNEAEHCI.get_Item(i).JCMDCMCCMAA;
			if (pOCDCOEICMC2 == POCDCOEICMC.Neutral)
			{
				return POCDCOEICMC.Neutral;
			}
			if (pOCDCOEICMC == POCDCOEICMC.Neutral)
			{
				pOCDCOEICMC = pOCDCOEICMC2;
			}
			else if (pOCDCOEICMC != pOCDCOEICMC2)
			{
				return POCDCOEICMC.Neutral;
			}
		}
		return pOCDCOEICMC;
	}

	public void EEHAHEKMKAH(MIJGPIOECCC FOKCCMBPPMC)
	{
		if (LEBGHLNENGK != FOKCCMBPPMC)
		{
			return;
		}
		LEBGHLNENGK = null;
		for (int i = 0; i < OHPHNEAEHCI.Count; i++)
		{
			OHPHNEAEHCI.get_Item(i).CNOMPKBIGNN(this);
		}
		if (JCMDCMCCMAA != POCDCOEICMC.PlayerSide)
		{
			return;
		}
		BJNEOGBAIPG bJNEOGBAIPG = PBHFMDPNICM<BJNEOGBAIPG>();
		if (bJNEOGBAIPG != null)
		{
			for (int j = 0; j < bJNEOGBAIPG.EGFOMHMALOC.Count; j++)
			{
				AGPJGJBJACB.BCNIAJHIGMK(bJNEOGBAIPG.EGFOMHMALOC.get_Item(j))?.CNOMPKBIGNN(this);
			}
		}
	}

	public void NJMLOGJIBJP(INPHGBFBBLC LMCLLHKLKJH)
	{
		if (IOHGPCEDBGC == LMCLLHKLKJH)
		{
			IOHGPCEDBGC = null;
		}
	}
}
