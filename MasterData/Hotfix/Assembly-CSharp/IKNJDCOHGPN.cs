using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class IKNJDCOHGPN : JILGJAOINLB
{
	public enum KHBCNAJNMBF
	{
		SchoolList,
		SchoolDetail,
		Gun,
		Item
	}

	[CompilerGenerated]
	private sealed class APBGBKJAHNG
	{
		public uint reason;

		internal void DOJGPDMGAKM()
		{
			Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IPKAGPABCDJ>(LODPNJFOIBN.UIRogue2ChapterPanel)?.OKNHLCDBELN(reason, DAEMJHOIEDL: false);
		}

		public APBGBKJAHNG()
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

	private const string GJNFGEJKHPN = "/RogueV2/{0}";

	[CompilerGenerated]
	private uint GFCOBKJGGLL__BackingField = 4u;

	[CompilerGenerated]
	private readonly LGFAIDCGEPJ HGACHNICIFD__BackingField;

	[CompilerGenerated]
	private readonly NECEFFIOFLB CIFKIFFJOBM__BackingField;

	[CompilerGenerated]
	private readonly AJLFHPAOLGG KIAFKDPLFPP__BackingField;

	[CompilerGenerated]
	private readonly KNGGLOCAIGK NAHEOFNKMEK__BackingField;

	[CompilerGenerated]
	private HICCBMLOGAL LDGCHMJIFLE__BackingField;

	private const string CFJLCHCFCFK = "/RogueV2/Difficulty/{0}/{1}";

	public const string DGMGEAALJEN = "/RogueV2/Challenge/{0}/{1}";

	private JILGJAOINLB KGEEIMPANJK;

	public uint NLCEOGLCJCH
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public uint PFINJNBFBFG
	{
		[CompilerGenerated]
		get
		{
			return GFCOBKJGGLL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GFCOBKJGGLL__BackingField = value;
		}
	}

	public LGFAIDCGEPJ AKFBPHIKGDJ
	{
		[CompilerGenerated]
		get
		{
			return HGACHNICIFD__BackingField;
		}
	}

	public NECEFFIOFLB CEFEFBPFNEF
	{
		[CompilerGenerated]
		get
		{
			return CIFKIFFJOBM__BackingField;
		}
	}

	public AJLFHPAOLGG KDLMMKDBNIE
	{
		[CompilerGenerated]
		get
		{
			return KIAFKDPLFPP__BackingField;
		}
	}

	public KNGGLOCAIGK DOBPJKAEKBP
	{
		[CompilerGenerated]
		get
		{
			return NAHEOFNKMEK__BackingField;
		}
	}

	public KFBGFGGEFOE EJCBONLLKJL => DOBPJKAEKBP.EJCBONLLKJL;

	public HICCBMLOGAL MFHLNIOHNNB
	{
		[CompilerGenerated]
		get
		{
			return LDGCHMJIFLE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LDGCHMJIFLE__BackingField = value;
		}
	}

	public EKHEIDDEGML GKOCPPCFGLO => DOBPJKAEKBP.GKOCPPCFGLO;

	public uint PINOENKOCNO => EJCBONLLKJL?.PINOENKOCNO ?? 0;

	public uint PEOPIGNALKL => EJCBONLLKJL?.PEOPIGNALKL ?? 0;

	public int DOGGLNKNBCK => EJCBONLLKJL?.JNIPKAKJKPG ?? 0;

	public int DECPPPJCJJL => EJCBONLLKJL?.NFFHFDOLJMJ ?? 0;

	public int IAAIMEBMILM()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public List<uint> DPEJDPIEDIG()
	{
		if (DOBPJKAEKBP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("当前GameInfo为空");
		}
		if (DOBPJKAEKBP.NNJELAHPNIH.HDPCLHELLKA != JOINEEFKECC.GGEEBLJIJJN.Chips)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"当前不是选择人形阶段, Cur:{DOBPJKAEKBP.NNJELAHPNIH.HDPCLHELLKA}");
		}
		return DOBPJKAEKBP.NNJELAHPNIH.BOGGAAAKMCA.HGCFJCOPOND.ToList();
	}

	public bool CGOFHBIIODN(uint IHCHOJFOAAJ)
	{
		return MFHLNIOHNNB.BOFAOOABIFC.Contains(IHCHOJFOAAJ);
	}

	private bool LAAAJMNBDKB(int HBPIDIGCCAA, int FGFDEEDIBAO)
	{
		return (HBPIDIGCCAA & (1 << FGFDEEDIBAO)) != 0;
	}

	public bool BCIGHOKEIDL(out HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG GEGHENLENEF)
	{
		if (DOBPJKAEKBP == null)
		{
			GEGHENLENEF = HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.None;
			return false;
		}
		GEGHENLENEF = DOBPJKAEKBP.APDEAGJFCDI;
		return true;
	}

	public void KABFGAGGGIN(bool OENNHHMNBJE)
	{
		Singleton<FBMILMFLJFI>.Instance.HJOAFGOEAGP(184, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IPKAGPABCDJ>(LODPNJFOIBN.UIRogue2ChapterPanel)?.BPKCDMPAHNK();
		});
	}

	private int DDEGMMKPAKN(uint OAENJCJJELG)
	{
		return Singleton<AccountNetCmdHandler>.Instance.DDEGMMKPAKN(OAENJCJJELG);
	}

	public bool DPGHKCCGPOF()
	{
		if (MFHLNIOHNNB == null)
		{
			return false;
		}
		return Mathf.Min(MFHLNIOHNNB.CBLHHMLLKCE, AKFBPHIKGDJ.AOHKGJJBKGN().Count) - (float)MFHLNIOHNNB.ODMADNJLOCE.Count > 0f;
	}

	public void IKJDLNGKHLB(uint MOCNOCHBIGD)
	{
		APBGBKJAHNG CS_0024_003C_003E8__locals2 = new APBGBKJAHNG();
		CS_0024_003C_003E8__locals2.reason = MOCNOCHBIGD;
		Singleton<FBMILMFLJFI>.Instance.HJOAFGOEAGP(184, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<IPKAGPABCDJ>(LODPNJFOIBN.UIRogue2ChapterPanel)?.OKNHLCDBELN(CS_0024_003C_003E8__locals2.reason, DAEMJHOIEDL: false);
		});
	}

	public void PLFMBHIBKDC(DMPPHNAHLFH JOCNGHAOCJD)
	{
		switch (JOCNGHAOCJD.BPIKNFFNDBC)
		{
		case DMPPHNAHLFH.NKMLLCGAHCO.TalentPoint:
			MFHLNIOHNNB.LOHGMHOMCDJ = JOCNGHAOCJD.LOHGMHOMCDJ;
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.CollectionUpdate:
			if (JOCNGHAOCJD.DBPMGDNNENN != null)
			{
				KDLMMKDBNIE.JBPKCCPHNCO(JOCNGHAOCJD.DBPMGDNNENN);
			}
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.LevelExp:
			if (JOCNGHAOCJD.EAFLHNKIABL != null)
			{
				MFHLNIOHNNB.CBLHHMLLKCE = JOCNGHAOCJD.EAFLHNKIABL.CBLHHMLLKCE;
				MFHLNIOHNNB.LDGIGHCJCIM = JOCNGHAOCJD.EAFLHNKIABL.LDGIGHCJCIM;
			}
			break;
		case DMPPHNAHLFH.NKMLLCGAHCO.BuffAddition:
		case DMPPHNAHLFH.NKMLLCGAHCO.BuffDelete:
		case DMPPHNAHLFH.NKMLLCGAHCO.BuffCountUpdate:
			DOBPJKAEKBP.DAEMENFMJJM(JOCNGHAOCJD);
			break;
		}
		EJCBONLLKJL.JBPKCCPHNCO(JOCNGHAOCJD);
	}

	public bool PGCCFGIDJLM()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		int num = dateTime.Year * 10000 + dateTime.Month * 100 + dateTime.Day;
		if (PGCDLFJOLEL.OOCOIBFDPPE($"RogueCurrentEnterDay/{PFINJNBFBFG}", 0) == num)
		{
			return false;
		}
		PGCDLFJOLEL.JLMFMPLFJFL($"RogueCurrentEnterDay/{PFINJNBFBFG}", num);
		return true;
	}

	private void EAIDHDEOKHM(uint OAENJCJJELG, int HBPIDIGCCAA)
	{
		Singleton<AccountNetCmdHandler>.Instance.EAIDHDEOKHM(OAENJCJJELG, HBPIDIGCCAA);
	}

	public void MFIGGBPKBBH()
	{
		DOBPJKAEKBP.NIJCKENBIHJ();
	}

	public (IList<uint> pointType, IList<uint> pointNum, uint presetId) FPGBCCEDOPI(FBGCLIOMHED AHIMLLJCLLP)
	{
		uint num = AHIMLLJCLLP.OMPKIALFHKL;
		uint num2 = AHIMLLJCLLP.FFILLFGDAOE;
		BPIILPDNIFM bPIILPDNIFM = LGFAIDCGEPJ.OGFHIEKPOKI(num, num2);
		if (bPIILPDNIFM == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"没有获取到对应的预设人形配置, gunId:{num}, gradeLv:{num2}");
		}
		RepeatedField<uint> repeatedField = bPIILPDNIFM?.LMOCFCKKJEK ?? null;
		uint item = bPIILPDNIFM?.BCIJLMDILFL ?? 0;
		uint dONIJOKCEHD = AKFBPHIKGDJ.EGLPDPCLLEL.LJOMEEFKLOK;
		RepeatedField<uint> repeatedField2 = LGFAIDCGEPJ.ELIIFDALLGL(num, dONIJOKCEHD)?.KEOAECELJAL ?? null;
		ICGIBJMKKJL.IIKAEJAGLLB(repeatedField2 != null && repeatedField != null && repeatedField2.Count == repeatedField.Count, "数据不准确，后面的逻辑会有问题!");
		return (pointType: repeatedField2, pointNum: repeatedField, presetId: item);
	}

	public void NIJCKENBIHJ()
	{
		AKFBPHIKGDJ.NIJCKENBIHJ();
		MFHLNIOHNNB = null;
		EJCBONLLKJL.NIJCKENBIHJ();
		DOBPJKAEKBP.NIJCKENBIHJ();
	}

	public static IKNJDCOHGPN GMBACJEEACH(uint OAENJCJJELG = 0u)
	{
		if (OAENJCJJELG == 0)
		{
			OAENJCJJELG = IHNMOEOLPGL.BBMMCEIGDCP;
		}
		return IHNMOEOLPGL.NBALAEIFIEO<IKNJDCOHGPN>(OAENJCJJELG);
	}

	public ECMAIKAJMOI DBLDNHLFAPJ(uint IHCHOJFOAAJ)
	{
		if (MFHLNIOHNNB == null)
		{
			return ECMAIKAJMOI.NotComplete;
		}
		BAENDFGEOBE dataById = LKPKEOCIFAI.IKOKJHNOOHM.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return ECMAIKAJMOI.NotComplete;
		}
		if (MFHLNIOHNNB.CBLHHMLLKCE >= dataById.JJDBINEHHEK)
		{
			if (MFHLNIOHNNB.ODMADNJLOCE.Contains(IHCHOJFOAAJ))
			{
				return ECMAIKAJMOI.Received;
			}
			return ECMAIKAJMOI.CanReceive;
		}
		return ECMAIKAJMOI.NotComplete;
	}

	public List<FBGCLIOMHED> HOJGGNKIPEI()
	{
		List<FBGCLIOMHED> list = new List<FBGCLIOMHED>();
		if (DOBPJKAEKBP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("当前GameInfo为空");
		}
		if (DOBPJKAEKBP.NNJELAHPNIH.HDPCLHELLKA != JOINEEFKECC.GGEEBLJIJJN.Guns)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"当前不是选择人形阶段, Cur:{DOBPJKAEKBP.NNJELAHPNIH.HDPCLHELLKA}");
		}
		foreach (FBGCLIOMHED item in DOBPJKAEKBP.NNJELAHPNIH.NNLNCDFHMCM.AIHNOHMJAKL)
		{
			list.Add(item);
		}
		return list;
	}

	public void NMIHIOBMMLP()
	{
		if (GKOCPPCFGLO != null && GKOCPPCFGLO.GBAHOHHICCB != null && GKOCPPCFGLO.GBAHOHHICCB.APDEAGJFCDI != HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.Started)
		{
			OKPECGKGFLA.JJBMGGIKJDB(new IPNPKHACNNM
			{
				PFINJNBFBFG = PFINJNBFBFG,
				OHENKKNONHP = new AOBKBGLJFOB.GAGJJIHPMCP.ANFLGALLNDG()
			}, null);
		}
		else
		{
			OKPECGKGFLA.IKPAFPMPFJI(1u);
		}
	}

	public List<FBGCLIOMHED> CBACMAKAJEF()
	{
		return EJCBONLLKJL?.BDFFMNOOPON(FGLDMNIDBMP: false);
	}

	public bool NNJLPGDNDBD(uint IHCHOJFOAAJ)
	{
		MJABPNIMNFJ dataById = LKPKEOCIFAI.MCKOANPMAPJ.GetDataById(IHCHOJFOAAJ);
		if (dataById.CNOINAKEJBH == 0)
		{
			return true;
		}
		if (MFHLNIOHNNB != null && MFHLNIOHNNB.MHBLLJFFIAP != null && (MFHLNIOHNNB.MHBLLJFFIAP.Contains(IHCHOJFOAAJ) || MFHLNIOHNNB.MHBLLJFFIAP.Contains(dataById.CNOINAKEJBH)))
		{
			return true;
		}
		return false;
	}

	public List<uint> KHIJOPJKNBE()
	{
		List<uint> list = new List<uint>();
		if (MFHLNIOHNNB == null)
		{
			return list;
		}
		foreach (BAENDFGEOBE item in AKFBPHIKGDJ.AOHKGJJBKGN())
		{
			if (item.JJDBINEHHEK <= MFHLNIOHNNB.CBLHHMLLKCE && !MFHLNIOHNNB.ODMADNJLOCE.Contains(item.BJHIGAPDGBP))
			{
				list.Add(item.BJHIGAPDGBP);
			}
		}
		return list;
	}

	public void OFGLJPLHCEA(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			PGCDLFJOLEL.JLMFMPLFJFL($"/RogueV2/Difficulty/{PFINJNBFBFG}/{IHCHOJFOAAJ}", 1);
		}
	}

	public bool CPFDFBDLDFF()
	{
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(PFINJNBFBFG);
		if (dataById == null)
		{
			return false;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num < dataById.PJGLDKEOBNI)
		{
			return false;
		}
		if (num > dataById.DPNEGCDHJHI)
		{
			return false;
		}
		return true;
	}

	public IKNJDCOHGPN()
	{
		HGACHNICIFD__BackingField = new LGFAIDCGEPJ();
		CIFKIFFJOBM__BackingField = new NECEFFIOFLB(this);
		KIAFKDPLFPP__BackingField = new AJLFHPAOLGG(AKFBPHIKGDJ);
		NAHEOFNKMEK__BackingField = new KNGGLOCAIGK(this);
	}

	public bool KEPOPGJGPDF()
	{
		if (MFHLNIOHNNB == null)
		{
			return false;
		}
		return Mathf.Min(MFHLNIOHNNB.CBLHHMLLKCE, AKFBPHIKGDJ.AOHKGJJBKGN().Count) - (float)MFHLNIOHNNB.ODMADNJLOCE.Count > 1f;
	}

	public uint GCMIOJAHOEB()
	{
		return MFHLNIOHNNB?.CBLHHMLLKCE ?? 0;
	}

	public bool HIIEBPJCGFN()
	{
		if (!DPGHKCCGPOF() && !CEFEFBPFNEF.HIIEBPJCGFN() && !KDLMMKDBNIE.HIIEBPJCGFN())
		{
			return PGCDLFJOLEL.OOCOIBFDPPE($"/RogueV2/{PFINJNBFBFG}", 0) == 0;
		}
		return true;
	}

	public void DMAFLJHLBJP(KHBCNAJNMBF AODHFNADKIC)
	{
		uint num = PFINJNBFBFG;
		int num2 = DDEGMMKPAKN(num);
		if (!LAAAJMNBDKB(num2, (int)AODHFNADKIC))
		{
			PAKLJOGNIHE dataById = LKPKEOCIFAI.DLMNKLHPJPB.GetDataById(num);
			if (dataById != null && AODHFNADKIC >= KHBCNAJNMBF.SchoolList && (int)AODHFNADKIC < dataById.HNDNHBDOJHO.Count)
			{
				FKICILOIMDJ.JIBCDPEOKFD((int)dataById.HNDNHBDOJHO[(int)AODHFNADKIC]);
				num2 |= 1 << (int)AODHFNADKIC;
				EAIDHDEOKHM(num, num2);
			}
		}
	}

	public void IJHFAOAOBNE(HAMDIOKCGCD BMMAPDMPOBK, JOINEEFKECC EGDBNFCGDDA, bool CHJDGFDBAOH)
	{
		DOBPJKAEKBP.IJHFAOAOBNE(BMMAPDMPOBK, EGDBNFCGDDA, CHJDGFDBAOH);
		DOBPJKAEKBP.BAALNBHJLJK(BMMAPDMPOBK?.HHOGJINJJFJ ?? 0);
		DOBPJKAEKBP.EJCBONLLKJL.MPHCHKDHGNG(BMMAPDMPOBK?.HHOGJINJJFJ ?? 0);
		if (BMMAPDMPOBK != null && BMMAPDMPOBK.APDEAGJFCDI == HAMDIOKCGCD.MGHPCLGPFBN.JJENNNJELAG.Sect)
		{
			DOBPJKAEKBP.EJCBONLLKJL.NIJCKENBIHJ();
		}
	}

	public void PBPBAOIKOCF(HICCBMLOGAL EICACILAFOP)
	{
		AKFBPHIKGDJ.NOFGECIHNJN(EICACILAFOP.NEHAAJCANMG);
		MFHLNIOHNNB = EICACILAFOP;
		CEFEFBPFNEF.HGMKMKCOHII(EICACILAFOP.NEHAAJCANMG);
		CEFEFBPFNEF.EEPEFFFHLEL(EICACILAFOP.PFPEJMICMDM);
		KDLMMKDBNIE.JBPKCCPHNCO(EICACILAFOP.PEBPKMBEJLF);
	}

	public uint HEHJDJENJCG()
	{
		return MFHLNIOHNNB?.LOHGMHOMCDJ ?? 0;
	}

	public void IFIDKJIOOKF(DNNCGBAAKHH FJIJPJEHALB)
	{
	}

	public void DOHDOPNKGLC()
	{
		PGCDLFJOLEL.JLMFMPLFJFL($"/RogueV2/{PFINJNBFBFG}", 1);
	}

	public int FBCBHHHBPMH()
	{
		return MFHLNIOHNNB.BOFAOOABIFC.Count;
	}

	public bool IHOOJHNDFAB(out ELACALJHMGK CBJNHMPKKCN)
	{
		CBJNHMPKKCN = default;
		if (MFHLNIOHNNB == null || GKOCPPCFGLO == null || GKOCPPCFGLO.FFAHJOPCPBL == null)
		{
			return false;
		}
		CBJNHMPKKCN.DJGPNFNMKKD = MFHLNIOHNNB.NEHAAJCANMG;
		CBJNHMPKKCN.JHJONAFJFEH = MFHLNIOHNNB.CBLHHMLLKCE;
		CBJNHMPKKCN.PBBGCPMEAKA = GKOCPPCFGLO.BAOEPAKCDLP;
		CBJNHMPKKCN.DFIEAENAOEP = GKOCPPCFGLO.IDCDOBMGOKG;
		MJABPNIMNFJ dataById = LKPKEOCIFAI.MCKOANPMAPJ.GetDataById(GKOCPPCFGLO.GBAHOHHICCB.MMDABBJGEAC);
		CBJNHMPKKCN.KKMMIFGPHDN = dataById.CGBPBKEOHLI;
		foreach (uint item in GKOCPPCFGLO.GBAHOHHICCB.NNKDMPDBBEI)
		{
			PBBGADFCONH dataById2 = LKPKEOCIFAI.IOMDLLBEILD.GetDataById(item);
			if (dataById2 != null)
			{
				if (dataById2.LKKDKMMMOKM == 1)
				{
					CBJNHMPKKCN.BIEENOLHIBL = dataById2.JJDBINEHHEK;
				}
				else if (dataById2.LKKDKMMMOKM == 2)
				{
					CBJNHMPKKCN.ICNEILPFKDG = dataById2.JJDBINEHHEK;
				}
			}
		}
		CBJNHMPKKCN.PGGGNOJCJJF = GKOCPPCFGLO.GBAHOHHICCB.HHOGJINJJFJ;
		CBJNHMPKKCN.KOPEKKOAHAD = new uint[GKOCPPCFGLO.GBAHOHHICCB.MBKDIPHKEFF.Length];
		for (int i = 0; i < CBJNHMPKKCN.KOPEKKOAHAD.Length; i++)
		{
			CBJNHMPKKCN.KOPEKKOAHAD[i] = GKOCPPCFGLO.GBAHOHHICCB.MBKDIPHKEFF[i];
		}
		CBJNHMPKKCN.OFKJHKMEIFI = new uint[GKOCPPCFGLO.GBAHOHHICCB.GOMHKPGCFHA.Length];
		for (int j = 0; j < CBJNHMPKKCN.OFKJHKMEIFI.Length; j++)
		{
			CBJNHMPKKCN.OFKJHKMEIFI[j] = GKOCPPCFGLO.GBAHOHHICCB.GOMHKPGCFHA[j];
		}
		CBJNHMPKKCN.KJDMDMKBFFI = new uint[GKOCPPCFGLO.GBAHOHHICCB.BPIJLMNOCNF.Length];
		for (int k = 0; k < CBJNHMPKKCN.KJDMDMKBFFI.Length; k++)
		{
			CBJNHMPKKCN.KJDMDMKBFFI[k] = GKOCPPCFGLO.GBAHOHHICCB.BPIJLMNOCNF[k];
		}
		CBJNHMPKKCN.ACFFDNHHDGH = GKOCPPCFGLO.OLFFCCHBKAN;
		CBJNHMPKKCN.FNENOEFABJO = GKOCPPCFGLO.DDEIPKLLCDB;
		CBJNHMPKKCN.IFBNBJDBGCH = GKOCPPCFGLO.FFAHJOPCPBL.JACCEOALOGN;
		FKOJHNAGDJG dataById3 = LKPKEOCIFAI.EHNNKJBHMJH.GetDataById(GKOCPPCFGLO.FFAHJOPCPBL.JACCEOALOGN);
		if (dataById3 != null)
		{
			CBJNHMPKKCN.MEOBLINMHAE = dataById3.MEOBLINMHAE;
		}
		return true;
	}

	public List<uint> HCFKADJIEIG()
	{
		if (DOBPJKAEKBP == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("当前GameInfo为空");
		}
		if (DOBPJKAEKBP.NNJELAHPNIH.HDPCLHELLKA != JOINEEFKECC.GGEEBLJIJJN.Precious)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"当前不是选择人形阶段, Cur:{DOBPJKAEKBP.NNJELAHPNIH.HDPCLHELLKA}");
		}
		return DOBPJKAEKBP.NNJELAHPNIH.GDGDELMJCPI.DFGMDPABJHD.ToList();
	}

	public string NFOHNMBCPAM()
	{
		return AKFBPHIKGDJ?.HKNGPGCCDAN();
	}

	public bool DFKDFALKIGM(uint IHCHOJFOAAJ)
	{
		if (NNJLPGDNDBD(IHCHOJFOAAJ) && !LDMLLKKNOOJ(IHCHOJFOAAJ))
		{
			return PGCDLFJOLEL.OOCOIBFDPPE($"/RogueV2/Difficulty/{PFINJNBFBFG}/{IHCHOJFOAAJ}", 0) == 0;
		}
		return false;
	}

	public bool GAHPLCIDDMH(FBGCLIOMHED AHIMLLJCLLP, out uint HIHOPLBLHGM)
	{
		uint num = AHIMLLJCLLP.OMPKIALFHKL;
		uint num2 = AHIMLLJCLLP.FFILLFGDAOE;
		BPIILPDNIFM bPIILPDNIFM = LGFAIDCGEPJ.OGFHIEKPOKI(num, num2);
		if (bPIILPDNIFM == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"没有获取到对应的预设人形配置, gunId:{num}, gradeLv:{num2}");
			HIHOPLBLHGM = 0u;
			return false;
		}
		HIHOPLBLHGM = bPIILPDNIFM.BCIJLMDILFL;
		return true;
	}

	public void PLFMBHIBKDC(EKHEIDDEGML BGEJIELBIGK, bool CHJDGFDBAOH)
	{
		DOBPJKAEKBP.JBPKCCPHNCO(BGEJIELBIGK, CHJDGFDBAOH);
		EJCBONLLKJL.MPMMMDLHDLL(BGEJIELBIGK);
		DOBPJKAEKBP.BAALNBHJLJK(BGEJIELBIGK?.GBAHOHHICCB?.HHOGJINJJFJ ?? 0);
	}

	public bool LDMLLKKNOOJ(uint IHCHOJFOAAJ)
	{
		if (MFHLNIOHNNB != null && MFHLNIOHNNB.MHBLLJFFIAP != null)
		{
			return MFHLNIOHNNB.MHBLLJFFIAP.Contains(IHCHOJFOAAJ);
		}
		return false;
	}

	public bool GDFMBHJDOPB(uint GLMHFKJLMDP, uint MFEDIPDEJIO, out uint HIHOPLBLHGM)
	{
		BPIILPDNIFM bPIILPDNIFM = LGFAIDCGEPJ.OGFHIEKPOKI(GLMHFKJLMDP, MFEDIPDEJIO);
		if (bPIILPDNIFM == null)
		{
			HIHOPLBLHGM = 0u;
			return false;
		}
		HIHOPLBLHGM = bPIILPDNIFM.MGHHIKEPMBM;
		return true;
	}

	public Sprite FLBBEBIGFCG()
	{
		return APCFNMEIDEM.NKNPPPJIJLH(PINOENKOCNO);
	}

	public bool CHBHOPHEGHL()
	{
		return GKOCPPCFGLO == null;
	}
}
