using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJBDJLDPFLI
{
	[CompilerGenerated]
	private sealed class EKFLCAMKBLB
	{
		public RolePublicCmdData role;

		public CJBDJLDPFLI _003C_003E4__this;

		public FBJLNPJIBGI data;

		public FPMEMJGMAJF _003C_003E9__2;

		public EKFLCAMKBLB()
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

		internal void OIDPFNMAOMF(GameObject o)
		{
			Singleton<PDAFHONNGIH>.Instance.AKHHAFHKOAA(role.FMMHLGLPKKM, (int ret) =>
			{
				if (ret == -1000001)
				{
					OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
					if (cNGCIHFGPBD != null)
					{
						RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(cNGCIHFGPBD.ELNACDAMPEL, 0L);
						rolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
						BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(rolePublicCmdData);
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
					}
				}
			});
		}

		internal void JNEDAPIHMJN(int ret)
		{
			_003C_003E4__this.HEFGHHHNJGF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			_003C_003E4__this.ILFOFAKHMEE.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			if (ret == -1000001)
			{
				_003C_003E4__this.CNOJEBGJKCK(data, role);
			}
		}
	}

	[CompilerGenerated]
	private sealed class MPCMOPBINNJ
	{
		public IPODFDGJIFP unit;

		public EKFLCAMKBLB CS_0024_003C_003E8__locals1;

		public MPCMOPBINNJ()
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

		internal void MAGIENLNOLH(GameObject o)
		{
			if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Guild))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390296));
				return;
			}
			Singleton<BGOLELMCJCK>.Instance.EHOBNDIKCIG(unit.JKGLMHDDPKA, CS_0024_003C_003E8__locals1.role.FMMHLGLPKKM, (int ret) =>
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.HEFGHHHNJGF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				CS_0024_003C_003E8__locals1._003C_003E4__this.ILFOFAKHMEE.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				if (ret == -1000001)
				{
					CS_0024_003C_003E8__locals1._003C_003E4__this.CNOJEBGJKCK(CS_0024_003C_003E8__locals1.data, CS_0024_003C_003E8__locals1.role);
				}
			});
		}
	}

	private Image JIBNDNKLMPI;

	private Image FADOJHJHPJN;

	private Transform DIPLEAOBNNL;

	private Transform NMCGHHFKIEN;

	private Text PPEGLHHLLGK;

	private Image KPMKOHGIGBM;

	private RectTransform LFNGDLPNECL;

	private GFButton HEFGHHHNJGF;

	private RectTransform ILFOFAKHMEE;

	private RectTransform LNINJGCHNLI;

	private Image HKPIIHEAFPA;

	private Image LLGDJMHFMAO;

	private Text GEIKINIHCGP;

	private Text HBPAJDJJOKA;

	private RectTransform JJMGAJIBNNN;

	private RectTransform IIPNNALKKGA;

	private RectTransform PCBKOBOPHAL;

	private RectTransform HOMLOPAJJOK;

	private RectTransform NGCOOKGPENG;

	private Image EMDIDHCLIHG;

	private Text NPCGONKJCIC;

	private Image GBMBDPFDBDA;

	private Text MACAPGPJEEK;

	private ScrollListChild FJMFMLJFPBI;

	private List<PJNPACGBAKN> EOPGHPEPCBD = new List<PJNPACGBAKN>();

	private List<PJNPACGBAKN> ACPMKNDNGOP = new List<PJNPACGBAKN>();

	private List<PJNPACGBAKN> BHKOIAIBCON = new List<PJNPACGBAKN>();

	private Action<FBJLNPJIBGI> EKKHGACDHMG;

	private RectTransform DDJPOFKPHNJ;

	private Text OCOJCOJHKNF;

	private Text NINOJJELICO;

	private List<Text> LDBMLFNDBLE = new List<Text>();

	private RectTransform LGOODPJEPEB;

	private List<GameObject> JMHJMDGIAGL = new List<GameObject>();

	private List<GameObject> BAMLPBAFDNA = new List<GameObject>();

	private List<GameObject> CMGOLOCGIDG = new List<GameObject>();

	private RectTransform CCAEHIGEPFD;

	private Text PHHLCONEDAH;

	private RectTransform KGDEGEOCAPJ;

	private Text GKECEKFPHIN;

	private Text DFGBGHMPACA;

	private Text HBBFEEKJKKI;

	public FBJLNPJIBGI MDOEPDEILIN;

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform BPFNKINGNGB;

	private RectTransform ANLLEKIDLMO;

	private GFButton JDNFAIHPNLG;

	private Image OCKGAAIHLOI;

	private Image ODECPBCEJCD;

	private Image MPHCFFEJJMC;

	private Image POHPOKCDHJG;

	private RectTransform GOPFIBCGCNJ;

	private RectTransform MDKPCMPBDOH;

	private Text ONJBKCOPDIL;

	private Text LMPNNDMAOAA;

	private Image FOAOKGCCPAC;

	private Image PPNFKKHBGFL;

	private RectTransform JGFNKKNKCHE;

	private RectTransform OECBPIJHPKF;

	private GFButton KJBHIMOFDIK;

	private RectTransform ABNLMILDHHI;

	private RectTransform EHNNBDDJDNA;

	private GFButton LCGLEBFDNCG;

	private RectTransform DCMCEIBBOOH;

	private RectTransform BIFEDALHINK;

	private Image NIIMJLDFHDP;

	private Text KOECDOIOPID;

	private Text HDFMKEPICIO;

	private Image MLJFBMKGOIH;

	private Text EILMBHFBKLD;

	private Text HHCLNHLOPIL;

	private Image NOINCLNLMFD;

	private Image FCEKMMEPBDF;

	private Animation EEDNBGAEAAL;

	private RectTransform NBDJEHCKODH;

	private Text GHKDHMAIKOO;

	private RectTransform CPGCFLLBDBD;

	private Text OLNJNNFMNMK;

	private Text DCLHIBHKHKB;

	private RectTransform FDKLLBNHGPN;

	private RectTransform FNDMHFBBDAB;

	private RectTransform IONBEMBKNIF;

	private RectTransform GOMHHIDBABL;

	private RectTransform NNHKCJDFKHE;

	private RectTransform ODCOODCINBC;

	private Image GICIBMFAFCB;

	private Text EOGBDEBDKBP;

	private Image MMCHEGMMBFG;

	private Text COPNLEGMBBP;

	private ScrollListChild PJIBMEFMNED;

	private GFButton MELKDPEPBBK;

	private RectTransform ALJAIADAONL;

	private RectTransform EBEFFKEKAMH;

	private RectTransform DLLJHALELIG;

	private RectTransform DAMDLHBLBON;

	private RectTransform GOJIKFLIHKE;

	private Image PHLMGDHHGNH;

	private Text GIHFCBIHCPN;

	private Image MDMKFEFCAKJ;

	private Text DJPLBKIPCHA;

	private ScrollListChild HMHLAKPKILI;

	private GFButton GMNILFIOGCN;

	private RectTransform HICLEBKJPOG;

	private Text DEIAAKCBIPB;

	private Text JPIKDMCHPEJ;

	private RectTransform LIDFJGBGGGA;

	private Text LMAADEOHEKB;

	private Text FIEEJHGIMIP;

	private RectTransform CDFHGKNGEGF;

	private RectTransform ABEPKJGCMJJ;

	private RectTransform AFEDAAMBIGG;

	private Text GEKHDNPDMCE;

	private RectTransform HBNAPLDCJOF;

	private Text AFKHJFMPFEI;

	private GFButton EADONMCLGIM;

	private GFButton GHAPDAFLGPP;

	private RectTransform GPOGHHHEEKJ;

	private Text EGGFMCMCMOK;

	private Text PKFKHBDEMNG;

	private GFButton JJDLBKCAEEG;

	private RectTransform HHABLBAPMCC;

	private Text KBENOGAJJCH;

	private Text NILJOMJJKHL;

	private GFButton ABCAEDGHNBM;

	private RectTransform MCIOMMAHCJC;

	private RectTransform PHKPOBJLEKE;

	private RectTransform OBENEKKBGKN;

	private RectTransform PNJEAFHKDCN;

	private Text HFNPHAELKID;

	private Text DIBGMBONOKE;

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public RectTransform LBDMPBPAJNK()
	{
		if (JJMGAJIBNNN == null)
		{
			JJMGAJIBNNN = IIOABMACGMK.GetComponent<RectTransform>();
		}
		return JJMGAJIBNNN;
	}

	public void AKHPIHDFNAN(Action<FBJLNPJIBGI> EKKHGACDHMG)
	{
		this.EKKHGACDHMG = EKKHGACDHMG;
	}

	public void MHEEICBDOEE()
	{
	}

	public void EKPALGJNNIE()
	{
		EEDNBGAEAAL.Play();
	}

	private void LEIBHHBDBPM(GameObject PJIBLJBPEAO)
	{
		EKKHGACDHMG?.Invoke(MDOEPDEILIN);
	}

	public void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
	}

	public void CNOJEBGJKCK(FBJLNPJIBGI DMLAAAJAFLL, RolePublicCmdData IOJPEFJHEJM)
	{
		EKFLCAMKBLB CS_0024_003C_003E8__locals121 = new EKFLCAMKBLB();
		CS_0024_003C_003E8__locals121.role = IOJPEFJHEJM;
		CS_0024_003C_003E8__locals121._003C_003E4__this = this;
		CS_0024_003C_003E8__locals121.data = DMLAAAJAFLL;
		MDOEPDEILIN = CS_0024_003C_003E8__locals121.data;
		BPFNKINGNGB.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals121.data.ECACABAAFDJ);
		ANLLEKIDLMO.gameObject.KLCJCELOAKB(!CS_0024_003C_003E8__locals121.data.ECACABAAFDJ);
		JIBNDNKLMPI = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? OCKGAAIHLOI : ODECPBCEJCD);
		FADOJHJHPJN = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? MPHCFFEJJMC : POHPOKCDHJG);
		DIPLEAOBNNL = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? MCIOMMAHCJC : OBENEKKBGKN);
		NMCGHHFKIEN = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? PHKPOBJLEKE : PNJEAFHKDCN);
		PPEGLHHLLGK = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? ONJBKCOPDIL : LMPNNDMAOAA);
		KPMKOHGIGBM = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? FOAOKGCCPAC : PPNFKKHBGFL);
		LFNGDLPNECL = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? JGFNKKNKCHE : OECBPIJHPKF);
		HEFGHHHNJGF = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? LCGLEBFDNCG : KJBHIMOFDIK);
		ILFOFAKHMEE = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? DCMCEIBBOOH : ABNLMILDHHI);
		LNINJGCHNLI = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? BIFEDALHINK : EHNNBDDJDNA);
		HKPIIHEAFPA = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? MLJFBMKGOIH : NIIMJLDFHDP);
		LLGDJMHFMAO = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? FCEKMMEPBDF : NOINCLNLMFD);
		GEIKINIHCGP = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? EILMBHFBKLD : KOECDOIOPID);
		HBPAJDJJOKA = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? HHCLNHLOPIL : HDFMKEPICIO);
		PCBKOBOPHAL = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? DLLJHALELIG : GOMHHIDBABL);
		HOMLOPAJJOK = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? DAMDLHBLBON : NNHKCJDFKHE);
		NGCOOKGPENG = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? GOJIKFLIHKE : ODCOODCINBC);
		EMDIDHCLIHG = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? PHLMGDHHGNH : GICIBMFAFCB);
		NPCGONKJCIC = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? GIHFCBIHCPN : EOGBDEBDKBP);
		GBMBDPFDBDA = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? MDMKFEFCAKJ : MMCHEGMMBFG);
		MACAPGPJEEK = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? DJPLBKIPCHA : COPNLEGMBBP);
		FJMFMLJFPBI = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? HMHLAKPKILI : PJIBMEFMNED);
		BHKOIAIBCON = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? ACPMKNDNGOP : EOPGHPEPCBD);
		IIPNNALKKGA = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? GOPFIBCGCNJ : MDKPCMPBDOH);
		DDJPOFKPHNJ = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? LIDFJGBGGGA : HICLEBKJPOG);
		OCOJCOJHKNF = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? LMAADEOHEKB : DEIAAKCBIPB);
		NINOJJELICO = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? FIEEJHGIMIP : JPIKDMCHPEJ);
		LGOODPJEPEB = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? ABEPKJGCMJJ : CDFHGKNGEGF);
		CMGOLOCGIDG = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? BAMLPBAFDNA : JMHJMDGIAGL);
		CCAEHIGEPFD = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? HBNAPLDCJOF : AFEDAAMBIGG);
		PHHLCONEDAH = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? AFKHJFMPFEI : GEKHDNPDMCE);
		KGDEGEOCAPJ = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? GPOGHHHEEKJ : HHABLBAPMCC);
		GKECEKFPHIN = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? EGGFMCMCMOK : KBENOGAJJCH);
		DFGBGHMPACA = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? PKFKHBDEMNG : NILJOMJJKHL);
		HBBFEEKJKKI = (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ ? DIBGMBONOKE : HFNPHAELKID);
		LGOODPJEPEB.gameObject.SetActive(value: false);
		GHKDHMAIKOO.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		IIPNNALKKGA.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		KPMKOHGIGBM.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals121.data.OLINKMKKBIH != 0 && CS_0024_003C_003E8__locals121.data.IPMLLDLDJMH == null);
		LFNGDLPNECL.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals121.data.IPMLLDLDJMH != null);
		NBDJEHCKODH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EBEFFKEKAMH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		PCBKOBOPHAL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		ALJAIADAONL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		DDJPOFKPHNJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		CCAEHIGEPFD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		KGDEGEOCAPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (CS_0024_003C_003E8__locals121.data.PAPJDGEPNMB == MOMFBGBNCDD.Team)
		{
			ALJAIADAONL.gameObject.JMHGAPHAOEO(!CS_0024_003C_003E8__locals121.data.ECACABAAFDJ);
			RolePublicCmdData rolePublicCmdData = Singleton<PDAFHONNGIH>.Instance.OHMLAGNBGHO(CS_0024_003C_003E8__locals121.data.OOOGHJHIOOK.FMMHLGLPKKM);
			if (rolePublicCmdData != null && rolePublicCmdData.IOAGMPDHOMG != null && rolePublicCmdData.IOAGMPDHOMG.Length > 0)
			{
				DCLHIBHKHKB.text = rolePublicCmdData.IOAGMPDHOMG;
			}
			else
			{
				DCLHIBHKHKB.text = CS_0024_003C_003E8__locals121.data.OOOGHJHIOOK.MOLMKCBPIAH;
			}
			KFJCEKBMONE kFJCEKBMONE = Singleton<BGOLELMCJCK>.Instance.PGPKHKBJJCN(CS_0024_003C_003E8__locals121.data.OOOGHJHIOOK.FMMHLGLPKKM);
			if (kFJCEKBMONE != null)
			{
				FDKLLBNHGPN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				FNDMHFBBDAB.gameObject.JMHGAPHAOEO(kFJCEKBMONE.AHPPPHNPKEJ == LIPACBGJBON.JobManager);
				IONBEMBKNIF.gameObject.JMHGAPHAOEO(kFJCEKBMONE.AHPPPHNPKEJ == LIPACBGJBON.JobLeader);
			}
			else
			{
				FDKLLBNHGPN.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				FNDMHFBBDAB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				IONBEMBKNIF.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			CPGCFLLBDBD.gameObject.JMHGAPHAOEO(CS_0024_003C_003E8__locals121.data.DLLEMJCBPAK);
			if (CS_0024_003C_003E8__locals121.data.DLLEMJCBPAK)
			{
				OLNJNNFMNMK.text = Singleton<KEOFKJALCNO>.Instance.AHINGKEGIBL(CS_0024_003C_003E8__locals121.data.LMPKNNDBFFF);
			}
		}
		if (CS_0024_003C_003E8__locals121.data.IPMLLDLDJMH != null)
		{
			MPCMOPBINNJ CS_0024_003C_003E8__locals126 = new MPCMOPBINNJ();
			CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals121;
			CS_0024_003C_003E8__locals126.unit = CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1.data.IPMLLDLDJMH.APEADKEAOKF;
			GEIKINIHCGP.text = CS_0024_003C_003E8__locals126.unit.MOLMKCBPIAH;
			HBPAJDJJOKA.text = $"Lv.{Singleton<BGOLELMCJCK>.Instance.MKAOAONBIKA(CS_0024_003C_003E8__locals126.unit.CBLHHMLLKCE)}";
			GALFFKMCEGB dataById = LKPKEOCIFAI.EFIEACJNFND.GetDataById(CS_0024_003C_003E8__locals126.unit.FBNJHONFMOB);
			LLGDJMHFMAO.sprite = APCFNMEIDEM.OBCOFMDHLHD(dataById.BJDKMKPAKCL);
			HGIADDBBDLJ dataById2 = LKPKEOCIFAI.OGOFGJOCOOO.GetDataById(CS_0024_003C_003E8__locals126.unit.IEPCNPBNCON);
			HKPIIHEAFPA.sprite = APCFNMEIDEM.OBCOFMDHLHD(dataById2.BJDKMKPAKCL);
			Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL();
			HEFGHHHNJGF.gameObject.KLCJCELOAKB(!CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1.data.ECACABAAFDJ && CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1.data.IPMLLDLDJMH.JHOIKBGPPNG == PIMOMFDLNMO.BCBDBPMGCNN.HPJFNPCGOLI.None);
			ILFOFAKHMEE.gameObject.KLCJCELOAKB(!CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1.data.ECACABAAFDJ && CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1.data.IPMLLDLDJMH.JHOIKBGPPNG == PIMOMFDLNMO.BCBDBPMGCNN.HPJFNPCGOLI.Agree);
			MHCKECCEIAH.DCCGIKDBLPO(HEFGHHHNJGF).onClick = (GameObject o) =>
			{
				if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Guild))
				{
					PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(390296));
				}
				else
				{
					Singleton<BGOLELMCJCK>.Instance.EHOBNDIKCIG(CS_0024_003C_003E8__locals126.unit.JKGLMHDDPKA, CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1.role.FMMHLGLPKKM, (int ret) =>
					{
						CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1._003C_003E4__this.HEFGHHHNJGF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
						CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1._003C_003E4__this.ILFOFAKHMEE.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
						if (ret == -1000001)
						{
							CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1._003C_003E4__this.CNOJEBGJKCK(CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1.data, CS_0024_003C_003E8__locals126.CS_0024_003C_003E8__locals1.role);
						}
					});
				}
			};
		}
		else if (CS_0024_003C_003E8__locals121.data.OLINKMKKBIH != 0)
		{
			HDFKLJFDGLD dataById3 = LKPKEOCIFAI.DMHANJNNHHD.GetDataById(CS_0024_003C_003E8__locals121.data.OLINKMKKBIH);
			if (dataById3 != null)
			{
				KPMKOHGIGBM.sprite = APCFNMEIDEM.NPPBJCMDLCL(dataById3.GPCAEFFCAME);
			}
		}
		else if (CS_0024_003C_003E8__locals121.data.EIDADCHEBGO != null)
		{
			NBDJEHCKODH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			EBEFFKEKAMH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			string text = "";
			string text2 = Singleton<KEOFKJALCNO>.Instance.NFOHNMBCPAM(CS_0024_003C_003E8__locals121.role.FMMHLGLPKKM);
			text = ((!(text2 == string.Empty)) ? ("<color=#317fab>" + text2 + "</color>") : ("<color=#df9e00ff>" + CS_0024_003C_003E8__locals121.role.MOLMKCBPIAH + "</color>"));
			for (int num = 0; num < LDBMLFNDBLE.Count; num++)
			{
				LDBMLFNDBLE.get_Item(num).gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			for (int num2 = 0; num2 < CS_0024_003C_003E8__locals121.data.EIDADCHEBGO.OLDCFFCHHMK.Count; num2++)
			{
				if (num2 >= LDBMLFNDBLE.Count)
				{
					Text item = UnityEngine.Object.Instantiate(GHKDHMAIKOO, GHKDHMAIKOO.transform.parent);
					LDBMLFNDBLE.Add(item);
				}
				string text3 = Singleton<KEOFKJALCNO>.Instance.CAHLIDGMMLK(CS_0024_003C_003E8__locals121.data.EIDADCHEBGO.OLDCFFCHHMK[num2], text);
				LDBMLFNDBLE.get_Item(num2).text = text3;
				LDBMLFNDBLE.get_Item(num2).gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
		}
		else if (CS_0024_003C_003E8__locals121.data.KDFPNEMDIGD != null)
		{
			NBDJEHCKODH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			EBEFFKEKAMH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			string text4 = "";
			string text5 = Singleton<KEOFKJALCNO>.Instance.NFOHNMBCPAM(CS_0024_003C_003E8__locals121.role.FMMHLGLPKKM);
			text4 = ((!(text5 == string.Empty)) ? ("<color=#317fab>" + text5 + "</color>") : ("<color=#df9e00ff>" + CS_0024_003C_003E8__locals121.role.MOLMKCBPIAH + "</color>"));
			for (int num3 = 0; num3 < LDBMLFNDBLE.Count; num3++)
			{
				LDBMLFNDBLE.get_Item(num3).gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			int num4 = 0;
			if (num4 >= LDBMLFNDBLE.Count)
			{
				Text item2 = UnityEngine.Object.Instantiate(GHKDHMAIKOO, GHKDHMAIKOO.transform.parent);
				LDBMLFNDBLE.Add(item2);
			}
			string text6 = Singleton<KEOFKJALCNO>.Instance.AIFMEKNGNAO(CS_0024_003C_003E8__locals121.data.KDFPNEMDIGD.KPHCPDGPJBC, CS_0024_003C_003E8__locals121.data.KDFPNEMDIGD.AKNKPAIBMKE, text4);
			LDBMLFNDBLE.get_Item(num4).text = text6;
			LDBMLFNDBLE.get_Item(num4).gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else if (CS_0024_003C_003E8__locals121.data.GACNCMMMLIM != null || CS_0024_003C_003E8__locals121.data.MJNGCGFBLKC != null)
		{
			PCBKOBOPHAL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			HOMLOPAJJOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			NGCOOKGPENG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			EMDIDHCLIHG.sprite = APCFNMEIDEM.FAANALJBEBA("Icon_Chat_Statistics");
			HNOIJIAPLAD dataById4 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(CS_0024_003C_003E8__locals121.data.GACNCMMMLIM?.AIOKFMEHHLI?.GICFPAGICGE ?? CS_0024_003C_003E8__locals121.data.MJNGCGFBLKC?.AIOKFMEHHLI?.GICFPAGICGE ?? 0, ignoreEmpty: true);
			string arg = "";
			if (dataById4 != null)
			{
				if (dataById4.PAPJDGEPNMB == 73)
				{
					uint num5 = CS_0024_003C_003E8__locals121.data.GACNCMMMLIM?.EIJHCFIFEOE ?? CS_0024_003C_003E8__locals121.data.MJNGCGFBLKC?.EIJHCFIFEOE ?? 0;
					OLHHEFFNOKP dataById5 = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(num5, ignoreEmpty: true);
					arg = ((dataById5 != null) ? JPKBLHJDOAI.MEKONCAOKFG(dataById5.CLPIBAHMDDP) : dataById4.LOFOELMBDBM.EFBNCCHMFCE);
				}
				else
				{
					arg = dataById4.LOFOELMBDBM.EFBNCCHMFCE;
				}
			}
			NPCGONKJCIC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390407), arg);
		}
		else if (CS_0024_003C_003E8__locals121.data.NKDDBPNMOAC != null || CS_0024_003C_003E8__locals121.data.PFJFCMPPIML != null)
		{
			PCBKOBOPHAL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			HOMLOPAJJOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			NGCOOKGPENG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			EMDIDHCLIHG.sprite = APCFNMEIDEM.FAANALJBEBA("Icon_Chat_Gashapon");
			NPCGONKJCIC.text = HOMJKCMHFCE.OEFJKLGKDEC(390408);
		}
		else if (CS_0024_003C_003E8__locals121.data.GNJJLECLHPJ != null || CS_0024_003C_003E8__locals121.data.PENPDAGINEH != null)
		{
			PCBKOBOPHAL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			HOMLOPAJJOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			NGCOOKGPENG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			GBMBDPFDBDA.sprite = APCFNMEIDEM.FAANALJBEBA("Icon_Chat_Team");
			string text7 = CS_0024_003C_003E8__locals121.data.GNJJLECLHPJ?.MOLMKCBPIAH ?? CS_0024_003C_003E8__locals121.data.PENPDAGINEH?.MOLMKCBPIAH;
			PKGAMGGALAG.JANPAGKLBHA.KDPBHCMJKII gNJJLECLHPJ = CS_0024_003C_003E8__locals121.data.GNJJLECLHPJ;
			uint? num6 = ((gNJJLECLHPJ != null) ? new uint?(gNJJLECLHPJ.BOFNDDFNGMD) : CS_0024_003C_003E8__locals121.data.PENPDAGINEH?.BOFNDDFNGMD);
			if (text7.Length > 0)
			{
				MACAPGPJEEK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390409), text7);
			}
			else
			{
				MACAPGPJEEK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390409), num6);
			}
			if (BHKOIAIBCON.Count <= 0)
			{
				for (int num7 = 0; num7 < 6; num7++)
				{
					PJNPACGBAKN item3 = new PJNPACGBAKN(FJMFMLJFPBI.GHHMGPGKEBD());
					BHKOIAIBCON.Add(item3);
				}
			}
			if (CMGOLOCGIDG.Count <= 0)
			{
				for (int num8 = 0; num8 < 6; num8++)
				{
					RectTransform rectTransform = UnityEngine.Object.Instantiate(LGOODPJEPEB, LGOODPJEPEB.parent);
					CMGOLOCGIDG.Add(rectTransform.gameObject);
				}
			}
			for (int num9 = 0; num9 < CMGOLOCGIDG.Count; num9++)
			{
				CMGOLOCGIDG.get_Item(num9).JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			if (CS_0024_003C_003E8__locals121.data.GNJJLECLHPJ != null)
			{
				for (int num10 = 0; num10 < BHKOIAIBCON.Count; num10++)
				{
					RepeatedField<PKGAMGGALAG.JANPAGKLBHA.KDPBHCMJKII.FBALJDBFJBJ.BIMILKBPHFE> repeatedField = CS_0024_003C_003E8__locals121.data.GNJJLECLHPJ.MJIDBHHPOLN;
					PJNPACGBAKN pJNPACGBAKN = BHKOIAIBCON.get_Item(num10);
					if (num10 >= repeatedField.Count)
					{
						pJNPACGBAKN.AGHHMENBCAK(IDJOLHPECMD: false);
						CMGOLOCGIDG.get_Item(num10).JMHGAPHAOEO(ECACABAAFDJ: true);
						continue;
					}
					PKGAMGGALAG.JANPAGKLBHA.KDPBHCMJKII.FBALJDBFJBJ.BIMILKBPHFE bIMILKBPHFE = repeatedField[num10];
					pJNPACGBAKN.PKBKGFGNFBL(bIMILKBPHFE.OMPKIALFHKL, bIMILKBPHFE.CBLHHMLLKCE, bIMILKBPHFE.LMDNLBCMGBO);
					pJNPACGBAKN.AGHHMENBCAK(IDJOLHPECMD: true);
					CMGOLOCGIDG.get_Item(num10).JMHGAPHAOEO(ECACABAAFDJ: false);
				}
			}
			else
			{
				for (int num11 = 0; num11 < BHKOIAIBCON.Count; num11++)
				{
					RepeatedField<JAHFLAFPBBB.CDGBIGLCLLK.DCOODKMHHDC.OGADDKPKNGB.BIFCONLPBKH> repeatedField2 = CS_0024_003C_003E8__locals121.data.PENPDAGINEH.MJIDBHHPOLN;
					PJNPACGBAKN pJNPACGBAKN2 = BHKOIAIBCON.get_Item(num11);
					if (num11 >= repeatedField2.Count)
					{
						pJNPACGBAKN2.AGHHMENBCAK(IDJOLHPECMD: false);
						CMGOLOCGIDG.get_Item(num11).JMHGAPHAOEO(ECACABAAFDJ: true);
						continue;
					}
					JAHFLAFPBBB.CDGBIGLCLLK.DCOODKMHHDC.OGADDKPKNGB.BIFCONLPBKH bIFCONLPBKH = repeatedField2[num11];
					pJNPACGBAKN2.PKBKGFGNFBL(bIFCONLPBKH.OMPKIALFHKL, bIFCONLPBKH.CBLHHMLLKCE, bIFCONLPBKH.LMDNLBCMGBO);
					pJNPACGBAKN2.AGHHMENBCAK(IDJOLHPECMD: true);
					CMGOLOCGIDG.get_Item(num11).JMHGAPHAOEO(ECACABAAFDJ: false);
				}
			}
		}
		else if (CS_0024_003C_003E8__locals121.data.NEBJKHLAPOI != null)
		{
			DDJPOFKPHNJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			OCOJCOJHKNF.text = (MFOJJCADFLK.FNGCCMMKDEK(CS_0024_003C_003E8__locals121.data.NEBJKHLAPOI.NGKDJOAJPGD) ? HOMJKCMHFCE.OEFJKLGKDEC((int)LKPKEOCIFAI.EKBDJOKEDPG.NOPLNEHAOCO) : CS_0024_003C_003E8__locals121.data.NEBJKHLAPOI.NGKDJOAJPGD);
			long fJLPDJOIEAI = CS_0024_003C_003E8__locals121.data.NEBJKHLAPOI.LNEHJDCIOMK;
			NINOJJELICO.text = Singleton<KEOFKJALCNO>.Instance.CAHLIDGMMLK(fJLPDJOIEAI);
		}
		else if (CS_0024_003C_003E8__locals121.data.CNKEDPFKOCK != null || CS_0024_003C_003E8__locals121.data.FDAOGKNEEPD != null)
		{
			CCAEHIGEPFD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			string format = HOMJKCMHFCE.OEFJKLGKDEC(580027);
			uint num12 = ((CS_0024_003C_003E8__locals121.data.CNKEDPFKOCK != null) ? CS_0024_003C_003E8__locals121.data.CNKEDPFKOCK.OMPKIALFHKL : CS_0024_003C_003E8__locals121.data.FDAOGKNEEPD.OMPKIALFHKL);
			PCODPEIDJAH dataById6 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num12);
			PHHLCONEDAH.text = string.Format(format, dataById6.LOFOELMBDBM.EFBNCCHMFCE);
		}
		else if (CS_0024_003C_003E8__locals121.data.DPJGPKDHPFN != null || CS_0024_003C_003E8__locals121.data.HOFDGLGICBC != null)
		{
			KGDEGEOCAPJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			string text8 = "";
			string empty = string.Empty;
			if (CS_0024_003C_003E8__locals121.data.HOFDGLGICBC != null)
			{
				text8 = CS_0024_003C_003E8__locals121.data.HOFDGLGICBC.MOLMKCBPIAH;
				empty = ELCLECKEIGP.DIMCCCJKNLM(CS_0024_003C_003E8__locals121.data.HOFDGLGICBC.IDCDOBMGOKG);
			}
			else
			{
				text8 = CS_0024_003C_003E8__locals121.data.DPJGPKDHPFN.MOLMKCBPIAH;
				empty = ELCLECKEIGP.DIMCCCJKNLM(CS_0024_003C_003E8__locals121.data.DPJGPKDHPFN.IDCDOBMGOKG);
			}
			if (MFOJJCADFLK.FNGCCMMKDEK(empty))
			{
				HBBFEEKJKKI.text = HOMJKCMHFCE.OEFJKLGKDEC(802205);
			}
			else
			{
				HBBFEEKJKKI.text = HOMJKCMHFCE.OEFJKLGKDEC(810177, empty);
			}
			if (MFOJJCADFLK.FNGCCMMKDEK(text8))
			{
				text8 = HOMJKCMHFCE.OEFJKLGKDEC(802243);
			}
			DFGBGHMPACA.text = text8;
			string text9 = "";
			text9 = ((!CS_0024_003C_003E8__locals121.data.ECACABAAFDJ) ? CS_0024_003C_003E8__locals121.role.MOLMKCBPIAH : Singleton<AccountNetCmdHandler>.Instance.GetName());
			GKECEKFPHIN.text = text9;
		}
		else
		{
			PPEGLHHLLGK.text = CS_0024_003C_003E8__locals121.data.DKMPBDOFJNA;
			IIPNNALKKGA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		if (CS_0024_003C_003E8__locals121.data.ECACABAAFDJ)
		{
			JHGMLCBBPHM.HKNFIHOKLMN(JIBNDNKLMPI, DIPLEAOBNNL, Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.GDCAAELMKBE, Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1);
			JHGMLCBBPHM.FNOACFNLKJI(FADOJHJHPJN, NMCGHHFKIEN, Singleton<AccountNetCmdHandler>.Instance.HBKAIPKJONM());
			return;
		}
		JHGMLCBBPHM.HKNFIHOKLMN(JIBNDNKLMPI, DIPLEAOBNNL, CS_0024_003C_003E8__locals121.role.GDCAAELMKBE, CS_0024_003C_003E8__locals121.role.FNECFFMCLPM == CKAPHICAFCE.Female);
		JHGMLCBBPHM.FNOACFNLKJI(FADOJHJHPJN, NMCGHHFKIEN, CS_0024_003C_003E8__locals121.role.KAPPEHLAOFG);
		MHCKECCEIAH.DCCGIKDBLPO(JDNFAIHPNLG).onClick = (GameObject o) =>
		{
			Singleton<PDAFHONNGIH>.Instance.AKHHAFHKOAA(CS_0024_003C_003E8__locals121.role.FMMHLGLPKKM, (int ret) =>
			{
				if (ret == -1000001)
				{
					OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
					if (cNGCIHFGPBD != null)
					{
						RolePublicCmdData rolePublicCmdData2 = new RolePublicCmdData(cNGCIHFGPBD.ELNACDAMPEL, 0L);
						rolePublicCmdData2.AIDHMDEGJPD(cNGCIHFGPBD);
						BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(rolePublicCmdData2);
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
					}
				}
			});
		};
	}

	public CJBDJLDPFLI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(MELKDPEPBBK).onClick = LEIBHHBDBPM;
		MHCKECCEIAH.DCCGIKDBLPO(GMNILFIOGCN).onClick = LEIBHHBDBPM;
		MHCKECCEIAH.DCCGIKDBLPO(EADONMCLGIM).onClick = LEIBHHBDBPM;
		MHCKECCEIAH.DCCGIKDBLPO(GHAPDAFLGPP).onClick = LEIBHHBDBPM;
		MHCKECCEIAH.DCCGIKDBLPO(JJDLBKCAEEG).onClick = LEIBHHBDBPM;
		MHCKECCEIAH.DCCGIKDBLPO(ABCAEDGHNBM).onClick = LEIBHHBDBPM;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BPFNKINGNGB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Self");
		ANLLEKIDLMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Other");
		JDNFAIHPNLG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Other");
		OCKGAAIHLOI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AvatarSelf");
		ODECPBCEJCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AvatarOther");
		MPHCFFEJJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FrameSelf");
		POHPOKCDHJG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_FrameOther");
		GOPFIBCGCNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextSelf");
		MDKPCMPBDOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextOther");
		ONJBKCOPDIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Self");
		LMPNNDMAOAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Other");
		FOAOKGCCPAC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EmojiSelf");
		PPNFKKHBGFL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EmojiOther");
		JGFNKKNKCHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_QuestSelf");
		OECBPIJHPKF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_QuestOther");
		KJBHIMOFDIK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AcceptOther");
		ABNLMILDHHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ApplyOther");
		EHNNBDDJDNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_JoinedOther");
		LCGLEBFDNCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AcceptSelf");
		DCMCEIBBOOH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ApplySelf");
		BIFEDALHINK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_JoinedSelf");
		NIIMJLDFHDP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GuildIconOther");
		KOECDOIOPID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GuildNameOther");
		HDFMKEPICIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GuildLevelOther");
		MLJFBMKGOIH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GuildIconSelf");
		EILMBHFBKLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GuildNameSelf");
		HHCLNHLOPIL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GuildLevelSelf");
		NOINCLNLMFD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GuildBgOther");
		FCEKMMEPBDF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_GuildBgSelf");
		EEDNBGAEAAL = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation");
		NBDJEHCKODH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpContent");
		GHKDHMAIKOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mTrans_ContentText");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
		OLNJNNFMNMK = EBPOFLJGDIC.GMBACJEEACH<Text>("mTrans_TimeText");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FDKLLBNHGPN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpType1");
		FNDMHFBBDAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpType2");
		IONBEMBKNIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpType3");
		GOMHHIDBABL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShareOther");
		NNHKCJDFKHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Share_OneOther");
		ODCOODCINBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Share_AvatarOther");
		GICIBMFAFCB = EBPOFLJGDIC.GMBACJEEACH<Image>("mTrans_Share_OneIconOther");
		EOGBDEBDKBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTrans_Share_OneTeamOther");
		MMCHEGMMBFG = EBPOFLJGDIC.GMBACJEEACH<Image>("mTrans_Share_AvatarIconOther");
		COPNLEGMBBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mTrans_Share_AvatarTeamOther");
		PJIBMEFMNED = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Share_AvatarListOther");
		MELKDPEPBBK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ShareInfoOther");
		ALJAIADAONL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpNameOther");
		EBEFFKEKAMH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMessage");
		DLLJHALELIG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpShareSelf");
		DAMDLHBLBON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Share_OneSelf");
		GOJIKFLIHKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Share_AvatarSelf");
		PHLMGDHHGNH = EBPOFLJGDIC.GMBACJEEACH<Image>("mTrans_Share_OneIconSelf");
		GIHFCBIHCPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mTrans_Share_OneTeamSelf");
		MDMKFEFCAKJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mTrans_Share_AvatarIconSelf");
		DJPLBKIPCHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mTrans_Share_AvatarTeamSelf");
		HMHLAKPKILI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Share_AvatarListSelf");
		GMNILFIOGCN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ShareInfoSelf");
		HICLEBKJPOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBlessOther");
		DEIAAKCBIPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BlessDesOther");
		JPIKDMCHPEJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BlessGetOther");
		LIDFJGBGGGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBlessSelf");
		LMAADEOHEKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BlessDesSelf");
		FIEEJHGIMIP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BlessGetSelf");
		CDFHGKNGEGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpEmptyOther");
		ABEPKJGCMJJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpEmptySelf");
		AFEDAAMBIGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ShareAIOther");
		GEKHDNPDMCE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShareAIOther");
		HBNAPLDCJOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ShareAISelf");
		AFKHJFMPFEI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShareAISelf");
		EADONMCLGIM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ShareAIOther");
		GHAPDAFLGPP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ShareAISelf");
		GPOGHHHEEKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLobbyDeco");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		JJDLBKCAEEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Lobby");
		HHABLBAPMCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLobbyDeco_1");
		KBENOGAJJCH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content_1");
		NILJOMJJKHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_2");
		ABCAEDGHNBM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Lobby_1");
		MCIOMMAHCJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerDynamicHead");
		PHKPOBJLEKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerDynamicHeadFrame");
		OBENEKKBGKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OtherDynamicHead");
		PNJEAFHKDCN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OtherDynamicHeadFrame");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		DIBGMBONOKE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle_1");
	}
}
