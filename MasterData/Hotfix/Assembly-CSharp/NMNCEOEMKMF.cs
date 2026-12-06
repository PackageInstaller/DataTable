using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Cysharp.Threading.Tasks;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NMNCEOEMKMF : global::ONKMKGKDLOA<KLIKAKFHHHP>
{
	private uint KPOKAGKCCDK;

	private uint PADBILADLAM;

	private List<MPCAEBJJGFD> IIOOHKIFPFF = new List<MPCAEBJJGFD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JGANJIDLKND;

	private Image NKLPOIGLNND;

	private RectTransform GJBKCNJOADE;

	private Image EFGJMOAAGPJ;

	private Text ILLHGGOBLKM;

	private Text GHKFPDKJFFK;

	private Text BNCHNGEHNEN;

	private RectTransform PJCENONMNED;

	private RectTransform EACLCFOLPHE;

	private Text DJMOEMAIAMH;

	private Text CKHKMIAIIAO;

	private Text ACKJGHMDHPB;

	private RectTransform CDCDLFCAANP;

	private RectTransform KHCEMEKHCKL;

	private Text GJGMGDGDPNI;

	private Text MGIJCMDOEHG;

	private Text EJIDOENMDBO;

	private SuperGridScrollerController JJJBPDGPECH;

	private Image NKODBFCOLEE;

	private Text MAEMMBAPFDL;

	private RectTransform ELLIHEMNPDP;

	private RectTransform BLEFHMPGPHN;

	private Button GELMJBIIPIG;

	private GFButton EHEHFLOKMCG;

	private GFButton KJKCDAOALLO;

	private GFButton ABCHOJPCOGJ;

	private Image FJDJALBOOAE;

	private RectTransform DMIKCECDGDC;

	private Button FBGFOJIJKPC;

	private RectTransform KHHBMPPIFNM;

	private RectTransform ICNADICLHGG;

	private RectTransform DFIENLBKLOF;

	private GFButton GCFAKIHKBJJ;

	private void PDAOLLCBACE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	private void MFJMJMBPDPP(GameObject ILBHDFODPJI)
	{
		FDOMMNJMGBL.JGMIDKLABHE lCHDHKPOFMB = new FDOMMNJMGBL.JGMIDKLABHE(JPCDKDEOKMG.HADLJHNHFNC, FDOMMNJMGBL.EFBIALINPME.VouchResultBattle);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossSupportShareDialog, lCHDHKPOFMB);
	}

	private void OKMAMJCGPKN(GameObject ILBHDFODPJI)
	{
		NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(JPCDKDEOKMG.KLCKEEDOBPO.OLDNKPFDELN), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
	}

	public NMNCEOEMKMF(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA, (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BAPLPIKFMKH();
	}

	private void NKBKKBIBCLA(GameObject ILBHDFODPJI)
	{
		Singleton<BNDNAEHHCIL>.Instance.HAPNLNJBALH(JPCDKDEOKMG.HADLJHNHFNC, () =>
		{
			OPGFOPIMOPF lCHDHKPOFMB = new OPGFOPIMOPF(JPCDKDEOKMG.HADLJHNHFNC);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossRankPanel, lCHDHKPOFMB);
		});
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JGANJIDLKND = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BossHpPercent");
		NKLPOIGLNND = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Boss");
		GJBKCNJOADE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ShareHint");
		EFGJMOAAGPJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ShareRewardItem");
		ILLHGGOBLKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShareRewardItemNum");
		GHKFPDKJFFK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunName");
		BNCHNGEHNEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunRank");
		PJCENONMNED = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RankUp");
		EACLCFOLPHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RankDown");
		DJMOEMAIAMH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GunSupportPoint");
		CKHKMIAIIAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextRankInfo");
		ACKJGHMDHPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PersonalSupportPoint");
		CDCDLFCAANP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PersonRankUp");
		KHCEMEKHCKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PersonRankDown");
		GJGMGDGDPNI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PersonNextRankInfo");
		MGIJCMDOEHG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupportRewardsInfo");
		EJIDOENMDBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NextRewardsInfo");
		JJJBPDGPECH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_SupportRewards");
		NKODBFCOLEE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SupportItem");
		MAEMMBAPFDL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupportItemNum");
		ELLIHEMNPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NextRankInfo");
		BLEFHMPGPHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PersonNextRankInfo");
		GELMJBIIPIG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Share");
		EHEHFLOKMCG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Rank");
		KJKCDAOALLO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_VouchRewardInfo");
		ABCHOJPCOGJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Support");
		FJDJALBOOAE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SupportGun");
		DMIKCECDGDC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRedPoint");
		FBGFOJIJKPC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Tip");
		KHHBMPPIFNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardInfo");
		ICNADICLHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FinishAllReward");
		DFIENLBKLOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_VouchRedPoint");
		GCFAKIHKBJJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_VouchItemDetailInfo");
	}

	private void BFBAKAJGEMG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	protected override void IBFLLHDMMKE()
	{
		GIJKHKOKNJF();
		base.IBFLLHDMMKE();
	}

	private void PFABEADPIAO(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
		{
			mJHJCPICCOD.OEFDOBHINHI((uint)IIOOHKIFPFF.get_Item(JFDBEBMJNEE).IMJMMNPMIEH, IIOOHKIFPFF.get_Item(JFDBEBMJNEE).INBEPFFJIJG, 0L);
		}
	}

	private void PNDJCCJLOID(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCA*/;
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GELMJBIIPIG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EHEHFLOKMCG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KJKCDAOALLO).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(ABCHOJPCOGJ).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(FBGFOJIJKPC).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GCFAKIHKBJJ).onClick = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, BEELJPFHPGB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnCampRankMsgReturned, BFBAKAJGEMG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, PDAOLLCBACE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnBossHpChanged, PNDJCCJLOID);
		JJJBPDGPECH.FNDPOPNPFMI = null;
		JJJBPDGPECH.PLPAJEHLGFB = null;
	}

	protected override UniTask ABFGFMNBKDO()
	{
		MBMALCLKELO dataById = LKPKEOCIFAI.FJGKDEHCBJB.GetDataById(JPCDKDEOKMG.OGEKMBHDCCN);
		Singleton<BNDNAEHHCIL>.Instance.JFBALIPCJAF(JPCDKDEOKMG.HADLJHNHFNC, null);
		Singleton<BNDNAEHHCIL>.Instance.DNACLEMABBM(JPCDKDEOKMG.KLCKEEDOBPO.IHCHOJFOAAJ, Singleton<BNDNAEHHCIL>.Instance.BBBOGGOKHLB(JPCDKDEOKMG.HADLJHNHFNC));
		GHKFPDKJFFK.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		FJDJALBOOAE.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.KOEOHACHIOF);
		NKLPOIGLNND.sprite = HFKAEGCLGKO.CNMNJOFOMOE(JPCDKDEOKMG.HADLJHNHFNC);
		MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
		if (JPCDKDEOKMG.KLCKEEDOBPO.NDAGBLJEBPL.Count > 0)
		{
			using IEnumerator<KeyValuePair<uint, uint>> enumerator = JPCDKDEOKMG.KLCKEEDOBPO.NDAGBLJEBPL.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<uint, uint> current = enumerator.Current;
				mPCAEBJJGFD.IMJMMNPMIEH = (int)current.Key;
				mPCAEBJJGFD.INBEPFFJIJG = (int)current.Value;
			}
		}
		EFGJMOAAGPJ.sprite = APCFNMEIDEM.NKNPPPJIJLH((uint)mPCAEBJJGFD.IMJMMNPMIEH);
		ILLHGGOBLKM.text = HOMJKCMHFCE.OEFJKLGKDEC(570162, mPCAEBJJGFD.INBEPFFJIJG.ToString());
		NKODBFCOLEE.sprite = APCFNMEIDEM.NKNPPPJIJLH(JPCDKDEOKMG.KLCKEEDOBPO.OLDNKPFDELN);
		KPOKAGKCCDK = Singleton<BNDNAEHHCIL>.Instance.NENBGCLBCCM(JPCDKDEOKMG.HADLJHNHFNC);
		PADBILADLAM = Singleton<BNDNAEHHCIL>.Instance.GNHMEIBOIJO(JPCDKDEOKMG.HADLJHNHFNC);
		EACLCFOLPHE.KJKHOEOBEPE(JLDANEKNAAH: false);
		PJCENONMNED.KJKHOEOBEPE(JLDANEKNAAH: false);
		KHCEMEKHCKL.KJKHOEOBEPE(JLDANEKNAAH: false);
		CDCDLFCAANP.KJKHOEOBEPE(JLDANEKNAAH: false);
		FMLOJIJGJJI();
		return base.ABFGFMNBKDO();
	}

	private void KNMIMPJKBCG(GameObject ILBHDFODPJI)
	{
		KNNNFPJAOJI.FNFNPALMPKM lCHDHKPOFMB = new KNNNFPJAOJI.FNFNPALMPKM
		{
			BBADBPKMNDA = JPCDKDEOKMG.HADLJHNHFNC
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossSupportDialog, lCHDHKPOFMB);
	}

	private void ADCEIKCNKPF(GameObject ILBHDFODPJI)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != (sbyte)checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
		/*Error near IL_0007: Unknown opcode: 0xAE*/;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GELMJBIIPIG).onClick = MFJMJMBPDPP;
		MHCKECCEIAH.DCCGIKDBLPO(EHEHFLOKMCG).onClick = NKBKKBIBCLA;
		MHCKECCEIAH.DCCGIKDBLPO(KJKCDAOALLO).onClick = MFONKPBFDGP;
		MHCKECCEIAH.DCCGIKDBLPO(ABCHOJPCOGJ).onClick = KNMIMPJKBCG;
		MHCKECCEIAH.DCCGIKDBLPO(FBGFOJIJKPC).onClick = ADCEIKCNKPF;
		MHCKECCEIAH.DCCGIKDBLPO(GCFAKIHKBJJ).onClick = OKMAMJCGPKN;
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, BEELJPFHPGB);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnCampRankMsgReturned, BFBAKAJGEMG);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, PDAOLLCBACE);
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnBossHpChanged, PNDJCCJLOID);
		JJJBPDGPECH.FNDPOPNPFMI = HMPHEIEPGNI;
		JJJBPDGPECH.PLPAJEHLGFB = PFABEADPIAO;
		UIRedPointWatcher.FNHOIPPPNIL(DMIKCECDGDC, "Main/Activity/WorldBoss/Battle/GunSupport/VouchReward");
		UIRedPointWatcher.FNHOIPPPNIL(DFIENLBKLOF, "Main/Activity/WorldBoss/Battle/GunSupport/VouchEnable");
	}

	private void HMPHEIEPGNI(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	private void JLCJDEBHMNL()
	{
		uint num = JPCDKDEOKMG.KLCKEEDOBPO.OGNPBBFEPAF;
		IAEKPLNJEON dataById = LKPKEOCIFAI.DDKOIKDFMCK.GetDataById(num);
		int num2 = dataById.BJHIGAPDGBP.Count - 1;
		MJNKNGIKHML mJNKNGIKHML = null;
		while (num2 >= 0)
		{
			MJNKNGIKHML dataById2 = LKPKEOCIFAI.HAPFPDHKFJE.GetDataById(dataById.BJHIGAPDGBP[num2]);
			if (dataById2.EHDNIIBHCKE <= JPCDKDEOKMG.OJFHKMNPENK)
			{
				break;
			}
			mJNKNGIKHML = dataById2;
			num2--;
		}
		MGIJCMDOEHG.text = HOMJKCMHFCE.OEFJKLGKDEC(570098) + HOMJKCMHFCE.OEFJKLGKDEC(570099, num2 + 1, dataById.BJHIGAPDGBP.Count);
		if (mJNKNGIKHML == null)
		{
			KHHBMPPIFNM.KJKHOEOBEPE(JLDANEKNAAH: false);
			ICNADICLHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		ICNADICLHGG.KJKHOEOBEPE(JLDANEKNAAH: false);
		KHHBMPPIFNM.KJKHOEOBEPE(JLDANEKNAAH: true);
		EJIDOENMDBO.text = HOMJKCMHFCE.OEFJKLGKDEC(570100, mJNKNGIKHML.EHDNIIBHCKE);
		IIOOHKIFPFF.Clear();
		foreach (KeyValuePair<uint, uint> item in mJNKNGIKHML.MJBEIBBKNIN)
		{
			IIOOHKIFPFF.Add(new MPCAEBJJGFD
			{
				IMJMMNPMIEH = (int)item.Key,
				INBEPFFJIJG = (int)item.Value
			});
		}
		IIOOHKIFPFF.Sort((MPCAEBJJGFD l, MPCAEBJJGFD r) =>
		{
			//IL_0002: Invalid comparison between Unknown and F4
			if ((float)/*Error near IL_0007: Stack underflow*/ <= 4f)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xB2*/;
		});
		JJJBPDGPECH.FHFAPLPACHG(IIOOHKIFPFF.Count);
		JJJBPDGPECH.OOBMAFNFHCM();
	}

	private void FMLOJIJGJJI()
	{
		ulong num = JPCDKDEOKMG.FOLFALAPPAC();
		ulong num2 = JPCDKDEOKMG.HCLPPJAGOKB();
		ulong num3 = num * 100 / num2;
		if (num3 == 0)
		{
			num3 = 1uL;
		}
		JGANJIDLKND.text = $"{num3}%";
		GJBKCNJOADE.KJKHOEOBEPE(!JPCDKDEOKMG.PFLLKFGHNPK());
		AIPDMABHGDG();
		JLCJDEBHMNL();
		CBEGCBOFBCO();
	}

	private void CBEGCBOFBCO()
	{
		MAEMMBAPFDL.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(JPCDKDEOKMG.KLCKEEDOBPO.OLDNKPFDELN, 0L).ToString();
	}

	private void BEELJPFHPGB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCA*/;
	}

	[CompilerGenerated]
	private void JFGECHGCPDF()
	{
		OPGFOPIMOPF lCHDHKPOFMB = new OPGFOPIMOPF(JPCDKDEOKMG.HADLJHNHFNC);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossRankPanel, lCHDHKPOFMB);
	}

	private void AIPDMABHGDG()
	{
		uint num = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(JPCDKDEOKMG.OGEKMBHDCCN);
		ulong num2 = Singleton<BNDNAEHHCIL>.Instance.JHJHPCLIPGN(JPCDKDEOKMG.OGEKMBHDCCN);
		BNCHNGEHNEN.text = num.ToString();
		BNCHNGEHNEN.color = HFKAEGCLGKO.LBAFJMCHHHP(num);
		DJMOEMAIAMH.text = num2.ToString();
		if (KPOKAGKCCDK != num)
		{
			EACLCFOLPHE.KJKHOEOBEPE(num > KPOKAGKCCDK);
			PJCENONMNED.KJKHOEOBEPE(num < KPOKAGKCCDK);
			KPOKAGKCCDK = num;
		}
		ulong num3 = Singleton<BNDNAEHHCIL>.Instance.GFNJAFDLKJF(JPCDKDEOKMG.HADLJHNHFNC, JPCDKDEOKMG.OGEKMBHDCCN);
		if (num3 != 0L && num3 <= LKPKEOCIFAI.OIMAKIHDIPN.PPCODFJMILD)
		{
			CKHKMIAIIAO.text = HOMJKCMHFCE.OEFJKLGKDEC(570111, num3);
			ELLIHEMNPDP.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			ELLIHEMNPDP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		uint num4 = Singleton<BNDNAEHHCIL>.Instance.OMMHPKBDFDO(JPCDKDEOKMG.HADLJHNHFNC);
		if (Singleton<BNDNAEHHCIL>.Instance.EBBEEKCDLJO(JPCDKDEOKMG.HADLJHNHFNC, out var GGELCJBEGHB))
		{
			ACKJGHMDHPB.text = HOMJKCMHFCE.OEFJKLGKDEC(570163, num4, HOMJKCMHFCE.OEFJKLGKDEC(570107, GGELCJBEGHB));
			if (PADBILADLAM != GGELCJBEGHB)
			{
				KHCEMEKHCKL.KJKHOEOBEPE(PADBILADLAM < GGELCJBEGHB);
				CDCDLFCAANP.KJKHOEOBEPE(PADBILADLAM > GGELCJBEGHB);
				PADBILADLAM = GGELCJBEGHB;
			}
		}
		else
		{
			if (GGELCJBEGHB != 0)
			{
				ACKJGHMDHPB.text = HOMJKCMHFCE.OEFJKLGKDEC(570163, num4, HOMJKCMHFCE.OEFJKLGKDEC(570108, GGELCJBEGHB));
			}
			else
			{
				ACKJGHMDHPB.text = HOMJKCMHFCE.OEFJKLGKDEC(570163, num4, HOMJKCMHFCE.OEFJKLGKDEC(570131));
			}
			KHCEMEKHCKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			CDCDLFCAANP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		num3 = Singleton<BNDNAEHHCIL>.Instance.JHEECIFNIMA(JPCDKDEOKMG.HADLJHNHFNC);
		if (num3 != 0L && num3 <= LKPKEOCIFAI.OIMAKIHDIPN.PPCODFJMILD)
		{
			BLEFHMPGPHN.KJKHOEOBEPE(JLDANEKNAAH: true);
			GJGMGDGDPNI.text = HOMJKCMHFCE.OEFJKLGKDEC(570111, num3);
		}
		else
		{
			BLEFHMPGPHN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		Singleton<BNDNAEHHCIL>.Instance.LKIILAIPNEB(JPCDKDEOKMG.HADLJHNHFNC);
	}

	private void MFONKPBFDGP(GameObject ILBHDFODPJI)
	{
		OHDAEFOCFGE.APGPHHAGMLC lCHDHKPOFMB = new OHDAEFOCFGE.APGPHHAGMLC
		{
			BBADBPKMNDA = JPCDKDEOKMG.HADLJHNHFNC
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossVoteDialog, lCHDHKPOFMB);
	}
}
