using System.Runtime.CompilerServices;
using CommonFrameWork;
using PlanarReflections3;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class HLGPCIGKCPK : NNKPNGPMLDC
{
	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private GameObject GCMJDPMOHGA;

	private GameObject MHHHJGPHONL;

	private PlanarReflectionsCaster DEFAPOEDHLB;

	private Camera CHOEKEBCMEL;

	private SceneGaussianBlur JDCGLENBKDM;

	private GameObject IAMFIMKNFHI;

	public static string DEFEJMKNLCM = "IsGachaModel";

	private bool MBPKGBBFJIL;

	private LightProbes PDJJJLJLLLC;

	public bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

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

	public Camera INFLLHBPEHE()
	{
		return CHOEKEBCMEL;
	}

	public override void IEHELNOGDLE(uint OFCGONAHHGK = 0u)
	{
		base.IEHELNOGDLE(OFCGONAHHGK);
		T0BGHelper.NGEGBPHNAND.BCFBGAJCIKL();
		LightmapSettings.lightProbes = null;
		LightProbes.TetrahedralizeAsync();
		if (null != DEFAPOEDHLB)
		{
			DEFAPOEDHLB.enabled = true;
		}
	}

	public override void DKJLAHHEPNA(float IMBDBDFDNLH)
	{
		base.DKJLAHHEPNA(IMBDBDFDNLH);
		NADNHMPLMBJ(JDCGLENBKDM, IAMFIMKNFHI, IMBDBDFDNLH);
	}

	protected override void GDFIIIIBNKO()
	{
		MBPKGBBFJIL = (bool)(DMLAAAJAFLL.JOKJKBCBJAG(DEFEJMKNLCM) ?? ((object)false));
		GAIJCGKOOKH = DMLAAAJAFLL.DFEGCAIJOBG;
		Scene activeScene = SceneManager.GetActiveScene();
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		new GameObject("[T0BGHelper]").AddComponent<T0BGHelper>().JMKDGKFAHAE(MBPKGBBFJIL);
		SceneManager.SetActiveScene(activeScene);
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			string name = gameObject.name;
			if (!(name == "_LightSetting"))
			{
				if (name == "Camera")
				{
					CHOEKEBCMEL = gameObject.GetComponent<Camera>();
				}
				continue;
			}
			MHHHJGPHONL = gameObject;
			Transform transform = MHHHJGPHONL.transform.Find("_PostEffect");
			if (transform != null)
			{
				IAMFIMKNFHI = transform.gameObject;
				Volume component = IAMFIMKNFHI.GetComponent<Volume>();
				if (component != null)
				{
					foreach (VolumeComponent component2 in component.profile.components)
					{
						if (component2 is SceneGaussianBlur jDCGLENBKDM)
						{
							JDCGLENBKDM = jDCGLENBKDM;
						}
					}
				}
			}
			PlanarReflectionsCaster[] componentsInChildren = MHHHJGPHONL.GetComponentsInChildren<PlanarReflectionsCaster>();
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				DEFAPOEDHLB = componentsInChildren[0];
			}
		}
		NHFFLPFCGJD(HAGLNLAFGNA: false);
		NFPCBJLKFBL = true;
		DHEEPDDFIEI(KGLHBNLBMMA: false);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		T0BGHelper.IMEHFOJFKKB.GCOIBHGFMOC();
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		if (NFPCBJLKFBL.Equals(KGLHBNLBMMA))
		{
			if (KGLHBNLBMMA)
			{
				SceneManager.SetActiveScene(GAIJCGKOOKH);
			}
			return;
		}
		NFPCBJLKFBL = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			SceneManager.SetActiveScene(GAIJCGKOOKH);
			T0BGHelper.NGEGBPHNAND.BCFBGAJCIKL();
		}
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (null != gameObject)
			{
				gameObject.SetActive(KGLHBNLBMMA);
			}
		}
		T0BGHelper.IMEHFOJFKKB?.NKPIPLNDBDI();
	}

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		base.FCHGPGONDMM(KGLHBNLBMMA);
	}

	public override void IDDOJLJBHFE()
	{
		base.IDDOJLJBHFE();
		EABKBIGJMEO(JDCGLENBKDM);
	}

	public static void CNKJIAKFACG(uint EEIHGBCNPPA)
	{
		if (EEIHGBCNPPA == 0)
		{
			return;
		}
		PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(EEIHGBCNPPA);
		if (dataById == null || dataById.NLCEOGLCJCH != 6)
		{
			return;
		}
		OGICBECHJNO dataById2 = LKPKEOCIFAI.MMHALPADLPJ.GetDataById(EEIHGBCNPPA);
		if (dataById2 != null)
		{
			string arg = IPLBBEFEDIP.CJFACLOEAON();
			string eHPLDGOLFJJ = string.Format("Assets/ArtsResource/Scene/Aimo/02Aimo_Command_BG/{0}/{0}{1}.unity", dataById2.PPGDKONNEKJ, arg);
			Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<HLGPCIGKCPK>(OPAIOHOAACK.T0BG, eHPLDGOLFJJ);
			T0BGHelper.T0BGId = EEIHGBCNPPA;
			if (dataById.LCGJGHODNLB != 0)
			{
				T0BGHelper.T0BGClothesData = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.LCGJGHODNLB);
			}
		}
	}

	public void NHFFLPFCGJD(bool HAGLNLAFGNA)
	{
		if (null != CHOEKEBCMEL)
		{
			CHOEKEBCMEL.enabled = HAGLNLAFGNA;
		}
	}
}
