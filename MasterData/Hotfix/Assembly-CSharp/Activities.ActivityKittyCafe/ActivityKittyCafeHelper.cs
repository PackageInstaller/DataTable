using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Unity.Profiling;
using UnityEngine;

namespace Activities.ActivityKittyCafe;

public class ActivityKittyCafeHelper : MonoSingleton<ActivityKittyCafeHelper>
{
	[CompilerGenerated]
	private bool JHJDAMNAGII__BackingField;

	private GameObject EIKEIFGOLFB;

	private GameObject NHOOJCBDPIJ;

	private GameObject KGAABLALEBJ;

	private List<ANKIKEGEIBL> EDIIOPAPMGD;

	public ActivityKittyCafeModelManager ModelManager;

	public ActivityKittyCafeCameraManager CameraManager;

	public ActivityKittyCafePlayerController PlayerController;

	public ActivityKittyCafeModelInteractManager ModelInteractManager;

	public ActivityKittyCafeStaffManager StaffManager;

	public ActivityKittyCafeDecorationManager DecorationManager;

	private bool MGKEADEPOHE = true;

	private const string PLHPPHGOJGP = "UIKittyCafe2LoadingDialog";

	[CompilerGenerated]
	private bool AFOGOPHECFC__BackingField;

	public bool CJMIODAMPAK
	{
		[CompilerGenerated]
		get
		{
			return JHJDAMNAGII__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHJDAMNAGII__BackingField = value;
		}
	}

	public GameObject IAGBMBEDEGG => NHOOJCBDPIJ;

	public GameObject OCEKBPNMLMO => KGAABLALEBJ;

	public bool EELCMEKGKPH
	{
		[CompilerGenerated]
		get
		{
			return AFOGOPHECFC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AFOGOPHECFC__BackingField = value;
		}
	}

	private bool KOFIGMBOGLJ()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void JIGCNEFAKAO(bool JLDANEKNAAH)
	{
		MGKEADEPOHE = JLDANEKNAAH;
	}

	public void CNPBKPOBKKB()
	{
		foreach (ANKIKEGEIBL item in EDIIOPAPMGD)
		{
			item?.CNPBKPOBKKB();
		}
	}

	public void OCHEEHEMFOP(bool DOPNDNCHIAB)
	{
		foreach (ANKIKEGEIBL item in EDIIOPAPMGD)
		{
			item?.OCHEEHEMFOP(DOPNDNCHIAB);
		}
	}

	private T EGPEEEIOKFM<T>() where T : MonoBehaviour, ANKIKEGEIBL
	{
		GameObject gameObject = new GameObject(typeof(T).Name);
		gameObject.transform.SetParent(transform);
		T val = gameObject.gameObject.AddComponent<T>();
		EDIIOPAPMGD.Add(val);
		return val;
	}

	private void BNKMNFLJGPK(ActivityKittyCafeModel FPGEFLMBLHH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 118;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	public void HDHBPLBCFEH()
	{
		if (CJMIODAMPAK)
		{
			return;
		}
		foreach (ANKIKEGEIBL item in EDIIOPAPMGD)
		{
			item?.HDHBPLBCFEH();
		}
		CJMIODAMPAK = true;
	}

	private void FMIFAENIIMH(ActivityKittyCafeModel FPGEFLMBLHH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 118;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	private new void OnDestroy()
	{
		MonoSingleton<ActivityKittyCafeHelper>.HIBKCGELMJI = null;
		GCOIBHGFMOC();
	}

	private void HOLGEMMMACF(ActivityKittyCafeModel FPGEFLMBLHH)
	{
		if (!(FPGEFLMBLHH == null))
		{
			switch ((MFACDEPEBID.OGMIKHBPENG)FPGEFLMBLHH.NMNNDHHFFIC)
			{
			case MFACDEPEBID.OGMIKHBPENG.CatNpc:
				FMIFAENIIMH(FPGEFLMBLHH);
				break;
			case MFACDEPEBID.OGMIKHBPENG.ResidentCatNpc:
				BNKMNFLJGPK(FPGEFLMBLHH);
				break;
			}
		}
	}

	private void BFHIPPDLAMM(ActivityKittyCafeModel FPGEFLMBLHH)
	{
		if (!(FPGEFLMBLHH == null) && !Singleton<LMAIIFAKIDH>.Instance.DKDHDGNCONF(FPGEFLMBLHH.FFBPLOIDHDG) && !FPGEFLMBLHH.HMFAGAIFKNI(MMFACILJIJO.CatRewardInteract) && !(Time.time - FPGEFLMBLHH.OFGKLBDLLJF <= CCFHCKFGGJA()))
		{
			FPGEFLMBLHH.OFGKLBDLLJF = Time.time;
			FPGEFLMBLHH.OLEDOONNOAM();
			Singleton<LMAIIFAKIDH>.Instance.FJLMANLCDKJ(FPGEFLMBLHH.FFBPLOIDHDG);
		}
	}

	public bool FANCCKDPKHH()
	{
		if (!MGKEADEPOHE)
		{
			return false;
		}
		return Singleton<LMAIIFAKIDH>.Instance.MDEMDFINAHI();
	}

	public void AEGIDENGAHP(ActivityKittyCafeModel FPGEFLMBLHH)
	{
		if (!(FPGEFLMBLHH == null))
		{
			HOLGEMMMACF(FPGEFLMBLHH);
		}
	}

	public void NMEJDNMKMGP(bool JMIBAFKJDJF)
	{
		NHOOJCBDPIJ.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void LHLBCFPFCGL(ActivityKittycafe2ArticleModel CJOFCHKDNGO)
	{
		if (!FANCCKDPKHH())
		{
			return;
		}
		if (CJOFCHKDNGO.PKCMHEJCJNC.GPDDACIFEMK == 2)
		{
			if (KOFIGMBOGLJ())
			{
				return;
			}
			if (CJOFCHKDNGO.CPBBLICNAGD())
			{
				MCBADPAOMJF mCBADPAOMJF = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.MFKJNBOIMGL();
				if (mCBADPAOMJF != null)
				{
					MHPEFIHCPBJ(mCBADPAOMJF.IHCHOJFOAAJ);
				}
				else
				{
					uint num = Singleton<LMAIIFAKIDH>.Instance.HKNHADGECON;
					MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(num + 1, ignoreEmpty: true);
					if (dataById == null)
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(275104));
					}
					else
					{
						uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
						if (num2 < dataById.BJOBIOMLHOD)
						{
							string text = DKPKAKAEJLO.FGFEBGGJAKA((uint)(int)dataById.BJOBIOMLHOD - num2);
							PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(275077, text));
						}
					}
				}
			}
			else if (Singleton<LMAIIFAKIDH>.Instance.LODDFGLDPKO.Count > 0)
			{
				MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.DOJKJENJCFN();
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(275160));
			}
		}
		else if (CJOFCHKDNGO.PKCMHEJCJNC.GPDDACIFEMK == 3)
		{
			if (OIPBBKDGBMO())
			{
				return;
			}
			CGBMGEDJEOK.GIHGGCIHBLK(1030002);
			CameraManager.BKNOIINGGHK(CJOFCHKDNGO.PKCMHEJCJNC.MEADJEFAKLH);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafePutPanel, CJOFCHKDNGO.PKCMHEJCJNC.MEADJEFAKLH);
		}
		PlayerController.KEMKEJJOGFH(CJOFCHKDNGO);
	}

	public MCBADPAOMJF MFKJNBOIMGL()
	{
		uint num = Singleton<LMAIIFAKIDH>.Instance.HKNHADGECON;
		uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (!Singleton<LMAIIFAKIDH>.Instance.LODDFGLDPKO.ContainsKey(num))
		{
			MCBADPAOMJF dataById = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(num, ignoreEmpty: true);
			if (num2 >= dataById.BJOBIOMLHOD)
			{
				return dataById;
			}
			return null;
		}
		MCBADPAOMJF dataById2 = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(num + 1, ignoreEmpty: true);
		if (dataById2 != null && num2 >= dataById2.BJOBIOMLHOD)
		{
			return dataById2;
		}
		foreach (KeyValuePair<uint, MHDPLPOODJA> item in Singleton<LMAIIFAKIDH>.Instance.LODDFGLDPKO.OrderBy((KeyValuePair<uint, MHDPLPOODJA> levelData) => levelData.Key))
		{
			MCBADPAOMJF dataById3 = LKPKEOCIFAI.JGKBGEIEEOH.GetDataById(item.Key);
			foreach (uint item2 in LKPKEOCIFAI.KNDEPDNCHCB.GetDataById(dataById3.INNJPDAGFLN).AEBGIGLHENM)
			{
				if (!item.Value.BNJDFMEJPJJ.Contains(item2))
				{
					return dataById3;
				}
			}
		}
		return null;
	}

	public override void Awake()
	{
		base.Awake();
		LPGHBBNLIFA();
		EDIIOPAPMGD = new List<ANKIKEGEIBL>();
		ModelManager = EGPEEEIOKFM<ActivityKittyCafeModelManager>();
		CameraManager = EGPEEEIOKFM<ActivityKittyCafeCameraManager>();
		PlayerController = EGPEEEIOKFM<ActivityKittyCafePlayerController>();
		ModelInteractManager = EGPEEEIOKFM<ActivityKittyCafeModelInteractManager>();
		StaffManager = EGPEEEIOKFM<ActivityKittyCafeStaffManager>();
		DecorationManager = EGPEEEIOKFM<ActivityKittyCafeDecorationManager>();
		MFACDEPEBID.AKKGPHLOBPM();
		CLOLOIGJNFF();
	}

	public void LKPGGHGNAOF(uint PJMBHGEABBN, MapField<uint, uint> MJBEIBBKNIN)
	{
		if (ModelManager == null || MJBEIBBKNIN.Count == 0)
		{
			return;
		}
		uint num = 0u;
		uint num2 = Singleton<LMAIIFAKIDH>.Instance.MHKACDHELAI.BECFPODMHFC;
		foreach (KeyValuePair<uint, uint> item in MJBEIBBKNIN)
		{
			if (item.Key == num2)
			{
				num += item.Value;
			}
		}
		ActivityKittyCafeModel fPGEFLMBLHH = ModelManager.IHLMGPCNGDN(PJMBHGEABBN);
		HCEFOGCKHAN.IMEHFOJFKKB?.MGKGKLHBNBM($"+{num}", fPGEFLMBLHH);
	}

	public void DBPNBAEKFPF(uint IHCHOJFOAAJ, uint ONGNCEJOLOF, uint OMBDIJEFBBF)
	{
		NNHFCOKELMB nNHFCOKELMB = new NNHFCOKELMB
		{
			APJLCBGMDML = 1u,
			JAPGHBLFAKE = "2",
			MNPDHJCGDIC = IHCHOJFOAAJ,
			ONGNCEJOLOF = ONGNCEJOLOF,
			OMBDIJEFBBF = OMBDIJEFBBF
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PlayAssetLog, null, nNHFCOKELMB);
	}

	private bool NJLGBKHLIEO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void GCOIBHGFMOC()
	{
		foreach (ANKIKEGEIBL item in EDIIOPAPMGD)
		{
			if (item != null)
			{
				item.EFMIHFBCBBP();
				item.DBACAELENFL();
			}
		}
		CJMIODAMPAK = false;
	}

	private bool OIPBBKDGBMO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void CLOLOIGJNFF()
	{
		foreach (ANKIKEGEIBL item in EDIIOPAPMGD)
		{
			item?.CLOLOIGJNFF();
		}
	}

	public static bool HFJADODBKOH()
	{
		string text = PGCDLFJOLEL.IEHPKLPNECJ("UIKittyCafe2LoadingDialog");
		string text2 = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()).ToString("yyyy-MM-dd");
		if (text == text2)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeMainPanel);
			return true;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeLoadingDialog);
		PGCDLFJOLEL.IAJOODHADFC("UIKittyCafe2LoadingDialog", text2);
		return false;
	}

	public void MHPEFIHCPBJ(uint NAJIIMOICOE)
	{
		KAMLBAFOHGG.IILEFEIJALF lCHDHKPOFMB = new KAMLBAFOHGG.IILEFEIJALF(NAJIIMOICOE, KAMLBAFOHGG.IPDCGKBEPFK.Festival);
		CGBMGEDJEOK.GIHGGCIHBLK(1030002);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeMakePanel, lCHDHKPOFMB);
	}

	private void LPGHBBNLIFA()
	{
		if (!(EIKEIFGOLFB != null))
		{
			EIKEIFGOLFB = new GameObject("[ActivityRoot]");
			NHOOJCBDPIJ = new GameObject("[ActorRoot]");
			NHOOJCBDPIJ.transform.SetParent(EIKEIFGOLFB.transform, worldPositionStays: false);
			KGAABLALEBJ = new GameObject("[ArticleRoot]");
			KGAABLALEBJ.transform.SetParent(EIKEIFGOLFB.transform, worldPositionStays: false);
		}
	}

	private void Update()
	{
		using (new ProfilerMarker("_UpdateAllActivityKittyCafeSystem").Auto())
		{
			foreach (ANKIKEGEIBL item in EDIIOPAPMGD)
			{
				item?.HIMGLOBHPPI();
			}
		}
	}

	public float CCFHCKFGGJA()
	{
		return LKPKEOCIFAI.MEMFGCNAAMO.AEMJIOGCEJM;
	}

	public void DOJKJENJCFN()
	{
		KAMLBAFOHGG.IILEFEIJALF lCHDHKPOFMB = new KAMLBAFOHGG.IILEFEIJALF(0u, KAMLBAFOHGG.IPDCGKBEPFK.Limited);
		CGBMGEDJEOK.GIHGGCIHBLK(1030002);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafeMakePanel, lCHDHKPOFMB);
	}

	public void HBPFBAALMJO(bool LGNBOLHDHNC = true)
	{
		foreach (uint item in LKPKEOCIFAI.GEPANKBOLHN.GetDataById(3L).KJDGFOJPJCL)
		{
			JAJFPFMAKBI dataById = LKPKEOCIFAI.DGOKJIFMHKI.GetDataById(item);
			if (dataById != null && !string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.PAHGGMFHDJO)) && Singleton<LMAIIFAKIDH>.Instance.KKJLIJBBOLP(dataById.OAECAMNLCID))
			{
				CGBMGEDJEOK.GIHGGCIHBLK(1030002);
				if (LGNBOLHDHNC)
				{
					CameraManager.BKNOIINGGHK(dataById.MEADJEFAKLH);
				}
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIKittyCafePutPanel, dataById.MEADJEFAKLH);
				return;
			}
		}
		LoggerHelper.Info("没有满足条件的猫猫放置点！");
	}
}
