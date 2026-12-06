using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JADFKFJJPEG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class FDNGIHHLFLP
	{
		public string _HUDNameplatePath;

		public JADFKFJJPEG _003C_003E4__this;

		public string _PopupTextPath;

		public string _FoiblePath;

		public string _EarlyWarningPath;

		public FDNGIHHLFLP()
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

		internal AHCLGBHAOKD LOLAHEANDMD()
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(_HUDNameplatePath);
			gameObject.transform.SetParent(_003C_003E4__this.PIDJADOBKDB);
			AHCLGBHAOKD aHCLGBHAOKD = new AHCLGBHAOKD(gameObject.transform);
			aHCLGBHAOKD.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			aHCLGBHAOKD.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			aHCLGBHAOKD.IIOABMACGMK.transform.localScale = Vector3.one;
			aHCLGBHAOKD.AGHHMENBCAK(IDJOLHPECMD: true);
			return aHCLGBHAOKD;
		}

		internal DJOBCCPEDMB DHGJPFNJBKP()
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(_EarlyWarningPath);
			gameObject.transform.SetParent(_003C_003E4__this.DFNEBELGMDI);
			DJOBCCPEDMB dJOBCCPEDMB = new DJOBCCPEDMB(gameObject.transform, _003C_003E4__this.DFNEBELGMDI);
			dJOBCCPEDMB.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			dJOBCCPEDMB.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			dJOBCCPEDMB.IIOABMACGMK.transform.localScale = Vector3.one;
			dJOBCCPEDMB.AGHHMENBCAK(IDJOLHPECMD: true);
			return dJOBCCPEDMB;
		}

		internal DBDNMNAFNIL AEMJOHFNDKI()
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(_FoiblePath);
			gameObject.transform.SetParent(_003C_003E4__this.KMMAIAFDLMB);
			DBDNMNAFNIL dBDNMNAFNIL = new DBDNMNAFNIL(gameObject.transform, _003C_003E4__this.KMMAIAFDLMB);
			dBDNMNAFNIL.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			dBDNMNAFNIL.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			dBDNMNAFNIL.IIOABMACGMK.transform.localScale = Vector3.one;
			dBDNMNAFNIL.AGHHMENBCAK(IDJOLHPECMD: true);
			return dBDNMNAFNIL;
		}

		internal IBBNJEGIDCL CGAPBANLOCM()
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(_PopupTextPath);
			gameObject.transform.SetParent(_003C_003E4__this.GDGLJBLMDCP);
			IBBNJEGIDCL iBBNJEGIDCL = new IBBNJEGIDCL(gameObject.transform, _003C_003E4__this);
			iBBNJEGIDCL.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			iBBNJEGIDCL.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			iBBNJEGIDCL.IIOABMACGMK.transform.localScale = Vector3.one;
			iBBNJEGIDCL.AGHHMENBCAK(IDJOLHPECMD: true);
			return iBBNJEGIDCL;
		}
	}

	[CompilerGenerated]
	private sealed class JLCAKAPOEGO
	{
		public Transform scoreNode;

		public JADFKFJJPEG _003C_003E4__this;

		internal void NNFACKJLCIG(object obj)
		{
			scoreNode.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			_003C_003E4__this.DAHBODHOAND.Enqueue(scoreNode);
			if (_003C_003E4__this.HHFOAJDMHDE.Count > 0)
			{
				AJKNCHEJGEA aJKNCHEJGEA = _003C_003E4__this.HHFOAJDMHDE.Peek();
				if (aJKNCHEJGEA == null || aJKNCHEJGEA.LLLONELJNAG)
				{
					_003C_003E4__this.HHFOAJDMHDE.Dequeue();
				}
			}
		}

		public JLCAKAPOEGO()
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

	private global::OEKGBMGBGED<AHCLGBHAOKD> NCKBMJNOGEA;

	private global::OEKGBMGBGED<IBBNJEGIDCL> MICDCFDGMLE;

	private global::OEKGBMGBGED<DBDNMNAFNIL> KJNNNLGMPBJ;

	private global::OEKGBMGBGED<DJOBCCPEDMB> GPJNLNNMPDK;

	private List<IBBNJEGIDCL> LCEPCHCPFII = new List<IBBNJEGIDCL>();

	private List<DBDNMNAFNIL> HPEKLPBIAHE = new List<DBDNMNAFNIL>();

	private List<PAJHHBEOKAA> OHIACPAJOMG = new List<PAJHHBEOKAA>();

	private FPAEDBAHGFF IFJINHIKFGC;

	private AAGFPNLJNJN MFPPEMMAFMC;

	private AJNPPMLNMFF OCABDCOLCHI;

	private DLBHEFKAGNF NBNLPGPAHCD;

	private IPNKFKJMNBD AFFJMEHIAOG;

	private AHCLGBHAOKD HHHEEHAAIKN;

	private BKBPIIIMHKD PJPECCEGIHN;

	private KCCNJPMMHIE HJJMFMKHAHP;

	public float EGBJCMFIBAC = 0.2f + 0.8f * Singleton<JEJFJPOIEMN>.Instance.BBOFOKJLDJD;

	private float KMOCPKNAJMC;

	private bool AHBFNCKLGBF;

	private float DOLLNHPCGFE;

	private float KHBPANAJABM;

	private float LDCENFKEHMO;

	private float JNGIABMBMMF;

	private float BCMKCAEPJOC;

	private Vector3 MNINGHEOHOK;

	private Vector3 CMNCBEDDINE;

	public static bool OHFOCPOLLEI;

	private Vector3 NEFGLAIGJEI;

	private float EBNILLLBNMB;

	private float IAKBANDKHKE = 0.2f;

	private float HDACPCPHHNK = 30f;

	private float NENIBAICKHD = 100f;

	private float IIEOFBBELIP;

	private Camera OEABMEOBION;

	private RenderTexture INIBECEFMJG;

	private bool DNCNDAJEPHI;

	private bool JGKHNFNFFLD;

	private float HALEBNBCFJP;

	private RectTransform PIDJADOBKDB;

	private RectTransform GDGLJBLMDCP;

	private RectTransform KMMAIAFDLMB;

	private RectTransform DFNEBELGMDI;

	private JJDBODAGOPM ODDBPLPEGNF;

	private Vector3 IOEPFLAINOB;

	private FBOOJMJLJJO MDHMPHLFFHO;

	private FBOOJMJLJJO AOHMBNEDNLG;

	private FBOOJMJLJJO GDBFBKBCHDB;

	private FBOOJMJLJJO FMBCJLLDMGN;

	private LCEEHEILKCH ABMBDKOALLN;

	public int BHPGBPCEBHD;

	private Queue<Transform> DAHBODHOAND = new Queue<Transform>();

	private float PPDNDJMCNCD;

	private Queue<AJKNCHEJGEA> HHFOAJDMHDE = new Queue<AJKNCHEJGEA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Image NGOGCHFGOMB;

	private Image BPFMJGFLCLJ;

	private Image NALGFEGIOJM;

	private Text AEAEMNGPIFA;

	private Text FDMBBEGCDIE;

	private GFButton FFMKONOGMHJ;

	private Button PMACHALDANG;

	private Button FBCFJGAFANL;

	private Button MPNMMJMADMP;

	private ScrollListChild ONEEMDBPDIL;

	private ScrollListChild BIJEGFPKCGO;

	private RectTransform CEIIDCLGEDH;

	private Text GLJLDHDGHPI;

	private Text HGNKBIILIBD;

	private RectTransform FFNJBODJFFH;

	private Text DJEDNCJHCID;

	private SmoothMask CPJDAMFFEAG;

	private RectTransform AHOANAEOMJL;

	private RectTransform NEPBLBJCOOK;

	private RectTransform MLENOFHAEAG;

	private CanvasGroup CPGDMGKJCBC;

	private PCKeyComponent BGAHBEODJDA;

	private Animator INMDMONNOFL;

	private ScrollListChild PBDKEKHPLDM;

	private Animator FFAMAJGONBI;

	private SmoothMask AGOKBDPADPF;

	private ScrollListChild OJOKCDAFDBE;

	private Animation JMABJANAOMF;

	private RectTransform APPLGKGEINO;

	private Text BNLFELKKCJM;

	private Image LAPLMAKOKHJ;

	private Text GAPBBEOBNKF;

	private Text ACGNCFKMIPG;

	private Animator GFFNKGGPJEB;

	private RectTransform HCLKAEMHKOC;

	private RectTransform KPAMBGAEKPC;

	private Text BNNDBLPMKPB;

	private Animation NIIGGBOHPFC;

	private Text CODCJAHHAHH;

	private Button GILOAGMADGA;

	private Button EOGCFHCGDOA;

	private PCKeyComponent GAHCIDJAOLO;

	private CanvasGroup ECHCJPIBHIA;

	public void NLMGOFPBELF(int LOKMLJIFKIO)
	{
		JMABJANAOMF.Play();
		EJLCMKLFOIK(LOKMLJIFKIO);
	}

	public DJOBCCPEDMB PNOCNPHNOHE()
	{
		return GPJNLNNMPDK.FFIDBACBGBP();
	}

	public Vector2 NCCCOEBKFGH()
	{
		return RectTransformUtility.WorldToScreenPoint(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, ODDBPLPEGNF.IIOABMACGMK.position);
	}

	public void GAPAODDLENO()
	{
		FFNJBODJFFH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void FDKIFBOMNDA()
	{
		HJJMFMKHAHP = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.player.playerGun;
		IOEPFLAINOB = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.transform.eulerAngles;
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			HDACPCPHHNK = HJJMFMKHAHP.DBCDJHACIAG.LPKPDJFJHIK;
		}
		else
		{
			HDACPCPHHNK = HJJMFMKHAHP.DBCDJHACIAG.GJAKFCIMAIE;
		}
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Normal)
		{
			HGNKBIILIBD.text = HOMJKCMHFCE.OEFJKLGKDEC(410057);
		}
		else
		{
			HGNKBIILIBD.text = HOMJKCMHFCE.OEFJKLGKDEC(410022);
		}
		JMNKAHAFJKC(0.5f, (object BPNAMLNEDMJ) =>
		{
			AFFJMEHIAOG.OKJMCMBCJAJ();
		});
		ODDBPLPEGNF.LPGHBBNLIFA();
		DNCNDAJEPHI = HJJMFMKHAHP.DEMPCKPCKPG == GIFFKPOBHJF.SniperRifle;
		if (DNCNDAJEPHI)
		{
			INIBECEFMJG = new RenderTexture(512, 512, 24, RenderTextureFormat.ARGBHalf);
			Camera camera = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera;
			OEABMEOBION = UnityEngine.Object.Instantiate(camera, camera.transform, worldPositionStays: true);
			OEABMEOBION.transform.MDCAEBBOIKK();
			OEABMEOBION.targetTexture = INIBECEFMJG;
			OEABMEOBION.fieldOfView = HJJMFMKHAHP.DBCDJHACIAG.JKEFMIHDGDF;
			OEABMEOBION.tag = "Untagged";
			OEABMEOBION.depth = -1f;
			OEABMEOBION.cullingMask = ~(1 << KBEBLHEANKM.AKMOFLDCHOE);
			ODDBPLPEGNF.JCMABNEKKLP(INIBECEFMJG);
		}
		MDHMPHLFFHO = new FBOOJMJLJJO(FBCFJGAFANL.transform);
		MDHMPHLFFHO.HACMGHNIMIE();
		AOHMBNEDNLG = new FBOOJMJLJJO(MPNMMJMADMP.transform);
		AOHMBNEDNLG.HACMGHNIMIE();
		GDBFBKBCHDB = new FBOOJMJLJJO(GILOAGMADGA.transform);
		GDBFBKBCHDB.CLIJIKDEBBL();
		GDBFBKBCHDB.DNFHALJBKAI();
		FMBCJLLDMGN = new FBOOJMJLJJO(EOGCFHCGDOA.transform);
		FMBCJLLDMGN.CLIJIKDEBBL();
		FMBCJLLDMGN.DNFHALJBKAI();
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.player.NIIEPDIHKLE(HHHEEHAAIKN);
	}

	public void LGHHAJCCLMA()
	{
		PJPECCEGIHN.LGHHAJCCLMA();
	}

	protected override void FAGHHFMMNLH()
	{
		FDNGIHHLFLP CS_0024_003C_003E8__locals16 = new FDNGIHHLFLP();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OHFOCPOLLEI = false;
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = LIKGPBPHAHE;
		ButtonEventTriggerListener.GMBACJEEACH(PMACHALDANG).onPress = CCLNLJDACEO;
		ButtonEventTriggerListener.GMBACJEEACH(FBCFJGAFANL).onClick = AHHGKGMBNGJ;
		ButtonEventTriggerListener.GMBACJEEACH(GILOAGMADGA).onClick = PMOMAEGOJJF;
		MLMKNPCIAIB(POIPEEKKLBO.OnEnemyCreat, GNECJIAMFKK);
		MLMKNPCIAIB(POIPEEKKLBO.OnGunUpgrade, LEFJEEBIIHG);
		MLMKNPCIAIB(POIPEEKKLBO.OnBossSkill, OCEBIMOMALI);
		RectTransform rectTransform = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("ActivityMiniGame/TpsShoot/TpsShootMainTopBossItem.prefab").AJCPPGBMDJO();
		rectTransform.SetParent(AHOANAEOMJL);
		rectTransform.MDCAEBBOIKK();
		OCABDCOLCHI = new AJNPPMLNMFF(rectTransform);
		OCABDCOLCHI.AGHHMENBCAK(IDJOLHPECMD: false);
		RectTransform rectTransform2 = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("ActivityMiniGame/TpsShoot/TpsShootMainTopNumItem.prefab").AJCPPGBMDJO();
		rectTransform2.SetParent(AHOANAEOMJL);
		rectTransform2.MDCAEBBOIKK();
		NBNLPGPAHCD = new DLBHEFKAGNF(rectTransform2);
		NBNLPGPAHCD.AGHHMENBCAK(IDJOLHPECMD: false);
		RectTransform rectTransform3 = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("ActivityMiniGame/TpsShoot/TpsShootMainTopStartItem.prefab").AJCPPGBMDJO();
		rectTransform3.SetParent(AHOANAEOMJL);
		rectTransform3.MDCAEBBOIKK();
		AFFJMEHIAOG = new IPNKFKJMNBD(rectTransform3);
		AFFJMEHIAOG.AGHHMENBCAK(IDJOLHPECMD: false);
		RectTransform rectTransform4 = PBDKEKHPLDM.GHHMGPGKEBD().AJCPPGBMDJO();
		rectTransform4.MDCAEBBOIKK();
		rectTransform4.anchoredPosition = Vector2.zero;
		HHHEEHAAIKN = new AHCLGBHAOKD(rectTransform4);
		HHHEEHAAIKN.AGHHMENBCAK(IDJOLHPECMD: true);
		RectTransform rectTransform5 = ONEEMDBPDIL.GHHMGPGKEBD().AJCPPGBMDJO();
		rectTransform5.MDCAEBBOIKK();
		PJPECCEGIHN = new BKBPIIIMHKD(rectTransform5);
		PJPECCEGIHN.AGHHMENBCAK(IDJOLHPECMD: false);
		RectTransform rectTransform6 = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("ActivityMiniGame/TpsShoot/TpsShootSkillEstimate.prefab").AJCPPGBMDJO();
		rectTransform6.SetParent(CEIIDCLGEDH);
		rectTransform6.MDCAEBBOIKK();
		ODDBPLPEGNF = new JJDBODAGOPM(rectTransform6);
		ODDBPLPEGNF.AGHHMENBCAK(IDJOLHPECMD: true);
		GameObject gameObject = new GameObject("HUDNameplateRoot");
		PIDJADOBKDB = gameObject.AddComponent<RectTransform>();
		PIDJADOBKDB.SetParent(CEIIDCLGEDH);
		PIDJADOBKDB.MDCAEBBOIKK();
		CS_0024_003C_003E8__locals16._HUDNameplatePath = "ActivityMiniGame/TpsShoot/TpsShootHUDNameplate.prefab";
		NCKBMJNOGEA = new global::OEKGBMGBGED<AHCLGBHAOKD>(() =>
		{
			GameObject gameObject5 = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(CS_0024_003C_003E8__locals16._HUDNameplatePath);
			gameObject5.transform.SetParent(CS_0024_003C_003E8__locals16._003C_003E4__this.PIDJADOBKDB);
			AHCLGBHAOKD aHCLGBHAOKD = new AHCLGBHAOKD(gameObject5.transform);
			aHCLGBHAOKD.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			aHCLGBHAOKD.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			aHCLGBHAOKD.IIOABMACGMK.transform.localScale = Vector3.one;
			aHCLGBHAOKD.AGHHMENBCAK(IDJOLHPECMD: true);
			return aHCLGBHAOKD;
		}, (AHCLGBHAOKD item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: true);
		}, (AHCLGBHAOKD item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		});
		GameObject gameObject2 = new GameObject("PopupTextRoot");
		GDGLJBLMDCP = gameObject2.AddComponent<RectTransform>();
		GDGLJBLMDCP.SetParent(CEIIDCLGEDH);
		GDGLJBLMDCP.MDCAEBBOIKK();
		CS_0024_003C_003E8__locals16._PopupTextPath = "ActivityMiniGame/TpsShoot/TpsShootPopupTextParent.prefab";
		MICDCFDGMLE = new global::OEKGBMGBGED<IBBNJEGIDCL>(() =>
		{
			GameObject gameObject5 = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(CS_0024_003C_003E8__locals16._PopupTextPath);
			gameObject5.transform.SetParent(CS_0024_003C_003E8__locals16._003C_003E4__this.GDGLJBLMDCP);
			IBBNJEGIDCL iBBNJEGIDCL = new IBBNJEGIDCL(gameObject5.transform, CS_0024_003C_003E8__locals16._003C_003E4__this);
			iBBNJEGIDCL.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			iBBNJEGIDCL.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			iBBNJEGIDCL.IIOABMACGMK.transform.localScale = Vector3.one;
			iBBNJEGIDCL.AGHHMENBCAK(IDJOLHPECMD: true);
			return iBBNJEGIDCL;
		}, (IBBNJEGIDCL item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: true);
		}, (IBBNJEGIDCL item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		});
		GameObject gameObject3 = new GameObject("FoibleRoot");
		KMMAIAFDLMB = gameObject3.AddComponent<RectTransform>();
		KMMAIAFDLMB.SetParent(CEIIDCLGEDH);
		KMMAIAFDLMB.MDCAEBBOIKK();
		CS_0024_003C_003E8__locals16._FoiblePath = "ActivityMiniGame/TpsShoot/TpsShootWeakness.prefab";
		KJNNNLGMPBJ = new global::OEKGBMGBGED<DBDNMNAFNIL>(() =>
		{
			GameObject gameObject5 = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(CS_0024_003C_003E8__locals16._FoiblePath);
			gameObject5.transform.SetParent(CS_0024_003C_003E8__locals16._003C_003E4__this.KMMAIAFDLMB);
			DBDNMNAFNIL dBDNMNAFNIL = new DBDNMNAFNIL(gameObject5.transform, CS_0024_003C_003E8__locals16._003C_003E4__this.KMMAIAFDLMB);
			dBDNMNAFNIL.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			dBDNMNAFNIL.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			dBDNMNAFNIL.IIOABMACGMK.transform.localScale = Vector3.one;
			dBDNMNAFNIL.AGHHMENBCAK(IDJOLHPECMD: true);
			return dBDNMNAFNIL;
		}, (DBDNMNAFNIL item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: true);
		}, (DBDNMNAFNIL item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		});
		GameObject gameObject4 = new GameObject("EarlyWarningRoot");
		DFNEBELGMDI = gameObject4.AddComponent<RectTransform>();
		DFNEBELGMDI.SetParent(CEIIDCLGEDH);
		DFNEBELGMDI.MDCAEBBOIKK();
		CS_0024_003C_003E8__locals16._EarlyWarningPath = "ActivityMiniGame/TpsShoot/TpsShootEarlyWarning.prefab";
		GPJNLNNMPDK = new global::OEKGBMGBGED<DJOBCCPEDMB>(() =>
		{
			GameObject gameObject5 = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(CS_0024_003C_003E8__locals16._EarlyWarningPath);
			gameObject5.transform.SetParent(CS_0024_003C_003E8__locals16._003C_003E4__this.DFNEBELGMDI);
			DJOBCCPEDMB dJOBCCPEDMB = new DJOBCCPEDMB(gameObject5.transform, CS_0024_003C_003E8__locals16._003C_003E4__this.DFNEBELGMDI);
			dJOBCCPEDMB.IIOABMACGMK.transform.localPosition = new Vector3(-10000f, 0f, 0f);
			dJOBCCPEDMB.IIOABMACGMK.transform.localRotation = Quaternion.identity;
			dJOBCCPEDMB.IIOABMACGMK.transform.localScale = Vector3.one;
			dJOBCCPEDMB.AGHHMENBCAK(IDJOLHPECMD: true);
			return dJOBCCPEDMB;
		}, (DJOBCCPEDMB item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: true);
		}, (DJOBCCPEDMB item) =>
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		});
		Transform transform = MPNMMJMADMP.transform.Find("Cast");
		if ((object)transform != null)
		{
			transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		Transform transform2 = EOGCFHCGDOA.transform.Find("Cast");
		if ((object)transform2 != null)
		{
			transform2.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		new JLAOALIBKFD(BGAHBEODJDA.GPJCOMGOKNB().transform).MHCBHMHCEJC("E");
		new JLAOALIBKFD(GAHCIDJAOLO.GPJCOMGOKNB().transform).MHCBHMHCEJC("Q");
		for (int num = 0; num < 3; num++)
		{
			PAJHHBEOKAA pAJHHBEOKAA = new PAJHHBEOKAA(BIJEGFPKCGO.GHHMGPGKEBD());
			switch (num)
			{
			case 0:
				pAJHHBEOKAA.NHAONKJBFNO("ESC");
				pAJHHBEOKAA.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(420001));
				break;
			case 1:
				pAJHHBEOKAA.HACMGHNIMIE(LAAOOEIGHKJ.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse1"));
				pAJHHBEOKAA.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(420002));
				if (TpsShootGameManager.FJBIJPPMPLK == PNDMODLPAKP.AutoFire)
				{
					pAJHHBEOKAA.AGHHMENBCAK(IDJOLHPECMD: false);
				}
				break;
			case 2:
				pAJHHBEOKAA.HACMGHNIMIE(LAAOOEIGHKJ.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse2"));
				pAJHHBEOKAA.PPFAMNKOMPJ(HOMJKCMHFCE.OEFJKLGKDEC(420003));
				break;
			}
			OHIACPAJOMG.Add(pAJHHBEOKAA);
		}
		PPDNDJMCNCD = APPLGKGEINO.GetComponent<Animation>().clip.length;
	}

	public void LEFJEEBIIHG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
		AAGFPNLJNJN aAGFPNLJNJN = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.MADNJMAPIHA();
		ACGNCFKMIPG.text = HOMJKCMHFCE.OEFJKLGKDEC(596020, aAGFPNLJNJN.JJDBINEHHEK);
		GFFNKGGPJEB.SetTrigger("WeaponLvUp");
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: true);
		EIKOPMKIJBL();
	}

	public void GIECKMGGMLJ(RaycastHit HCAMKFEPJJI, int LOKMLJIFKIO, bool OAPPFGCJBJJ, bool EOODJGMBMDG)
	{
		HCAOCIAMDLB().LPGHBBNLIFA(HCAMKFEPJJI.point, LOKMLJIFKIO, OAPPFGCJBJJ, EOODJGMBMDG);
	}

	private void GCDMAFHIOGH()
	{
		if (DNCNDAJEPHI)
		{
			FDIMOPHBINN playerState = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.player.playerState;
			JGKHNFNFFLD = playerState == FDIMOPHBINN.Attack;
			OEABMEOBION.KJKHOEOBEPE(JGKHNFNFFLD);
			if (JGKHNFNFFLD && OEABMEOBION != null)
			{
				Ray ray = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.ScreenPointToRay(NCCCOEBKFGH());
				OEABMEOBION.transform.rotation = Quaternion.LookRotation(ray.direction);
			}
		}
	}

	private void OCEBIMOMALI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.NGKDJOAJPGD is MGNGELDIAPD.FDNBMIPBPGF pAICNDDONKG)
		{
			OCABDCOLCHI.FIIHOCEFODB(pAICNDDONKG);
		}
	}

	public void BKBEHEHMMCD(AAGFPNLJNJN DFGPLNFHAEB)
	{
	}

	private void PMOMAEGOJJF(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.NELILKLIHMF();
	}

	public void MKHFNPJEGBG(DJOBCCPEDMB OIAPNLFMIFI)
	{
		GPJNLNNMPDK.BCBFIPBDBGO(OIAPNLFMIFI);
	}

	public IBBNJEGIDCL HCAOCIAMDLB()
	{
		return MICDCFDGMLE.FFIDBACBGBP();
	}

	public void PGJADCCEKKB()
	{
		PJPECCEGIHN.PGJADCCEKKB();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NGOGCHFGOMB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RatingShadow");
		BPFMJGFLCLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_RatingBg");
		NALGFEGIOJM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Rating");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		FDMBBEGCDIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Remaining");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		PMACHALDANG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnFire");
		FBCFJGAFANL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSkill");
		MPNMMJMADMP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSkill_1");
		ONEEMDBPDIL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpRightSkill");
		BIJEGFPKCGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PC");
		CEIIDCLGEDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NameplateRoot");
		GLJLDHDGHPI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeTitle");
		HGNKBIILIBD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RemainingTitle");
		FFNJBODJFFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReloading");
		DJEDNCJHCID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Reloading");
		CPJDAMFFEAG = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mBar_Reloading");
		AHOANAEOMJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTopInfo");
		NEPBLBJCOOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Mobile");
		MLENOFHAEAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PC");
		CPGDMGKJCBC = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_InputKeyIcon");
		BGAHBEODJDA = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_Btn_InputKeyIcon_PC");
		INMDMONNOFL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpRating");
		PBDKEKHPLDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpHUDNameplate");
		FFAMAJGONBI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpReloading");
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mImg_Progress");
		OJOKCDAFDBE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TpsShootCapacity");
		JMABJANAOMF = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_GrpTime");
		APPLGKGEINO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Score");
		BNLFELKKCJM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AddScore");
		LAPLMAKOKHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weapon");
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ACGNCFKMIPG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv_1");
		GFFNKGGPJEB = EBPOFLJGDIC.GMBACJEEACH<Animator>("mMainAnimator_Root");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		KPAMBGAEKPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHintSkill");
		BNNDBLPMKPB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Skill");
		NIIGGBOHPFC = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAnimation_Trans_Num");
		CODCJAHHAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_1");
		GILOAGMADGA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnWarzone");
		EOGCFHCGDOA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSkill_2");
		GAHCIDJAOLO = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_InputKeyIcon");
		ECHCJPIBHIA = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_InputKeyIcon_1");
	}

	public DBDNMNAFNIL EGPIGHKDJJL()
	{
		return KJNNNLGMPBJ.FFIDBACBGBP();
	}

	private void GNECJIAMFKK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Enemy enemy = DKMPBDOFJNA.NGKDJOAJPGD as Enemy;
		if (!(enemy == null) && (enemy.enemyType == ADMJFBJEAGF.Elite || enemy.enemyType == ADMJFBJEAGF.Boss))
		{
			OCABDCOLCHI.LECBFKLDBMA(enemy.enemyType);
		}
	}

	public void HHNNHAMLIBH()
	{
		ODDBPLPEGNF.MNFFKANOJNE();
	}

	private void ELAHIKNFDIA()
	{
		if (!TpsShootGameManager.KNELMBIGANO && (TpsShootGameManager.FJBIJPPMPLK == PNDMODLPAKP.ManualFire || AHBFNCKLGBF))
		{
			return;
		}
		if (OHFOCPOLLEI)
		{
			if ((Vector3.Distance(ODDBPLPEGNF.IIOABMACGMK.localPosition, NEFGLAIGJEI) <= HDACPCPHHNK && HALEBNBCFJP < NENIBAICKHD) || TpsShootGameManager.KNELMBIGANO)
			{
				float t = (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - EBNILLLBNMB) / IAKBANDKHKE;
				ODDBPLPEGNF.IIOABMACGMK.localPosition = Vector3.Lerp(ODDBPLPEGNF.IIOABMACGMK.localPosition, NEFGLAIGJEI, t);
			}
			else
			{
				OHFOCPOLLEI = false;
			}
		}
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - IIEOFBBELIP < 0.2f && !TpsShootGameManager.KNELMBIGANO)
		{
			return;
		}
		IIEOFBBELIP = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		Dictionary<Enemy, List<Collider>> kKFKHLBHKOL = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemySpawner.KKFKHLBHKOL;
		if (kKFKHLBHKOL.Count <= 0)
		{
			return;
		}
		Vector2 a = NCCCOEBKFGH();
		float num = float.MaxValue;
		Vector2 screenPoint = Vector2.zero;
		foreach (KeyValuePair<Enemy, List<Collider>> item in kKFKHLBHKOL)
		{
			Enemy key = item.Key;
			if (key.isDie)
			{
				continue;
			}
			if (TpsShootGameManager.KNELMBIGANO)
			{
				if (key.AEDFHHMOFEA<PCBDHNINODD>().MEEEPLDGHBJ is KPOIGHBJMIJ { KDIKOAGBKKI: not false } kPOIGHBJMIJ)
				{
					foreach (KPOIGHBJMIJ.GOOHHGJEKMG item2 in kPOIGHBJMIJ.ACDFPHHPPHF)
					{
						Vector2 vector = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.WorldToScreenPoint(item2.KILFPECINGN.transform.position);
						float num2 = Vector2.Distance(a, vector);
						if (num2 < num && item2.KILFPECINGN.gameObject.activeInHierarchy)
						{
							num = num2;
							screenPoint = vector;
						}
					}
				}
				else if (key.bindInfo.autoPlayTarget != null)
				{
					Vector2 vector2 = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.WorldToScreenPoint(key.bindInfo.autoPlayTarget.position);
					float num3 = Vector2.Distance(a, vector2);
					if (num3 < num)
					{
						num = num3;
						screenPoint = vector2;
					}
				}
				continue;
			}
			foreach (Collider item3 in item.Value)
			{
				if (item3 != null)
				{
					Vector2 vector3 = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.WorldToScreenPoint(item3.transform.position);
					float num4 = Vector2.Distance(a, vector3);
					if (num4 < num)
					{
						num = num4;
						screenPoint = vector3;
					}
				}
			}
		}
		if (num <= HDACPCPHHNK || TpsShootGameManager.KNELMBIGANO)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(ODDBPLPEGNF.IIOABMACGMK.parent as RectTransform, screenPoint, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			if (EANLGNOHIBE.GetComponent<RectTransform>().rect.Contains(localPoint))
			{
				NEFGLAIGJEI = localPoint;
				EBNILLLBNMB = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
				OHFOCPOLLEI = true;
			}
			else
			{
				OHFOCPOLLEI = false;
			}
		}
		else
		{
			OHFOCPOLLEI = false;
		}
	}

	public void EJOPEHOMFMD(uint AONJIOIEOGI)
	{
		JLCAKAPOEGO CS_0024_003C_003E8__locals13 = new JLCAKAPOEGO();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		if (DAHBODHOAND.Count > 0)
		{
			CS_0024_003C_003E8__locals13.scoreNode = DAHBODHOAND.Dequeue();
			CS_0024_003C_003E8__locals13.scoreNode.SetSiblingIndex(CS_0024_003C_003E8__locals13.scoreNode.parent.childCount - 1);
		}
		else
		{
			CS_0024_003C_003E8__locals13.scoreNode = UnityEngine.Object.Instantiate(APPLGKGEINO, APPLGKGEINO.parent);
		}
		CS_0024_003C_003E8__locals13.scoreNode.Find("Text_Time").GetComponent<Text>().text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(420014), AONJIOIEOGI);
		CS_0024_003C_003E8__locals13.scoreNode.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		AJKNCHEJGEA item = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PPDNDJMCNCD, (object obj) =>
		{
			CS_0024_003C_003E8__locals13.scoreNode.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CS_0024_003C_003E8__locals13._003C_003E4__this.DAHBODHOAND.Enqueue(CS_0024_003C_003E8__locals13.scoreNode);
			if (CS_0024_003C_003E8__locals13._003C_003E4__this.HHFOAJDMHDE.Count > 0)
			{
				AJKNCHEJGEA aJKNCHEJGEA = CS_0024_003C_003E8__locals13._003C_003E4__this.HHFOAJDMHDE.Peek();
				if (aJKNCHEJGEA == null || aJKNCHEJGEA.LLLONELJNAG)
				{
					CS_0024_003C_003E8__locals13._003C_003E4__this.HHFOAJDMHDE.Dequeue();
				}
			}
		});
		HHFOAJDMHDE.Enqueue(item);
	}

	public JADFKFJJPEG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NGHOELNANMG = true;
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		EIKOPMKIJBL();
		HCLKAEMHKOC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void BKENOGAPIFL(object BPNAMLNEDMJ)
	{
		AFFJMEHIAOG.OKJMCMBCJAJ();
	}

	public void EIKOPMKIJBL()
	{
		AAGFPNLJNJN aAGFPNLJNJN = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.MADNJMAPIHA();
		string text = aAGFPNLJNJN.JJDBINEHHEK.ToString();
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.PEOPKBBBGNM())
		{
			text = "MAX";
		}
		HIEJIPNLGIL dataById = LKPKEOCIFAI.GMHNKBKLEIH.GetDataById(aAGFPNLJNJN.BEDBACABAJI);
		LAPLMAKOKHJ.sprite = APCFNMEIDEM.CBCCOEEJCOB(dataById.PKKLENJALOA);
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(596019, text);
	}

	private void AHHGKGMBNGJ(GameObject PJIBLJBPEAO)
	{
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.LGHHAJCCLMA();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		LJIPPOPFDJA();
		foreach (KeyValuePair<DJOBCCPEDMB, bool> item in GPJNLNNMPDK.BDOIMJIIIEI)
		{
			if (item.Value)
			{
				item.Key.Update();
			}
		}
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameState != PDHODOACMJP.Playing)
		{
			return;
		}
		GLCCJLLDMAE();
		ODDBPLPEGNF.Update();
		OCABDCOLCHI.Update();
		AFFJMEHIAOG.Update();
		HHHEEHAAIKN.Update();
		PJPECCEGIHN.Update();
		NBNLPGPAHCD.Update();
		if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			NEPBLBJCOOK.KJKHOEOBEPE(JLDANEKNAAH: false);
			MLENOFHAEAG.KJKHOEOBEPE(JLDANEKNAAH: true);
			GILOAGMADGA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			EOGCFHCGDOA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			AOHMBNEDNLG.EFNODPDPDBH();
			FMBCJLLDMGN.HMGLPNBAMIJ();
		}
		else if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
		{
			NEPBLBJCOOK.KJKHOEOBEPE(JLDANEKNAAH: true);
			MLENOFHAEAG.KJKHOEOBEPE(JLDANEKNAAH: false);
			GILOAGMADGA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			EOGCFHCGDOA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			MDHMPHLFFHO.EFNODPDPDBH();
			GDBFBKBCHDB.HMGLPNBAMIJ();
		}
		foreach (KeyValuePair<AHCLGBHAOKD, bool> item2 in NCKBMJNOGEA.BDOIMJIIIEI)
		{
			if (item2.Value)
			{
				item2.Key.Update();
			}
		}
		foreach (KeyValuePair<IBBNJEGIDCL, bool> item3 in MICDCFDGMLE.BDOIMJIIIEI)
		{
			if (item3.Value)
			{
				IBBNJEGIDCL key = item3.Key;
				key.LKOLLIOIEBI();
				if (key.OGNKJJLEODG)
				{
					LCEPCHCPFII.Add(key);
				}
			}
		}
		if (LCEPCHCPFII.Count > 0)
		{
			foreach (IBBNJEGIDCL item4 in LCEPCHCPFII)
			{
				item4.EANFJGHKCNK();
			}
			LCEPCHCPFII.Clear();
		}
		if (HJJMFMKHAHP.NBKHNKKKJKE)
		{
			if (!FFAMAJGONBI.GetCurrentAnimatorStateInfo(0).IsName("Ani_TpsShootMainPanel_Reloading_FadeIn"))
			{
				FFAMAJGONBI.SetTrigger("FadeIn");
			}
			CPJDAMFFEAG.FillAmount = HJJMFMKHAHP.KIFEJKLINCE;
		}
		else if (!FFAMAJGONBI.GetCurrentAnimatorStateInfo(0).IsName("Ani_TpsShootMainPanel_Reloading_FadeOut"))
		{
			FFAMAJGONBI.SetTrigger("FadeOut");
		}
		uint num = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.DCLBCEMNHKI;
		NHELLOFIBCL dataById = LKPKEOCIFAI.FPHOFJJKABJ.GetDataById(num);
		if (dataById.PAPJDGEPNMB == 99 || dataById.PAPJDGEPNMB == 2)
		{
			int num2 = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemySpawner.CBKCKHOINNF();
			if (num2 > 0 && num2 <= LKPKEOCIFAI.ANBAOBPFKMD.KPAPPJICPKK)
			{
				NBNLPGPAHCD.AGHHMENBCAK(IDJOLHPECMD: true);
				NBNLPGPAHCD.LJLBLONNGIH(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curWaveData.DCLBCEMNHKI, num2);
			}
			else
			{
				NBNLPGPAHCD.AKPGFBCHOBE();
			}
		}
		else
		{
			NBNLPGPAHCD.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		foreach (KeyValuePair<DBDNMNAFNIL, bool> item5 in KJNNNLGMPBJ.BDOIMJIIIEI)
		{
			if (item5.Value)
			{
				DBDNMNAFNIL key2 = item5.Key;
				if (key2.OGNKJJLEODG)
				{
					HPEKLPBIAHE.Add(key2);
				}
			}
		}
		if (HPEKLPBIAHE.Count > 0)
		{
			foreach (DBDNMNAFNIL item6 in HPEKLPBIAHE)
			{
				if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - item6.LLKHAPJBHMI >= 0.5f)
				{
					item6.EANFJGHKCNK();
				}
			}
			HPEKLPBIAHE.Clear();
		}
		Vector2 referenceResolution = Singleton<KOOODOBOGBA>.Instance.DAJGMGOEDPL.referenceResolution;
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() == this)
		{
			float x = 0f;
			float y = 0f;
			float num3 = 1f;
			if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC || Application.isEditor)
			{
				x = Input.GetAxis("Mouse X");
				y = Input.GetAxis("Mouse Y");
				num3 = LKPKEOCIFAI.ANBAOBPFKMD.DHJIJNPGAAA[0];
			}
			else if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile)
			{
				if (GFInput.touchCount > 0)
				{
					Touch touch = GFInput.GetTouch(0);
					x = touch.deltaPosition.x;
					y = touch.deltaPosition.y;
				}
				num3 = LKPKEOCIFAI.ANBAOBPFKMD.DHJIJNPGAAA[1];
			}
			Vector3 vector = new Vector3(x, y, 0f) * num3;
			HALEBNBCFJP = vector.magnitude / Time.deltaTime;
			vector *= EGBJCMFIBAC;
			ODDBPLPEGNF.IIOABMACGMK.localPosition += vector;
			float matchWidthOrHeight = Singleton<KOOODOBOGBA>.Instance.DAJGMGOEDPL.matchWidthOrHeight;
			float a = (float)Screen.width / referenceResolution.x;
			float b = (float)Screen.height / referenceResolution.y;
			float num4 = Mathf.Lerp(a, b, matchWidthOrHeight);
			Vector2 vector2 = new Vector2((float)Screen.width / num4, (float)Screen.height / num4) / 2f;
			Vector2 anchoredPosition = ODDBPLPEGNF.AJCPPGBMDJO.anchoredPosition;
			anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, 0f - vector2.x, vector2.x);
			anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, 0f - vector2.y, vector2.y);
			ODDBPLPEGNF.AJCPPGBMDJO.anchoredPosition = anchoredPosition;
		}
		RepeatedField<double> repeatedField = LKPKEOCIFAI.ANBAOBPFKMD.KBBLIAJPEBO;
		Vector3 localPosition = ODDBPLPEGNF.IIOABMACGMK.localPosition;
		Vector3 zero = Vector3.zero;
		if (localPosition.x < 0f)
		{
			zero.y = (float)((double)(localPosition.x / referenceResolution.x) * repeatedField[2]);
		}
		else
		{
			zero.y = (float)((double)(localPosition.x / referenceResolution.x) * repeatedField[3]);
		}
		if (localPosition.y < 0f)
		{
			zero.x = 0f - (float)((double)(localPosition.y / referenceResolution.y) * repeatedField[1]);
		}
		else
		{
			zero.x = 0f - (float)((double)(localPosition.y / referenceResolution.y) * repeatedField[0]);
		}
		MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.transform.eulerAngles = IOEPFLAINOB + zero;
		if (AHBFNCKLGBF)
		{
			float num5 = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - DOLLNHPCGFE;
			if (num5 < KHBPANAJABM)
			{
				float num6 = num5 / KHBPANAJABM;
				ODDBPLPEGNF.IIOABMACGMK.localPosition = MNINGHEOHOK + new Vector3(0f, JNGIABMBMMF * num6, 0f);
			}
			else
			{
				ODDBPLPEGNF.IIOABMACGMK.localPosition = MNINGHEOHOK + new Vector3(0f, JNGIABMBMMF, 0f);
				if (num5 < KHBPANAJABM + LDCENFKEHMO)
				{
					float num7 = (num5 - KHBPANAJABM) / LDCENFKEHMO;
					ODDBPLPEGNF.IIOABMACGMK.localPosition = CMNCBEDDINE - new Vector3(0f, BCMKCAEPJOC * num7, 0f);
				}
				else
				{
					ODDBPLPEGNF.IIOABMACGMK.localPosition = CMNCBEDDINE - new Vector3(0f, BCMKCAEPJOC, 0f);
					AHBFNCKLGBF = false;
				}
			}
		}
		PMACHALDANG.KJKHOEOBEPE(TpsShootGameManager.FJBIJPPMPLK == PNDMODLPAKP.ManualFire && GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile);
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType == OOEMDLNBMFK.Defense)
		{
			AGOKBDPADPF.KJKHOEOBEPE(JLDANEKNAAH: true);
			AGOKBDPADPF.FillAmount = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.FHKLHBDOMJM();
		}
		else
		{
			AGOKBDPADPF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		LJOBJGDPOOJ();
		ELAHIKNFDIA();
		GCDMAFHIOGH();
	}

	public void PKLDCDCKHLO(AAGFPNLJNJN DFGPLNFHAEB)
	{
		if (IFJINHIKFGC == null)
		{
			IFJINHIKFGC = new FPAEDBAHGFF(OJOKCDAFDBE.JBJILGPFMHJ());
		}
		IFJINHIKFGC.PKBKGFGNFBL(DFGPLNFHAEB, DEMILKMLPFH: true);
	}

	public AHCLGBHAOKD MNKILNIKKEI()
	{
		return NCKBMJNOGEA.FFIDBACBGBP();
	}

	public void GIECKMGGMLJ(Vector3 MJKKFAGFKPA, int LOKMLJIFKIO, bool OAPPFGCJBJJ, bool EOODJGMBMDG)
	{
		HCAOCIAMDLB().LPGHBBNLIFA(MJKKFAGFKPA, LOKMLJIFKIO, OAPPFGCJBJJ, EOODJGMBMDG);
	}

	public void JEECHHBMPHO(MILOOLGACKD HCPOADIFHII)
	{
		if (!MFOJJCADFLK.FNGCCMMKDEK(HCPOADIFHII.EAPDALGAFOH.OCOOAOBGNGM.EFBNCCHMFCE))
		{
			KPAMBGAEKPC.KJKHOEOBEPE(JLDANEKNAAH: false);
			BNNDBLPMKPB.text = HCPOADIFHII.EAPDALGAFOH.OCOOAOBGNGM.EFBNCCHMFCE;
			KPAMBGAEKPC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void LJOBJGDPOOJ()
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType == OOEMDLNBMFK.Defense && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameModel == DJAKJIGMLPP.Normal)
		{
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.FABLLFFFNCE == 1)
			{
				AEAEMNGPIFA.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.HMAGKDKDAEM() + "%";
			}
			else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.FABLLFFFNCE == 2)
			{
				AEAEMNGPIFA.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.JIJGMBOJGGH().ToString();
			}
		}
		else if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.battleType == OOEMDLNBMFK.Score)
		{
			AEAEMNGPIFA.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.OAHCNFKCEAL.ToString();
		}
		else
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime);
			string text = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
			AEAEMNGPIFA.text = text;
		}
		GLJLDHDGHPI.text = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.NHFCKBIMINK.EFBNCCHMFCE;
		LCEEHEILKCH lCEEHEILKCH = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.DHEDBNHHBBA(out var HEKKEIAPPEP);
		if (lCEEHEILKCH != null)
		{
			NALGFEGIOJM.fillAmount = HEKKEIAPPEP;
			if (ABMBDKOALLN == null || ABMBDKOALLN.LLHOLOLDGHL != lCEEHEILKCH.LLHOLOLDGHL)
			{
				LAAOOEIGHKJ.EGLKJCPBMCJ(BPFMJGFLCLJ, NGOGCHFGOMB, lCEEHEILKCH.LLHOLOLDGHL);
				LAAOOEIGHKJ.EGLKJCPBMCJ(NALGFEGIOJM, null, lCEEHEILKCH.LLHOLOLDGHL);
				INMDMONNOFL.SetTrigger("Switch");
			}
		}
		ABMBDKOALLN = lCEEHEILKCH;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public void JABDAOPBAKL(DBDNMNAFNIL OIAPNLFMIFI)
	{
		OIAPNLFMIFI.OOMCDCDJIBD();
	}

	public void OHAEBPGPOFC(IBBNJEGIDCL MMDHDHPHCIO)
	{
		MICDCFDGMLE.BCBFIPBDBGO(MMDHDHPHCIO);
	}

	public void NOCJCLHADHL()
	{
		AHBFNCKLGBF = true;
		DOLLNHPCGFE = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		uint num = ((GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC) ? HJJMFMKHAHP.KKAILHOFOAE.LGBOAOBJJMK : HJJMFMKHAHP.KKAILHOFOAE.LOKHDGKHGKE);
		KHBPANAJABM = (float)num * 0.001f;
		uint num2 = ((GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC) ? HJJMFMKHAHP.KKAILHOFOAE.BMPILHPLMGD : HJJMFMKHAHP.KKAILHOFOAE.GOJBOEFAFME);
		LDCENFKEHMO = (float)num2 * 0.001f;
		JNGIABMBMMF = HJJMFMKHAHP.GOPPCPNADDN;
		BCMKCAEPJOC = HJJMFMKHAHP.FPIMNBINBNC;
		MNINGHEOHOK = ODDBPLPEGNF.IIOABMACGMK.localPosition;
		CMNCBEDDINE = MNINGHEOHOK + new Vector3(0f, JNGIABMBMMF, 0f);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CCLNLJDACEO(GameObject PJIBLJBPEAO)
	{
		Player player = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.player;
		if (player.playerState == FDIMOPHBINN.Attack)
		{
			player.LLCOECJFCLM();
			BHPGBPCEBHD++;
		}
	}

	public void FOFLDJIGGEI(DBDNMNAFNIL OIAPNLFMIFI)
	{
		KJNNNLGMPBJ.BCBFIPBDBGO(OIAPNLFMIFI);
	}

	private void LJIPPOPFDJA()
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameState != PDHODOACMJP.Playing)
		{
			return;
		}
		if (Input.GetKeyUp(KeyCode.Escape))
		{
			if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UITpsShootPauseDialog))
			{
				LIKGPBPHAHE(null);
			}
		}
		else if (Input.GetKeyUp(KeyCode.Q))
		{
			PMOMAEGOJJF(null);
		}
		else if (Input.GetKeyUp(KeyCode.E))
		{
			AHHGKGMBNGJ(null);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void GLCCJLLDMAE()
	{
		if (!(KMOCPKNAJMC > 0f) || !(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - KMOCPKNAJMC < 1f))
		{
			KMOCPKNAJMC = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		}
	}

	public void EJLCMKLFOIK(int AONJIOIEOGI)
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.LEIAGFOPDHJ == 2 && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curMissionData.FABLLFFFNCE == 2)
		{
			NIIGGBOHPFC.KJKHOEOBEPE(JLDANEKNAAH: false);
			CODCJAHHAHH.text = $"-{AONJIOIEOGI}";
			NIIGGBOHPFC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void ECLAIEECBPB(AHCLGBHAOKD JNCOKEMDKBN)
	{
		NCKBMJNOGEA.BCBFIPBDBGO(JNCOKEMDKBN);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OCABDCOLCHI.MHEEICBDOEE();
		NBNLPGPAHCD.MHEEICBDOEE();
		AFFJMEHIAOG.MHEEICBDOEE();
		ODDBPLPEGNF.MHEEICBDOEE();
		foreach (KeyValuePair<AHCLGBHAOKD, bool> item in NCKBMJNOGEA.BDOIMJIIIEI)
		{
			item.Key.MHEEICBDOEE();
		}
		foreach (KeyValuePair<IBBNJEGIDCL, bool> item2 in MICDCFDGMLE.BDOIMJIIIEI)
		{
			item2.Key.MHEEICBDOEE();
		}
		foreach (KeyValuePair<DBDNMNAFNIL, bool> item3 in KJNNNLGMPBJ.BDOIMJIIIEI)
		{
			item3.Key.MHEEICBDOEE();
		}
		foreach (KeyValuePair<DJOBCCPEDMB, bool> item4 in GPJNLNNMPDK.BDOIMJIIIEI)
		{
			item4.Key.MHEEICBDOEE();
		}
		foreach (PAJHHBEOKAA item5 in OHIACPAJOMG)
		{
			item5.MHEEICBDOEE();
		}
		LAAOOEIGHKJ.IMKGPOMMNEO();
		while (HHFOAJDMHDE.Count > 0)
		{
			AJKNCHEJGEA aJKNCHEJGEA = HHFOAJDMHDE.Dequeue();
			if (aJKNCHEJGEA != null)
			{
				aJKNCHEJGEA.OFCHJEBIIKP();
				aJKNCHEJGEA = null;
			}
		}
	}

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootPauseDialog);
	}

	public void KEHHHEIEMAO(int DJNPALMDAEK)
	{
		FDMBBEGCDIE.text = DJNPALMDAEK.ToString("D2");
	}

	public void GGNIPNCMNGJ(bool OAPPFGCJBJJ)
	{
		ODDBPLPEGNF.GADLGNDNDHP(OAPPFGCJBJJ);
	}
}
