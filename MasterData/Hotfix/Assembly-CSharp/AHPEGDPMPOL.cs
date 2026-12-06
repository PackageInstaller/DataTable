using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarkSpace;
using GF.DarKov;
using GF.DarKov.FogOfWar.SDF;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class AHPEGDPMPOL : BOKNLBMHDEO, JCMIIHNGEBA, KHGLMFEDMKD, LJICMLLGJLG
{
	private const string CBBMGHEJDJK = "QuickLoad/ECS";

	private Transform GDLEOKDBOJD;

	private Vector3 IDEGNNPDIKE;

	private DarKovDitherScreenFadeAreaSettings MOBCLFLGBCB;

	private VisionOcclusionSystem JCCMCGCBOGJ;

	private VisionOcclusionPlayerDriver HNHKKDPAHKA;

	private float IGLCODGMJJF;

	private bool NOKGLHBKPEN;

	private NOIBENINIII EOEBNMAOJMK;

	private bool JJNDPENGHNG;

	private const float AGMGBPFMLPB = 1000f;

	[CompilerGenerated]
	private bool PJBINCJPOMN__BackingField;

	[CompilerGenerated]
	private Volume IINGMJBLHHL__BackingField;

	public VisionOcclusionPlayerDriver IMFCEHPNLBA => HNHKKDPAHKA;

	public bool FEHHILPOENP
	{
		[CompilerGenerated]
		get
		{
			return PJBINCJPOMN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PJBINCJPOMN__BackingField = value;
		}
	}

	public Volume EHMDIDANIGG
	{
		[CompilerGenerated]
		get
		{
			return IINGMJBLHHL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IINGMJBLHHL__BackingField = value;
		}
	}

	private NOIBENINIII FCCAEKANIPO()
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			KLEJAKJNEKA dNCPDCJEAIG = DNCPDCJEAIG;
			if (dNCPDCJEAIG == null)
			{
				return null;
			}
			nOIBENINIII = dNCPDCJEAIG.MAOHHLJACDI;
		}
		return nOIBENINIII;
	}

	private void MDGEKFJDONH()
	{
		ADNICNOHBJB aDNICNOHBJB = PHLALMOHEID.NJDAHKKCOKB?.OOAMFGHCGLH;
		if (!JJNDPENGHNG && aDNICNOHBJB != null)
		{
			aDNICNOHBJB.BMHOHLKEOAF.BKLNOBHICGJ(INGJKBLOOPB);
			JJNDPENGHNG = true;
		}
	}

	public void BIJAGMIABAF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Unknown opcode: 0xB1*/;
	}

	public static bool BOFAFPKGFBK(Camera FIDKFDAAMKD, Vector2 IGMLPMEPABC, float DFMNOEMKJHK, out Vector3 MJKKFAGFKPA)
	{
		Ray ray = FIDKFDAAMKD.ScreenPointToRay(IGMLPMEPABC);
		Vector3 origin = ray.origin;
		Vector3 direction = ray.direction;
		if (Mathf.Abs(direction.y) < 1E-06f)
		{
			MJKKFAGFKPA = Vector3.zero;
			return false;
		}
		float num = (DFMNOEMKJHK - origin.y) / direction.y;
		if (num < 0f)
		{
			MJKKFAGFKPA = Vector3.zero;
			return false;
		}
		MJKKFAGFKPA = origin + direction * num;
		return true;
	}

	public override void LPGHBBNLIFA()
	{
	}

	private void GBILDBPLKLD(Vector2 LLEFBNOPGNC, Vector3 HPKFHKCGLKF)
	{
		NIIBADLKGOK(1, LLEFBNOPGNC, HPKFHKCGLKF);
		NIIBADLKGOK(3, LLEFBNOPGNC, HPKFHKCGLKF);
	}

	public override void GCOIBHGFMOC()
	{
		AEPBCEIOEAI.BHNNKCGGBLK(null);
		AEPBCEIOEAI.KGMHJINBNED();
		PMOPOAMOAHO.KKEFBKJAOGA<GPGCCNAJCIN>()?.KDJGOAOGOLM();
		NOKGLHBKPEN = false;
		DFBFPIPEODI.FKBEHNIDJED("QuickLoad/ECS");
	}

	private void CCEMMAAOBAI()
	{
		ADNICNOHBJB aDNICNOHBJB = PHLALMOHEID.NJDAHKKCOKB?.OOAMFGHCGLH;
		if (!JJNDPENGHNG || aDNICNOHBJB == null)
		{
			JJNDPENGHNG = false;
			return;
		}
		aDNICNOHBJB.BMHOHLKEOAF.MODICEEOPPK(INGJKBLOOPB);
		JJNDPENGHNG = false;
	}

	public void EGAKNLEFFAO(float NFAIIBBIKEP, float DPDFIEHLFLD, float BMOGEGIEHCL, float EBGEJBIDMBH)
	{
		if (!(HNHKKDPAHKA == null))
		{
			float spotRadius = Mathf.Max(0f, DPDFIEHLFLD) * Mathf.Max(0f, 1f + BMOGEGIEHCL);
			HNHKKDPAHKA.AlwaysVisibleRadius = Mathf.Max(0f, EBGEJBIDMBH);
			HNHKKDPAHKA.SpotRadius = spotRadius;
			HNHKKDPAHKA.SpotAngleDeg = Mathf.Clamp(NFAIIBBIKEP, 0f, 360f);
		}
	}

	private void PADMKADBNEK()
	{
		GameObject playerRoot = DarKovGameRoot.Ins.PlayerRoot;
		if (!(playerRoot == null))
		{
			MOBCLFLGBCB = playerRoot.GetComponent<DarKovDitherScreenFadeAreaSettings>();
			if (MOBCLFLGBCB == null)
			{
				MOBCLFLGBCB = playerRoot.AddComponent<DarKovDitherScreenFadeAreaSettings>();
			}
			Vector2[] array = new Vector2[4];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = FLBOHHONBHM(i + 1);
			}
			MOBCLFLGBCB.OMBGEHJKCHB(array);
		}
	}

	private void ODMMEIEKPCF()
	{
		if (!(HNHKKDPAHKA == null) && !FEHHILPOENP)
		{
			DMKADGNKAHF dMKADGNKAHF = EOEBNMAOJMK?.MFIOGNJJLCB;
			if (dMKADGNKAHF != null)
			{
				float nFAIIBBIKEP = (float)dMKADGNKAHF.JOKJKBCBJAG(6004) / 1000f;
				float dPDFIEHLFLD = (float)dMKADGNKAHF.JOKJKBCBJAG(6005) / 1000f;
				float bMOGEGIEHCL = (float)dMKADGNKAHF.JOKJKBCBJAG(6006) / 1000f;
				float eBGEJBIDMBH = (float)dMKADGNKAHF.JOKJKBCBJAG(6007) / 1000f;
				EGAKNLEFFAO(nFAIIBBIKEP, dPDFIEHLFLD, bMOGEGIEHCL, eBGEJBIDMBH);
			}
		}
	}

	private void NIIBADLKGOK(int HBEALIHDADG, Vector2 LLEFBNOPGNC, Vector3 HPKFHKCGLKF)
	{
		if (MOBCLFLGBCB == null || !MOBCLFLGBCB.GJKEBOMLJBN(HBEALIHDADG, out var CBJMLLKCMJD) || CBJMLLKCMJD.y <= 0f)
		{
			AEPBCEIOEAI.HBOONEAAKGD(HBEALIHDADG);
		}
		else
		{
			AEPBCEIOEAI.KJBFLKMKIGL(HBEALIHDADG, LLEFBNOPGNC, HPKFHKCGLKF, CBJMLLKCMJD.x, CBJMLLKCMJD.y);
		}
	}

	private void DJJDLFDEIOE(int HBEALIHDADG, Vector3 HPKFHKCGLKF)
	{
		if (MOBCLFLGBCB == null || !MOBCLFLGBCB.GJKEBOMLJBN(HBEALIHDADG, out var CBJMLLKCMJD) || CBJMLLKCMJD.y <= 0f)
		{
			AEPBCEIOEAI.HBOONEAAKGD(HBEALIHDADG);
		}
		else
		{
			AEPBCEIOEAI.JEGBJGHMKIF(HBEALIHDADG, HPKFHKCGLKF, CBJMLLKCMJD.x, CBJMLLKCMJD.y);
		}
	}

	private void CKKNOJIBHNK()
	{
		GameObject fogOfWarRoot = DarKovGameRoot.Ins.FogOfWarRoot;
		if (fogOfWarRoot == null)
		{
			LoggerHelper.Error("[DarKovFadeEffect] FogOfWarRoot is null!");
			GPGCCNAJCIN gPGCCNAJCIN = PMOPOAMOAHO.KKEFBKJAOGA<GPGCCNAJCIN>();
			if (gPGCCNAJCIN != null && !gPGCCNAJCIN.JMPMDLNJKKJ)
			{
				gPGCCNAJCIN.KDJGOAOGOLM();
			}
			return;
		}
		if (HNHKKDPAHKA == null)
		{
			Transform transform = fogOfWarRoot.transform.Find("VisionPlayer");
			GameObject gameObject = ((transform != null) ? transform.gameObject : new GameObject("VisionPlayer"));
			gameObject.transform.SetParent(fogOfWarRoot.transform);
			HNHKKDPAHKA = gameObject.PLEEIGGKEIJ<VisionOcclusionPlayerDriver>();
			HNHKKDPAHKA.HeightOffset = 1f;
		}
		JCCMCGCBOGJ = (DarKovGameRoot.NCKFCHONFCG(out var HLIPHBIPNJE) ? HLIPHBIPNJE : null);
		if (JCCMCGCBOGJ != null)
		{
			string text = FFHMEDHDOCG.LBEIAOMNICN((Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as JDLIKLIDHNC)?.FCPKPJJDJLD?.DMMMCJNEBOB);
			if (string.IsNullOrEmpty(text))
			{
				LoggerHelper.Error("[DarKovFadeEffect] 无法解析当前暗区场景，静态视野遮挡数据将不加载。");
			}
			JCCMCGCBOGJ.blueNoiseTexPath = FFHMEDHDOCG.LDGIILOPPCD("LDR_LLL1_0");
			JCCMCGCBOGJ.spotCookieTexPath = FFHMEDHDOCG.LDGIILOPPCD("light_01");
			JCCMCGCBOGJ.runtimeBakeTarget = HNHKKDPAHKA.transform;
			JCCMCGCBOGJ.staticSdfSettings.sceneBakeDataPath = text;
		}
		if (JCCMCGCBOGJ == null)
		{
			LoggerHelper.Error("[DarKovFadeEffect] VisionOcclusionSystem is null!");
			GPGCCNAJCIN gPGCCNAJCIN2 = PMOPOAMOAHO.KKEFBKJAOGA<GPGCCNAJCIN>();
			if (gPGCCNAJCIN2 != null && !gPGCCNAJCIN2.JMPMDLNJKKJ)
			{
				gPGCCNAJCIN2.KDJGOAOGOLM();
			}
		}
		else
		{
			JCCMCGCBOGJ.NPDMGKJOMDO();
			JCCMCGCBOGJ.enableFogRendering = true;
			PMOPOAMOAHO.KKEFBKJAOGA<GPGCCNAJCIN>()?.OKKCCPOEPCF(JCCMCGCBOGJ, HNHKKDPAHKA, HNHKKDPAHKA.transform);
		}
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	private void JACILNFAJHO()
	{
		DMKADGNKAHF dMKADGNKAHF = EOEBNMAOJMK?.MFIOGNJJLCB;
		if (dMKADGNKAHF != null)
		{
			dMKADGNKAHF.BKLNOBHICGJ(6004, PAKHJIMEKLH);
			dMKADGNKAHF.BKLNOBHICGJ(6005, PAKHJIMEKLH);
			dMKADGNKAHF.BKLNOBHICGJ(6006, PAKHJIMEKLH);
			dMKADGNKAHF.BKLNOBHICGJ(6007, PAKHJIMEKLH);
			dMKADGNKAHF.BKLNOBHICGJ(8005, BKLFHKDACFJ);
		}
	}

	public static void KCAFHPALHMG()
	{
		int num = LayerMask.NameToLayer("TinyObjectsCulling");
		int num2 = LayerMask.NameToLayer("TransparentEnvironment");
		if (num < 0 || num2 < 0)
		{
			LoggerHelper.Error("[DarKovFadeEffect] Missing TinyObjectsCulling or TransparentEnvironment layer.");
		}
		int num3 = 0;
		if (num >= 0)
		{
			num3 |= 1 << num;
		}
		if (num2 >= 0)
		{
			num3 |= 1 << num2;
		}
		DFBFPIPEODI.NPDMGKJOMDO(new DFBFPIPEODI.GGCJKDIOJPN
		{
			GFDENMIGMOJ = num3,
			OMLALAAODEJ = num,
			MEMNBOEEDNJ = num2,
			JKMAGDFHKPD = true,
			AJALBADPAKG = "QuickLoad/ECS"
		});
		if (DFBFPIPEODI.IIIIEDEGGIB)
		{
			DFBFPIPEODI.IMEHFOJFKKB.MFDOJCKKBOK(DOPNDNCHIAB: true, "QuickLoad/ECS");
		}
	}

	private void DFEFDCIEAHB()
	{
		NOIBENINIII nOIBENINIII = FCCAEKANIPO();
		if (EOEBNMAOJMK != nOIBENINIII)
		{
			KHPNDHJKLPO();
			EOEBNMAOJMK = nOIBENINIII;
			JACILNFAJHO();
			ODMMEIEKPCF();
		}
	}

	private void INGJKBLOOPB(uint NHLLDNKMFMG, uint GCJPMPHCKAN)
	{
		DFEFDCIEAHB();
		ODMMEIEKPCF();
	}

	private void DOMOCMELMHJ(Vector3 HPKFHKCGLKF)
	{
		DJJDLFDEIOE(2, HPKFHKCGLKF);
		DJJDLFDEIOE(4, HPKFHKCGLKF);
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		DFBFPIPEODI dFBFPIPEODI = DFBFPIPEODI.IMEHFOJFKKB;
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (GDLEOKDBOJD != null && nOIBENINIII != null && MOBCLFLGBCB != null)
		{
			dFBFPIPEODI?.KBIODHOOFGE(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI.y, MOBCLFLGBCB.GGLLOGABKCA, MOBCLFLGBCB.OBLCHAKONKG);
		}
		else
		{
			dFBFPIPEODI?.BILEKOABPBP();
		}
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC;
		if (camera == null)
		{
			AEPBCEIOEAI.BHNNKCGGBLK(null);
			AEPBCEIOEAI.KGMHJINBNED();
			return;
		}
		AEPBCEIOEAI.BHNNKCGGBLK(camera);
		if (GDLEOKDBOJD != null)
		{
			DOMOCMELMHJ(GDLEOKDBOJD.position);
			Vector2 vector = PHLALMOHEID.NJDAHKKCOKB?.GNFKCACBMDO?.HHEJPFBKEEO ?? ((Vector2)Input.mousePosition);
			if (BOFAFPKGFBK(camera, vector, GDLEOKDBOJD.position.y, out IDEGNNPDIKE))
			{
				GBILDBPLKLD(vector, IDEGNNPDIKE);
			}
			else
			{
				AEPBCEIOEAI.HBOONEAAKGD(1);
				AEPBCEIOEAI.HBOONEAAKGD(3);
			}
		}
		else
		{
			AEPBCEIOEAI.KGMHJINBNED();
		}
		if (DFBFPIPEODI.IIIIEDEGGIB)
		{
			DFBFPIPEODI.IMEHFOJFKKB.EAAOGEBCGMN(camera);
		}
		MDGEKFJDONH();
		DFEFDCIEAHB();
		ICOGAFMBOJK(PHLIBECGKMO);
	}

	private void KHPNDHJKLPO()
	{
		NOIBENINIII eOEBNMAOJMK = EOEBNMAOJMK;
		EOEBNMAOJMK = null;
		DMKADGNKAHF dMKADGNKAHF = eOEBNMAOJMK?.MFIOGNJJLCB;
		if (dMKADGNKAHF != null)
		{
			dMKADGNKAHF.MODICEEOPPK(6004, PAKHJIMEKLH);
			dMKADGNKAHF.MODICEEOPPK(6005, PAKHJIMEKLH);
			dMKADGNKAHF.MODICEEOPPK(6006, PAKHJIMEKLH);
			dMKADGNKAHF.MODICEEOPPK(6007, PAKHJIMEKLH);
			dMKADGNKAHF.MODICEEOPPK(8005, BKLFHKDACFJ);
		}
	}

	private void PAKHJIMEKLH(int IMBDBDFDNLH, int PGMLDKCMECP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Unknown opcode: 0xB1*/;
	}

	private Vector3 LNIFCDENKLL()
	{
		PMNDGJJMIOH pMNDGJJMIOH = PHLALMOHEID.NJDAHKKCOKB;
		NOIBENINIII nOIBENINIII = pMNDGJJMIOH?.AGKLHECLKBL;
		KLELDLJCBHC kLELDLJCBHC = pMNDGJJMIOH?.CCCCIFLEDCH?.GMAICDBKAAG ?? default(KLELDLJCBHC);
		if (kLELDLJCBHC.AFFJPPPMDLD)
		{
			return kLELDLJCBHC.NLNIOFKGBOH;
		}
		IKGIAKKDHIC iKGIAKKDHIC = ((nOIBENINIII != null && nOIBENINIII.HPMHAMDGPII != null) ? nOIBENINIII.HPMHAMDGPII.JMPFMEIHELG : null);
		if (iKGIAKKDHIC != null)
		{
			Vector2 vector = iKGIAKKDHIC.CCLNPLIBHLP("InputForwardKey");
			Vector3 result = new Vector3(vector.x, 0f, vector.y);
			if (result.sqrMagnitude > 1E-06f)
			{
				return result;
			}
		}
		if (GDLEOKDBOJD != null)
		{
			Vector3 result2 = Vector3.ProjectOnPlane(GDLEOKDBOJD.forward, Vector3.up);
			if (result2.sqrMagnitude > 1E-06f)
			{
				return result2;
			}
		}
		return Vector3.forward;
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		if (DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC == null)
		{
			LoggerHelper.Error("[DarKovFadeEffect] DarKovCamera is null!");
			return;
		}
		PADMKADBNEK();
		GDLEOKDBOJD = IMKMEEMFBJP.FMFKPIGFEJD;
		CKKNOJIBHNK();
		MDGEKFJDONH();
		DFEFDCIEAHB();
		ODMMEIEKPCF();
	}

	private void BKLFHKDACFJ(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		if (!(HNHKKDPAHKA == null) && !FEHHILPOENP)
		{
			HNHKKDPAHKA.SpotEnable = JOCLPKEJGPM == 0;
		}
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		KHPNDHJKLPO();
		CCEMMAAOBAI();
		AEPBCEIOEAI.KGMHJINBNED();
		GDLEOKDBOJD = null;
		DFBFPIPEODI.IMEHFOJFKKB?.BILEKOABPBP();
		if (EHMDIDANIGG != null && EHMDIDANIGG.profile.TryGet<DarKovFogOfWar>(out var component))
		{
			component.active = false;
		}
	}

	private static Vector2 FLBOHHONBHM(int HBEALIHDADG)
	{
		RepeatedField<double> repeatedField;
		switch (HBEALIHDADG)
		{
		case 1:
			repeatedField = LKPKEOCIFAI.PBKDJDIEMAG.HKKLHELKNED;
			break;
		case 2:
			repeatedField = LKPKEOCIFAI.PBKDJDIEMAG.EEGNEHJPLME;
			break;
		case 3:
			repeatedField = LKPKEOCIFAI.PBKDJDIEMAG.DLOBAMMONLN;
			break;
		case 4:
			repeatedField = LKPKEOCIFAI.PBKDJDIEMAG.MAKGDDCOLBL;
			break;
		default:
			return new Vector2(0f, 0.01f);
		}
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return new Vector2(0f, 0.01f);
		}
		float num = Mathf.Max(0.01f, (float)repeatedField[0]);
		return new Vector2((repeatedField.Count > 1) ? Mathf.Clamp((float)repeatedField[1], 0f, num) : (num * 0.75f), num);
	}

	private void ICOGAFMBOJK(float PHLIBECGKMO)
	{
		if (HNHKKDPAHKA == null || GDLEOKDBOJD == null)
		{
			NOKGLHBKPEN = false;
			return;
		}
		Vector3 position = GDLEOKDBOJD.position;
		HNHKKDPAHKA.transform.position = position;
		Vector3 vector = LNIFCDENKLL();
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		if (NOKGLHBKPEN)
		{
			float maxDelta = Mathf.Max(0f, HNHKKDPAHKA.VisionForwardMaxDegPerSec) * PHLIBECGKMO;
			IGLCODGMJJF = Mathf.MoveTowardsAngle(IGLCODGMJJF, num, maxDelta);
			IGLCODGMJJF = Mathf.Repeat(IGLCODGMJJF, 360f);
		}
		else
		{
			IGLCODGMJJF = num;
			NOKGLHBKPEN = true;
		}
		HNHKKDPAHKA.transform.rotation = Quaternion.Euler(0f, IGLCODGMJJF, 0f);
	}
}
