using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using UnityEngine;

public class PKMPPCKFFBA : EGDFHCLGNNK
{
	public EFNAKENMKLE AKFBPHIKGDJ;

	public IFPCCNPLCMG NMDDKOLKCLD;

	public KCEHGCGKGFO CGAIBGDLJON;

	[CompilerGenerated]
	private POPIJDEONEE CMIAEAPNPKI__BackingField;

	public CKOAKEEIPHO ILMDPHKJLCP;

	[CompilerGenerated]
	private bool OOFLBJDNFLG__BackingField;

	[CompilerGenerated]
	private bool NKHEEJOKFCN__BackingField;

	public JGPJCNIDCEF OMONPKEONDC;

	public uint ILPBKBJOJJO;

	public bool KICKGBKOBGA = true;

	public uint CDDHONHLOCA;

	public AAOGAKBJMDP DMKGPKDNCBD;

	public AAOGAKBJMDP GHHADLHNPMF;

	public GJCMJDEOPKH COFKKJLBOOH;

	public bool NCKNOAHCJJC;

	public uint EJKEKIMBJLB;

	public uint MKCJOCBBDMM;

	public bool OBMHACCDHGK;

	public Dictionary<uint, int> DCHKKNHDMEA = new Dictionary<uint, int>();

	public uint[] NJOBDCOHGKD;

	[CompilerGenerated]
	private AMIDLGNGHOB DIGGINAHDKC__BackingField;

	public POPIJDEONEE KBOLOLNLALF
	{
		[CompilerGenerated]
		get
		{
			return CMIAEAPNPKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CMIAEAPNPKI__BackingField = value;
		}
	}

	public bool MNEFOBDNBMD
	{
		[CompilerGenerated]
		get
		{
			return OOFLBJDNFLG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOFLBJDNFLG__BackingField = value;
		}
	}

	public bool FNEAHCNJPCC
	{
		[CompilerGenerated]
		get
		{
			return NKHEEJOKFCN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NKHEEJOKFCN__BackingField = value;
		}
	}

	public PMGDNBGNODK JKHMLMIAGKA => (PMGDNBGNODK)NMDDKOLKCLD.NLCEOGLCJCH;

	public AMIDLGNGHOB IOJKEEMPOOA
	{
		[CompilerGenerated]
		get
		{
			return DIGGINAHDKC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DIGGINAHDKC__BackingField = value;
		}
	}

	private void OPHNDOBFLBN()
	{
		PMGDNBGNODK pMGDNBGNODK = JKHMLMIAGKA;
		if (pMGDNBGNODK == PMGDNBGNODK.Cover)
		{
			KBOLOLNLALF = POPIJDEONEE.MBJEKCKOAJM(OMONPKEONDC);
		}
		OCDADMHMIHM.AJMMDNLNKAH(this, out ILMDPHKJLCP.FMJNPOFJCNJ);
		MNEFOBDNBMD = pMGDNBGNODK == PMGDNBGNODK.AdsorbBox || pMGDNBGNODK == PMGDNBGNODK.CarAbsorbBox;
		FNEAHCNJPCC = pMGDNBGNODK == PMGDNBGNODK.PreGrass || pMGDNBGNODK == PMGDNBGNODK.Grass;
	}

	public bool DDPGMDBFDKM()
	{
		if (IOJKEEMPOOA == null)
		{
			return false;
		}
		return IOJKEEMPOOA.HOKEAMJDMPB;
	}

	public Vector3 IDLBBOPLJBP()
	{
		if (ILMDPHKJLCP.NCLJKHGLKKB != 0 && ILMDPHKJLCP.FAGMGGJEEDO != null)
		{
			return ILMDPHKJLCP.FAGMGGJEEDO.COAJIAIFHLN.EHHBOIHKAOJ;
		}
		return GIHKAGKCKEL.GMBACJEEACH<KMEBJJCDDAN>().EEICGDNBCHC.EHHBOIHKAOJ;
	}

	public void EIPDKCCGPKM(RepeatedField<DGJLFHADLFC.CAIPNONDJJK.HHCDLJJMOBM> PFKHNBDJFPM)
	{
		if (PFKHNBDJFPM == null)
		{
			return;
		}
		DCHKKNHDMEA.Clear();
		foreach (DGJLFHADLFC.CAIPNONDJJK.HHCDLJJMOBM item in PFKHNBDJFPM)
		{
			DCHKKNHDMEA.Add(item.BJHIGAPDGBP, (int)item.MAAHNFPPCKM);
		}
	}

	public bool MIJMFAHIOBP(out uint NGKBHCLPODG)
	{
		NGKBHCLPODG = OMONPKEONDC.FBEEBPBMAIC;
		return OMONPKEONDC.FBEEBPBMAIC != 0;
	}

	public override void GGMBBFPLMHH()
	{
	}

	public void BPIBHGLKHHE(bool MOBMOGDPKIL)
	{
		KICKGBKOBGA = MOBMOGDPKIL;
	}

	public override void NIJCKENBIHJ()
	{
		GIHKAGKCKEL.MODICEEOPPK<uint>(KPLJGJAKILE.DHCJHBNLKOC.State, EACOOKHOGFI);
	}

	public override void LPGHBBNLIFA(PMAJBIADNEP DMLAAAJAFLL = null)
	{
		if (DMLAAAJAFLL != null)
		{
			CPHAJOBJLKL(DMLAAAJAFLL as MLEDOEHDOAM);
		}
	}

	public void JCBJNHHBIDC(BDMBBEEBBJP FAGMGGJEEDO)
	{
		ILMDPHKJLCP.FAGMGGJEEDO = FAGMGGJEEDO;
	}

	public void HDOHNNOIPDI(uint IHFNNGEKEBJ)
	{
		CDDHONHLOCA = IHFNNGEKEBJ;
	}

	private void EACOOKHOGFI(global::ADHEAPEAPHH<uint> IMBDBDFDNLH)
	{
		if (NMDDKOLKCLD.DCNCKLOKFJM.TryGetValue(global::ADHEAPEAPHH<uint>.MEKONCAOKFG(IMBDBDFDNLH), out var value))
		{
			AMIDLGNGHOB dataById = LKPKEOCIFAI.HKCFHICMCBP.GetDataById(value, ignoreEmpty: true);
			if (dataById == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC("DzIobjInteractData id = {0} 无法在 DzIobjInteractDatas 找到 state  ={1}", value, IMBDBDFDNLH);
			}
			else
			{
				IOJKEEMPOOA = dataById;
			}
		}
	}

	private void CPHAJOBJLKL(MLEDOEHDOAM DMLAAAJAFLL)
	{
		MKCJOCBBDMM = DMLAAAJAFLL.EJNJEKKMDMC;
		OMONPKEONDC = DMLAAAJAFLL.OMONPKEONDC;
		ILPBKBJOJJO = DMLAAAJAFLL.ILPBKBJOJJO;
		KICKGBKOBGA = DMLAAAJAFLL.BGBGGKCDOJC.KICKGBKOBGA;
		CDDHONHLOCA = DMLAAAJAFLL.BGBGGKCDOJC.CDDHONHLOCA;
		GHHADLHNPMF = DMLAAAJAFLL.BGBGGKCDOJC.HOHEIBLEKPC;
		NCKNOAHCJJC = DMLAAAJAFLL.NCKNOAHCJJC;
		EJKEKIMBJLB = DMLAAAJAFLL.EJKEKIMBJLB;
		OBMHACCDHGK = DMLAAAJAFLL.OBMHACCDHGK;
		DCHKKNHDMEA = new Dictionary<uint, int>(DMLAAAJAFLL.BGBGGKCDOJC.DCHKKNHDMEA.Count);
		foreach (DGJLFHADLFC.CAIPNONDJJK.HHCDLJJMOBM item in DMLAAAJAFLL.BGBGGKCDOJC.DCHKKNHDMEA)
		{
			DCHKKNHDMEA.Add(item.BJHIGAPDGBP, (int)item.MAAHNFPPCKM);
		}
		NJOBDCOHGKD = new uint[DMLAAAJAFLL.BGBGGKCDOJC.NJOBDCOHGKD.Count];
		for (int i = 0; i < NJOBDCOHGKD.Length; i++)
		{
			NJOBDCOHGKD[i] = DMLAAAJAFLL.BGBGGKCDOJC.NJOBDCOHGKD[i];
		}
		ILMDPHKJLCP.MILIEDLJBEC = DMLAAAJAFLL.MILIEDLJBEC;
		ILMDPHKJLCP.NCLJKHGLKKB = DMLAAAJAFLL.NCLJKHGLKKB;
		ILMDPHKJLCP.JIOGAHLDAJJ = DMLAAAJAFLL.JIOGAHLDAJJ;
		NMDDKOLKCLD = LKPKEOCIFAI.GLIGGOJOOMK.GetDataById(DMLAAAJAFLL.ILPBKBJOJJO);
		CGAIBGDLJON = JGPJCNIDCEF.KKOPFLGCHAL(DMLAAAJAFLL.OMONPKEONDC.OPFMJMDDPLF);
		OPHNDOBFLBN();
		EFNAKENMKLE eFNAKENMKLE = new EFNAKENMKLE();
		IFPCCNPLCMG nMDDKOLKCLD = NMDDKOLKCLD;
		MapField<uint, uint> mapField = nMDDKOLKCLD.BFNMHCFDELN;
		if (mapField != null)
		{
			foreach (KeyValuePair<uint, uint> item2 in mapField)
			{
				AMIDLGNGHOB dataById = LKPKEOCIFAI.HKCFHICMCBP.GetDataById(item2.Value);
				uint key = item2.Key;
				eFNAKENMKLE.PLBKDLLOLPH((int)key, dataById);
			}
		}
		MapField<uint, uint> mapField2 = nMDDKOLKCLD.FPJOIPDPBCK;
		if (mapField2 != null)
		{
			foreach (KeyValuePair<uint, uint> item3 in mapField2)
			{
				uint key2 = item3.Key;
				uint value = item3.Value;
				eFNAKENMKLE.BCPMMLICFGG(key2, value);
			}
		}
		AKFBPHIKGDJ = eFNAKENMKLE;
		GIHKAGKCKEL.BKLNOBHICGJ<uint>(KPLJGJAKILE.DHCJHBNLKOC.State, EACOOKHOGFI);
	}
}
