using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using CriWare;
using Framework.Model;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

public class BFKNODAKDKC
{
	[CompilerGenerated]
	private sealed class NHIPANBBAHI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BFKNODAKDKC _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/) < /*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (checked(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/) < /*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NHIPANBBAHI(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			BFKNODAKDKC bFKNODAKDKC = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				bFKNODAKDKC.OEOIHHKGOAG(bFKNODAKDKC.DALEILMPKEK);
				bFKNODAKDKC.NFBKGLPBDJO();
				bFKNODAKDKC.KJGMLMDABCK();
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private Dictionary<Renderer, ShadowCastingMode> NKAPODBNNNN;

	private JPKGADFIJAC GJLEPOGNBNM;

	private const string MKIDMPHMPKM = "GameEndPoint";

	private const string GEPGONNMGBP = "ResultPerformance/GameEndShow";

	private const string OFPGLKOBIKN = "{0}/c_{1}_Ending";

	private const string PKCCHOOGKHF = "{0}/c_{1}_EndingIdle";

	private const string OCKOGBBIHKM = "GameEndShow/GameEndShowSceneEffect/SceneEffect_";

	private PCOILLAMMGA PJGHDCBAPCJ;

	private IPHBEHDEJNM EGHADHBGELB;

	private FPBJCEDENFE EOBKJOJDOMM;

	private HNOIJIAPLAD GGDJHIIDFHN;

	private uint IDGMEJEOHHP;

	private uint CAOHDDBHFNL;

	private List<EDAIMMMNBCO> OMCPLOODIEF = new List<EDAIMMMNBCO>(4);

	private long BBJHNBDHHOI;

	[CompilerGenerated]
	private static bool JOFJIJJPMBP__BackingField;

	private GunEffectSetting MODIIMMIKEJ;

	private GameObject AJKNPDCGGAH;

	private GameObject COOACLAFIJN;

	private GameObject JFFEHEKCNGH;

	private GameObject PLKHFCIPFNB;

	private HCMEGELGGDA DALEILMPKEK;

	private bool EOEBCBLLMLO;

	private EDAIMMMNBCO AOHBKIPJOEM;

	private MNLCOEFAPKJ HAODNGLLBBH;

	private uint ODMGFDOMPLB = 1017u;

	private GameObject EANLGNOHIBE;

	private GameObject MLNIFNKDOGK;

	private uint HOOKKGHPFKJ;

	private PlayableDirector EOAJPFMPHOC;

	private PlayableDirector IIFJMNHDCMB;

	private bool PMAENOFOIHA;

	public static bool GCKEKIHDCJN
	{
		[CompilerGenerated]
		get
		{
			return JOFJIJJPMBP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JOFJIJJPMBP__BackingField = value;
		}
	}

	private void MLHCLINFMEK()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleWinShowPanel, new object[7] { true, GGDJHIIDFHN, PJGHDCBAPCJ, CAOHDDBHFNL, IDGMEJEOHHP, EGHADHBGELB, EOBKJOJDOMM });
	}

	private void HDPIPHPJHBL(GameObject BPNAMLNEDMJ, uint MODIEMEFHFD, bool LHAKAMMMCHM = false)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		MODIIMMIKEJ = BPNAMLNEDMJ.GGIKAPJFCNL<GunEffectSetting>();
		if (MODIIMMIKEJ == null)
		{
			LoggerHelper.Error("BattleSettlementHelper SetLoveVowRingEnable AddComponent<GunEffectSetting> Error");
			return;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(MODIEMEFHFD);
		if (eOICOPLMKAL != null)
		{
			if (eOICOPLMKAL.JMHBABDFIPA() == EOICOPLMKAL.PJKOHEKBGBE.None)
			{
				MODIIMMIKEJ.HDPIPHPJHBL(NMBFAHLNFFF: false, 0u);
			}
			else
			{
				MODIIMMIKEJ.HDPIPHPJHBL(LHAKAMMMCHM, eOICOPLMKAL.OCKHIGMCDLE);
			}
		}
	}

	private void EANGFBEADMB()
	{
		HCMEGELGGDA hCMEGELGGDA = null;
		if (BBJHNBDHHOI > 0)
		{
			hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(BBJHNBDHHOI);
			if (hCMEGELGGDA != null && !(hCMEGELGGDA is IMIPKEGHHMP))
			{
				hCMEGELGGDA = null;
			}
		}
		if (hCMEGELGGDA == null)
		{
			List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
			if (list.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				hCMEGELGGDA = list.get_Item(index);
			}
		}
		hCMEGELGGDA?.AMKNLFKIFDO(PEJCAMCAJGM.eLose);
	}

	private void NFBKGLPBDJO()
	{
		VolumeProfile volumeProfile = GameObject.Find("_PostEffect")?.GetComponent<Volume>().profile;
		if (volumeProfile != null && volumeProfile.TryGet<BloomExt>(out var component))
		{
			component.intensity.Override(0.2f);
		}
	}

	private void BBAGMHDDMMK(GameObject IGGGAMCABOJ, GameObject JAAMKLPDEIA, uint KLJHMGFHEJD, uint CLEJHENANDK, uint JDKNMENIOLK, Animator JODIKCJCEIP, Dictionary<uint, uint> DJHPNGODINL, uint AAPCABNCGEA = 0u)
	{
		Transform transform = IGGGAMCABOJ.transform;
		Transform transform2 = JAAMKLPDEIA.transform;
		if (!(null == transform) && !(null == transform2))
		{
			EOAJPFMPHOC = transform.GetComponent<PlayableDirector>();
			IIFJMNHDCMB = transform2.GetComponent<PlayableDirector>();
			if (!(null == EOAJPFMPHOC) && !(null == IIFJMNHDCMB))
			{
				EOAJPFMPHOC.extrapolationMode = DirectorWrapMode.Hold;
				IIFJMNHDCMB.extrapolationMode = DirectorWrapMode.Loop;
				BLKMLNCJPID(EOAJPFMPHOC, KLJHMGFHEJD, CLEJHENANDK, JODIKCJCEIP, JDKNMENIOLK, DJHPNGODINL);
				BLKMLNCJPID(IIFJMNHDCMB, KLJHMGFHEJD, CLEJHENANDK, JODIKCJCEIP, JDKNMENIOLK, DJHPNGODINL);
				EOAJPFMPHOC.gameObject.SetActive(value: true);
				IIFJMNHDCMB.gameObject.SetActive(value: false);
				EOAJPFMPHOC.Play();
				PMAENOFOIHA = false;
				HJONPMMPHPJ();
			}
		}
	}

	[CompilerGenerated]
	private void IGEIAEDJDHC(object BPHHALPPCME)
	{
		if (PJGHDCBAPCJ?.HANLLKICLBO?.ControlFight != null)
		{
			LCDPPDDNNMK controlFight = PJGHDCBAPCJ.HANLLKICLBO.ControlFight;
			uint dONIJOKCEHD = controlFight.NIGNAOPNOIE;
			uint aABOHNOOMCM = controlFight.AABOHNOOMCM;
			HJFEJIAOIBL hJFEJIAOIBL = new HJFEJIAOIBL(0, controlFight, dONIJOKCEHD, aABOHNOOMCM);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISettlementControlFightDialog, new object[6] { true, GGDJHIIDFHN, PJGHDCBAPCJ, CAOHDDBHFNL, IDGMEJEOHHP, hJFEJIAOIBL });
		}
	}

	public static uint MJOGGKGFAPJ(IPJEBGDPLAL FHHHHHIMABG, uint IHCHOJFOAAJ)
	{
		if (FHHHHHIMABG == IPJEBGDPLAL.CashStage)
		{
			return IADJEMMCAGO(IHCHOJFOAAJ);
		}
		return 0u;
	}

	public void IMOOPLCBNPD(DNJBEJGCEKM IHIJNGMLPPK, StageSide EEDOJHNLKID)
	{
		OMCPLOODIEF.Clear();
		GCKEKIHDCJN = true;
		PJGHDCBAPCJ = (PCOILLAMMGA)IHIJNGMLPPK.PGLIFEADPLM;
		CAOHDDBHFNL = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
		EGHADHBGELB = IHIJNGMLPPK.JOKJKBCBJAG("BattlePreResult") as IPHBEHDEJNM;
		EOBKJOJDOMM = IHIJNGMLPPK.JOKJKBCBJAG("BattleExtraResult") as FPBJCEDENFE;
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		HCMEGELGGDA hCMEGELGGDA = null;
		if (BBJHNBDHHOI > 0)
		{
			hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(BBJHNBDHHOI);
			if (hCMEGELGGDA != null && !(hCMEGELGGDA is IMIPKEGHHMP))
			{
				hCMEGELGGDA = null;
			}
			if (hCMEGELGGDA != null && hCMEGELGGDA.BOJNNPENBGF.NMNNDHHFFIC != "Avatar")
			{
				hCMEGELGGDA = null;
			}
		}
		if (hCMEGELGGDA == null)
		{
			List<HCMEGELGGDA> list2 = new List<HCMEGELGGDA>(list);
			List<HCMEGELGGDA> list3 = new List<HCMEGELGGDA>(list.Count);
			list.RemoveAll((HCMEGELGGDA role) => role.BOJNNPENBGF.NMNNDHHFFIC != "Avatar");
			for (int num = 0; num < list.Count; num++)
			{
				HCMEGELGGDA hCMEGELGGDA2 = list.get_Item(num);
				if (hCMEGELGGDA2 is IMIPKEGHHMP && !hCMEGELGGDA2.LADOMFNPHAO)
				{
					list3.Add(hCMEGELGGDA2);
				}
			}
			if (list3.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list3.Count);
				hCMEGELGGDA = list3.get_Item(index);
			}
			else if (list.Count > 0)
			{
				int index2 = UnityEngine.Random.Range(0, list.Count);
				hCMEGELGGDA = list.get_Item(index2);
			}
			else
			{
				int index3 = UnityEngine.Random.Range(0, list2.Count);
				hCMEGELGGDA = list2.get_Item(index3);
			}
		}
		if (hCMEGELGGDA == null || !(hCMEGELGGDA is IMIPKEGHHMP))
		{
			IReadOnlyList<IMIPKEGHHMP> readOnlyList = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.CGJHIIJCHAI();
			if (readOnlyList.Count > 0)
			{
				hCMEGELGGDA = readOnlyList.get_Item(0);
			}
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
		Singleton<MessageSystemEx>.Instance.SendMessage(687u, null);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BHENDENNKBB();
		foreach (KeyValuePair<long, BIGJNAILOBD> item in Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JKJBKMHKIKK)
		{
			item.Value.GCOIBHGFMOC();
		}
		Singleton<INILNBIPACN>.Instance.GCOIBHGFMOC();
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.HCLHDBKIEJN.BHENDENNKBB();
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.BHENDENNKBB();
		Singleton<KOOODOBOGBA>.Instance.PALIDJMBLNP(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		DALEILMPKEK = hCMEGELGGDA;
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(MDAEMGHOEGA());
	}

	public void Update()
	{
		if ((bool)EOAJPFMPHOC)
		{
			double num = EOAJPFMPHOC.duration - EOAJPFMPHOC.time;
			if (!PMAENOFOIHA && num == 0.0)
			{
				PMAENOFOIHA = true;
				EOAJPFMPHOC.gameObject.SetActive(value: false);
				IIFJMNHDCMB.gameObject.SetActive(value: true);
				IIFJMNHDCMB.Play();
			}
		}
	}

	private void HJONPMMPHPJ()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			Dictionary<int, Action> dictionary = JFFEAICEGIB();
			IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
			if (lOADBBADNNB != null && lOADBBADNNB.DCNCKLOKFJM == OCHNGDJDAHH.Update && !(lOADBBADNNB is IIOGOAAHIJH))
			{
				if (dictionary.TryGetValue(GGDJHIIDFHN.NLCEOGLCJCH, out var value))
				{
					value();
				}
				else if (!CMJDINJAECO())
				{
					MLHCLINFMEK();
				}
			}
			GCKEKIHDCJN = false;
			Singleton<MGBNOPPFPEK>.Instance.KCICICOFFCI();
		});
	}

	public void CCFOMIPHJFG(KJLCJGNNNKL OONDKLOOFHB)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(11, OONDKLOOFHB.AKKIOHAPEMJ, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void IJGIKNEIGIH()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			if (PJGHDCBAPCJ?.HANLLKICLBO?.ControlFight != null)
			{
				LCDPPDDNNMK controlFight = PJGHDCBAPCJ.HANLLKICLBO.ControlFight;
				uint dONIJOKCEHD = controlFight.NIGNAOPNOIE;
				uint aABOHNOOMCM = controlFight.AABOHNOOMCM;
				HJFEJIAOIBL hJFEJIAOIBL = new HJFEJIAOIBL(0, controlFight, dONIJOKCEHD, aABOHNOOMCM);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISettlementControlFightDialog, new object[6] { true, GGDJHIIDFHN, PJGHDCBAPCJ, CAOHDDBHFNL, IDGMEJEOHHP, hJFEJIAOIBL });
			}
		});
	}

	private void ACAJKAEONJB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BBJHNBDHHOI = (long)IHIJNGMLPPK.PGLIFEADPLM;
	}

	private bool DBGABOALBDM()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void PNGDIELKGHH(OIJGDINJGNE.LBMNKGFMMNC BLBAOLKJKLI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreSpecialSettlementPanel, BLBAOLKJKLI);
	}

	private void LIBIGKAHACC()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPVPCombatDefeat, new object[4] { true, GGDJHIIDFHN, PJGHDCBAPCJ, CAOHDDBHFNL });
	}

	private void OEOIHHKGOAG(HCMEGELGGDA IOJPEFJHEJM)
	{
		EOEBCBLLMLO = false;
		Dictionary<uint, uint> dJHPNGODINL = null;
		HBNAENDIDKG aEIHLNILLBN = null;
		EDAIMMMNBCO eDAIMMMNBCO = null;
		if (GGDJHIIDFHN != null && PJGHDCBAPCJ != null && GGDJHIIDFHN.PAPJDGEPNMB == 63 && PJGHDCBAPCJ.AKKIOHAPEMJ == EGAHAJMOIEO.Lose)
		{
			uint num = 0u;
			if (LKPKEOCIFAI.GKAMLPIDIHB.GetDataById(GGDJHIIDFHN.BJHIGAPDGBP) != null)
			{
				num = LKPKEOCIFAI.GKAMLPIDIHB.GetDataById(GGDJHIIDFHN.BJHIGAPDGBP).OINLJGAIAHL;
			}
			KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(num);
			if (dataById != null)
			{
				aEIHLNILLBN = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById.DMNKAJIIKHO);
			}
			HAODNGLLBBH = new MNLCOEFAPKJ(0, num, dataById.DMNKAJIIKHO, 0u, 0u, BNAHFCALABP: true, 786444u, 0u, DGFNGDCIDMG: false, EHOBNAJBCIL: false, KHLPPBLHHFP: false, 0, null, null, LPHAKJKCELJ: true);
			eDAIMMMNBCO = HAODNGLLBBH.JOPHHGNACBO as EDAIMMMNBCO;
			HAODNGLLBBH.KBJKNDFOAPD();
			AOHBKIPJOEM = eDAIMMMNBCO;
		}
		else
		{
			LMINGDBBECB lMINGDBBECB = null;
			LNJCOKGPMCH lNJCOKGPMCH = null;
			if (GGDJHIIDFHN != null)
			{
				lNJCOKGPMCH = LKPKEOCIFAI.JDOHNDEIBGA.GetDataById(GGDJHIIDFHN.BJHIGAPDGBP, ignoreEmpty: true);
			}
			if (lNJCOKGPMCH != null && lNJCOKGPMCH.BJHIGAPDGBP.Count > 0)
			{
				RepeatedField<uint> repeatedField = lNJCOKGPMCH.BJHIGAPDGBP;
				uint num2 = uint.MaxValue;
				foreach (uint item in repeatedField)
				{
					if (num2 > item)
					{
						num2 = item;
					}
				}
				lMINGDBBECB = LKPKEOCIFAI.LKHLLNDLJBC.GetDataById(num2);
				bool flag = lMINGDBBECB.HPDKHEDKEFP;
				uint num3 = 0u;
				Dictionary<uint, uint> dictionary = null;
				IList<uint> list = null;
				IList<uint> list2 = null;
				uint num4 = 0u;
				uint num5 = 0u;
				OOEDOMCFFAM oOEDOMCFFAM = null;
				if (flag)
				{
					EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL.get_Item(0);
					ODMGFDOMPLB = eOICOPLMKAL.OMPKIALFHKL;
					num3 = eOICOPLMKAL.GOOJKACKHMK.CMJCEJMNODO;
					num5 = eOICOPLMKAL.BOHJCMEPBHO;
					oOEDOMCFFAM = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num5);
					dictionary = oOEDOMCFFAM.CLNBDIDKEEM(eOICOPLMKAL.DHANAGEHHOM.HJAMBANEMFE);
					list = eOICOPLMKAL.GOOJKACKHMK.DKDOMIBBDEE;
					list2 = eOICOPLMKAL.GOOJKACKHMK.NDKENKKMGNK;
					num4 = eOICOPLMKAL.GOOJKACKHMK.PPELAJBDGDG;
				}
				else
				{
					ODMGFDOMPLB = lMINGDBBECB.OMPKIALFHKL;
					num3 = lMINGDBBECB.HOHEFNPLCLH;
					num5 = lMINGDBBECB.LCGJGHODNLB;
					oOEDOMCFFAM = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num5);
					dictionary = new Dictionary<uint, uint>();
					foreach (KeyValuePair<uint, uint> item2 in lMINGDBBECB.ICJONJNACNG)
					{
						dictionary.Add(item2.Key, item2.Value);
					}
					list = lMINGDBBECB.JGFJALEAGJM;
					list2 = lMINGDBBECB.BLKIFJEDFLL;
					num4 = lMINGDBBECB.CMNLKANEFNO;
				}
				aEIHLNILLBN = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(oOEDOMCFFAM.MMLHFJHBGHG);
				dJHPNGODINL = dictionary;
				HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(num3, list, list2, HOLJOACHMPG: true, num4);
				HAODNGLLBBH = new MNLCOEFAPKJ(0, ODMGFDOMPLB, oOEDOMCFFAM.DHHOFLAJEIH, 0u, BNAHFCALABP: true, 0u, oOEDOMCFFAM.IHCHOJFOAAJ, DGFNGDCIDMG: false, EHOBNAJBCIL: false, KHLPPBLHHFP: false, 0, eGPCDADEGAM, dictionary);
				eDAIMMMNBCO = HAODNGLLBBH.JOPHHGNACBO as EDAIMMMNBCO;
				HAODNGLLBBH.KBJKNDFOAPD();
				KDBMMHFJHPO dataById2 = LKPKEOCIFAI.JGDKEIMBOJE.GetDataById(oOEDOMCFFAM.MMLHFJHBGHG);
				if (dataById2 != null && dataById2.BLFHCKIEJKM != 0)
				{
					AEKFOBHKCNL dataById3 = LKPKEOCIFAI.PJFPNMEHFBF.GetDataById(dataById2.BLFHCKIEJKM);
					if (dataById3 != null)
					{
						CGBMGEDJEOK.GIHGGCIHBLK(dataById3.GMCCHNAFGMJ.BGEHJPHGIKO(), (GameObject)eDAIMMMNBCO.JLJJLHALGAD);
					}
				}
				AOHBKIPJOEM = eDAIMMMNBCO;
				EOEBCBLLMLO = true;
			}
			else if (IOJPEFJHEJM.BOJNNPENBGF.NMNNDHHFFIC != "Avatar")
			{
				EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(1017L);
				ODMGFDOMPLB = 1017u;
				OOEDOMCFFAM dataById4 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(eOICOPLMKAL2.BOHJCMEPBHO);
				aEIHLNILLBN = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(eOICOPLMKAL2.DHHOFLAJEIH);
				PCODPEIDJAH dataById5 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(1017L);
				HAODNGLLBBH = new MNLCOEFAPKJ(0, dataById5.IHCHOJFOAAJ, dataById4.DHHOFLAJEIH, 0u, dataById5.FBCJAAKEGHB, BNAHFCALABP: true, 786444u, dataById4.IHCHOJFOAAJ, DGFNGDCIDMG: false, EHOBNAJBCIL: false, KHLPPBLHHFP: false, 0);
				dJHPNGODINL = dataById4.CLNBDIDKEEM(HAODNGLLBBH.EBIOPCOGKMC.HJAMBANEMFE);
				eDAIMMMNBCO = HAODNGLLBBH.JOPHHGNACBO as EDAIMMMNBCO;
				HAODNGLLBBH.KBJKNDFOAPD();
				AOHBKIPJOEM = eDAIMMMNBCO;
			}
			else
			{
				DALEILMPKEK.AMKNLFKIFDO(PEJCAMCAJGM.eWin);
				aEIHLNILLBN = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(IOJPEFJHEJM.MPFHIJHNEIP);
				IMIPKEGHHMP iMIPKEGHHMP = DALEILMPKEK as IMIPKEGHHMP;
				dJHPNGODINL = iMIPKEGHHMP.EBIOPCOGKMC.JKBFIAPPDKF.CLNBDIDKEEM(iMIPKEGHHMP.EBIOPCOGKMC.HJAMBANEMFE);
				LOFAFFKBFAG nGCFMHOJJAH = new LOFAFFKBFAG(OIKBOGPMPMI: false, DEDMOHPPFOD: true, BINGCINBMBG: true);
				eDAIMMMNBCO = (AOHBKIPJOEM = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.ALNNMLLBAKD(IOJPEFJHEJM, IOJPEFJHEJM.MPFHIJHNEIP, IOJPEFJHEJM.GEHDGIPELJC, IOJPEFJHEJM.GOOJKACKHMK, KLFLCLAAAAC.eGun, KBEBLHEANKM.HFBHJCMDEBI, null, NGBDPOEPMGK: false, iMIPKEGHHMP.EBIOPCOGKMC.KANONCMHDLH(), LDNLLAHEDIE: false, nGCFMHOJJAH));
				ODMGFDOMPLB = IOJPEFJHEJM.MPFHIJHNEIP;
			}
		}
		TransformConstraint transformConstraint = (eDAIMMMNBCO.JLJJLHALGAD as GameObject)?.GetComponentInChildren<TransformConstraint>();
		if (transformConstraint != null)
		{
			transformConstraint.enabled = false;
		}
		eDAIMMMNBCO?.LNALFBKLEBA(DOPNDNCHIAB: false);
		GameObject gameObject = eDAIMMMNBCO?.JLJJLHALGAD as GameObject;
		if (gameObject != null)
		{
			ALPJOPIBECH(gameObject);
		}
		if (GGDJHIIDFHN.PAPJDGEPNMB == 63 && PJGHDCBAPCJ.AKKIOHAPEMJ == EGAHAJMOIEO.Lose)
		{
			LJMBJGEHJJC(eDAIMMMNBCO.JLJJLHALGAD as GameObject, aEIHLNILLBN, GGDJHIIDFHN.BJHIGAPDGBP);
		}
		else
		{
			LJMBJGEHJJC(eDAIMMMNBCO.JLJJLHALGAD as GameObject, aEIHLNILLBN, 0u, dJHPNGODINL);
		}
	}

	private static CNIHEGJDDHA CCDMJLMPEGJ(uint IPOPMAMCKGL)
	{
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IPOPMAMCKGL, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		using (IEnumerator<uint> enumerator = dataById.FJMIGGHJDHN.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				CNIHEGJDDHA dataById2 = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(current, ignoreEmpty: true);
				if (dataById2 == null)
				{
					return null;
				}
				if (!Singleton<ANLAMDLLMCM>.Instance.JHIENMAPIJD(dataById2.DDEBGGPJONC))
				{
					return null;
				}
				if (dataById2.PAPJDGEPNMB == 2 && !LKPKEOCIFAI.NFHGNKKDPII.DGEFCFFDLKL.Contains(IPOPMAMCKGL))
				{
					return null;
				}
				return dataById2;
			}
		}
		return null;
	}

	private void ALPJOPIBECH(GameObject PEDANDMBJDE)
	{
		if (PEDANDMBJDE == null)
		{
			return;
		}
		NKAPODBNNNN = new Dictionary<Renderer, ShadowCastingMode>();
		SkinnedMeshRenderer[] componentsInChildren = PEDANDMBJDE.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (!(skinnedMeshRenderer == null) && skinnedMeshRenderer.gameObject.name.ToLower().Contains("_hair"))
			{
				NKAPODBNNNN.set_Item((Renderer)skinnedMeshRenderer, skinnedMeshRenderer.shadowCastingMode);
				skinnedMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			}
		}
	}

	private void EIFHKBHCDOE()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is CEGMFEDDFFH)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleWeeklyBossWinPanel, new object[4] { true, GGDJHIIDFHN, PJGHDCBAPCJ, CAOHDDBHFNL });
		}
	}

	private void PLOCFDCADPK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIBattleDefeatPanel);
		if (PJGHDCBAPCJ?.HANLLKICLBO?.ControlFight != null)
		{
			LCDPPDDNNMK controlFight = PJGHDCBAPCJ.HANLLKICLBO.ControlFight;
			uint dONIJOKCEHD = controlFight.NIGNAOPNOIE;
			uint aABOHNOOMCM = controlFight.AABOHNOOMCM;
			HJFEJIAOIBL hJFEJIAOIBL = new HJFEJIAOIBL(0, controlFight, dONIJOKCEHD, aABOHNOOMCM);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISettlementControlFightDialog, new object[6] { true, GGDJHIIDFHN, PJGHDCBAPCJ, CAOHDDBHFNL, IDGMEJEOHHP, hJFEJIAOIBL });
		}
	}

	private void COJNNHCDABI()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JJPFELPADHE)
		{
			MLHCLINFMEK();
		}
		else if (PJGHDCBAPCJ?.HANLLKICLBO?.EndlessTower != null)
		{
			EINNGOPADBF endlessTower = PJGHDCBAPCJ.HANLLKICLBO.EndlessTower;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerSettlementDialog, new object[8]
			{
				true,
				GGDJHIIDFHN,
				PJGHDCBAPCJ,
				CAOHDDBHFNL,
				IDGMEJEOHHP,
				EGHADHBGELB,
				EOBKJOJDOMM,
				new CHBKHAOAPLC.KMELAIPANJJ
				{
					KPHCPDGPJBC = endlessTower.KPHCPDGPJBC,
					PHFCPKNENHD = endlessTower.PHFCPKNENHD,
					MBKDIPHKEFF = endlessTower.MBKDIPHKEFF.ToList(),
					EPDMNIHLPHF = true,
					KKMFANPAHMM = PJGHDCBAPCJ
				}
			});
		}
	}

	public void CNPBKPOBKKB(HNOIJIAPLAD DMLAAAJAFLL, uint IHCHOJFOAAJ)
	{
		GGDJHIIDFHN = DMLAAAJAFLL;
		IDGMEJEOHHP = IHCHOJFOAAJ;
	}

	public BFKNODAKDKC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(629u, ACAJKAEONJB);
	}

	private static uint IADJEMMCAGO(uint PAPNJOHELJJ)
	{
		OBNDPEFMLBD dataById = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(PAPNJOHELJJ + 1, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0u;
		}
		OBNDPEFMLBD dataById2 = LKPKEOCIFAI.HJACKGNMAOD.GetDataById(PAPNJOHELJJ);
		if (dataById2 != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(dataById2.BJHIGAPDGBP, NOFFPLPFIDD: false);
			if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				return dataById.BJHIGAPDGBP;
			}
		}
		return 0u;
	}

	private Dictionary<int, Action> JFFEAICEGIB()
	{
		return new Dictionary<int, Action>
		{
			{ 51, IJGIKNEIGIH },
			{ 73, COJNNHCDABI }
		};
	}

	private Dictionary<IPJEBGDPLAL, Action> IIJKCNACDHA()
	{
		return new Dictionary<IPJEBGDPLAL, Action>
		{
			{
				IPJEBGDPLAL.WeeklyStage,
				EIFHKBHCDOE
			},
			{
				IPJEBGDPLAL.NrtpvpStage,
				LIBIGKAHACC
			},
			{
				IPJEBGDPLAL.InfiniteStage,
				PLOCFDCADPK
			},
			{
				IPJEBGDPLAL.EventScoreStage,
				BOFPJONPJDL
			},
			{
				IPJEBGDPLAL.EndlessTowerStage,
				KILJJBAKGGD
			}
		};
	}

	private void JNIJNNBMHIK()
	{
		if (GGDJHIIDFHN.PFIHIPFBJPN == 1 && GGDJHIIDFHN.NLCEOGLCJCH != 20)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(677u, null);
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleDefeatPanel, new object[6] { false, GGDJHIIDFHN, PJGHDCBAPCJ, CAOHDDBHFNL, IDGMEJEOHHP, GJLEPOGNBNM });
	}

	private void KILJJBAKGGD()
	{
	}

	private void BLKMLNCJPID(PlayableDirector EOAJPFMPHOC, uint KLJHMGFHEJD, uint CLEJHENANDK, Animator JODIKCJCEIP, uint BOHJCMEPBHO, Dictionary<uint, uint> DJHPNGODINL)
	{
		bool dMMEEGPIEGH = Singleton<JPNCPBHPNLA>.Instance.GKPPPLJANMI(KLJHMGFHEJD, CLEJHENANDK);
		bool hGJBNJAKENI = Singleton<JPNCPBHPNLA>.Instance.FIHAGECDHMC(KLJHMGFHEJD, CLEJHENANDK);
		if (BOHJCMEPBHO != 0)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BOHJCMEPBHO);
			if (dataById != null)
			{
				FEBFGMODJPK.NAPEBHPKMDG(EOAJPFMPHOC, JODIKCJCEIP, dataById.HACANAMJBIG, MOOEAIDOGJM: false, hGJBNJAKENI, dMMEEGPIEGH);
			}
			BMMDFPOMILL.EAFKFOIONPD(EOAJPFMPHOC.gameObject, BOHJCMEPBHO, DJHPNGODINL);
		}
		if (GGDJHIIDFHN.PAPJDGEPNMB == 63 && PJGHDCBAPCJ.AKKIOHAPEMJ == EGAHAJMOIEO.Lose)
		{
			foreach (PlayableBinding output in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (output.streamName.Contains("Character"))
				{
					EOAJPFMPHOC.SetGenericBinding(output.sourceObject, JODIKCJCEIP);
				}
			}
			EOAJPFMPHOC.RebuildGraph();
		}
		if (AOHBKIPJOEM != null && AOHBKIPJOEM.HFDJAMHIMAA<ModelLgpBehaviour>() != null)
		{
			foreach (PlayableBinding output2 in EOAJPFMPHOC.playableAsset.outputs)
			{
				if (output2.streamName.Contains("Load Effect Track") || output2.streamName.Contains("PlayerCostumeEffect"))
				{
					EOAJPFMPHOC.SetGenericBinding(output2.sourceObject, AOHBKIPJOEM.HFDJAMHIMAA<ModelLgpBehaviour>());
				}
			}
		}
		EOAJPFMPHOC.playOnAwake = false;
		EOAJPFMPHOC.initialTime = 0.02;
	}

	private void AHHADIBCMJH()
	{
		if (NKAPODBNNNN == null)
		{
			return;
		}
		foreach (KeyValuePair<Renderer, ShadowCastingMode> item in NKAPODBNNNN)
		{
			if (item.Key != null && !item.Key.Equals(null))
			{
				item.Key.shadowCastingMode = item.Value;
			}
		}
		NKAPODBNNNN.Clear();
		NKAPODBNNNN = null;
	}

	public void GCOIBHGFMOC()
	{
		AHHADIBCMJH();
		Singleton<MessageSystemEx>.Instance.RemoveListener(629u, ACAJKAEONJB);
		PJGHDCBAPCJ = null;
		EGHADHBGELB = null;
		EOBKJOJDOMM = null;
		GGDJHIIDFHN = null;
		if (COOACLAFIJN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(COOACLAFIJN);
			COOACLAFIJN = null;
		}
		if (PLKHFCIPFNB != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PLKHFCIPFNB);
			PLKHFCIPFNB = null;
		}
		if (AJKNPDCGGAH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AJKNPDCGGAH);
			AJKNPDCGGAH = null;
		}
		if (JFFEHEKCNGH != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JFFEHEKCNGH);
			JFFEHEKCNGH = null;
		}
		if (MODIIMMIKEJ != null)
		{
			MODIIMMIKEJ.GCOIBHGFMOC();
			MODIIMMIKEJ = null;
		}
		foreach (EDAIMMMNBCO item in OMCPLOODIEF)
		{
			item.GCOIBHGFMOC();
		}
		OMCPLOODIEF.Clear();
		GCKEKIHDCJN = false;
		if (IIFJMNHDCMB != null)
		{
			FEBFGMODJPK.CBBIOKLAKDP(IIFJMNHDCMB);
		}
		if (EOAJPFMPHOC != null)
		{
			FEBFGMODJPK.CBBIOKLAKDP(EOAJPFMPHOC);
		}
		EOEBCBLLMLO = false;
	}

	public void MLGCGGPHIMG(JFOJBINEEHF.JKKFCDJEGIA BLBAOLKJKLI)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDarkzoneExploreSettlementPanel, BLBAOLKJKLI);
	}

	public static CNIHEGJDDHA NMAABJDIGLD(IPJEBGDPLAL FHHHHHIMABG, uint IHCHOJFOAAJ, out bool IHLBNNCELJB)
	{
		IHLBNNCELJB = false;
		switch (FHHHHHIMABG)
		{
		case IPJEBGDPLAL.NormalStage:
		case IPJEBGDPLAL.SequenceStage:
		case IPJEBGDPLAL.EventStage:
		case IPJEBGDPLAL.RogueStage:
		case IPJEBGDPLAL.RougeStageV2:
			return CCDMJLMPEGJ(IHCHOJFOAAJ);
		default:
			return null;
		}
	}

	public static GameObject PHJDLEJBGBD(HNOIJIAPLAD PLIAKPIMEOB)
	{
		GameObject gameObject = GameObject.Find("GameEndPoint");
		if (gameObject == null)
		{
			UnityEngine.Debug.LogError("胜利结算异常,场景" + SceneManager.GetActiveScene().name + " 找不到节点GameEndPoint, 请关卡确认!");
			gameObject = new GameObject("GameEndPoint_Error");
			gameObject.transform.position = Vector3.zero;
		}
		else if (PLIAKPIMEOB != null)
		{
			string n = $"_{PLIAKPIMEOB.IPAAIIGIIAF}_{PLIAKPIMEOB.KJBBMPMNNEI}".ToLower();
			Transform transform = gameObject.transform.Find(n);
			if (transform != null)
			{
				gameObject = transform.gameObject;
			}
		}
		return gameObject;
	}

	public bool AIKNGJMOEGA()
	{
		if (GGDJHIIDFHN == null)
		{
			return true;
		}
		int num = GGDJHIIDFHN.PAPJDGEPNMB;
		if (num == 73)
		{
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private void GHIDCJCLAKJ(object BPHHALPPCME)
	{
		Dictionary<int, Action> dictionary = JFFEAICEGIB();
		IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
		if (lOADBBADNNB != null && lOADBBADNNB.DCNCKLOKFJM == OCHNGDJDAHH.Update && !(lOADBBADNNB is IIOGOAAHIJH))
		{
			if (dictionary.TryGetValue(GGDJHIIDFHN.NLCEOGLCJCH, out var value))
			{
				value();
			}
			else if (!CMJDINJAECO())
			{
				MLHCLINFMEK();
			}
		}
		GCKEKIHDCJN = false;
		Singleton<MGBNOPPFPEK>.Instance.KCICICOFFCI();
	}

	private void KJGMLMDABCK()
	{
		if (Singleton<OGNDAJIEOHA>.Instance != null)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI != null)
			{
				foreach (KeyValuePair<long, GEDOJPFMCMG> item in Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OLIDDNBAMOL)
				{
					if (item.Value is HCMEGELGGDA { LADOMFNPHAO: false, JEMOHMDKCNI: not null } hCMEGELGGDA)
					{
						hCMEGELGGDA.JEMOHMDKCNI.OGBAHCALEMB = true;
					}
				}
			}
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE != null)
			{
				foreach (KeyValuePair<long, GAAJGCNDHEC> item2 in Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.IINLELPBAPI)
				{
					if (!item2.Value.FPLKIAJEPHG && item2.Value.AEMIODFJKKJ != null)
					{
						item2.Value.AEMIODFJKKJ.FPNPPHIPMGF(IMBDBDFDNLH: false);
					}
				}
			}
		}
		if (Singleton<AHNCODGNMBN>.Instance != null)
		{
			foreach (KeyValuePair<int, KPGPJBGMJON> item3 in Singleton<AHNCODGNMBN>.Instance.BFPBHKACFKB)
			{
				if (item3.Value != null)
				{
					item3.Value.NMFPABAAILM();
				}
			}
			foreach (KeyValuePair<int, KGOBFJEEKGN> item4 in Singleton<AHNCODGNMBN>.Instance.EECBMBKIIHD)
			{
				if (item4.Value != null)
				{
					item4.Value.NMFPABAAILM();
					item4.Value.GCOIBHGFMOC();
				}
			}
			foreach (KeyValuePair<uint, CAHGGMPHJHB> item5 in Singleton<AHNCODGNMBN>.Instance.HOEDIMDPGMA)
			{
				if (item5.Value != null)
				{
					item5.Value.PAGFAABHEIO();
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(696u, false);
		if (Singleton<BACPBJAAMDE>.Instance != null)
		{
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
			Singleton<BACPBJAAMDE>.Instance.KGLBMNBHBCE();
		}
		Singleton<OGNDAJIEOHA>.Instance?.IMGJCKONECM?.LPKIKJLHIMG?.OKMFELMAADJ();
		CGBMGEDJEOK.FHDBJEBELGP(16);
		CGBMGEDJEOK.GIHGGCIHBLK(90090);
		if (Singleton<OGNDAJIEOHA>.Instance != null)
		{
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HGINJPHMCPM = false;
		}
	}

	private void LJMBJGEHJJC(GameObject BPNAMLNEDMJ, HBNAENDIDKG AEIHLNILLBN, uint LAEKFILDHAB = 0u, Dictionary<uint, uint> DJHPNGODINL = null)
	{
		EANLGNOHIBE = PHJDLEJBGBD(GGDJHIIDFHN);
		AJKNPDCGGAH = Singleton<JIHMNDGPNMF>.Instance.NCMNDICMHNH("ResultPerformance/GameEndShow");
		AJKNPDCGGAH.transform.SetParent(EANLGNOHIBE.transform, worldPositionStays: false);
		GameOverShowCtrl component = AJKNPDCGGAH.GetComponent<GameOverShowCtrl>();
		CriLipsShapeForAtomSource componentInChildren = BPNAMLNEDMJ.GetComponentInChildren<CriLipsShapeForAtomSource>();
		if (componentInChildren != null)
		{
			if (CriWareAudioController.IMEHFOJFKKB == null)
			{
				return;
			}
			CriWareAudioController.IMEHFOJFKKB.characterSource.BIOFEJMNAIB.player.StopWithoutReleaseTime();
			if (componentInChildren.enabled && componentInChildren.atomAnalyzer != null)
			{
				componentInChildren.AttachToAtomSource(CriWareAudioController.IMEHFOJFKKB.characterSource.BIOFEJMNAIB);
			}
			else
			{
				componentInChildren.source = CriWareAudioController.IMEHFOJFKKB.characterSource.BIOFEJMNAIB;
				componentInChildren.enabled = true;
			}
			componentInChildren.samplingRate = 48000;
		}
		string text = AEIHLNILLBN.CCBHNBCDEEE;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			if (array.Length == 3)
			{
				AJKNPDCGGAH.transform.localEulerAngles = new Vector3(float.Parse(array[0]), float.Parse(array[1]), float.Parse(array[2]));
			}
		}
		Transform transform = BPNAMLNEDMJ.transform;
		transform.SetParent(component.Points.get_Item(0), worldPositionStays: false);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		if (AOHBKIPJOEM != null)
		{
			OMCPLOODIEF.Add(AOHBKIPJOEM);
		}
		string text2 = string.Empty;
		uint num = 1017u;
		if (DALEILMPKEK != null && AOHBKIPJOEM != null)
		{
			if (EOEBCBLLMLO)
			{
				num = HAODNGLLBBH.EBIOPCOGKMC.JKBFIAPPDKF.AHIMLLJCLLP;
				text2 = HAODNGLLBBH.EBIOPCOGKMC.JKBFIAPPDKF.AALGIMEMDCD;
			}
			else if (DALEILMPKEK.BOJNNPENBGF.NMNNDHHFFIC != "Avatar")
			{
				num = 1017u;
				OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(HAODNGLLBBH.EBIOPCOGKMC.LCGJGHODNLB);
				if (dataById != null)
				{
					text2 = dataById.AALGIMEMDCD;
				}
			}
			else
			{
				num = (DALEILMPKEK as IMIPKEGHHMP).EBIOPCOGKMC.JKBFIAPPDKF.AFALBEJNOGK;
				text2 = (DALEILMPKEK as IMIPKEGHHMP).EBIOPCOGKMC.JKBFIAPPDKF.AALGIMEMDCD;
			}
		}
		else
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(HOOKKGHPFKJ);
			num = HOOKKGHPFKJ;
			if (eOICOPLMKAL != null)
			{
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(eOICOPLMKAL.BOHJCMEPBHO);
				if (dataById2 != null)
				{
					text2 = dataById2.AALGIMEMDCD;
				}
			}
		}
		if (LAEKFILDHAB == 0)
		{
			HDPIPHPJHBL(BPNAMLNEDMJ, num, LHAKAMMMCHM: true);
		}
		string text3;
		if (LAEKFILDHAB == 0)
		{
			text3 = $"{text2}/c_{text2}_Ending";
			string lJOKKHADJFE = $"{text2}/c_{text2}_EndingIdle";
			COOACLAFIJN = Singleton<JIHMNDGPNMF>.Instance.JLBDBEKGABD(text3);
			JFFEHEKCNGH = Singleton<JIHMNDGPNMF>.Instance.JLBDBEKGABD(lJOKKHADJFE);
		}
		else
		{
			MLHMJKAIMIH dataById3 = LKPKEOCIFAI.GKAMLPIDIHB.GetDataById(LAEKFILDHAB);
			text3 = dataById3.NIODLFDOOOE;
			string lJOKKHADJFE = dataById3.JNNDHPJDNBO;
			COOACLAFIJN = Singleton<JIHMNDGPNMF>.Instance.CPGMCIAPIKN(text3);
			JFFEHEKCNGH = Singleton<JIHMNDGPNMF>.Instance.CPGMCIAPIKN(lJOKKHADJFE);
		}
		if (COOACLAFIJN == null || JFFEHEKCNGH == null)
		{
			UnityEngine.Debug.LogError("胜利结算异常,相机名" + text3 + ", 请关卡确认!");
			COOACLAFIJN = Singleton<JIHMNDGPNMF>.Instance.NCMNDICMHNH("GameEndShow/Gameendshow_NemesisSSR01");
			JFFEHEKCNGH = Singleton<JIHMNDGPNMF>.Instance.NCMNDICMHNH("GameEndShow/Gameendshow_NemesisSSR01");
		}
		COOACLAFIJN.transform.SetParent(component.Points.get_Item(1), worldPositionStays: false);
		JFFEHEKCNGH.transform.SetParent(component.Points.get_Item(1), worldPositionStays: false);
		if (DALEILMPKEK != null && AOHBKIPJOEM != null)
		{
			if (GGDJHIIDFHN.PAPJDGEPNMB == 63 && PJGHDCBAPCJ.AKKIOHAPEMJ == EGAHAJMOIEO.Lose)
			{
				Animator jODIKCJCEIP = AOHBKIPJOEM.HFDJAMHIMAA<Animator>();
				uint kLJHMGFHEJD = 0u;
				uint jDKNMENIOLK = 0u;
				uint cLEJHENANDK = 0u;
				uint aAPCABNCGEA = LKPKEOCIFAI.GKAMLPIDIHB.GetDataById(LAEKFILDHAB).OINLJGAIAHL;
				BBAGMHDDMMK(COOACLAFIJN, JFFEHEKCNGH, kLJHMGFHEJD, cLEJHENANDK, jDKNMENIOLK, jODIKCJCEIP, DJHPNGODINL, aAPCABNCGEA);
			}
			else if (EOEBCBLLMLO)
			{
				Animator jODIKCJCEIP2 = AOHBKIPJOEM.HFDJAMHIMAA<Animator>();
				uint kLJHMGFHEJD2 = HAODNGLLBBH.PKOJJGANFBH;
				uint jDKNMENIOLK2 = HAODNGLLBBH.EBIOPCOGKMC.JKBFIAPPDKF.IHCHOJFOAAJ;
				uint cLEJHENANDK2 = HAODNGLLBBH.EGPCDADEGAM.HOHEFNPLCLH;
				BBAGMHDDMMK(COOACLAFIJN, JFFEHEKCNGH, kLJHMGFHEJD2, cLEJHENANDK2, jDKNMENIOLK2, jODIKCJCEIP2, DJHPNGODINL);
			}
			else if (DALEILMPKEK.BOJNNPENBGF.NMNNDHHFFIC != "Avatar")
			{
				Animator jODIKCJCEIP3 = AOHBKIPJOEM.HFDJAMHIMAA<Animator>();
				uint kLJHMGFHEJD3 = 1017u;
				uint jDKNMENIOLK3 = HAODNGLLBBH.EBIOPCOGKMC.JKBFIAPPDKF.IHCHOJFOAAJ;
				uint cLEJHENANDK3 = HAODNGLLBBH.EGPCDADEGAM.HOHEFNPLCLH;
				BBAGMHDDMMK(COOACLAFIJN, JFFEHEKCNGH, kLJHMGFHEJD3, cLEJHENANDK3, jDKNMENIOLK3, jODIKCJCEIP3, DJHPNGODINL);
			}
			else
			{
				Animator jODIKCJCEIP4 = AOHBKIPJOEM.HFDJAMHIMAA<Animator>();
				uint kLJHMGFHEJD4 = (uint)DALEILMPKEK.MCGAGLHLLPG;
				uint jDKNMENIOLK4 = (DALEILMPKEK as IMIPKEGHHMP).EBIOPCOGKMC.JKBFIAPPDKF.IHCHOJFOAAJ;
				uint cLEJHENANDK4 = DALEILMPKEK.GOOJKACKHMK.HOHEFNPLCLH;
				BBAGMHDDMMK(COOACLAFIJN, JFFEHEKCNGH, kLJHMGFHEJD4, cLEJHENANDK4, jDKNMENIOLK4, jODIKCJCEIP4, DJHPNGODINL);
			}
		}
		else
		{
			Animator component2 = MLNIFNKDOGK.GetComponent<Animator>();
			EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(HOOKKGHPFKJ);
			if (eOICOPLMKAL2 != null)
			{
				BBAGMHDDMMK(COOACLAFIJN, JFFEHEKCNGH, HOOKKGHPFKJ, eOICOPLMKAL2.GOOJKACKHMK.CMJCEJMNODO, eOICOPLMKAL2.BOHJCMEPBHO, component2, DJHPNGODINL);
			}
		}
		RandomEmotionCtrl componentInChildren2 = BPNAMLNEDMJ.GetComponentInChildren<RandomEmotionCtrl>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.FANBMNGPLKC();
		}
		if (JFFEHEKCNGH != null)
		{
			BKFPAPJGPAJ(JFFEHEKCNGH);
		}
		if (COOACLAFIJN != null)
		{
			BKFPAPJGPAJ(COOACLAFIJN);
		}
		if (AJKNPDCGGAH != null)
		{
			BKFPAPJGPAJ(AJKNPDCGGAH);
		}
		LODCustomGroup componentInChildren3 = BPNAMLNEDMJ.GetComponentInChildren<LODCustomGroup>();
		if (componentInChildren3 != null)
		{
			componentInChildren3.FOILKELLMPC(0, EEHMCOEDBDI: false, COCPLDFPOOD: true);
		}
	}

	public void CNPBKPOBKKB(HNOIJIAPLAD DMLAAAJAFLL)
	{
		GGDJHIIDFHN = DMLAAAJAFLL;
	}

	public static uint NFNMKMPFCKI(CNIHEGJDDHA BNAJAFLAEGH)
	{
		return BNAJAFLAEGH?.NLCEOGLCJCH ?? 0;
	}

	public void HMHHAFPMLND(GameObject JFLDLGDLELG, HBNAENDIDKG AEIHLNILLBN, uint OJEAADJOEEG)
	{
		GCKEKIHDCJN = true;
		NFMMPPKLDPM.LJADMMHEHPF = true;
		CGBMGEDJEOK.FHDBJEBELGP(62);
		CGBMGEDJEOK.GIHGGCIHBLK(90090);
		if (JFLDLGDLELG != null && AEIHLNILLBN != null)
		{
			MLNIFNKDOGK = JFLDLGDLELG;
			HOOKKGHPFKJ = OJEAADJOEEG;
			ODMGFDOMPLB = OJEAADJOEEG;
			LJMBJGEHJJC(JFLDLGDLELG, AEIHLNILLBN);
			JFLDLGDLELG.transform.position = EANLGNOHIBE.transform.position;
			JFLDLGDLELG.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		NFBKGLPBDJO();
	}

	private void BOFPJONPJDL()
	{
		if (GGDJHIIDFHN.PFIHIPFBJPN == 1 && GJLEPOGNBNM != JPKGADFIJAC.UserSetFinish)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(677u, null);
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
		}
	}

	public static CNIHEGJDDHA DIEADPPPIGK(uint IPOPMAMCKGL)
	{
		CNIHEGJDDHA dataById = LKPKEOCIFAI.JFCAOAOGKMG.GetDataById(IPOPMAMCKGL, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		return dataById;
	}

	public void ODALPMDIHKP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		KJGMLMDABCK();
		PJGHDCBAPCJ = (PCOILLAMMGA)IHIJNGMLPPK.PGLIFEADPLM;
		HJONPMMPHPJ();
	}

	private bool CMJDINJAECO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void BKFPAPJGPAJ(GameObject BPNAMLNEDMJ)
	{
		PlayableDirector component = BPNAMLNEDMJ.GetComponent<PlayableDirector>();
		if ((bool)component)
		{
			foreach (PlayableBinding output in component.playableAsset.outputs)
			{
				if (output.streamName.Contains("Control Track"))
				{
					(output.sourceObject as TrackAsset).muted = true;
				}
				if (output.streamName.Contains("fire"))
				{
					(output.sourceObject as TrackAsset).muted = false;
				}
			}
		}
		Transform[] componentsInChildren = BPNAMLNEDMJ.transform.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform != null && (transform.gameObject.name == "glow_boli" || transform.gameObject.name == "FX_fog"))
			{
				UnityEngine.Object.DestroyImmediate(transform.gameObject);
			}
		}
	}

	public void JGOAMCJOGAH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GCKEKIHDCJN = true;
		CAOHDDBHFNL = (uint)IHIJNGMLPPK.NGKDJOAJPGD;
		PJGHDCBAPCJ = (PCOILLAMMGA)IHIJNGMLPPK.PGLIFEADPLM;
		GJLEPOGNBNM = (JPKGADFIJAC)IHIJNGMLPPK.JOKJKBCBJAG("FinishReason");
		IMHOCDOPHBO lOADBBADNNB = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB;
		if (lOADBBADNNB != null && lOADBBADNNB.DCNCKLOKFJM == OCHNGDJDAHH.Update)
		{
			Dictionary<IPJEBGDPLAL, Action> dictionary = IIJKCNACDHA();
			bool flag = dictionary.ContainsKey((IPJEBGDPLAL)GGDJHIIDFHN.PAPJDGEPNMB);
			if (flag)
			{
				IPJEBGDPLAL iPJEBGDPLAL = (IPJEBGDPLAL)GGDJHIIDFHN.PAPJDGEPNMB;
				if (iPJEBGDPLAL == IPJEBGDPLAL.EndlessTowerStage && (Singleton<OGNDAJIEOHA>.Instance?.MKFKIGOPDGB?.JJPFELPADHE ?? false))
				{
					flag = false;
				}
			}
			if (flag)
			{
				dictionary.get_Item((IPJEBGDPLAL)GGDJHIIDFHN.PAPJDGEPNMB)();
			}
			else if (!DBGABOALBDM())
			{
				JNIJNNBMHIK();
			}
		}
		EANGFBEADMB();
		GCKEKIHDCJN = false;
		Singleton<MGBNOPPFPEK>.Instance.KCICICOFFCI();
	}

	[IteratorStateMachine(typeof(NHIPANBBAHI))]
	private IEnumerator MDAEMGHOEGA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new NHIPANBBAHI(0)
		{
			_003C_003E4__this = this
		};
	}
}
