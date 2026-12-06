using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DayNightWeather;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class BIKHJNADLGI : IMHOCDOPHBO
{
	[CompilerGenerated]
	private sealed class KJCJDOGEBHE
	{
		public BIKHJNADLGI _003C_003E4__this;

		public int revision;

		public KJCJDOGEBHE()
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

	[CompilerGenerated]
	private sealed class GMJNNDOMJOB
	{
		public int index;

		public DNKJAAMJPIM appearanceData;

		public KJCJDOGEBHE CS_0024_003C_003E8__locals1;

		internal void LJJKACLICEM(PAKFDMOIIFN modelObject)
		{
			IKHCOCMKLJO iKHCOCMKLJO = modelObject as IKHCOCMKLJO;
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.MDJJMEBNKPL(CS_0024_003C_003E8__locals1.revision, index, appearanceData) && iKHCOCMKLJO != null && !(iKHCOCMKLJO.LLJMDMEOLKJ == null))
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.NCLIJFMGNDB(iKHCOCMKLJO, index);
			}
		}

		public GMJNNDOMJOB()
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

	private const uint DIAPBHHKMPB = 86400u;

	public const int PPKNEOGLGDB = 3;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private GameObject GCMJDPMOHGA;

	private GameObject MHHHJGPHONL;

	public Light PKNAHFFHCKO;

	[CompilerGenerated]
	private Volume IINGMJBLHHL__BackingField;

	private Vector3 DHHOJJLJIHK;

	private Vector3 GNCIEGGBKNL;

	private GameObject IAMFIMKNFHI;

	private SceneGaussianBlur JDCGLENBKDM;

	private GameObject IFGAEMLHLFL;

	private DayNightWeatherController HOGIANCEEOG;

	private bool HKJECADEOBC = true;

	private bool CGMFCPENJIG;

	private bool KJJDMPIKBCO;

	[CompilerGenerated]
	private ESDarkZoneMainPanelCameraCtrl GGPLFEAKIHC__BackingField;

	private MCKKOICHNAD FABDDFLCAPB;

	private readonly DNKJAAMJPIM[] DKGAGKJJCAK = new DNKJAAMJPIM[3];

	private int FIBJKPJFEAC;

	private Animator CCJFJPJDFLM;

	public Scene GAIJCGKOOKH
	{
		[CompilerGenerated]
		get
		{
			return AFFFFNJLBNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFFFFNJLBNO__BackingField = value;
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

	public GameObject BEHGDIDAFDH => IFGAEMLHLFL;

	private ESDarkZoneMainPanelCameraCtrl OKCIGDAPKMO
	{
		[CompilerGenerated]
		get
		{
			return GGPLFEAKIHC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GGPLFEAKIHC__BackingField = value;
		}
	}

	private MCKKOICHNAD DCCHDIJCDLI => FABDDFLCAPB;

	private bool MDJJMEBNKPL(int CGPDPNMJNGG, int JFDBEBMJNEE, DNKJAAMJPIM OCKNBKOCOBI)
	{
		if (CGPDPNMJNGG == FIBJKPJFEAC && JFDBEBMJNEE >= 0 && JFDBEBMJNEE < 3)
		{
			return DKGAGKJJCAK[JFDBEBMJNEE] == OCKNBKOCOBI;
		}
		return false;
	}

	private DayNightWeatherController GEDLNGNBEOG()
	{
		if (!GAIJCGKOOKH.IsValid())
		{
			return null;
		}
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			if (!(rootGameObjects[i] == null))
			{
				DayNightWeatherController componentInChildren = rootGameObjects[i].GetComponentInChildren<DayNightWeatherController>(includeInactive: true);
				if (componentInChildren != null)
				{
					return componentInChildren;
				}
			}
		}
		return null;
	}

	private DayNightWeatherController MPKGFNEFGFI()
	{
		if (HOGIANCEEOG != null)
		{
			return HOGIANCEEOG;
		}
		if (!GAIJCGKOOKH.IsValid())
		{
			return null;
		}
		HOGIANCEEOG = GEDLNGNBEOG();
		return HOGIANCEEOG;
	}

	public bool IHLGKELEKLH(uint NIIFDJDJMNP, bool DLKJKFDFOJE = false)
	{
		DayNightWeatherController dayNightWeatherController = MPKGFNEFGFI();
		if (dayNightWeatherController == null)
		{
			if (!CGMFCPENJIG)
			{
				Debug.LogWarning("[DarKovMainScene] 场景中未找到 DayNightWeatherController，跳过局外昼夜天气应用。");
				CGMFCPENJIG = true;
			}
			return false;
		}
		if (dayNightWeatherController.profile == null)
		{
			if (!KJJDMPIKBCO)
			{
				Debug.LogWarning("[DarKovMainScene] DayNightWeatherController 未配置 Profile，跳过局外昼夜天气应用。", dayNightWeatherController);
				KJJDMPIKBCO = true;
			}
			return false;
		}
		float num = (float)(NIIFDJDJMNP % 86400) / 3600f;
		DGKDAPLGOAK defaultWeather = dayNightWeatherController.profile.defaultWeather;
		if (HKJECADEOBC)
		{
			dayNightWeatherController.BCMAAHHCAPP();
		}
		if (!dayNightWeatherController.CFPPAAHMOCL(num, defaultWeather, DLKJKFDFOJE, ECGNEKMILKJ: true))
		{
			Debug.LogWarning($"[DarKovMainScene] 局外昼夜天气应用失败。hour={num:0.00}, weather={defaultWeather}", dayNightWeatherController);
			return false;
		}
		HKJECADEOBC = false;
		return true;
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		GCMJDPMOHGA?.SetActive(KGLHBNLBMMA);
		MHHHJGPHONL?.SetActive(KGLHBNLBMMA);
		IFGAEMLHLFL?.SetActive(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			HKJECADEOBC = true;
		}
		else
		{
			DCCHDIJCDLI?.NFAHIIFNOLK(ECACABAAFDJ: false);
		}
	}

	protected override void GDFIIIIBNKO()
	{
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		FABDDFLCAPB = new MCKKOICHNAD("DarKovMainSceneTeamModels");
		SceneManager.MoveGameObjectToScene(DCCHDIJCDLI.GGFFAOOEBIO.gameObject, GAIJCGKOOKH);
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "_ArtNode":
				GCMJDPMOHGA = gameObject;
				DHHOJJLJIHK = GCMJDPMOHGA.transform.position;
				break;
			case "LightSetting":
			{
				MHHHJGPHONL = gameObject;
				GNCIEGGBKNL = MHHHJGPHONL.transform.position;
				Transform transform = MHHHJGPHONL.transform.Find("_PostEffect");
				if (!(transform != null))
				{
					break;
				}
				IAMFIMKNFHI = transform.gameObject;
				Volume volume = (EHMDIDANIGG = IAMFIMKNFHI.GetComponent<Volume>());
				if (!(volume != null))
				{
					break;
				}
				foreach (VolumeComponent component2 in volume.profile.components)
				{
					if (component2 is SceneGaussianBlur jDCGLENBKDM)
					{
						JDCGLENBKDM = jDCGLENBKDM;
					}
				}
				break;
			}
			}
		}
		JPIJPAKKFFE();
	}

	public bool DPDAIHKINGD(IList<EOICOPLMKAL> PENBKGDBKDB)
	{
		if (!GAIJCGKOOKH.IsValid() || DCCHDIJCDLI == null)
		{
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			EOICOPLMKAL obj = ((PENBKGDBKDB != null && i < PENBKGDBKDB.Count) ? PENBKGDBKDB.get_Item(i) : null);
			DKGAGKJJCAK[i] = PLLLOEIFMGO((uint)(obj?.ABJMLBBDLJF ?? 0));
		}
		PJFCEDLEMGI();
		return true;
	}

	public override void KNHCFMMCAAJ()
	{
		Singleton<GGMNGOPDEGJ>.Instance.MOLDBGCPHMJ = IMHJBDDPHGM;
	}

	private void NCLIJFMGNDB(IKHCOCMKLJO FPGEFLMBLHH, int JFDBEBMJNEE)
	{
		JCGCCBHGMAH(JFDBEBMJNEE, out var OPADFCOKLIM, out var LLKOLAIIBDB);
		FPGEFLMBLHH.JGHOMMNALCB = JFDBEBMJNEE;
		FPGEFLMBLHH.PPJGFEAOAKE.SetParent(null);
		if (GAIJCGKOOKH.IsValid() && FPGEFLMBLHH.LLJMDMEOLKJ.scene != GAIJCGKOOKH)
		{
			SceneManager.MoveGameObjectToScene(FPGEFLMBLHH.LLJMDMEOLKJ, GAIJCGKOOKH);
		}
		FPGEFLMBLHH.PPJGFEAOAKE.localScale = Vector3.one;
		FPGEFLMBLHH.PPJGFEAOAKE.position = OPADFCOKLIM;
		FPGEFLMBLHH.PPJGFEAOAKE.localEulerAngles = LLKOLAIIBDB;
		KBEBLHEANKM.CKHENGIOEJI(FPGEFLMBLHH.PPJGFEAOAKE, LayerMask.NameToLayer("Friend"));
		FPGEFLMBLHH.FJCKNDEFDKB(KGLHBNLBMMA: true);
	}

	public void KKBDPIGBNAH(string ADFAFGDMBLM)
	{
		if (!(CCJFJPJDFLM == null))
		{
			CCJFJPJDFLM.SetTrigger(ADFAFGDMBLM);
		}
	}

	private void PJFCEDLEMGI()
	{
		KJCJDOGEBHE kJCJDOGEBHE = new KJCJDOGEBHE();
		kJCJDOGEBHE._003C_003E4__this = this;
		kJCJDOGEBHE.revision = ++FIBJKPJFEAC;
		DCCHDIJCDLI.NFAHIIFNOLK(ECACABAAFDJ: false);
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		for (int i = 0; i < 3; i++)
		{
			repeatedField.Add(DKGAGKJJCAK[i]?.OMPKIALFHKL ?? 0);
		}
		DCCHDIJCDLI.AMCFDINFLLL = repeatedField;
		for (int j = 0; j < 3; j++)
		{
			GMJNNDOMJOB CS_0024_003C_003E8__locals12 = new GMJNNDOMJOB();
			CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1 = kJCJDOGEBHE;
			CS_0024_003C_003E8__locals12.appearanceData = DKGAGKJJCAK[j];
			if (CS_0024_003C_003E8__locals12.appearanceData == null)
			{
				continue;
			}
			CS_0024_003C_003E8__locals12.index = j;
			DCCHDIJCDLI.CNNDFBJMMFH(CS_0024_003C_003E8__locals12.appearanceData, CS_0024_003C_003E8__locals12.index, BFANDOFGJBP: true, (PAKFDMOIIFN modelObject) =>
			{
				IKHCOCMKLJO iKHCOCMKLJO = modelObject as IKHCOCMKLJO;
				if (CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.MDJJMEBNKPL(CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.revision, CS_0024_003C_003E8__locals12.index, CS_0024_003C_003E8__locals12.appearanceData) && iKHCOCMKLJO != null && !(iKHCOCMKLJO.LLJMDMEOLKJ == null))
				{
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.NCLIJFMGNDB(iKHCOCMKLJO, CS_0024_003C_003E8__locals12.index);
				}
			});
		}
	}

	protected override void MHEEICBDOEE()
	{
		FIBJKPJFEAC++;
		Array.Clear(DKGAGKJJCAK, 0, DKGAGKJJCAK.Length);
		DCCHDIJCDLI?.GCOIBHGFMOC();
		FABDDFLCAPB = null;
		GAIJCGKOOKH = default;
		GCMJDPMOHGA = null;
		MHHHJGPHONL = null;
		PKNAHFFHCKO = null;
		EHMDIDANIGG = null;
		IAMFIMKNFHI = null;
		JDCGLENBKDM = null;
		HOGIANCEEOG = null;
		HKJECADEOBC = true;
		CGMFCPENJIG = false;
		KJJDMPIKBCO = false;
		if (IFGAEMLHLFL != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IFGAEMLHLFL);
			IFGAEMLHLFL = null;
		}
		base.MHEEICBDOEE();
	}

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (KGLHBNLBMMA && GAIJCGKOOKH.IsValid())
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
		}
		base.FCHGPGONDMM(KGLHBNLBMMA);
	}

	private void JCGCCBHGMAH(int JFDBEBMJNEE, out Vector3 OPADFCOKLIM, out Vector3 LLKOLAIIBDB)
	{
		switch (JFDBEBMJNEE)
		{
		case 0:
			OPADFCOKLIM = OKCIGDAPKMO.ChrPoint1.transform.position;
			LLKOLAIIBDB = OKCIGDAPKMO.ChrPoint1.transform.eulerAngles;
			break;
		case 1:
			OPADFCOKLIM = OKCIGDAPKMO.ChrPoint2.transform.position;
			LLKOLAIIBDB = OKCIGDAPKMO.ChrPoint2.transform.eulerAngles;
			break;
		case 2:
			OPADFCOKLIM = OKCIGDAPKMO.ChrPoint3.transform.position;
			LLKOLAIIBDB = OKCIGDAPKMO.ChrPoint3.transform.eulerAngles;
			break;
		default:
			OPADFCOKLIM = Vector3.zero;
			LLKOLAIIBDB = Vector3.zero;
			break;
		}
	}

	private void JPIJPAKKFFE()
	{
		IFGAEMLHLFL = Singleton<JIHMNDGPNMF>.Instance.ADFMNCLBGPH("DarKovMainCamera");
		IFGAEMLHLFL.name = "cameraObj";
		SceneManager.MoveGameObjectToScene(IFGAEMLHLFL, GAIJCGKOOKH);
		OKCIGDAPKMO = IFGAEMLHLFL.GetComponentInChildren<ESDarkZoneMainPanelCameraCtrl>(includeInactive: true);
		CCJFJPJDFLM = IFGAEMLHLFL.GetComponentInChildren<Animator>(includeInactive: true);
	}

	private static DNKJAAMJPIM PLLLOEIFMGO(uint GLMHFKJLMDP)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ >= 3)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xE1*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}
}
