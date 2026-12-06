using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

public class BGOLELMCJCK : Singleton<BGOLELMCJCK>
{
	[CompilerGenerated]
	private sealed class GLMIPECIFPH
	{
		public BGOLELMCJCK _003C_003E4__this;

		public ulong kick_uid;

		public GLMIPECIFPH()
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

		internal void PKDOIFNBIEO(int o)
		{
			if (o != -1000001)
			{
				return;
			}
			for (int i = 0; i < _003C_003E4__this.FNHAJCKGKGP.Count; i++)
			{
				if (_003C_003E4__this.FNHAJCKGKGP.get_Item(i).GPNEDNDNELJ == kick_uid)
				{
					_003C_003E4__this.FNHAJCKGKGP.RemoveAt(i);
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class OJCJCEMNLHM
	{
		public RolePublicCmdData mRolePublicCmdData;

		public OJCJCEMNLHM()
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

		internal void DLLLMKIMNCP(int ret)
		{
			if (ret == -1000001)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					mRolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(mRolePublicCmdData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
			}
		}
	}

	public RepeatedField<IFLHMBPNEPO> JELENGLBMPD = new RepeatedField<IFLHMBPNEPO>();

	public RepeatedField<EGJIPMNLFBK> POCHODNCIHH = new RepeatedField<EGJIPMNLFBK>();

	public HCNDLKLOBNJ ABCPDDIOOJG;

	public List<KFJCEKBMONE> NEADFPNABGI = new List<KFJCEKBMONE>();

	public List<HJJCNPKOOOE> EFOLPEGDEMF = new List<HJJCNPKOOOE>();

	public List<GPPFEPEJFKH> LGGMDECONAD = new List<GPPFEPEJFKH>();

	public List<ulong> EJNEFFOFCNA = new List<ulong>();

	public bool PAPALGDPAPF;

	private string NFNDMMBEDAF = "OpenGuildApplyDialog";

	private ulong KOAHCODJKPH;

	public List<NIEEKLHGOHN> NCBONAAKCGN = new List<NIEEKLHGOHN>();

	public List<HFPBIIGAJOD> FNPFFDKIBNN = new List<HFPBIIGAJOD>();

	public List<NIEEKLHGOHN> OJLDPCOOJGE = new List<NIEEKLHGOHN>();

	public List<NIEEKLHGOHN> KJAJMHNJAPK = new List<NIEEKLHGOHN>();

	public List<KFJCEKBMONE> JNGECFFPOBL = new List<KFJCEKBMONE>();

	public readonly Dictionary<ulong, AIFLOBFCICA> KNNACGBKBPK = new Dictionary<ulong, AIFLOBFCICA>();

	private List<NNDHHPBNKDM> OMIMAPFNPAL = new List<NNDHHPBNKDM>();

	private NNDHHPBNKDM PLFHLHKCMEI = new NNDHHPBNKDM();

	private uint OAENJCJJELG = 10001u;

	private MBODMMLLPAP KNPGPGKIGOM = new MBODMMLLPAP();

	private uint LLGJDPHPFBC = 1u;

	private uint NEPMIEALGDO;

	private ulong MOGHJKEBODL;

	private RepeatedField<uint> IAAFFDAGGGN = new RepeatedField<uint>();

	private RepeatedField<uint> FPANGGIGBNE = new RepeatedField<uint>();

	private RepeatedField<uint> ADMNOAODIJL = new RepeatedField<uint>();

	private RepeatedField<uint> LLHOMIKKOGG = new RepeatedField<uint>();

	private List<uint> GIMCKOGPGCG = new List<uint>();

	private uint CPHCIBGPEML;

	private bool DCLDJJNLLAO;

	private List<KFJCEKBMONE> NHOIMOHKEGI = new List<KFJCEKBMONE>();

	private KFJCEKBMONE HLLIKPHNEPO = new KFJCEKBMONE();

	private int BGAIEOIMIHP;

	private RepeatedField<MCBDBHMHNGB> MHPMIFPKFAA = new RepeatedField<MCBDBHMHNGB>();

	private RepeatedField<uint> FEHCKDLLIAC = new RepeatedField<uint>();

	private RepeatedField<uint> OEIGJMIOFCE = new RepeatedField<uint>();

	private List<MCBDBHMHNGB> MANCKKIBJGG = new List<MCBDBHMHNGB>();

	private List<RolePublicCmdData> FNHAJCKGKGP = new List<RolePublicCmdData>();

	private HashSet<uint> NFILLGGBAJB = new HashSet<uint>();

	private HashSet<uint> OIJIGPANIAB = new HashSet<uint>();

	public KLEDKMBBEAH OFBMGHEDEHL;

	private uint JIIPEPEMJPO;

	private bool BGFDEPNMIAL;

	private uint FOLFFCJEHCH;

	private uint KDAAKOENDAD;

	private uint BKINJNAGPKB;

	private uint MJDLNLFHOAA;

	private POPLFBOMEOP HACFLICJODJ;

	public const string HPBDAAFAEAN = "GuildReverseGunKey";

	public uint AKBMHOBHBDO => MJDLNLFHOAA;

	public uint ACGHGENHBGP => BKINJNAGPKB;

	public uint GCMCHBAAIPK => KDAAKOENDAD;

	public uint IEIPJLFPLKJ => FOLFFCJEHCH;

	public uint BJJDGJBHGNC
	{
		get
		{
			return JIIPEPEMJPO;
		}
		set
		{
			JIIPEPEMJPO = value;
		}
	}

	public bool GIHEIMLKKDM
	{
		get
		{
			return BGFDEPNMIAL;
		}
		set
		{
			BGFDEPNMIAL = value;
		}
	}

	public List<RolePublicCmdData> BHGLLEALBOH
	{
		get
		{
			return FNHAJCKGKGP;
		}
		set
		{
			FNHAJCKGKGP = value;
		}
	}

	public RepeatedField<MCBDBHMHNGB> AKPBPMDOOCA
	{
		get
		{
			return MHPMIFPKFAA;
		}
		set
		{
			MHPMIFPKFAA = value;
		}
	}

	public List<MCBDBHMHNGB> HGLHFLCKAOA
	{
		get
		{
			return MANCKKIBJGG;
		}
		set
		{
			MANCKKIBJGG = value;
		}
	}

	public List<KFJCEKBMONE> DCGDHOFDBGI
	{
		get
		{
			return NHOIMOHKEGI;
		}
		set
		{
			NHOIMOHKEGI = value;
		}
	}

	public KFJCEKBMONE BJIEJCAIEHH => HLLIKPHNEPO;

	public int BCCPNLCAICA => BGAIEOIMIHP;

	public LIPACBGJBON OIFMAAPKCCN => HLLIKPHNEPO.AHPPPHNPKEJ;

	public uint GICPGENGDIP
	{
		get
		{
			return NEPMIEALGDO;
		}
		set
		{
			NEPMIEALGDO = value;
		}
	}

	public ulong LBPLNFOLKLG
	{
		get
		{
			return MOGHJKEBODL;
		}
		set
		{
			MOGHJKEBODL = value;
		}
	}

	public RepeatedField<uint> JCLNOOOAGEN
	{
		get
		{
			return IAAFFDAGGGN;
		}
		set
		{
			IAAFFDAGGGN = value;
		}
	}

	public RepeatedField<uint> GLCKCPJGNOE
	{
		get
		{
			return FPANGGIGBNE;
		}
		set
		{
			FPANGGIGBNE = value;
		}
	}

	public RepeatedField<uint> GFFEAOIHKEK
	{
		get
		{
			return ADMNOAODIJL;
		}
		set
		{
			ADMNOAODIJL = value;
		}
	}

	public uint MHGAHHKJAFJ
	{
		get
		{
			return LLGJDPHPFBC;
		}
		set
		{
			LLGJDPHPFBC = value;
		}
	}

	public uint PFINJNBFBFG => OAENJCJJELG;

	public MBODMMLLPAP EDCBMGDOMME
	{
		get
		{
			if (KNPGPGKIGOM == null)
			{
				KNPGPGKIGOM = new MBODMMLLPAP();
			}
			return KNPGPGKIGOM;
		}
	}

	public NNDHHPBNKDM PFGEOIBNCEI => PLFHLHKCMEI;

	public List<NNDHHPBNKDM> CADEJJNJJIP => OMIMAPFNPAL;

	public uint FMHCJHHGJHP()
	{
		return CPHCIBGPEML;
	}

	public Sprite GMAHOEJDMGK()
	{
		uint num = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI;
		if (num == 0)
		{
			return null;
		}
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(num);
		if (dataById.OFCGONAHHGK.Length > 0)
		{
			Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.OFCGONAHHGK);
			if (sprite != null)
			{
				return sprite;
			}
		}
		return null;
	}

	public void BEIKPEEICPA(RepeatedField<uint> EJPEBFLLLEB)
	{
		NKGKLNBDFMN();
		NFILLGGBAJB.Clear();
		for (int i = 0; i < EJPEBFLLLEB.Count; i++)
		{
			NFILLGGBAJB.Add(EJPEBFLLLEB[i]);
		}
	}

	public long ACAOLIBILDG()
	{
		if (DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).Hour < LKPKEOCIFAI.LLICJMKAENC.DMKDBNOALCD)
		{
			return NJLJGIPKOMP.CMICHFAEINJ() + LKPKEOCIFAI.LLICJMKAENC.DMKDBNOALCD * 3600;
		}
		return NJLJGIPKOMP.MLKPLLMDONJ() + LKPKEOCIFAI.LLICJMKAENC.DMKDBNOALCD * 3600;
	}

	public int NDJFFLPBKFK()
	{
		int num = 0;
		for (int i = 0; i < NEADFPNABGI.Count; i++)
		{
			FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(NEADFPNABGI.get_Item(i).JBGLLFEKJMH);
			if (fAKAOGGEFPN != null && fAKAOGGEFPN.OFCHBADIANN.BPGJCDADCCG)
			{
				num++;
			}
		}
		return num;
	}

	public int HENEPICBDJN()
	{
		int num = 0;
		for (int i = 0; i < NEADFPNABGI.Count; i++)
		{
			if (NEADFPNABGI.get_Item(i).AHPPPHNPKEJ == LIPACBGJBON.JobManager)
			{
				num++;
			}
		}
		return num;
	}

	public void IJHGJFGDKKI(uint INLLLLLKLDA, uint INBEPFFJIJG, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FEMNGAOBAJC fEMNGAOBAJC = new FEMNGAOBAJC();
		if (INLLLLLKLDA < GMDHDIBKINA.MIDAGIDGFDI)
		{
			if (INLLLLLKLDA + INBEPFFJIJG >= GMDHDIBKINA.MIDAGIDGFDI)
			{
				INBEPFFJIJG = (uint)GMDHDIBKINA.MIDAGIDGFDI - INLLLLLKLDA;
			}
			if (INBEPFFJIJG != 0)
			{
				fEMNGAOBAJC.GKAJGGPDEPI = INLLLLLKLDA;
				fEMNGAOBAJC.DLNMMODBIIJ = INBEPFFJIJG;
				KDAAKOENDAD = Math.Max(INLLLLLKLDA + INBEPFFJIJG + 1, KDAAKOENDAD);
				Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fEMNGAOBAJC, JJKNCOLEFOO);
			}
		}
	}

	public void ILELPBHOIPH(ulong FJLPDJOIEAI, bool AEGBCJKHFEL, bool PDNEGGAJMFC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BFHFDHAPBAJ bFHFDHAPBAJ = new BFHFDHAPBAJ();
		bFHFDHAPBAJ.PAOIKBEKPFM = FJLPDJOIEAI;
		bFHFDHAPBAJ.CLFGJDFPJFD = AEGBCJKHFEL;
		bFHFDHAPBAJ.PJIFOMMHDOI = PDNEGGAJMFC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bFHFDHAPBAJ, JJKNCOLEFOO);
	}

	private int JKJJLONLJJB(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		KFJCEKBMONE kFJCEKBMONE = PGPKHKBJJCN(Singleton<AccountNetCmdHandler>.Instance.GetUID());
		if (kFJCEKBMONE == null || (kFJCEKBMONE != null && (kFJCEKBMONE.AHPPPHNPKEJ == LIPACBGJBON.JobNone || kFJCEKBMONE.AHPPPHNPKEJ == LIPACBGJBON.JobNormal)))
		{
			return num;
		}
		for (int i = 0; i < EFOLPEGDEMF.Count; i++)
		{
			if (EFOLPEGDEMF.get_Item(i).OLFBMNHBNCI > GLALGEJMAAG())
			{
				num++;
			}
		}
		return num;
	}

	private int PIIJEFAIIIO(RolePublicCmdData MDLJCPCEJCM, RolePublicCmdData JNMGEKPDOCF)
	{
		if (MDLJCPCEJCM.HGLHPMJMKMB && !JNMGEKPDOCF.HGLHPMJMKMB)
		{
			return -1;
		}
		if (!MDLJCPCEJCM.HGLHPMJMKMB && JNMGEKPDOCF.HGLHPMJMKMB)
		{
			return 1;
		}
		if (MDLJCPCEJCM.GDNMDEGNDEK && !JNMGEKPDOCF.GDNMDEGNDEK)
		{
			return 1;
		}
		if (!MDLJCPCEJCM.GDNMDEGNDEK && JNMGEKPDOCF.GDNMDEGNDEK)
		{
			return -1;
		}
		if (MDLJCPCEJCM.BCFBEMOGGHD && !JNMGEKPDOCF.BCFBEMOGGHD)
		{
			return 1;
		}
		if (!MDLJCPCEJCM.BCFBEMOGGHD && JNMGEKPDOCF.BCFBEMOGGHD)
		{
			return -1;
		}
		if (MDLJCPCEJCM.CLJIHFNBOGI > JNMGEKPDOCF.CLJIHFNBOGI)
		{
			return 1;
		}
		if (MDLJCPCEJCM.CLJIHFNBOGI < JNMGEKPDOCF.CLJIHFNBOGI)
		{
			return -1;
		}
		if (MDLJCPCEJCM.FMMHLGLPKKM > JNMGEKPDOCF.FMMHLGLPKKM)
		{
			return 1;
		}
		if (MDLJCPCEJCM.FMMHLGLPKKM < JNMGEKPDOCF.FMMHLGLPKKM)
		{
			return -1;
		}
		return 0;
	}

	public bool JDBFMIGPJJM()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return false;
		}
		List<MBODMMLLPAP> list = new List<MBODMMLLPAP>();
		MBODMMLLPAP mBODMMLLPAP = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME;
		LKPKEOCIFAI.CGELICDEEND.ForcePreLoadAll();
		List<MBODMMLLPAP> list2 = LKPKEOCIFAI.CGELICDEEND.GetList();
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2.get_Item(i));
		}
		list.Sort((MBODMMLLPAP x, MBODMMLLPAP y) => x.BJHIGAPDGBP.CompareTo(y.BJHIGAPDGBP));
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (mBODMMLLPAP.OLHCEDOOEKK >= num)
		{
			return true;
		}
		return false;
	}

	private void MGLJJKEAACM(NCEKEANKKDE JPFCMHEDDEJ)
	{
		EFOLPEGDEMF.Clear();
		for (int i = 0; i < JPFCMHEDDEJ.FDKDANOLAJH.Count; i++)
		{
			EFOLPEGDEMF.Add(JPFCMHEDDEJ.FDKDANOLAJH[i]);
		}
		EFOLPEGDEMF.Sort((HJJCNPKOOOE x, HJJCNPKOOOE y) => (int)(y.OLFBMNHBNCI - x.OLFBMNHBNCI));
	}

	public void EHOBNDIKCIG(ulong FJLPDJOIEAI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BNFAHLGDBNI bNFAHLGDBNI = new BNFAHLGDBNI();
		bNFAHLGDBNI.JKGLMHDDPKA = FJLPDJOIEAI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bNFAHLGDBNI, JJKNCOLEFOO);
	}

	public int JPEJABCNHPA(RepeatedField<uint> MAKPDELHELO)
	{
		int num = 0;
		for (int i = 0; i < MAKPDELHELO.Count; i++)
		{
			BBKEDJFEDDH dataById = LKPKEOCIFAI.DCNJCPPIJHJ.GetDataById(MAKPDELHELO[i]);
			if (NEPMIEALGDO >= dataById.OOPCDMFNNIE)
			{
				num++;
			}
		}
		return num;
	}

	public int ALNDPMHLJAK()
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + GMDHDIBKINA.ALANIFJCIJJ;
		string text = MHKPFFBGAFP();
		if (PlayerPrefs.GetString(key) != text)
		{
			return 1;
		}
		return 0;
	}

	public void KCEOAMLOHIO()
	{
		NEADFPNABGI = NEADFPNABGI.OrderByDescending((KFJCEKBMONE info) =>
		{
			FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(info.JBGLLFEKJMH);
			if (fAKAOGGEFPN == null)
			{
				return 0L;
			}
			return fAKAOGGEFPN.OFCHBADIANN.BPGJCDADCCG ? DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() : info.LNOGPCDJGOH;
		}).ThenBy((KFJCEKBMONE info) => info.AHPPPHNPKEJ).ThenByDescending((KFJCEKBMONE info) => info.IMKAMHENCMK)
			.ThenByDescending((KFJCEKBMONE info) => info.GNALGAMAGIF)
			.ThenBy((Func<KFJCEKBMONE, ulong>)((KFJCEKBMONE info) =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/) > 4)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}))
			.ToList();
	}

	private void DHKANLEIBBF()
	{
		Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		OIJBOIMLFEE();
	}

	private void BOOIPDCMEML(ODKIOAMHENO DMMEIDPBBBH)
	{
		if (DMMEIDPBBBH.FIIFNPMLODN)
		{
			Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.EPDLGDGNCPL(DMMEIDPBBBH.JKGLMHDDPKA);
			ELEDMLNOOIE();
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(390286));
			Singleton<MessageSystemEx>.Instance.SendMessage(200015u, this);
		}
		else
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(390260));
		}
	}

	public int MKAOAONBIKA(uint JJDBINEHHEK)
	{
		return (int)LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(JJDBINEHHEK).CBLHHMLLKCE;
	}

	private void JHPLECJJIED(KMJPAJPNCKB GHMDDJNJGPG)
	{
	}

	private void DHGENIGOKPM(EALPKEMHGOL DMMEIDPBBBH)
	{
		JELENGLBMPD = DMMEIDPBBBH.FNLAACEMHOF;
		Singleton<MessageSystemEx>.Instance.SendMessage(2004u, null);
	}

	public int KJCKJBMBHEA()
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (EDCBMGDOMME == null || num >= KNPGPGKIGOM.OLHCEDOOEKK)
		{
			return 0;
		}
		string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + GMDHDIBKINA.KKOGJEMFABK;
		string text = MHKPFFBGAFP();
		if (PlayerPrefs.GetString(key) != text)
		{
			return 1;
		}
		return 0;
	}

	public void EHDKOMIMIMJ(uint JDIOPLGDMBD)
	{
		CPHCIBGPEML = JDIOPLGDMBD;
	}

	private void IDEJMJKNJBC(DKGJPJJFPAE ACDFFMFLLKL)
	{
	}

	private void MPFIDIBFPHK(KLMKFMILKJN KAABCJHOAGA)
	{
	}

	public void AEBGGPMNDEO(ulong HGPFJNKBEOF, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GLMIPECIFPH CS_0024_003C_003E8__locals7 = new GLMIPECIFPH();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.kick_uid = HGPFJNKBEOF;
		HBKPADKLIGG hBKPADKLIGG = new HBKPADKLIGG();
		hBKPADKLIGG.GIDOPABDNDB = CS_0024_003C_003E8__locals7.kick_uid;
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int o) =>
		{
			if (o == -1000001)
			{
				for (int i = 0; i < CS_0024_003C_003E8__locals7._003C_003E4__this.FNHAJCKGKGP.Count; i++)
				{
					if (CS_0024_003C_003E8__locals7._003C_003E4__this.FNHAJCKGKGP.get_Item(i).GPNEDNDNELJ == CS_0024_003C_003E8__locals7.kick_uid)
					{
						CS_0024_003C_003E8__locals7._003C_003E4__this.FNHAJCKGKGP.RemoveAt(i);
						break;
					}
				}
			}
		}));
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hBKPADKLIGG, JJKNCOLEFOO);
	}

	public void ONPOFIOLJFC(uint FJNMJHHEEME, uint OFCGONAHHGK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ABJJHLMFOCF aBJJHLMFOCF = new ABJJHLMFOCF();
		aBJJHLMFOCF.IEPCNPBNCON = FJNMJHHEEME;
		aBJJHLMFOCF.FBNJHONFMOB = OFCGONAHHGK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aBJJHLMFOCF, JJKNCOLEFOO);
	}

	public void ILEBLKMOPKI(ulong EAOLMHBPFDM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BGGJPHHOEGN bGGJPHHOEGN = new BGGJPHHOEGN();
		bGGJPHHOEGN.GAHPMJJMKDD = EAOLMHBPFDM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bGGJPHHOEGN, JJKNCOLEFOO);
	}

	public void CPIEMIMBBAH()
	{
		KJAJMHNJAPK.Clear();
		OJLDPCOOJGE.Clear();
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		for (int i = 0; i < NCBONAAKCGN.Count; i++)
		{
			MADPBNNGJHL dataById = LKPKEOCIFAI.CBOFGDAIMPP.GetDataById(NCBONAAKCGN.get_Item(i).MCGAGLHLLPG);
			if (dataById != null)
			{
				DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(NCBONAAKCGN.get_Item(i).JOGLHHDALBE);
				DateTime dateTime3 = new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, (int)LKPKEOCIFAI.LLICJMKAENC.DMKDBNOALCD, 0, 0);
				DateTime dateTime4 = dateTime3.AddDays((int)dataById.CMMIDOMAAOA);
				dateTime3 = dateTime3.AddDays((int)dataById.CIFOEEDKKJG);
				bool flag = dateTime3 <= dateTime;
				bool flag2 = dateTime4 > dateTime;
				if (!flag)
				{
					OJLDPCOOJGE.Add(NCBONAAKCGN.get_Item(i));
				}
				else if (flag2)
				{
					KJAJMHNJAPK.Add(NCBONAAKCGN.get_Item(i));
				}
			}
		}
		KJAJMHNJAPK.Sort(GFKOFOGHKDK);
		Singleton<MessageSystemEx>.Instance.SendMessage(LLIPIIEONAB.SupplyUpdate, null, null);
	}

	public uint NAOFBGGNHAD()
	{
		return LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH;
	}

	public List<EOICOPLMKAL> OFLFEDHHMJO(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = POPLFBOMEOP.Level;
		HPGJEDJCMNM.Sort(LPPLLLIHPFJ);
		return HPGJEDJCMNM;
	}

	public int MBNCCCIJAPH(uint JJDBINEHHEK)
	{
		return (int)LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(JJDBINEHHEK).ACEEEDMKNEL;
	}

	public string GKAKKFBHHDO()
	{
		List<MBODMMLLPAP> list = new List<MBODMMLLPAP>();
		MBODMMLLPAP mBODMMLLPAP = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME;
		List<MBODMMLLPAP> list2 = LKPKEOCIFAI.CGELICDEEND.GetList();
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2.get_Item(i));
		}
		list.Sort((MBODMMLLPAP x, MBODMMLLPAP y) => x.BJHIGAPDGBP.CompareTo(y.BJHIGAPDGBP));
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (mBODMMLLPAP.OLHCEDOOEKK < num)
		{
			long bNAJLNADEPE = 0L;
			List<MBODMMLLPAP> list3 = list;
			for (int num2 = 0; num2 < list3.Count - 1; num2++)
			{
				if (list3.get_Item(num2).OLHCEDOOEKK < num && list3.get_Item(num2 + 1).OLFFCCHBKAN > num)
				{
					bNAJLNADEPE = list3.get_Item(num2 + 1).OLFFCCHBKAN;
					break;
				}
			}
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390289), NJLJGIPKOMP.DPNHHMCGAOC(bNAJLNADEPE));
		}
		return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(273001), NJLJGIPKOMP.DPNHHMCGAOC(mBODMMLLPAP.OLHCEDOOEKK));
	}

	public void NCJKCAKKDLB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NOEFDHCEPIN dKMPBDOFJNA = new NOEFDHCEPIN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void LNFJNAFBBKI(string LOFOELMBDBM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		PHJCFEBKHFK pHJCFEBKHFK = new PHJCFEBKHFK();
		pHJCFEBKHFK.MOLMKCBPIAH = LOFOELMBDBM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pHJCFEBKHFK, JJKNCOLEFOO);
	}

	public void PKKKHEGKOJC(string LOFOELMBDBM, string LBDEGAOEGCA, int HOGMCKOOKPE, uint HDAMCEKMIEL, uint KJIDHOEDLKG, List<uint> NPFGLJPMBBE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		ADNNANPKMMO aDNNANPKMMO = new ADNNANPKMMO();
		aDNNANPKMMO.MOLMKCBPIAH = LOFOELMBDBM;
		aDNNANPKMMO.JJOCFLFDMEB = LBDEGAOEGCA;
		aDNNANPKMMO.PCEABPNNHDP = HOGMCKOOKPE == 1;
		aDNNANPKMMO.IEPCNPBNCON = HDAMCEKMIEL;
		aDNNANPKMMO.FBNJHONFMOB = KJIDHOEDLKG;
		for (int i = 0; i < NPFGLJPMBBE.Count; i++)
		{
			aDNNANPKMMO.ABFBMMMEEHJ.Add(NPFGLJPMBBE.get_Item(i));
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aDNNANPKMMO, JJKNCOLEFOO);
	}

	public float PCHBKJBBABG(uint JJDBINEHHEK, uint GOLBJICPKEE)
	{
		LKPKEOCIFAI.IHPLHHGNJPN.ForcePreLoadAll();
		if (JJDBINEHHEK >= LBLKLGLGDLI())
		{
			return 1f;
		}
		if (GOLBJICPKEE == 0)
		{
			return 0f;
		}
		KBBJDCJPABD dataById = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(JJDBINEHHEK);
		return (float)(GOLBJICPKEE - dataById.LDGIGHCJCIM) * 1f / (float)dataById.MIBKNKNEFFE;
	}

	public void JDJKMBEKIDG(List<uint> GBBGJIHLGHK)
	{
		GIMCKOGPGCG.Clear();
		if (GBBGJIHLGHK != null)
		{
			GIMCKOGPGCG.AddRange(GBBGJIHLGHK);
		}
	}

	public bool DFHBDCFPNAB(uint JDIOPLGDMBD)
	{
		return LLHOMIKKOGG.Contains(JDIOPLGDMBD);
	}

	public int GFDCJKHNHBL()
	{
		int num = 0;
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (EDCBMGDOMME == null || num2 >= KNPGPGKIGOM.OLHCEDOOEKK)
		{
			return num;
		}
		AJFACHFNALD dataById = LKPKEOCIFAI.JLOFHCEFPPF.GetDataById(EDCBMGDOMME.ECBLNDALGCL);
		if (dataById == null)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			KEKJOAGEEFA dataById2 = LKPKEOCIFAI.HIMDGPCLKID.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null)
			{
				bool flag = LBPLNFOLKLG >= dataById2.CFPDINLKEEA;
				bool flag2 = GLCKCPJGNOE.Contains(dataById2.BJHIGAPDGBP);
				if (flag && !flag2)
				{
					num++;
				}
			}
		}
		return num;
	}

	public void KOOAGECNFMM(int HOGMCKOOKPE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		POKEDAAPKGN pOKEDAAPKGN = new POKEDAAPKGN();
		pOKEDAAPKGN.PCEABPNNHDP = HOGMCKOOKPE == 1;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(pOKEDAAPKGN, JJKNCOLEFOO);
	}

	private void AIGLEFEMAAH(JPKMGLDGPHD DMMEIDPBBBH)
	{
		Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.EPDLGDGNCPL(DMMEIDPBBBH.JKGLMHDDPKA);
		Singleton<MessageSystemEx>.Instance.SendMessage(200014u, this);
	}

	public void FJFKNDJCGJE(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BHPPCLJODFG dKMPBDOFJNA = new BHPPCLJODFG();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private int GFKOFOGHKDK(NIEEKLHGOHN MDLJCPCEJCM, NIEEKLHGOHN JNMGEKPDOCF)
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(MDLJCPCEJCM.JOGLHHDALBE);
		DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(JNMGEKPDOCF.JOGLHHDALBE);
		MADPBNNGJHL dataById = LKPKEOCIFAI.CBOFGDAIMPP.GetDataById(MDLJCPCEJCM.MCGAGLHLLPG);
		MADPBNNGJHL dataById2 = LKPKEOCIFAI.CBOFGDAIMPP.GetDataById(JNMGEKPDOCF.MCGAGLHLLPG);
		DateTime value = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, (int)LKPKEOCIFAI.LLICJMKAENC.DMKDBNOALCD, 0, 0).AddDays((int)dataById.CIFOEEDKKJG);
		return new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, (int)LKPKEOCIFAI.LLICJMKAENC.DMKDBNOALCD, 0, 0).AddDays((int)dataById2.CIFOEEDKKJG).CompareTo(value);
	}

	public TimeSpan OMNMIEJMDGI(uint CCHKHABFNNM, long PBJMDCFEFIA)
	{
		MADPBNNGJHL dataById = LKPKEOCIFAI.CBOFGDAIMPP.GetDataById(CCHKHABFNNM);
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(PBJMDCFEFIA);
		DateTime dateTime2 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, (int)LKPKEOCIFAI.LLICJMKAENC.DMKDBNOALCD, 0, 0).AddDays((int)dataById.CIFOEEDKKJG);
		return dateTime2 - dateTime;
	}

	public void CPNLCEDKBID(ulong EAOLMHBPFDM, bool GFPBBHNADGJ = false, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JAKPAOLGGDN jAKPAOLGGDN = new JAKPAOLGGDN();
		jAKPAOLGGDN.GAHPMJJMKDD = EAOLMHBPFDM;
		jAKPAOLGGDN.IGFGNFPOPFL = GFPBBHNADGJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jAKPAOLGGDN, JJKNCOLEFOO);
	}

	public bool JOOBFFIAAOM(bool KHGIGPAOPDF = false)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HJEOEEHIBHG.CGFPBGJAIHK;
		DateTime dateTime = new DateTime((int)repeatedField[0], (int)repeatedField[1], (int)repeatedField[2], (int)LKPKEOCIFAI.LLICJMKAENC.DMKDBNOALCD, 0, 0, DateTimeKind.Utc).AddDays(LKPKEOCIFAI.LLICJMKAENC.EKCEEFMHLBB);
		int num = DateTime.Compare(DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()), dateTime);
		if ((num < 0) & KHGIGPAOPDF)
		{
			DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).LocalDateTime;
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(arg0: Mathf.CeilToInt((float)(dateTime - localDateTime).TotalDays), format: HOMJKCMHFCE.OEFJKLGKDEC(390276)));
		}
		return num >= 0;
	}

	public void OGHFGBKNPJF(List<uint> NNBHCBOBLJC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		OKEJHIHGBJM oKEJHIHGBJM = new OKEJHIHGBJM();
		for (int i = 0; i < NNBHCBOBLJC.Count; i++)
		{
			oKEJHIHGBJM.MKPNLCKKDLG.Add(NNBHCBOBLJC.get_Item(i));
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(oKEJHIHGBJM, JJKNCOLEFOO);
	}

	public bool BGBBJIBNFFM(uint GLMHFKJLMDP)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP).ELOCBMCEJAJ;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (NFILLGGBAJB.Contains(repeatedField[i]))
			{
				return true;
			}
		}
		return false;
	}

	public string EFNLGEADBIC(uint CMIJCFHPPEM)
	{
		AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			return string.Empty;
		}
		List<string> list = new List<string>();
		string[] array = dataById.EKLCJLPPFLD.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2 != null && array2.Length > 1)
			{
				int.TryParse(array2[1], out var result);
				AMOLJFDNBBA dataById2 = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(result);
				if (dataById2 != null)
				{
					list.Add(dataById2.MOLMKCBPIAH.EFBNCCHMFCE);
				}
			}
		}
		string format = dataById.CBKAMNBKFLA.EFBNCCHMFCE;
		object[] args = list.ToArray();
		return string.Format(format, args);
	}

	public void KBPNLFNKGJJ()
	{
		JDJKMBEKIDG(null);
		MHNPNFCFOPM(LNJIBHAJNFB: false);
		EHDKOMIMIMJ(0u);
	}

	public int KNPGIJPIPCF(KFJCEKBMONE CDDKJHPCIPI, KFJCEKBMONE ENBBGLFKEEH)
	{
		return (int)(CDDKJHPCIPI.IMKAMHENCMK - ENBBGLFKEEH.IMKAMHENCMK);
	}

	public void HIEEPMPIBJD()
	{
		ABCPDDIOOJG = null;
		JELENGLBMPD.Clear();
		POCHODNCIHH.Clear();
		NEADFPNABGI.Clear();
		EFOLPEGDEMF.Clear();
		LGGMDECONAD.Clear();
		EJNEFFOFCNA.Clear();
		PAPALGDPAPF = false;
		EJNEFFOFCNA.Clear();
	}

	private int LPPLLLIHPFJ(EOICOPLMKAL MDLJCPCEJCM, EOICOPLMKAL JNMGEKPDOCF)
	{
		int num = EKKEFLAFIHJ(MDLJCPCEJCM, JNMGEKPDOCF);
		if (num == 2)
		{
			if (MDLJCPCEJCM.JJDBINEHHEK < JNMGEKPDOCF.JJDBINEHHEK)
			{
				return 1;
			}
			if (MDLJCPCEJCM.JJDBINEHHEK > JNMGEKPDOCF.JJDBINEHHEK)
			{
				return -1;
			}
			if (MDLJCPCEJCM.IHEAEIAIEAK < JNMGEKPDOCF.IHEAEIAIEAK)
			{
				return 1;
			}
			if (MDLJCPCEJCM.IHEAEIAIEAK > JNMGEKPDOCF.IHEAEIAIEAK)
			{
				return -1;
			}
			if (MDLJCPCEJCM.LLHOLOLDGHL < JNMGEKPDOCF.LLHOLOLDGHL)
			{
				return 1;
			}
			if (MDLJCPCEJCM.LLHOLOLDGHL > JNMGEKPDOCF.LLHOLOLDGHL)
			{
				return -1;
			}
			if (MDLJCPCEJCM.IHCHOJFOAAJ < JNMGEKPDOCF.IHCHOJFOAAJ)
			{
				return 1;
			}
			if (MDLJCPCEJCM.IHCHOJFOAAJ > JNMGEKPDOCF.IHCHOJFOAAJ)
			{
				return -1;
			}
			return 0;
		}
		return num;
	}

	public int BFHKALBPCHP()
	{
		int num = (int)PLNOKHGIEKN.DHHGAJOIBII(LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH);
		if (num <= 0)
		{
			num = 1;
		}
		return num;
	}

	public int PGECAOKGFID(KFJCEKBMONE CDDKJHPCIPI, KFJCEKBMONE ENBBGLFKEEH)
	{
		return (int)(ENBBGLFKEEH.IMKAMHENCMK - CDDKJHPCIPI.IMKAMHENCMK);
	}

	public int FKNJMKNALLK(KFJCEKBMONE CDDKJHPCIPI, KFJCEKBMONE ENBBGLFKEEH)
	{
		return (int)(CDDKJHPCIPI.GNALGAMAGIF - ENBBGLFKEEH.GNALGAMAGIF);
	}

	private void MPCJOLDOENK(BLGBDNHMPPI GHMDDJNJGPG)
	{
	}

	public bool KKGFFJOEOHA(uint JDIOPLGDMBD)
	{
		BAIKBMBFLNB dataById = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(JDIOPLGDMBD);
		foreach (uint item in LLHOMIKKOGG)
		{
			if (LKPKEOCIFAI.BNHLMENJBNG.GetDataById(item).CPDJOLKJDGL == dataById.CPDJOLKJDGL)
			{
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	private void COHAAMOICMF(int DNKLMJLIBHG)
	{
		FJFKNDJCGJE();
		if (DNKLMJLIBHG == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildMainPanel);
		}
	}

	public int EMKDEOLPNKE()
	{
		int num = FMJGBJPNLOP();
		if (num > 0)
		{
			return num;
		}
		return KJCKJBMBHEA();
	}

	public int EKKEFLAFIHJ(EOICOPLMKAL MDLJCPCEJCM, EOICOPLMKAL JNMGEKPDOCF)
	{
		bool flag = Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO((uint)MDLJCPCEJCM.BJHIGAPDGBP);
		bool flag2 = Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO((uint)JNMGEKPDOCF.BJHIGAPDGBP);
		bool flag3 = Singleton<BGOLELMCJCK>.Instance.BGBBJIBNFFM((uint)MDLJCPCEJCM.ABJMLBBDLJF);
		bool flag4 = Singleton<BGOLELMCJCK>.Instance.NECFBNMGADN((uint)MDLJCPCEJCM.ABJMLBBDLJF);
		bool flag5 = flag4 & flag3;
		bool flag6 = Singleton<BGOLELMCJCK>.Instance.BGBBJIBNFFM((uint)JNMGEKPDOCF.ABJMLBBDLJF);
		bool flag7 = Singleton<BGOLELMCJCK>.Instance.NECFBNMGADN((uint)JNMGEKPDOCF.ABJMLBBDLJF);
		bool flag8 = flag7 & flag6;
		if (flag && !flag2)
		{
			return 1;
		}
		if (!flag & flag2)
		{
			return -1;
		}
		if (flag5 != flag8)
		{
			return flag8.CompareTo(flag5);
		}
		if (flag3 != flag6)
		{
			return flag6.CompareTo(flag3);
		}
		if (flag4 != flag7)
		{
			return flag7.CompareTo(flag4);
		}
		return 2;
	}

	private void ECNBEPGEGGO(OGHPIFMGMNC BPNAMLNEDMJ)
	{
		ulong key = BPNAMLNEDMJ.PFHIJPPCDDH.BJHIGAPDGBP;
		if (KNNACGBKBPK.ContainsKey(BPNAMLNEDMJ.PFHIJPPCDDH.BJHIGAPDGBP))
		{
			KNNACGBKBPK.set_Item(key, BPNAMLNEDMJ.PFHIJPPCDDH);
		}
		else
		{
			KNNACGBKBPK.Add(key, BPNAMLNEDMJ.PFHIJPPCDDH);
		}
	}

	private void BCFHFFMNJKH(IEINOLPGOLC HPJADDPNLIO)
	{
		LGGMDECONAD.Clear();
		for (int i = 0; i < HPJADDPNLIO.DBJCJDCFJKH.Count; i++)
		{
			DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(HPJADDPNLIO.DBJCJDCFJKH[i].FJGEBJEBPJG).LocalDateTime;
			string text = $"{localDateTime:yyyy/MM/dd}";
			bool flag = false;
			for (int j = 0; j < LGGMDECONAD.Count; j++)
			{
				if (LGGMDECONAD.get_Item(j).DKENEFLAICB == text)
				{
					LGGMDECONAD.get_Item(j).GOCDFGIIOJO.Add(HPJADDPNLIO.DBJCJDCFJKH[i]);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				GPPFEPEJFKH gPPFEPEJFKH = new GPPFEPEJFKH();
				gPPFEPEJFKH.DKENEFLAICB = text;
				gPPFEPEJFKH.GOCDFGIIOJO.Add(HPJADDPNLIO.DBJCJDCFJKH[i]);
				LGGMDECONAD.Add(gPPFEPEJFKH);
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PBCIODDCALH>(AFKDMDMGOAJ.MsgScGetGuildSupplyList, BCJKDFANPGL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OGHPIFMGMNC>(AFKDMDMGOAJ.MsgScGetGuildSupplyDetail, ECNBEPGEGGO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PDJPJLMCEGO>(AFKDMDMGOAJ.MsgScGainSupply, CFMIJFGIKID);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JLNBPOMFJPP>(AFKDMDMGOAJ.MsgScGetGuildScoreRank, BPODLPNEJPD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EHNFFHPEJND>(AFKDMDMGOAJ.MsgScGetGuildBattleMissionInfo, ILHAEAOBEPL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PODHGMGEPCN>(AFKDMDMGOAJ.MsgScGainIndividualScoreReward, MGLOCOBBLDP);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LDIMELKMMAA>(AFKDMDMGOAJ.MsgScGainGuildScoreReward, NHHEFOIILLF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KAIMCEFMOBK>(AFKDMDMGOAJ.MsgScGetGuildBattleRecord, KJKCEEKBOIJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<MOBPKFMJJEK>(AFKDMDMGOAJ.MsgScGuildList, OBNFINAHGMC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EALPKEMHGOL>(AFKDMDMGOAJ.MsgScSearchGuild, DHGENIGOKPM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FHMFLOMKJCE>(AFKDMDMGOAJ.MsgScGuildSelfApplyList, LIGOKGONCJM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ODKIOAMHENO>(AFKDMDMGOAJ.MsgScJoinGuild, BOOIPDCMEML);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JPKMGLDGPHD>(AFKDMDMGOAJ.MsgScCreateGuild, AIGLEFEMAAH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PELEKBCHKGP>(AFKDMDMGOAJ.MsgScGuildInfo, ELGHNMHIOKG);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KMJPAJPNCKB>(AFKDMDMGOAJ.MsgScGuildCancelSelfApply, JHPLECJJIED);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EIOLABCHMJN>(AFKDMDMGOAJ.MsgScGuildMemberList, NFBAPADDOAK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<FLLBJCDCNEB>(AFKDMDMGOAJ.MsgScChangeGuildAnnouncement, HENFODHOEBI);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PDKIPLONLIN>(AFKDMDMGOAJ.MsgScChangeGuildName, PHCMELLFJJD);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OBJIKFOFJCD>(AFKDMDMGOAJ.MsgScChangeGuildDeclaration, CPKLNBLDGDL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DKGJPJJFPAE>(AFKDMDMGOAJ.MsgScSetGuildAutoApprove, IDEJMJKNJBC);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<LCLPLLAPPPP>(AFKDMDMGOAJ.MsgScChangeGuildFlag, HEPGBBKPBIF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<KLMKFMILKJN>(AFKDMDMGOAJ.MsgScChangeGuildSign, MPFIDIBFPHK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BLBFMMHDNJB>(AFKDMDMGOAJ.MsgScDisbandGuild, DLGDJECIHAN);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HPDJFGOBIMF>(AFKDMDMGOAJ.MsgScKickGuildMember, FLDKPGNDPEO);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OAFGNJIEBHO>(AFKDMDMGOAJ.MsgScLeaveGuild, BMKELPGMFMM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<NCEKEANKKDE>(AFKDMDMGOAJ.MsgScGuildApplyList, MGLJJKEAACM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BLGBDNHMPPI>(AFKDMDMGOAJ.MsgScHandleGuildApply, MPCJOLDOENK);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<AHFFILGOKCH>(AFKDMDMGOAJ.MsgScSetGuildJob, OMGFIEFKIBA);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BIPNKBOGGHG>(AFKDMDMGOAJ.MsgScChangeLeader, PMEJAJMBDHE);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IEINOLPGOLC>(AFKDMDMGOAJ.MsgScGetGuildTrends, BCFHFFMNJKH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<EHIAMPCLIAI>(AFKDMDMGOAJ.MsgScGuildKick, DDMGHNKGCOJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BBHCCNGDAFL>(AFKDMDMGOAJ.MsgScGuildSync, OCLDHNLOHIJ);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Guild/MemberApply", JKJJLONLJJB);
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Guild", PEDCDNFNKNG);
	}

	private void PMEJAJMBDHE(BIPNKBOGGHG JGLKDGCIIFO)
	{
	}

	public void MLKOIEBPNHC(Text AEAEMNGPIFA, FAKAOGGEFPN OOOGHJHIOOK)
	{
		long aCLFPPIKKDP = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - OOOGHJHIOOK.OFCHBADIANN.BMMHNGOILAN;
		MLKOIEBPNHC(AEAEMNGPIFA, aCLFPPIKKDP);
	}

	private void LIGOKGONCJM(FHMFLOMKJCE JPFCMHEDDEJ)
	{
		POCHODNCIHH = JPFCMHEDDEJ.FDKDANOLAJH;
	}

	[CompilerGenerated]
	private void HALNDPMPMBP(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			return;
		}
		CLPMCMLGEHO((int code1) =>
		{
			if (code1 == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildEditPanel);
			}
		});
	}

	public void HMEHIPBNNLL(uint IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		COKNJDFKPDH cOKNJDFKPDH = new COKNJDFKPDH();
		cOKNJDFKPDH.BJHIGAPDGBP = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cOKNJDFKPDH, JJKNCOLEFOO);
	}

	public string JCFEDOHIGEL(FAKAOGGEFPN OOOGHJHIOOK)
	{
		if (OOOGHJHIOOK != null && GMDHDIBKINA.HNOPMMFEIMP.TryGetValue(OOOGHJHIOOK.LOABHGHJKHG, out var value))
		{
			return value;
		}
		return "";
	}

	public int PEDCDNFNKNG(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		int num = 0;
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0L)
		{
			num += JKJJLONLJJB(CBJNHMPKKCN);
			if (num > 0)
			{
				return num;
			}
			num += IPCFBPEPCOJ();
			if (num > 0)
			{
				return num;
			}
			num += EMKDEOLPNKE();
			if (num > 0)
			{
				return num;
			}
			num += ALNDPMHLJAK();
			if (num > 0)
			{
				return num;
			}
			num += (int)Singleton<DJPFBGFCPHG>.Instance.FIHBBJAHPIM(0u);
			if (num > 0)
			{
				return num;
			}
			num += Singleton<PDAFHONNGIH>.Instance.BJPEKLCCDGF(null);
		}
		return num;
	}

	private void MGLOCOBBLDP(PODHGMGEPCN BPNAMLNEDMJ)
	{
		for (int i = 0; i < BPNAMLNEDMJ.ANBNAFAFAFC.Count; i++)
		{
			JCLNOOOAGEN.Add(BPNAMLNEDMJ.ANBNAFAFAFC[i]);
		}
	}

	public Sprite POBABFNAPFN()
	{
		uint num = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI;
		if (num == 0)
		{
			return null;
		}
		BIMHNPFDLLC dataById = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(num);
		if (dataById.KLPGHIAFNLC.Length > 0)
		{
			Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.KLPGHIAFNLC);
			if (sprite != null)
			{
				return sprite;
			}
		}
		return null;
	}

	public void BLNLCBEPIEL(ulong IHCHOJFOAAJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		NDCFLLIKKHL nDCFLLIKKHL = new NDCFLLIKKHL();
		nDCFLLIKKHL.JKGLMHDDPKA = IHCHOJFOAAJ;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(nDCFLLIKKHL, JJKNCOLEFOO);
	}

	public void CMLPCLLJGDN(uint IHCHOJFOAAJ, bool HEJGACGKEBN, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HANAPAJPNJO hANAPAJPNJO = new HANAPAJPNJO();
		hANAPAJPNJO.BJHIGAPDGBP = IHCHOJFOAAJ;
		hANAPAJPNJO.IGFGNFPOPFL = HEJGACGKEBN;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(hANAPAJPNJO, JJKNCOLEFOO);
	}

	public void LACEFHMNJCE(ulong FJLPDJOIEAI = 0uL, string FCMKJABEDAA = "", FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JCOABBOHCII jCOABBOHCII = new JCOABBOHCII();
		jCOABBOHCII.JKGLMHDDPKA = FJLPDJOIEAI;
		jCOABBOHCII.EIADDNIJOLC = FCMKJABEDAA;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(jCOABBOHCII, JJKNCOLEFOO);
	}

	private void BMKELPGMFMM(OAFGNJIEBHO DMMEIDPBBBH)
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(390282));
		ABCPDDIOOJG = null;
		Singleton<MessageSystemEx>.Instance.SendMessage(2001u, null);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/ChatNew/Guild");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Guild/ChatEntryInGuild");
	}

	public bool OHIHBOAOKAO(uint GLMHFKJLMDP)
	{
		List<uint> list = Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(GLMHFKJLMDP);
		for (int i = 0; i < list.Count; i++)
		{
			if (ADMNOAODIJL.Contains(list.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private void PHCMELLFJJD(PDKIPLONLIN LOFOELMBDBM)
	{
	}

	public void BJHBBDCNAGG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AHBGJPAIGJG dKMPBDOFJNA = new AHBGJPAIGJG();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void EKOEKGPIBKG(string IENPIIEJDPC, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AMKGKDAJBHJ aMKGKDAJBHJ = new AMKGKDAJBHJ();
		aMKGKDAJBHJ.MGONDDALDKG = IENPIIEJDPC;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(aMKGKDAJBHJ, JJKNCOLEFOO);
	}

	public void PHAJIFJJHCG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HAKMFIGMJLK dKMPBDOFJNA = new HAKMFIGMJLK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public unsafe static string IADBJOLNGPB(long LMPKNNDBFFF)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			*(IntPtr*)(nint)/*Error near IL_0004: Stack underflow*/ = (IntPtr)(int)checked((uint)/*Error near IL_0003: Stack underflow*/);
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		}
		/*Error near IL_0020: Unknown opcode: 0xEC*/;
	}

	public void DBKFPADGLIB()
	{
		KDAAKOENDAD = 0u;
	}

	private void ELGHNMHIOKG(PELEKBCHKGP CBJNHMPKKCN)
	{
		ABCPDDIOOJG = CBJNHMPKKCN.KPJHGPOLIOJ;
		Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.EPDLGDGNCPL(CBJNHMPKKCN.KPJHGPOLIOJ.BJHIGAPDGBP, CBJNHMPKKCN.KPJHGPOLIOJ.MOLMKCBPIAH);
		OAENJCJJELG = CBJNHMPKKCN.NEHAAJCANMG;
		JIIPEPEMJPO = CBJNHMPKKCN.BJJDGJBHGNC;
		BGFDEPNMIAL = CBJNHMPKKCN.NLJHODPHHPH;
		KNPGPGKIGOM = LKPKEOCIFAI.CGELICDEEND.GetDataById(PFINJNBFBFG, ignoreEmpty: true);
		BKINJNAGPKB = CBJNHMPKKCN.ACGHGENHBGP;
		NKGKLNBDFMN();
	}

	public int JLBKGCLGGIJ(uint JJDBINEHHEK)
	{
		KBBJDCJPABD dataById = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(JJDBINEHHEK);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IABMINFEPCA.GetDataById(dataById.CBLHHMLLKCE)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			repeatedField.Sort();
			uint num = repeatedField[repeatedField.Count - 1];
			if (num < LBLKLGLGDLI())
			{
				num++;
			}
			return (int)LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(num).GOLBJICPKEE;
		}
		return (int)dataById.LDGIGHCJCIM;
	}

	public string MHKPFFBGAFP()
	{
		DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		return DKPKAKAEJLO.ODOGCFLNIEM(ACAOLIBILDG()).ToString("yyyy-MM-dd-hh");
	}

	public bool EDHLEAACPEO(uint IHCHOJFOAAJ)
	{
		if (LKPKEOCIFAI.GGLFNJOJJLD.GetDataById(IHCHOJFOAAJ).LPCJFHNJHGJ[0] == 0)
		{
			return true;
		}
		if (ABCPDDIOOJG != null && ABCPDDIOOJG.LMDGJGBIIGF.IndexOf(IHCHOJFOAAJ) > -1)
		{
			return true;
		}
		return false;
	}

	private void HEPGBBKPBIF(LCLPLLAPPPP LIGNEHLDCCF)
	{
	}

	public Sprite HAFOHHCEFDG(uint LLHOLOLDGHL)
	{
		Sprite sprite = null;
		return LLHOLOLDGHL switch
		{
			1u => APCFNMEIDEM.OBCOFMDHLHD(GMDHDIBKINA.CKGHKBPNJBA), 
			2u => APCFNMEIDEM.OBCOFMDHLHD(GMDHDIBKINA.GPBDJPAHEPA), 
			3u => APCFNMEIDEM.OBCOFMDHLHD(GMDHDIBKINA.ILMMEFFCHLK), 
			_ => APCFNMEIDEM.OBCOFMDHLHD(GMDHDIBKINA.JBBBBLCMEJA), 
		};
	}

	private int MHMIOEMGMBB(EOICOPLMKAL MDLJCPCEJCM, EOICOPLMKAL JNMGEKPDOCF)
	{
		int num = EKKEFLAFIHJ(MDLJCPCEJCM, JNMGEKPDOCF);
		if (num == 2)
		{
			if (MDLJCPCEJCM.LLHOLOLDGHL < JNMGEKPDOCF.LLHOLOLDGHL)
			{
				return 1;
			}
			if (MDLJCPCEJCM.LLHOLOLDGHL > JNMGEKPDOCF.LLHOLOLDGHL)
			{
				return -1;
			}
			if (MDLJCPCEJCM.IHEAEIAIEAK < JNMGEKPDOCF.IHEAEIAIEAK)
			{
				return 1;
			}
			if (MDLJCPCEJCM.IHEAEIAIEAK > JNMGEKPDOCF.IHEAEIAIEAK)
			{
				return -1;
			}
			if (MDLJCPCEJCM.JJDBINEHHEK < JNMGEKPDOCF.JJDBINEHHEK)
			{
				return 1;
			}
			if (MDLJCPCEJCM.JJDBINEHHEK > JNMGEKPDOCF.JJDBINEHHEK)
			{
				return -1;
			}
			if (MDLJCPCEJCM.IHCHOJFOAAJ < JNMGEKPDOCF.IHCHOJFOAAJ)
			{
				return 1;
			}
			if (MDLJCPCEJCM.IHCHOJFOAAJ > JNMGEKPDOCF.IHCHOJFOAAJ)
			{
				return -1;
			}
			return 0;
		}
		return num;
	}

	public string EJDEPBFBHHA()
	{
		if (ABCPDDIOOJG != null)
		{
			return GMDHDIBKINA.HNOPMMFEIMP.get_Item(ABCPDDIOOJG.FBNJHONFMOB);
		}
		return "";
	}

	public void CFBOEDPEGCN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MJBMMOFCHAF dKMPBDOFJNA = new MJBMMOFCHAF();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int NBHKNNBGGCI(KFJCEKBMONE CDDKJHPCIPI, KFJCEKBMONE ENBBGLFKEEH)
	{
		return (int)(ENBBGLFKEEH.GNALGAMAGIF - CDDKJHPCIPI.GNALGAMAGIF);
	}

	private void NFBAPADDOAK(EIOLABCHMJN JPFCMHEDDEJ)
	{
		NEADFPNABGI.Clear();
		NHOIMOHKEGI.Clear();
		JNGECFFPOBL.Clear();
		FNHAJCKGKGP.Clear();
		for (int i = 0; i < JPFCMHEDDEJ.JOAFMDCLOCD.Count; i++)
		{
			NHOIMOHKEGI.Add(JPFCMHEDDEJ.JOAFMDCLOCD[i]);
			NEADFPNABGI.Add(JPFCMHEDDEJ.JOAFMDCLOCD[i]);
			JNGECFFPOBL.Add(JPFCMHEDDEJ.JOAFMDCLOCD[i]);
		}
		NHOIMOHKEGI.Sort((KFJCEKBMONE a, KFJCEKBMONE b) =>
		{
			if (a.PMBIIAEIJFH != b.PMBIIAEIJFH)
			{
				return b.PMBIIAEIJFH.CompareTo(a.PMBIIAEIJFH);
			}
			return (a.JPLDLDFPHNI != b.JPLDLDFPHNI) ? b.JPLDLDFPHNI.CompareTo(a.JPLDLDFPHNI) : 0;
		});
		JNGECFFPOBL = (from o in JNGECFFPOBL
			orderby o.FACMIBLKGMI descending, o.DKNCJEPGFOG descending
			select o).ThenBy((Func<KFJCEKBMONE, ulong>)((KFJCEKBMONE o) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (checked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/) > 4)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		})).ToList();
		for (int num = 0; num < NHOIMOHKEGI.Count; num++)
		{
			FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(NHOIMOHKEGI.get_Item(num).JBGLLFEKJMH);
			if (fAKAOGGEFPN != null)
			{
				if (fAKAOGGEFPN.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
				{
					HLLIKPHNEPO = NHOIMOHKEGI.get_Item(num);
					BGAIEOIMIHP = num + 1;
				}
				RolePublicCmdData rolePublicCmdData = new RolePublicCmdData(fAKAOGGEFPN, 0L);
				rolePublicCmdData.MIFMMLKLHLK(NHOIMOHKEGI.get_Item(num).JBGLLFEKJMH.ILFMAOACBAK);
				rolePublicCmdData.HGLHPMJMKMB = fAKAOGGEFPN.EEKPIJAHOFK == JPFCMHEDDEJ.DJHFMJCDLHJ;
				if (rolePublicCmdData.OJMMBKNFBDC.EEKPIJAHOFK != Singleton<AccountNetCmdHandler>.Instance.GetUID())
				{
					FNHAJCKGKGP.Add(rolePublicCmdData);
				}
			}
		}
		FNHAJCKGKGP.Sort(PIIJEFAIIIO);
	}

	private void CPKLNBLDGDL(OBJIKFOFJCD BJCMMILPDJE)
	{
		ABCPDDIOOJG.JJOCFLFDMEB = BJCMMILPDJE.JJOCFLFDMEB;
	}

	public void POOILOJAJOK(FAKAOGGEFPN OOOGHJHIOOK, JKEGHMGGLNJ KDFPNEMDIGD = null)
	{
		OJCJCEMNLHM CS_0024_003C_003E8__locals5 = new OJCJCEMNLHM();
		if (OOOGHJHIOOK.EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			return;
		}
		CS_0024_003C_003E8__locals5.mRolePublicCmdData = new RolePublicCmdData(OOOGHJHIOOK, 0L);
		CS_0024_003C_003E8__locals5.mRolePublicCmdData.MIFMMLKLHLK(KDFPNEMDIGD);
		Singleton<PDAFHONNGIH>.Instance.AKHHAFHKOAA(CS_0024_003C_003E8__locals5.mRolePublicCmdData.FMMHLGLPKKM, (int ret) =>
		{
			if (ret == -1000001)
			{
				OJBJHFGJOGP.LACGGAKKAMN.CNGCIHFGPBD cNGCIHFGPBD = Singleton<PDAFHONNGIH>.Instance.APEFOGHMJJG;
				if (cNGCIHFGPBD != null)
				{
					CS_0024_003C_003E8__locals5.mRolePublicCmdData.AIDHMDEGJPD(cNGCIHFGPBD);
					BEOOOJEHFDD.OJAEMJINOLK lCHDHKPOFMB = new BEOOOJEHFDD.OJAEMJINOLK(CS_0024_003C_003E8__locals5.mRolePublicCmdData);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderInfoCardDialogV2, lCHDHKPOFMB);
				}
			}
		});
	}

	public int IPCFBPEPCOJ()
	{
		int num = 0;
		for (int i = 0; i < OJLDPCOOJGE.Count; i++)
		{
			if (!OJLDPCOOJGE.get_Item(i).FOLJDDNEINN)
			{
				num++;
			}
		}
		return num;
	}

	public int DANLIBPHAIJ()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return 0;
		}
		int num = 0;
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (EDCBMGDOMME == null || num2 >= KNPGPGKIGOM.OLHCEDOOEKK)
		{
			return num;
		}
		DFPDMCLOOPC dataById = LKPKEOCIFAI.IBKPDIEEAOB.GetDataById(EDCBMGDOMME.CIHGJDLCCFL);
		if (dataById == null)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			BBKEDJFEDDH dataById2 = LKPKEOCIFAI.DCNJCPPIJHJ.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null && JCLNOOOAGEN.Contains(dataById2.BJHIGAPDGBP))
			{
				num++;
			}
		}
		return num;
	}

	private int BAGBMAJPGHF(EOICOPLMKAL MDLJCPCEJCM, EOICOPLMKAL JNMGEKPDOCF)
	{
		int num = EKKEFLAFIHJ(MDLJCPCEJCM, JNMGEKPDOCF);
		if (num == 2)
		{
			if (MDLJCPCEJCM.IHEAEIAIEAK < JNMGEKPDOCF.IHEAEIAIEAK)
			{
				return 1;
			}
			if (MDLJCPCEJCM.IHEAEIAIEAK > JNMGEKPDOCF.IHEAEIAIEAK)
			{
				return -1;
			}
			if (MDLJCPCEJCM.LLHOLOLDGHL < JNMGEKPDOCF.LLHOLOLDGHL)
			{
				return 1;
			}
			if (MDLJCPCEJCM.LLHOLOLDGHL > JNMGEKPDOCF.LLHOLOLDGHL)
			{
				return -1;
			}
			if (MDLJCPCEJCM.JJDBINEHHEK < JNMGEKPDOCF.JJDBINEHHEK)
			{
				return 1;
			}
			if (MDLJCPCEJCM.JJDBINEHHEK > JNMGEKPDOCF.JJDBINEHHEK)
			{
				return -1;
			}
			if (MDLJCPCEJCM.IHCHOJFOAAJ < JNMGEKPDOCF.IHCHOJFOAAJ)
			{
				return 1;
			}
			if (MDLJCPCEJCM.IHCHOJFOAAJ > JNMGEKPDOCF.IHCHOJFOAAJ)
			{
				return -1;
			}
			return 0;
		}
		return num;
	}

	public void ELEDMLNOOIE()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
		{
			MLJBPCKPDEN((int CLPIBAHMDDP) =>
			{
				if (CLPIBAHMDDP == -1000001)
				{
					BJHBBDCNAGG((int DNKLMJLIBHG) =>
					{
						FJFKNDJCGJE();
						if (DNKLMJLIBHG == -1000001)
						{
							Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildMainPanel);
						}
					});
				}
			});
		}
		else
		{
			OIJBOIMLFEE();
		}
	}

	public void CLPMCMLGEHO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		KNJECABPEIN dKMPBDOFJNA = new KNJECABPEIN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool NECFBNMGADN(uint GLMHFKJLMDP)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP).ELOCBMCEJAJ;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (OIJIGPANIAB.Contains(repeatedField[i]))
			{
				return true;
			}
		}
		return false;
	}

	public void LEPKBFHKPDI(ulong FJLPDJOIEAI, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		MGKDAFKLBCK mGKDAFKLBCK = new MGKDAFKLBCK();
		mGKDAFKLBCK.GFJCBGCMIEG = FJLPDJOIEAI;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(mGKDAFKLBCK, JJKNCOLEFOO);
	}

	[CompilerGenerated]
	private void JHJAGGHJLIG(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			FJFKNDJCGJE();
		}
	}

	public int OLJODBOCIJC()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return 0;
		}
		return Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH, 0L);
	}

	public void GPLLABNPBOI()
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + GMDHDIBKINA.ALANIFJCIJJ;
		string value = MHKPFFBGAFP();
		PlayerPrefs.SetString(key, value);
	}

	private void DDMGHNKGCOJ(EHIAMPCLIAI IIHOEADLJIG)
	{
		Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.EPDLGDGNCPL(0uL, "");
		ABCPDDIOOJG = null;
		Singleton<MessageSystemEx>.Instance.SendMessage(2003u, null, IIHOEADLJIG.PFLBNNMJCOL);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/ChatNew/Guild");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Guild/ChatEntryInGuild");
	}

	public void MLKOIEBPNHC(Text AEAEMNGPIFA, KFJCEKBMONE CBJNHMPKKCN)
	{
		long aCLFPPIKKDP = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - CBJNHMPKKCN.LNOGPCDJGOH;
		MLKOIEBPNHC(AEAEMNGPIFA, aCLFPPIKKDP);
	}

	public int CLEHBMKFJNH(RepeatedField<uint> MAKPDELHELO)
	{
		int num = 0;
		for (int i = 0; i < MAKPDELHELO.Count; i++)
		{
			KEKJOAGEEFA dataById = LKPKEOCIFAI.HIMDGPCLKID.GetDataById(MAKPDELHELO[i]);
			if (MOGHJKEBODL >= dataById.OOPCDMFNNIE)
			{
				num++;
			}
		}
		return num;
	}

	public void EHOBNDIKCIG(ulong FJLPDJOIEAI, ulong GGEGHEMHKAK, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		BNFAHLGDBNI bNFAHLGDBNI = new BNFAHLGDBNI();
		bNFAHLGDBNI.JKGLMHDDPKA = FJLPDJOIEAI;
		bNFAHLGDBNI.GNEENJHMNII = GGEGHEMHKAK;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bNFAHLGDBNI, JJKNCOLEFOO);
	}

	public float BJIKHJOJOJH(uint PDCENGFIBDB, uint GOLBJICPKEE)
	{
		LKPKEOCIFAI.IABMINFEPCA.ForcePreLoadAll();
		uint num = LKPKEOCIFAI.IABMINFEPCA[(int)LKPKEOCIFAI.IABMINFEPCA.Count - 1].CBLHHMLLKCE;
		if (PDCENGFIBDB >= num)
		{
			return 0f;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IABMINFEPCA.GetDataById(PDCENGFIBDB)?.BJHIGAPDGBP;
		RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.IABMINFEPCA.GetDataById(PDCENGFIBDB + 1)?.BJHIGAPDGBP;
		KBBJDCJPABD dataById = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(repeatedField[0]);
		KBBJDCJPABD dataById2 = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(repeatedField2[0]);
		int num2 = (int)(GOLBJICPKEE - dataById.LDGIGHCJCIM);
		if (num2 <= 0)
		{
			return 0f;
		}
		int num3 = (int)(dataById2.LDGIGHCJCIM - dataById.LDGIGHCJCIM);
		return (float)num2 * 1f / (float)num3;
	}

	private void BCJKDFANPGL(PBCIODDCALH BPNAMLNEDMJ)
	{
		RepeatedField<NIEEKLHGOHN> repeatedField = BPNAMLNEDMJ.KNEDMFJMJHA;
		RepeatedField<MFGKAOKKJKG> repeatedField2 = BPNAMLNEDMJ.AKPBPMDOOCA;
		NCBONAAKCGN.Clear();
		FNPFFDKIBNN.Clear();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			NCBONAAKCGN.Add(repeatedField[i]);
		}
		for (int j = 0; j < repeatedField2.Count; j++)
		{
			HFPBIIGAJOD hFPBIIGAJOD = new HFPBIIGAJOD();
			hFPBIIGAJOD.GNBGNKJJAKF = repeatedField2[j];
			hFPBIIGAJOD.MCGAGLHLLPG = repeatedField2[j].MCGAGLHLLPG;
			FNPFFDKIBNN.Add(hFPBIIGAJOD);
		}
		DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		NCBONAAKCGN.Sort((NIEEKLHGOHN ACCGGGPIHAM, NIEEKLHGOHN FMDHHEJLPML) =>
		{
			if (ACCGGGPIHAM.FOLJDDNEINN && !FMDHHEJLPML.FOLJDDNEINN)
			{
				return 1;
			}
			if (!ACCGGGPIHAM.FOLJDDNEINN && FMDHHEJLPML.FOLJDDNEINN)
			{
				return -1;
			}
			TimeSpan timeSpan = OMNMIEJMDGI(ACCGGGPIHAM.MCGAGLHLLPG, ACCGGGPIHAM.JOGLHHDALBE);
			TimeSpan timeSpan2 = OMNMIEJMDGI(FMDHHEJLPML.MCGAGLHLLPG, FMDHHEJLPML.JOGLHHDALBE);
			if (timeSpan > timeSpan2)
			{
				return 1;
			}
			return (timeSpan < timeSpan2) ? (-1) : 0;
		});
		CPIEMIMBBAH();
	}

	public List<EOICOPLMKAL> FBNBLKOOGPJ(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = POPLFBOMEOP.Rank;
		HPGJEDJCMNM.Sort(MHMIOEMGMBB);
		return HPGJEDJCMNM;
	}

	public uint NBDPLNCAFAG()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return 0u;
		}
		return Singleton<BGOLELMCJCK>.Instance.GICPGENGDIP;
	}

	public void JBIEGIKHDLH(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JONKPCLIIHJ dKMPBDOFJNA = new JONKPCLIIHJ();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void NKGKLNBDFMN()
	{
		OIJIGPANIAB.Clear();
		if (KNPGPGKIGOM != null && KNPGPGKIGOM.MDHLAHJEJEC != null)
		{
			for (int i = 0; i < KNPGPGKIGOM.MDHLAHJEJEC.Count; i++)
			{
				OIJIGPANIAB.Add(KNPGPGKIGOM.MDHLAHJEJEC[i]);
			}
		}
	}

	public void NPMHCNEEEDG()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return;
		}
		MLJBPCKPDEN();
		PHAJIFJJHCG();
		BJHBBDCNAGG((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				FJFKNDJCGJE();
			}
		});
	}

	private void CFMIJFGIKID(PDJPJLMCEGO BPNAMLNEDMJ)
	{
		RepeatedField<OLBLCLNJPFK> repeatedField = BPNAMLNEDMJ.BAAFFGEDLBK;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			for (int j = 0; j < NCBONAAKCGN.Count; j++)
			{
				if (NCBONAAKCGN.get_Item(j).BJHIGAPDGBP == repeatedField[i].GAHPMJJMKDD)
				{
					NCBONAAKCGN.get_Item(j).FOLJDDNEINN = true;
				}
			}
		}
	}

	public bool MMBJJAKNAMP()
	{
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= KNPGPGKIGOM.OLHCEDOOEKK)
		{
			return true;
		}
		return false;
	}

	public void OBJBBGKJJOA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GFINPAHADEI dKMPBDOFJNA = new GFINPAHADEI();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public void MLJBPCKPDEN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		EDLNIMNBOBL dKMPBDOFJNA = new EDLNIMNBOBL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public string CFKABLKOIBN()
	{
		if (ABCPDDIOOJG != null)
		{
			HGIADDBBDLJ dataById = LKPKEOCIFAI.OGOFGJOCOOO.GetDataById(ABCPDDIOOJG.IEPCNPBNCON);
			if (dataById != null)
			{
				return dataById.AECBKAOPHBA;
			}
		}
		return "";
	}

	public void LFJOCEEHONO(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		HNDFEBLOAHK dKMPBDOFJNA = new HNDFEBLOAHK();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int MNNCOKHIJHP()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return 0;
		}
		if (Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.CIHGJDLCCFL == 0)
		{
			return 0;
		}
		return LKPKEOCIFAI.JLOFHCEFPPF.GetDataById(Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.CIHGJDLCCFL).BJHIGAPDGBP.Count;
	}

	private void HENFODHOEBI(FLLBJCDCNEB GIOJCKDDCNA)
	{
		ABCPDDIOOJG.MGONDDALDKG = Regex.Replace(GIOJCKDDCNA.MGONDDALDKG, "<quad[^>]*", " ");
	}

	[CompilerGenerated]
	private int KPIMJKHELOE(NIEEKLHGOHN ACCGGGPIHAM, NIEEKLHGOHN FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.FOLJDDNEINN && !FMDHHEJLPML.FOLJDDNEINN)
		{
			return 1;
		}
		if (!ACCGGGPIHAM.FOLJDDNEINN && FMDHHEJLPML.FOLJDDNEINN)
		{
			return -1;
		}
		TimeSpan timeSpan = OMNMIEJMDGI(ACCGGGPIHAM.MCGAGLHLLPG, ACCGGGPIHAM.JOGLHHDALBE);
		TimeSpan timeSpan2 = OMNMIEJMDGI(FMDHHEJLPML.MCGAGLHLLPG, FMDHHEJLPML.JOGLHHDALBE);
		if (timeSpan > timeSpan2)
		{
			return 1;
		}
		if (timeSpan < timeSpan2)
		{
			return -1;
		}
		return 0;
	}

	public string NDOBBLCNAAO(uint CFPDINLKEEA)
	{
		if (CFPDINLKEEA <= 99999)
		{
			return string.Concat(CFPDINLKEEA);
		}
		if (CFPDINLKEEA <= 999999)
		{
			return $"{$"{(float)CFPDINLKEEA * 1f / 1000f:N1}"}k";
		}
		return $"{$"{(float)CFPDINLKEEA * 1f / 1000000f:N1}"}m";
	}

	public string FMGNFLIEKBH(FAKAOGGEFPN OOOGHJHIOOK)
	{
		if (OOOGHJHIOOK != null)
		{
			HGIADDBBDLJ dataById = LKPKEOCIFAI.OGOFGJOCOOO.GetDataById(OOOGHJHIOOK.CFLCPMOBKKJ);
			if (dataById != null)
			{
				return dataById.AECBKAOPHBA;
			}
		}
		return "";
	}

	public long ALDHOFEOOPF()
	{
		List<MBODMMLLPAP> list = new List<MBODMMLLPAP>();
		LKPKEOCIFAI.CGELICDEEND.ForcePreLoadAll();
		List<MBODMMLLPAP> list2 = LKPKEOCIFAI.CGELICDEEND.GetList();
		for (int i = 0; i < list2.Count; i++)
		{
			list.Add(list2.get_Item(i));
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		list.Sort((MBODMMLLPAP x, MBODMMLLPAP y) => x.BJHIGAPDGBP.CompareTo(y.BJHIGAPDGBP));
		for (int num2 = 0; num2 < list.Count - 1; num2++)
		{
			if (list.get_Item(num2).OLHCEDOOEKK < num && list.get_Item(num2 + 1).OLFFCCHBKAN > num)
			{
				return list.get_Item(num2 + 1).OLFFCCHBKAN;
			}
		}
		return 0L;
	}

	public int FMJGBJPNLOP()
	{
		return GFDCJKHNHBL() + EKHEACPIBNH();
	}

	public ulong FCCFNLKKDDJ()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return 0uL;
		}
		return Singleton<BGOLELMCJCK>.Instance.LBPLNFOLKLG;
	}

	public void DAIDKFHOKBF()
	{
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_" + NFNDMMBEDAF, (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
	}

	public void EFEKDIHOOCG()
	{
		if (KOAHCODJKPH == 0)
		{
			uint num = 0u;
			for (int i = 0; i < NEADFPNABGI.Count; i++)
			{
				uint num2 = NEADFPNABGI.get_Item(i).IMKAMHENCMK;
				if (num2 > num)
				{
					num = num2;
					KOAHCODJKPH = NEADFPNABGI.get_Item(i).EEKPIJAHOFK;
				}
			}
		}
		int num3 = -1;
		for (int j = 0; j < NEADFPNABGI.Count; j++)
		{
			if (NEADFPNABGI.get_Item(j).EEKPIJAHOFK == KOAHCODJKPH)
			{
				num3 = j;
				break;
			}
		}
		if (num3 < 0)
		{
			KOAHCODJKPH = 0uL;
			EFEKDIHOOCG();
		}
		else if (num3 > 0)
		{
			KFJCEKBMONE item = NEADFPNABGI.get_Item(num3);
			NEADFPNABGI.RemoveAt(num3);
			NEADFPNABGI.Insert(0, item);
		}
	}

	public void MLKOIEBPNHC(Text AEAEMNGPIFA, long ACLFPPIKKDP)
	{
		if (ACLFPPIKKDP < 86400)
		{
			AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(390082);
		}
		else if (ACLFPPIKKDP < 2592000)
		{
			long num = ACLFPPIKKDP / 86400;
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390083), num);
		}
		else
		{
			AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(390216);
		}
	}

	public List<BAIKBMBFLNB> IEMBFONALKB()
	{
		uint num = LKPKEOCIFAI.CGELICDEEND.GetDataById(Singleton<BGOLELMCJCK>.Instance.PFINJNBFBFG).AHKECFPCJMB;
		uint num2 = Singleton<BGOLELMCJCK>.Instance.MHGAHHKJAFJ;
		List<BAIKBMBFLNB> list = new List<BAIKBMBFLNB>();
		MEPCGBPLBCN dataById = LKPKEOCIFAI.EMGNJCGAOEH.GetDataById(num2);
		if (dataById == null)
		{
			return null;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			uint num3 = dataById.BJHIGAPDGBP[i];
			BAIKBMBFLNB dataById2 = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(num3);
			if (dataById2.PAPJDGEPNMB == num)
			{
				list.Add(dataById2);
			}
		}
		return list;
	}

	public bool IKCNKGCEEBC()
	{
		return HACFLICJODJ == POPLFBOMEOP.FightingCapacity;
	}

	public bool BGBBJIBNFFM(uint GLMHFKJLMDP, uint NKBNMFCIGHD)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP).ELOCBMCEJAJ;
		List<uint> list = new List<uint>();
		BAIKBMBFLNB dataById = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(NKBNMFCIGHD);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.HNFPIKGOGBC.Count; i++)
			{
				list.Add(dataById.HNFPIKGOGBC[i]);
			}
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			if (list.Contains(repeatedField[j]))
			{
				return true;
			}
		}
		return false;
	}

	public bool HIOBGECFPNE()
	{
		return DCLDJJNLLAO;
	}

	public uint LBLKLGLGDLI()
	{
		uint num = 1u;
		LKPKEOCIFAI.IHPLHHGNJPN.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.IHPLHHGNJPN.Count; i++)
		{
			if (num < LKPKEOCIFAI.IHPLHHGNJPN[i].IHCHOJFOAAJ)
			{
				num = LKPKEOCIFAI.IHPLHHGNJPN[i].IHCHOJFOAAJ;
			}
		}
		return num;
	}

	private void OMGFIEFKIBA(AHFFILGOKCH MFKMEHDOAHM)
	{
	}

	public int GLALGEJMAAG()
	{
		return PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_" + NFNDMMBEDAF, 0);
	}

	public void OIJBOIMLFEE()
	{
		LFJOCEEHONO((int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				CLPMCMLGEHO((int code1) =>
				{
					if (code1 == -1000001)
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildEditPanel);
					}
				});
			}
		});
	}

	private void OBNFINAHGMC(MOBPKFMJJEK JPFCMHEDDEJ)
	{
		JELENGLBMPD = JPFCMHEDDEJ.FNLAACEMHOF;
	}

	public Sprite EICNGGFEKGE()
	{
		return APCFNMEIDEM.NKNPPPJIJLH(LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH);
	}

	public bool DMKKLACAHMA()
	{
		return GameSettingConfig.GetInt("GuildReverseGunKey") != 0;
	}

	private void KJKCEEKBOIJ(KAIMCEFMOBK BPNAMLNEDMJ)
	{
		AKPBPMDOOCA = BPNAMLNEDMJ.AKPBPMDOOCA;
		AKPBPMDOOCA.Sort((MCBDBHMHNGB a, MCBDBHMHNGB b) => (a.CFAGEAGKLIM.KBHCBAHHAOO < b.CFAGEAGKLIM.KBHCBAHHAOO) ? 1 : (-1));
		HGLHFLCKAOA.Clear();
		for (int num = 0; num < AKPBPMDOOCA.Count; num++)
		{
			if (AccountNetCmdHandler.MBOFIKPHPBM(AKPBPMDOOCA[num].JBGLLFEKJMH).EEKPIJAHOFK == Singleton<AccountNetCmdHandler>.Instance.GetUID())
			{
				HGLHFLCKAOA.Add(AKPBPMDOOCA[num]);
			}
		}
	}

	private void BPODLPNEJPD(JLNBPOMFJPP BPNAMLNEDMJ)
	{
		for (int i = 0; i < BPNAMLNEDMJ.CADEJJNJJIP.Count; i++)
		{
			if (CADEJJNJJIP.Count > BPNAMLNEDMJ.CADEJJNJJIP[i].IILPPJKCLIO - 1)
			{
				CADEJJNJJIP.set_Item((int)(BPNAMLNEDMJ.CADEJJNJJIP[i].IILPPJKCLIO - 1), BPNAMLNEDMJ.CADEJJNJJIP[i]);
			}
			else
			{
				CADEJJNJJIP.Add(BPNAMLNEDMJ.CADEJJNJJIP[i]);
			}
		}
		CADEJJNJJIP.Sort((NNDHHPBNKDM rankInfoA, NNDHHPBNKDM rankInfoB) => rankInfoA.IILPPJKCLIO.CompareTo(rankInfoB.IILPPJKCLIO));
		PLFHLHKCMEI = BPNAMLNEDMJ.CLFGPLADPCI;
		MJDLNLFHOAA = BPNAMLNEDMJ.FGNBMOKEJJL;
		Singleton<MessageSystemEx>.Instance.SendMessage(LLIPIIEONAB.RefreshRank, null, null);
	}

	public List<EOICOPLMKAL> NBFDICJILDC(List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		HACFLICJODJ = POPLFBOMEOP.FightingCapacity;
		HPGJEDJCMNM.Sort(BAGBMAJPGHF);
		return HPGJEDJCMNM;
	}

	public void OIAJDEKCKGD()
	{
		string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + GMDHDIBKINA.KKOGJEMFABK;
		string value = MHKPFFBGAFP();
		PlayerPrefs.SetString(key, value);
	}

	public void MHNPNFCFOPM(bool LNJIBHAJNFB = true)
	{
		DCLDJJNLLAO = LNJIBHAJNFB;
	}

	public int EKCJHIMNOJO()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return 0;
		}
		if (Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.ECBLNDALGCL == 0)
		{
			return 0;
		}
		return LKPKEOCIFAI.IBKPDIEEAOB.GetDataById(Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.ECBLNDALGCL).BJHIGAPDGBP.Count;
	}

	private void ILHAEAOBEPL(EHNFFHPEJND BPNAMLNEDMJ)
	{
		OAENJCJJELG = BPNAMLNEDMJ.NEHAAJCANMG;
		LLGJDPHPFBC = BPNAMLNEDMJ.MHGAHHKJAFJ;
		NEPMIEALGDO = BPNAMLNEDMJ.GICPGENGDIP;
		MOGHJKEBODL = BPNAMLNEDMJ.LBPLNFOLKLG;
		IAAFFDAGGGN = BPNAMLNEDMJ.JCLNOOOAGEN;
		FPANGGIGBNE = BPNAMLNEDMJ.GLCKCPJGNOE;
		ADMNOAODIJL = BPNAMLNEDMJ.GFFEAOIHKEK;
		LLHOMIKKOGG = BPNAMLNEDMJ.FPNLJHEOMGB;
		FOLFFCJEHCH = BPNAMLNEDMJ.EJFAAHPPGEJ;
	}

	public void ILGCINAFHMG(ulong FJLPDJOIEAI, LIPACBGJBON MFKMEHDOAHM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		CNJJFKLELFG cNJJFKLELFG = new CNJJFKLELFG();
		cNJJFKLELFG.JDIFBOCFHBG = FJLPDJOIEAI;
		cNJJFKLELFG.AHPPPHNPKEJ = MFKMEHDOAHM;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(cNJJFKLELFG, JJKNCOLEFOO);
	}

	[CompilerGenerated]
	private void MDDIFMPPKFO(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			return;
		}
		BJHBBDCNAGG((int DNKLMJLIBHG) =>
		{
			FJFKNDJCGJE();
			if (DNKLMJLIBHG == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildMainPanel);
			}
		});
	}

	private void FLDKPGNDPEO(HPDJFGOBIMF BPNAMLNEDMJ)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(2002u, null);
	}

	public bool MEGJDMKMLGJ(uint JDIOPLGDMBD)
	{
		uint num = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.AHKECFPCJMB;
		BAIKBMBFLNB dataById = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(JDIOPLGDMBD);
		uint num2 = Singleton<BGOLELMCJCK>.Instance.MHGAHHKJAFJ;
		MEPCGBPLBCN dataById2 = LKPKEOCIFAI.EMGNJCGAOEH.GetDataById(num2);
		if (dataById2 == null)
		{
			return false;
		}
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			uint num3 = dataById2.BJHIGAPDGBP[i];
			BAIKBMBFLNB dataById3 = LKPKEOCIFAI.BNHLMENJBNG.GetDataById(num3);
			if (dataById3.PAPJDGEPNMB == num && dataById3.CPDJOLKJDGL == dataById.CPDJOLKJDGL)
			{
				return true;
			}
		}
		return false;
	}

	public int KKNKOBKFANF(uint JJDBINEHHEK)
	{
		KBBJDCJPABD dataById = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(JJDBINEHHEK);
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IABMINFEPCA.GetDataById(dataById.JJDBINEHHEK)?.BJHIGAPDGBP;
		if (repeatedField == null)
		{
			return (int)dataById.GOLBJICPKEE;
		}
		repeatedField.Sort();
		dataById = LKPKEOCIFAI.IHPLHHGNJPN.GetDataById(repeatedField[0]);
		return (int)dataById.GOLBJICPKEE;
	}

	public KFJCEKBMONE PGPKHKBJJCN(ulong FJLPDJOIEAI)
	{
		for (int i = 0; i < NEADFPNABGI.Count; i++)
		{
			FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(NEADFPNABGI.get_Item(i).JBGLLFEKJMH);
			if (fAKAOGGEFPN != null && fAKAOGGEFPN.EEKPIJAHOFK == FJLPDJOIEAI)
			{
				return NEADFPNABGI.get_Item(i);
			}
		}
		return null;
	}

	public bool NECFBNMGADN(uint GLMHFKJLMDP, uint OAENJCJJELG)
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP).ELOCBMCEJAJ;
		List<uint> list = new List<uint>();
		MBODMMLLPAP dataById = LKPKEOCIFAI.CGELICDEEND.GetDataById(OAENJCJJELG);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.HNFPIKGOGBC.Count; i++)
			{
				list.Add(dataById.HNFPIKGOGBC[i]);
			}
		}
		for (int j = 0; j < repeatedField.Count; j++)
		{
			if (list.Contains(repeatedField[j]))
			{
				return true;
			}
		}
		return false;
	}

	public int EKHEACPIBNH()
	{
		int num = 0;
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (EDCBMGDOMME == null || num2 >= KNPGPGKIGOM.OLHCEDOOEKK)
		{
			return num;
		}
		DFPDMCLOOPC dataById = LKPKEOCIFAI.IBKPDIEEAOB.GetDataById(EDCBMGDOMME.CIHGJDLCCFL);
		if (dataById == null)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			BBKEDJFEDDH dataById2 = LKPKEOCIFAI.DCNJCPPIJHJ.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null)
			{
				bool flag = GICPGENGDIP >= dataById2.CFPDINLKEEA;
				bool flag2 = JCLNOOOAGEN.Contains(dataById2.BJHIGAPDGBP);
				if (flag && !flag2)
				{
					num++;
				}
			}
		}
		return num;
	}

	private void DLGDJECIHAN(BLBFMMHDNJB DMMEIDPBBBH)
	{
		Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.EPDLGDGNCPL(0uL, "");
		ABCPDDIOOJG = null;
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/ChatNew/Guild");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Guild/ChatEntryInGuild");
	}

	public void HJLAOCOCDEG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IGNMNOLHKOL dKMPBDOFJNA = new IGNMNOLHKOL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int GDAGAEMDJBN()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			return 0;
		}
		int num = 0;
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (EDCBMGDOMME == null || num2 >= KNPGPGKIGOM.OLHCEDOOEKK)
		{
			return num;
		}
		AJFACHFNALD dataById = LKPKEOCIFAI.JLOFHCEFPPF.GetDataById(EDCBMGDOMME.ECBLNDALGCL);
		if (dataById == null)
		{
			return num;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			KEKJOAGEEFA dataById2 = LKPKEOCIFAI.HIMDGPCLKID.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null && GLCKCPJGNOE.Contains(dataById2.BJHIGAPDGBP))
			{
				num++;
			}
		}
		return num;
	}

	public List<uint> LJCKPEONMOH()
	{
		return GIMCKOGPGCG;
	}

	private void NHHEFOIILLF(LDIMELKMMAA BPNAMLNEDMJ)
	{
		for (int i = 0; i < BPNAMLNEDMJ.ANBNAFAFAFC.Count; i++)
		{
			FPANGGIGBNE.Add(BPNAMLNEDMJ.ANBNAFAFAFC[i]);
		}
	}

	public void GDDBEMEAKHK(string BJCMMILPDJE, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		LHLPGPPJEGN lHLPGPPJEGN = new LHLPGPPJEGN();
		lHLPGPPJEGN.JJOCFLFDMEB = BJCMMILPDJE;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(lHLPGPPJEGN, JJKNCOLEFOO);
	}

	public void IDPBEJPMPIE(bool NGGIDABBFJA)
	{
		OAHHBHPLKLK oAHHBHPLKLK = new OAHHBHPLKLK();
		if (NGGIDABBFJA)
		{
			oAHHBHPLKLK.GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(390252);
			oAHHBHPLKLK.NGKDJOAJPGD = HOMJKCMHFCE.OEFJKLGKDEC(390253);
		}
		else
		{
			oAHHBHPLKLK.GOLAOIABNFD = HOMJKCMHFCE.OEFJKLGKDEC(390254);
			oAHHBHPLKLK.NGKDJOAJPGD = HOMJKCMHFCE.OEFJKLGKDEC(390255);
		}
		oAHHBHPLKLK.OFLMODLFFIJ = DHKANLEIBBF;
		oAHHBHPLKLK.JGADKJFLAGN = false;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildMemberUpDialog, oAHHBHPLKLK);
	}

	private void OCLDHNLOHIJ(BBHCCNGDAFL GHKBODMCNCP)
	{
		Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.EPDLGDGNCPL(GHKBODMCNCP.JKGLMHDDPKA, GHKBODMCNCP.EIADDNIJOLC);
	}
}
