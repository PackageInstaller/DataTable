using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class CKLDCNIBFAG : Singleton<CKLDCNIBFAG>
{
	[CompilerGenerated]
	private sealed class DJIKCEKAOAJ
	{
		public uint gridId;

		public FEDKCLFAFGA display;

		public DJIKCEKAOAJ()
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

		internal void PLLNBLBMMIL(object o)
		{
			Singleton<KMLMIFNHHKP>.Instance.LDOOFNLNCDJ(gridId, display);
		}
	}

	[CompilerGenerated]
	private sealed class BAAJBCGJMFP
	{
		public uint gridId;

		public FEDKCLFAFGA display;

		internal void LJOOFLNBGJF(object o)
		{
			Singleton<KMLMIFNHHKP>.Instance.LDOOFNLNCDJ(gridId, display);
		}

		public BAAJBCGJMFP()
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
	}

	private bool KNKHPDEKBFO;

	[CompilerGenerated]
	private bool JEPJIKPAJOJ__BackingField;

	private ICNPPCEGEMN EAFLADEAELA;

	private List<ICNPPCEGEMN> LNBHCCHNKKG;

	private KALOCHMCOHF LJJHLBDFEAH;

	private List<KALOCHMCOHF> IEEMEAAKHNG;

	public uint FPDGDIHGFKD;

	public List<uint> FCKNDNJCOHF = new List<uint>(3);

	private List<MPIIALPBPBD> BJBGGEBNIGP = new List<MPIIALPBPBD>();

	[CompilerGenerated]
	private BHHDGENKCJH PEDBEHKEJKL__BackingField;

	[CompilerGenerated]
	private PAEGKGNBNAC IHKDIFMMBHK__BackingField;

	[CompilerGenerated]
	private bool KPDLJNGCEEK__BackingField;

	public bool ABLMAHPEOOL => KNKHPDEKBFO;

	public bool POMHDKJFMIP
	{
		[CompilerGenerated]
		get
		{
			return JEPJIKPAJOJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JEPJIKPAJOJ__BackingField = value;
		}
	}

	public ICNPPCEGEMN KGKDMPAAENL => EAFLADEAELA;

	public List<ICNPPCEGEMN> NJMGDDDLBFG => LNBHCCHNKKG;

	public KALOCHMCOHF FLKFGHKHLCP => LJJHLBDFEAH;

	public List<KALOCHMCOHF> CALECALFEBO => IEEMEAAKHNG;

	public BHHDGENKCJH OJPKJKGGLJI
	{
		[CompilerGenerated]
		get
		{
			return PEDBEHKEJKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PEDBEHKEJKL__BackingField = value;
		}
	}

	public PAEGKGNBNAC KMFFABBJMBM
	{
		[CompilerGenerated]
		get
		{
			return IHKDIFMMBHK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IHKDIFMMBHK__BackingField = value;
		}
	}

	public bool EGDOIPPLKJI
	{
		[CompilerGenerated]
		get
		{
			return KPDLJNGCEEK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KPDLJNGCEEK__BackingField = value;
		}
	}

	public MEIFJKEJNGG CCHEBJJOLPC(string OBPFFNOFNIO, float BOKCMAMPIMN)
	{
		GameObject nMMILDIJDLE = Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP().HEBKNOICEHN.GBNCDMBLKMC();
		return Singleton<NMDGEMMKONC>.Instance.ALKPHMHCNPG(nMMILDIJDLE, OBPFFNOFNIO, BOKCMAMPIMN);
	}

	public void JOGODEGEGMK(uint ADGAEJOCILH, uint DLJNBCHPFLJ, float BOKCMAMPIMN)
	{
		BAAJBCGJMFP CS_0024_003C_003E8__locals6 = new BAAJBCGJMFP();
		CS_0024_003C_003E8__locals6.gridId = ADGAEJOCILH;
		CS_0024_003C_003E8__locals6.display = Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<FEDKCLFAFGA>(CS_0024_003C_003E8__locals6.gridId, Tuple.Create(DLJNBCHPFLJ, CS_0024_003C_003E8__locals6.gridId));
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(BOKCMAMPIMN - 0.1f, (object o) =>
		{
			Singleton<KMLMIFNHHKP>.Instance.LDOOFNLNCDJ(CS_0024_003C_003E8__locals6.gridId, CS_0024_003C_003E8__locals6.display);
		});
	}

	public FIHOMDAHGMK MGNGKIPDNEL()
	{
		JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL hFEONDBAKJL = Singleton<HNODGCDADKL>.Instance.KCMKEAGNNJL(0u);
		if (hFEONDBAKJL != null && hFEONDBAKJL.HEOOJPLCFJB)
		{
			return FIHOMDAHGMK.ScoreOut;
		}
		bool flag = true;
		foreach (JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL item in Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP)
		{
			if (item.HCCEKGHIDPL != 0 && !item.HEOOJPLCFJB)
			{
				flag = false;
			}
		}
		if (flag)
		{
			return FIHOMDAHGMK.ScoreWin;
		}
		if (!ABLMAHPEOOL && Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[0] + Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[2] == 0 && Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[1] == 0)
		{
			return FIHOMDAHGMK.DiceOut;
		}
		return FIHOMDAHGMK.None;
	}

	private void FAPFADJDPNN(MPIIALPBPBD ICKANINNNBN)
	{
		if (BJBGGEBNIGP.IndexOf(ICKANINNNBN) > 0)
		{
			JPEAOPCAEDK.MLMGJKIELBH("重复注册System：" + ICKANINNNBN.GetType());
			return;
		}
		BJBGGEBNIGP.Add(ICKANINNNBN);
		ICKANINNNBN.LPGHBBNLIFA();
	}

	public void DMMDEGIMLJD(uint ADGAEJOCILH, uint DLJNBCHPFLJ, float BOKCMAMPIMN)
	{
		DJIKCEKAOAJ CS_0024_003C_003E8__locals5 = new DJIKCEKAOAJ();
		CS_0024_003C_003E8__locals5.gridId = ADGAEJOCILH;
		CS_0024_003C_003E8__locals5.display = Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<FEDKCLFAFGA>(CS_0024_003C_003E8__locals5.gridId, DLJNBCHPFLJ);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(BOKCMAMPIMN - 0.1f, (object o) =>
		{
			Singleton<KMLMIFNHHKP>.Instance.LDOOFNLNCDJ(CS_0024_003C_003E8__locals5.gridId, CS_0024_003C_003E8__locals5.display);
		});
	}

	public bool KAKFKPDPKMD()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			_ = /*Error near IL_0002: Stack underflow*/* 3;
			/*Error near IL_0002: Read out of bounds.*/;
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (MPIIALPBPBD item in BJBGGEBNIGP)
		{
			item.GCOIBHGFMOC();
		}
		BJBGGEBNIGP.Clear();
		if (OJPKJKGGLJI != null)
		{
			OJPKJKGGLJI.GCOIBHGFMOC();
			OJPKJKGGLJI = null;
		}
		HHDHEEPJKHB();
	}

	public ELEDEFGDLKB LONKMFKJALA()
	{
		if (Singleton<KMLMIFNHHKP>.Instance.FJDFLINCLEK)
		{
			return ELEDEFGDLKB.GamePlaying;
		}
		JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL hFEONDBAKJL = Singleton<HNODGCDADKL>.Instance.KCMKEAGNNJL(0u);
		if (hFEONDBAKJL != null && hFEONDBAKJL.HEOOJPLCFJB)
		{
			return ELEDEFGDLKB.GameEnd;
		}
		bool flag = true;
		foreach (JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL item in Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP)
		{
			if (item.HCCEKGHIDPL != 0 && !item.HEOOJPLCFJB)
			{
				flag = false;
			}
		}
		if (flag)
		{
			return ELEDEFGDLKB.GameEnd;
		}
		if (!ABLMAHPEOOL && Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[0] + Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[2] == 0 && Singleton<HNODGCDADKL>.Instance.PLJEKEMMKGF[1] == 0)
		{
			return ELEDEFGDLKB.GameEnd;
		}
		return ELEDEFGDLKB.GamePlaying;
	}

	public void Update()
	{
		foreach (MPIIALPBPBD item in BJBGGEBNIGP)
		{
			item.Update();
		}
	}

	public IIPNIKLEMEM GFFPJINGBPH()
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is GGJBMFCIMLP)
		{
			return KMFFABBJMBM.GGOAFPJADHM;
		}
		return LKPKEOCIFAI.JLMCEBIPGDF.GetDataById(Singleton<HNODGCDADKL>.Instance.GOFPNGBJHIE);
	}

	public bool BKALHKIEALP()
	{
		if (!KAKFKPDPKMD())
		{
			CEJCGMAEDGF.MGGKCHOAANE<EABDBMMOALC>();
		}
		return true;
	}

	public void GHLHNJJLAJM(KDFOCPPHMCG IAFDJEGAPCB, PAEGKGNBNAC JMJNBCNMDEB)
	{
		EAFLADEAELA = IAFDJEGAPCB.LDHKEFNGGCH;
		IIPNIKLEMEM dataById = LKPKEOCIFAI.JLMCEBIPGDF.GetDataById(IAFDJEGAPCB.PHFCPKNENHD);
		KNKHPDEKBFO = dataById.PAPJDGEPNMB == 2;
		KMFFABBJMBM = JMJNBCNMDEB;
		if (OJPKJKGGLJI == null)
		{
			OJPKJKGGLJI = new BHHDGENKCJH();
		}
		FAPFADJDPNN(Singleton<GAHOKFNCHNN>.Instance);
		FAPFADJDPNN(Singleton<HAPJHGJPHMA>.Instance);
		FAPFADJDPNN(Singleton<AIMDECDAPLD>.Instance);
		FAPFADJDPNN(Singleton<KMLMIFNHHKP>.Instance);
		FAPFADJDPNN(Singleton<EALCOLPADAD>.Instance);
		FAPFADJDPNN(Singleton<NMDGEMMKONC>.Instance);
	}
}
