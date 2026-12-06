using CommonFrameWork;
using GF2.Message;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public class DebugDarKovFowTuning : DarKovMonoDebugBase<DebugDarKovFowTuning>
{
	private const string IGKPDOKBNPH = "视野Debug/属性覆盖";

	private const string FGPFFOKNHNG = "视野Debug/Driver参数";

	private const string LAANEEJLNJD = "视野Debug/Player Local Brightness";

	private const float NDNOGGPNLJO = 1000f;

	private static LJICMLLGJLG MCMEIFAAHOI;

	private static bool BOFBPCNAIAK;

	private bool JMAGHNINBHC;

	private bool LMBPDFIOLEA;

	private bool BAEKJMGGEFD;

	private int DFEBKMEELIN;

	private Color DMGPIICIGIP;

	private Color GGFIICLDJBI;

	public bool EnableFowVisionDebugTool;

	public bool EnableFowVisionDebugOverride = true;

	[Range(1f, 360f)]
	public float DebugFieldOfView = 100f;

	public float DebugViewRange = 14f;

	public float DebugViewRangeBoostRatio;

	public float DebugViewRoundRange = 3f;

	public bool DebugFlattenToXZ = true;

	public int DebugSectorSmoothness = 32;

	public Color DebugAlwaysRadiusColor = new Color(0f, 1f, 0f, 0.2f);

	public Color DebugSectorColor = new Color(1f, 0f, 0f, 0.1f);

	public static bool MHLPBNFGPCL
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private bool ONMJDDNMOJH
	{
		get
		{
			if (PlayerCharacterShadowController.CLMHKIKNFKA != null)
			{
				return PlayerCharacterShadowController.CLMHKIKNFKA.debugLocalBrightnessParams.x > 0.5f;
			}
			return false;
		}
	}

	private float PKEOGIPJCFK
	{
		get
		{
			if (!(PlayerCharacterShadowController.CLMHKIKNFKA != null))
			{
				return 0f;
			}
			return PlayerCharacterShadowController.CLMHKIKNFKA.AAOKNCBCKDF;
		}
	}

	private Vector3 OOEHFBHCKHO
	{
		get
		{
			if (!(PlayerCharacterShadowController.CLMHKIKNFKA != null))
			{
				return Vector3.zero;
			}
			return PlayerCharacterShadowController.CLMHKIKNFKA.debugLocalBrightnessCenterWS;
		}
	}

	private float HPDPNEPHMME
	{
		get
		{
			if (!(PlayerCharacterShadowController.CLMHKIKNFKA != null))
			{
				return 0f;
			}
			return PlayerCharacterShadowController.CLMHKIKNFKA.debugLocalBrightnessParams.y;
		}
	}

	private float CBKFIAAKDCG
	{
		get
		{
			if (!(PlayerCharacterShadowController.CLMHKIKNFKA != null))
			{
				return 0f;
			}
			return PlayerCharacterShadowController.CLMHKIKNFKA.debugLocalBrightnessParams.z;
		}
	}

	private float ADLAILLBCGI
	{
		get
		{
			if (!(PlayerCharacterShadowController.CLMHKIKNFKA != null))
			{
				return 0f;
			}
			return PlayerCharacterShadowController.CLMHKIKNFKA.debugLocalBrightnessParams.w;
		}
	}

	private void Update()
	{
	}

	private void FCNPIKEPHPD()
	{
		DMKADGNKAHF dMKADGNKAHF = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.MFIOGNJJLCB;
		if (dMKADGNKAHF != null)
		{
			DebugFieldOfView = (float)dMKADGNKAHF.JOKJKBCBJAG(6004) / 1000f;
			DebugViewRange = (float)dMKADGNKAHF.JOKJKBCBJAG(6005) / 1000f;
			DebugViewRangeBoostRatio = (float)dMKADGNKAHF.JOKJKBCBJAG(6006) / 1000f;
			DebugViewRoundRange = (float)dMKADGNKAHF.JOKJKBCBJAG(6007) / 1000f;
			KHHAIAPMDAF();
		}
	}

	private void NFFCPNPEJEA(VisionOcclusionPlayerDriver OBPEBNBOJPJ)
	{
		if (!LMBPDFIOLEA || OBPEBNBOJPJ == null)
		{
			LMBPDFIOLEA = false;
			return;
		}
		OBPEBNBOJPJ.flattenToXZ = BAEKJMGGEFD;
		OBPEBNBOJPJ.sectorSmoothness = DFEBKMEELIN;
		OBPEBNBOJPJ.alwaysRadiusColor = DMGPIICIGIP;
		OBPEBNBOJPJ.sectorColor = GGFIICLDJBI;
		LMBPDFIOLEA = false;
	}

	private void IPEEOGCCFKK()
	{
		if (JMAGHNINBHC)
		{
			LJICMLLGJLG mCMEIFAAHOI = MCMEIFAAHOI;
			NFFCPNPEJEA(mCMEIFAAHOI?.IMFCEHPNLBA);
			if (mCMEIFAAHOI != null)
			{
				mCMEIFAAHOI.FEHHILPOENP = false;
				mCMEIFAAHOI.BIJAGMIABAF();
			}
			JMAGHNINBHC = false;
		}
	}

	private void ABANAMAAEOD(VisionOcclusionPlayerDriver OBPEBNBOJPJ)
	{
		if (!(OBPEBNBOJPJ == null))
		{
			OBPEBNBOJPJ.flattenToXZ = DebugFlattenToXZ;
			OBPEBNBOJPJ.sectorSmoothness = Mathf.Max(3, DebugSectorSmoothness);
			OBPEBNBOJPJ.alwaysRadiusColor = DebugAlwaysRadiusColor;
			OBPEBNBOJPJ.sectorColor = DebugSectorColor;
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "视野参数测试";
	}

	private void KHLCOKBNMNP(VisionOcclusionPlayerDriver OBPEBNBOJPJ)
	{
		if (!LMBPDFIOLEA && !(OBPEBNBOJPJ == null))
		{
			BAEKJMGGEFD = OBPEBNBOJPJ.flattenToXZ;
			DFEBKMEELIN = OBPEBNBOJPJ.sectorSmoothness;
			DMGPIICIGIP = OBPEBNBOJPJ.alwaysRadiusColor;
			GGFIICLDJBI = OBPEBNBOJPJ.sectorColor;
			LMBPDFIOLEA = true;
		}
	}

	public static bool FPBKCFMCCBH(out bool DOPNDNCHIAB)
	{
		DOPNDNCHIAB = false;
		PDOCNHDPILG.DLPJCGHFIBL("当前包型不支持视野迷雾 GM");
		return false;
	}

	private void KHHAIAPMDAF()
	{
		LJICMLLGJLG mCMEIFAAHOI = MCMEIFAAHOI;
		if (mCMEIFAAHOI != null)
		{
			if (EnableFowVisionDebugTool && EnableFowVisionDebugOverride)
			{
				KHLCOKBNMNP(mCMEIFAAHOI.IMFCEHPNLBA);
				mCMEIFAAHOI.FEHHILPOENP = true;
				mCMEIFAAHOI.EGAKNLEFFAO(DebugFieldOfView, DebugViewRange, DebugViewRangeBoostRatio, DebugViewRoundRange);
				ABANAMAAEOD(mCMEIFAAHOI.IMFCEHPNLBA);
				JMAGHNINBHC = true;
			}
			else
			{
				IPEEOGCCFKK();
			}
		}
	}

	public static void BJDOOBMGAJD(LJICMLLGJLG OINGEAGOEFI)
	{
		if (MCMEIFAAHOI == OINGEAGOEFI)
		{
			DebugDarKovFowTuning debugDarKovFowTuning = DarKovMonoDebugBase<DebugDarKovFowTuning>.IMEHFOJFKKB;
			if (debugDarKovFowTuning != null)
			{
				debugDarKovFowTuning.IPEEOGCCFKK();
			}
			else if (BOFBPCNAIAK)
			{
				OINGEAGOEFI.FEHHILPOENP = false;
				OINGEAGOEFI.BIJAGMIABAF();
			}
			MCMEIFAAHOI = null;
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Invalid branch target*/;
	}

	private void OGDDHHMMNPI()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1110031u, 0);
	}

	public static void DNGOOEBKGBL(LJICMLLGJLG OINGEAGOEFI)
	{
		MCMEIFAAHOI = OINGEAGOEFI;
		DebugDarKovFowTuning debugDarKovFowTuning = DarKovMonoDebugBase<DebugDarKovFowTuning>.IMEHFOJFKKB;
		if (debugDarKovFowTuning != null)
		{
			if (BOFBPCNAIAK)
			{
				debugDarKovFowTuning.EnableFowVisionDebugTool = true;
				debugDarKovFowTuning.EnableFowVisionDebugOverride = true;
				debugDarKovFowTuning.DebugViewRoundRange = 99f;
			}
			debugDarKovFowTuning.KHHAIAPMDAF();
		}
		else if (BOFBPCNAIAK)
		{
			LPEPDNFJBDF(OINGEAGOEFI);
		}
	}

	private void OnValidate()
	{
		KHHAIAPMDAF();
	}

	private static bool LPEPDNFJBDF(LJICMLLGJLG OINGEAGOEFI)
	{
		DMKADGNKAHF dMKADGNKAHF = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.MFIOGNJJLCB;
		if (OINGEAGOEFI == null || dMKADGNKAHF == null)
		{
			return false;
		}
		OINGEAGOEFI.FEHHILPOENP = true;
		OINGEAGOEFI.EGAKNLEFFAO((float)dMKADGNKAHF.JOKJKBCBJAG(6004) / 1000f, (float)dMKADGNKAHF.JOKJKBCBJAG(6005) / 1000f, (float)dMKADGNKAHF.JOKJKBCBJAG(6006) / 1000f, 99f);
		return true;
	}
}
