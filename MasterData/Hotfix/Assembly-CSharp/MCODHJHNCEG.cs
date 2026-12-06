using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;

public class MCODHJHNCEG : EHLCMKIIAHC
{
	public class IINNGJKEBBP
	{
		private MCODHJHNCEG NMMILDIJDLE;

		private HashSet<BDMBBEEBBJP> BAOGGBOOJLD;

		private HashSet<uint> FHENHOJOOKL;

		private int IKHEPJIDDEP;

		[CompilerGenerated]
		private bool MHCGLNIGOIP__BackingField;

		[CompilerGenerated]
		private HKDBNFEGLEN GJNGKGAMLED__BackingField;

		public bool JMPMDLNJKKJ
		{
			[CompilerGenerated]
			get
			{
				return MHCGLNIGOIP__BackingField;
			}
			[CompilerGenerated]
			set
			{
				MHCGLNIGOIP__BackingField = value;
			}
		}

		public int MIABIJBFLBE => IKHEPJIDDEP;

		public HKDBNFEGLEN HKPLECJPOMA
		{
			[CompilerGenerated]
			get
			{
				return GJNGKGAMLED__BackingField;
			}
			[CompilerGenerated]
			set
			{
				GJNGKGAMLED__BackingField = value;
			}
		}

		public void HFOJINEOAKB(bool HAMJCPFIONN)
		{
			if (JMPMDLNJKKJ != HAMJCPFIONN)
			{
				JMPMDLNJKKJ = HAMJCPFIONN;
				if (BAOGGBOOJLD != null && BAOGGBOOJLD.Count > 0)
				{
					NMMILDIJDLE.OABKKALIAFF(this);
				}
			}
		}

		public IINNGJKEBBP(HKDBNFEGLEN PAPJDGEPNMB, MCODHJHNCEG FCCAIMEGIKH, int NPEELJIPCGE)
		{
			NMMILDIJDLE = FCCAIMEGIKH;
			IKHEPJIDDEP = NPEELJIPCGE;
			HKPLECJPOMA = PAPJDGEPNMB;
			BAOGGBOOJLD = new HashSet<BDMBBEEBBJP>();
			FHENHOJOOKL = new HashSet<uint>();
			GDFIIIIBNKO();
		}

		public void GDFIIIIBNKO()
		{
		}

		public bool GMHGIIECKNI()
		{
			return FHENHOJOOKL.Count > 0;
		}

		public bool JLKDFENOPAK()
		{
			return BAOGGBOOJLD.Count > 0;
		}

		public void DGIHJOCHHPA()
		{
			NMMILDIJDLE = null;
			BAOGGBOOJLD?.Clear();
		}

		public void IBIFHHAAPMB()
		{
			if (BAOGGBOOJLD == null)
			{
				return;
			}
			foreach (BDMBBEEBBJP item in BAOGGBOOJLD)
			{
				item.IBIFHHAAPMB();
			}
		}

		public HashSet<uint> MBCNNMMFGOE()
		{
			return FHENHOJOOKL;
		}

		public void IOCPBEEGMBN(BDMBBEEBBJP LHNLBNABPBD)
		{
			BAOGGBOOJLD.Remove(LHNLBNABPBD);
			if (LHNLBNABPBD.PEEMMOOCIEB())
			{
				FHENHOJOOKL.Remove(LHNLBNABPBD.EJNJEKKMDMC);
			}
		}

		public void EKANILHLPBK(BDMBBEEBBJP LHNLBNABPBD)
		{
			BAOGGBOOJLD.Add(LHNLBNABPBD);
			if (LHNLBNABPBD.PEEMMOOCIEB())
			{
				FHENHOJOOKL.Add(LHNLBNABPBD.EJNJEKKMDMC);
			}
		}
	}

	[CompilerGenerated]
	private int AEKOCHNHCGN__BackingField;

	private HashSet<IINNGJKEBBP> LMPGMGEMGCF;

	private List<IINNGJKEBBP> AKPDMDMOEBL;

	private IINNGJKEBBP OHDOOKJOICK;

	private int GJIOHFPMBEF;

	public int BCKBIPCGIHD
	{
		[CompilerGenerated]
		get
		{
			return AEKOCHNHCGN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AEKOCHNHCGN__BackingField = value;
		}
	}

	public HKDBNFEGLEN HKPLECJPOMA
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public IINNGJKEBBP FDEOBNIDMHN => AKPDMDMOEBL.get_Item(0);

	public void BGEOHDGJPOC()
	{
		OHDOOKJOICK = null;
		if (AKPDMDMOEBL == null)
		{
			return;
		}
		foreach (IINNGJKEBBP item in AKPDMDMOEBL)
		{
			item?.DGIHJOCHHPA();
		}
		AKPDMDMOEBL = null;
	}

	private void HFOJINEOAKB(IINNGJKEBBP MOOIAKONNFG, bool KGLHBNLBMMA)
	{
		if (MOOIAKONNFG != null && MOOIAKONNFG.HKPLECJPOMA != HKDBNFEGLEN.NormalWorld)
		{
			MOOIAKONNFG.HFOJINEOAKB(KGLHBNLBMMA);
		}
	}

	private void OABKKALIAFF(IINNGJKEBBP MOOIAKONNFG)
	{
		LMPGMGEMGCF.Add(MOOIAKONNFG);
	}

	public IINNGJKEBBP BCELIMFBDAG(int IKHEPJIDDEP)
	{
		if (IKHEPJIDDEP < 0 || IKHEPJIDDEP >= AKPDMDMOEBL.Count)
		{
			LoggerHelper.Error($"显示层最大 {AKPDMDMOEBL.Count} 当前超过数量, 添加失败");
			return null;
		}
		return AKPDMDMOEBL.get_Item(IKHEPJIDDEP);
	}

	public MCODHJHNCEG(int HGBFLAPDKOG)
	{
		AKPDMDMOEBL = new List<IINNGJKEBBP>(HGBFLAPDKOG);
		LMPGMGEMGCF = new HashSet<IINNGJKEBBP>();
		OAIPNNEOCOP(this);
		FDEOBNIDMHN.HFOJINEOAKB(HAMJCPFIONN: true);
		OHDOOKJOICK = FDEOBNIDMHN;
		AGNHODKDHFA();
	}

	public void AGNHODKDHFA()
	{
		if (LMPGMGEMGCF == null || LMPGMGEMGCF.Count <= 0)
		{
			return;
		}
		foreach (IINNGJKEBBP item in LMPGMGEMGCF)
		{
			item.IBIFHHAAPMB();
		}
		LMPGMGEMGCF.Clear();
	}

	public void LMPAFJNAMPC(BDMBBEEBBJP LHNLBNABPBD, IINNGJKEBBP BNLMPJGCNOC, IINNGJKEBBP OPGGAKHEHLP)
	{
		BNLMPJGCNOC?.IOCPBEEGMBN(LHNLBNABPBD);
		OPGGAKHEHLP?.EKANILHLPBK(LHNLBNABPBD);
		if (LHNLBNABPBD.BINOPALHLCI)
		{
			IINNGJKEBBP iINNGJKEBBP = LHNLBNABPBD.COAJIAIFHLN.LJKBKGBOOHG;
			IINNGJKEBBP oHDOOKJOICK = OHDOOKJOICK;
			if (iINNGJKEBBP == oHDOOKJOICK)
			{
				return;
			}
			HFOJINEOAKB(oHDOOKJOICK, KGLHBNLBMMA: false);
			HFOJINEOAKB(iINNGJKEBBP, KGLHBNLBMMA: true);
			OHDOOKJOICK = iINNGJKEBBP;
			AGNHODKDHFA();
		}
		IINNGJKEBBP iINNGJKEBBP2 = LHNLBNABPBD.COAJIAIFHLN.LJKBKGBOOHG;
		if (iINNGJKEBBP2 != null)
		{
			LHNLBNABPBD.LHPOIMFHADD(DAEJCEHFLKJ.EnterGrass, iINNGJKEBBP2.HKPLECJPOMA == HKDBNFEGLEN.Grass);
		}
	}

	public void OAIPNNEOCOP(EHLCMKIIAHC LKFFLAFOKNK)
	{
		IINNGJKEBBP item = new IINNGJKEBBP(LKFFLAFOKNK.HKPLECJPOMA, this, GJIOHFPMBEF);
		AKPDMDMOEBL.Add(item);
		LKFFLAFOKNK.BCKBIPCGIHD = GJIOHFPMBEF++;
	}
}
