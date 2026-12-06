using System.Collections.Generic;
using AlanTools.Weather;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace DayNightWeather;

[ExecuteAlways]
public class DayNightWeatherController : MonoBehaviour
{
	private struct GGMKKLALIKE
	{
		public bool KHDOHAOPMGH;

		public DayNightWeatherProfileSO AHHEGJHDLCE;

		public float AACGEKCJNAB;

		public DGKDAPLGOAK BCGNDGLJCFK;

		public TimeWeatherSetting MNKEFIKDDBH;

		public long NLILLFPKAIB;
	}

	public DayNightWeatherProfileSO profile;

	public List<Light> auxiliaryDirectionalLights = new List<Light>();

	public List<Light> auxiliarySpotLights = new List<Light>();

	public List<Light> auxiliaryPointLights = new List<Light>();

	public List<ReflectionProbe> reflectionProbes = new List<ReflectionProbe>();

	private NCIKBEEOEMC.JOMBPPCPFCB EPOIDFODCKK;

	private bool MBLKNHLHEDD;

	private DayNightWeatherProfileSO HOIJBOOGCFD;

	private NCIKBEEOEMC.CCJNJEPHCGK DLMMJALAOIA;

	private TimeWeatherSetting GJCACJIPBON;

	private DayNightWeatherProfileSO PDJNEDBDOEJ;

	private bool KAAJPBGOMAG;

	private bool COFJLCJCEGH;

	private string FBIGAKEEDKK;

	private string OAMMHOKPFEO;

	private DGKDAPLGOAK MIGGLIFOFKA;

	private bool LMMNHJMMPEB;

	private DGKDAPLGOAK IAJECFBDNKO;

	private DGKDAPLGOAK CCCHLGMAJFG;

	private GGMKKLALIKE MMLOGNANGML;

	private GGMKKLALIKE ADNMPGIDFIK;

	private long CBMGMFCDBLM;

	private float JINKCBNHKGK = 1f;

	private float DCJBCFONJDB = 1f;

	private float NBHEDCLDABK = 1f;

	private float OFLAILOKEPP;

	private float CAPFMOAHHDC;

	private float OEIDEJDDELJ;

	private float IFLIFNHKEPJ;

	private float KGEKNELOPEL;

	private float HEEOKEGNBLI;

	private float KOGBCBCLHEJ;

	private TimeWeatherSetting GLELOFIAJAE;

	private AJKDCALCPPN GEPEOILOMMB;

	private bool HHPDNNOLIGC;

	public static bool GCODIFFJOJB
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	private void KJFLBDFGGEG(Scene AEPJJGGOCLM, Scene JOCLPKEJGPM)
	{
		if (Application.isPlaying)
		{
			if (gameObject.scene != JOCLPKEJGPM)
			{
				MCIEKGMIGMP();
			}
			else
			{
				PAHNNOMKAEL();
			}
		}
	}

	public void GNKJNDFEMFI(TimeWeatherSetting HKEECEAMPNH)
	{
		if (HKEECEAMPNH == null)
		{
			return;
		}
		if (Application.isPlaying)
		{
			if (LMKBOEGBEMK())
			{
				NCIKBEEOEMC.IDNILJNLFLG(HKEECEAMPNH, EPOIDFODCKK, DPLGBEHPCFD: true);
				GLELOFIAJAE = NCIKBEEOEMC.LGBDIGJNPOM(HKEECEAMPNH, HKEECEAMPNH, 0f);
			}
			return;
		}
		APMIFEENKBM();
		if (HKEECEAMPNH.postEffect == null)
		{
			HKEECEAMPNH.postEffect = new PostEffectSettings();
		}
		if (HKEECEAMPNH.material == null)
		{
			HKEECEAMPNH.material = new WeatherMaterialSettings();
		}
		PostEffectVolumeBindings jFECKPKINIC = ((profile != null) ? profile.postEffectVolumeBindings : null);
		string lPCPLBPEAIK = ((profile != null) ? profile.skyboxPanoramicPath : null);
		NCIKBEEOEMC.HNLBCMJHEBI(HKEECEAMPNH.lighting, auxiliaryDirectionalLights, auxiliarySpotLights, auxiliaryPointLights, reflectionProbes);
		NCIKBEEOEMC.CLPKAEHJFGL(HKEECEAMPNH.sky, lPCPLBPEAIK);
		NCIKBEEOEMC.NMKCHDBLJEH(HKEECEAMPNH.postEffect, jFECKPKINIC);
		NCIKBEEOEMC.OHCPCCJEIKG(HKEECEAMPNH.material, (profile != null) ? profile.sharedMaterialTargets : null);
		NCIKBEEOEMC.KEJNPFIGEBD(HKEECEAMPNH.grass);
		NCIKBEEOEMC.PFMNELLCLPM(HKEECEAMPNH.fogVisual, null, 0f);
		if (LMKBOEGBEMK())
		{
			NCIKBEEOEMC.CNPEDFJOKNP(HKEECEAMPNH.weatherFx, null, 0f, EPOIDFODCKK);
		}
		HDFFKKHFHGM();
		NCIKBEEOEMC.FGFAMBECKLC(HKEECEAMPNH.weatherFx, null, 0f, EPOIDFODCKK);
		DynamicGI.UpdateEnvironment();
	}

	private void HDFFKKHFHGM()
	{
		if (EPOIDFODCKK == null)
		{
			EPOIDFODCKK = new NCIKBEEOEMC.JOMBPPCPFCB();
		}
		GBAOPEGDDPP();
	}

	private void PCNPCKDBDOK(float PHLIBECGKMO)
	{
		if (!Mathf.Approximately(OEIDEJDDELJ, KGEKNELOPEL))
		{
			KOGBCBCLHEJ += PHLIBECGKMO;
			float t = ((HEEOKEGNBLI > 0f) ? Mathf.Clamp01(KOGBCBCLHEJ / HEEOKEGNBLI) : 1f);
			OEIDEJDDELJ = Mathf.Lerp(IFLIFNHKEPJ, KGEKNELOPEL, Mathf.SmoothStep(0f, 1f, t));
			NCIKBEEOEMC.DDPGACLFKLB(EPOIDFODCKK, OEIDEJDDELJ);
		}
	}

	public void BCMAAHHCAPP()
	{
		NCIKBEEOEMC.NAOCLPDGDDF(EPOIDFODCKK);
		PGBMKKNBLGJ();
		MBLKNHLHEDD = false;
		COFJLCJCEGH = false;
		FBIGAKEEDKK = null;
		OAMMHOKPFEO = null;
		GLELOFIAJAE = null;
		HHPDNNOLIGC = false;
	}

	private bool EGPEACHADAF(float CHELPAKEKJD, DGKDAPLGOAK APHNAKNEGED, out TimeWeatherSetting HKEECEAMPNH)
	{
		if (DCOMKGEKNAC(MMLOGNANGML, CHELPAKEKJD, APHNAKNEGED))
		{
			MMLOGNANGML.NLILLFPKAIB = ++CBMGMFCDBLM;
			HKEECEAMPNH = MMLOGNANGML.MNKEFIKDDBH;
			return true;
		}
		if (DCOMKGEKNAC(ADNMPGIDFIK, CHELPAKEKJD, APHNAKNEGED))
		{
			ADNMPGIDFIK.NLILLFPKAIB = ++CBMGMFCDBLM;
			HKEECEAMPNH = ADNMPGIDFIK.MNKEFIKDDBH;
			return true;
		}
		HKEECEAMPNH = null;
		return false;
	}

	private void OnDisable()
	{
		SceneManager.activeSceneChanged -= KJFLBDFGGEG;
		MCIEKGMIGMP();
		JBHJGGIIGMD();
	}

	private void NPMOHCKCJBO(List<SharedAuxiliaryLightDefinition> HMFIILKHHPD, List<Light> DBGBFAJMMJB, LightType ANOJLEPEKGL)
	{
		if (DBGBFAJMMJB == null)
		{
			return;
		}
		DBGBFAJMMJB.Clear();
		if (HMFIILKHHPD != null)
		{
			for (int i = 0; i < HMFIILKHHPD.Count; i++)
			{
				SharedAuxiliaryLightDefinition lPKBAELNKLH = HMFIILKHHPD.get_Item(i);
				Light item = NHEEHGLNDCJ(lPKBAELNKLH, ANOJLEPEKGL);
				DBGBFAJMMJB.Add(item);
			}
		}
	}

	private void Update()
	{
		if (Application.isPlaying && HOIJBOOGCFD != profile)
		{
			JPAHLJPGNOP();
		}
		if (Application.isPlaying)
		{
			PCNPCKDBDOK(Time.deltaTime);
		}
		if (Application.isPlaying && !Mathf.Approximately(JINKCBNHKGK, NBHEDCLDABK))
		{
			CAPFMOAHHDC += Time.deltaTime;
			float num = ((OFLAILOKEPP > 0f) ? Mathf.Clamp01(CAPFMOAHHDC / OFLAILOKEPP) : 1f);
			JINKCBNHKGK = Mathf.Lerp(DCJBCFONJDB, NBHEDCLDABK, Mathf.SmoothStep(0f, 1f, num));
			if (num >= 1f)
			{
				JINKCBNHKGK = NBHEDCLDABK;
			}
			NCIKBEEOEMC.OJPABJBHJCC(EPOIDFODCKK, JINKCBNHKGK);
		}
	}

	public bool IOPNONHBDPN(out TimeWeatherSetting MJCKAFAFJCH)
	{
		MJCKAFAFJCH = GLELOFIAJAE;
		return MJCKAFAFJCH != null;
	}

	private void KAKKKHPIOFC(List<SharedReflectionProbeDefinition> HMFIILKHHPD, List<ReflectionProbe> FGJIBILOEAB)
	{
		if (FGJIBILOEAB == null)
		{
			return;
		}
		FGJIBILOEAB.Clear();
		if (HMFIILKHHPD != null)
		{
			for (int i = 0; i < HMFIILKHHPD.Count; i++)
			{
				FGJIBILOEAB.Add(KHBBFBKCOEE(HMFIILKHHPD.get_Item(i)));
			}
		}
	}

	private void OnValidate()
	{
		JPAHLJPGNOP();
	}

	public void EHBJFJBFADN(float IEELGIJIDAL, float MKLGCENPBKL)
	{
		if (Application.isPlaying)
		{
			IEELGIJIDAL = Mathf.Clamp01(IEELGIJIDAL);
			if (MKLGCENPBKL <= 0f || Mathf.Approximately(JINKCBNHKGK, IEELGIJIDAL))
			{
				JINKCBNHKGK = IEELGIJIDAL;
				DCJBCFONJDB = IEELGIJIDAL;
				NBHEDCLDABK = IEELGIJIDAL;
				OFLAILOKEPP = 0f;
				CAPFMOAHHDC = 0f;
				NCIKBEEOEMC.OJPABJBHJCC(EPOIDFODCKK, IEELGIJIDAL);
			}
			else
			{
				DCJBCFONJDB = JINKCBNHKGK;
				NBHEDCLDABK = IEELGIJIDAL;
				OFLAILOKEPP = MKLGCENPBKL;
				CAPFMOAHHDC = 0f;
			}
		}
	}

	private void PDIKPIHFPKB(float CHELPAKEKJD, DGKDAPLGOAK APHNAKNEGED, TimeWeatherSetting HKEECEAMPNH)
	{
		GGMKKLALIKE gGMKKLALIKE = new GGMKKLALIKE
		{
			KHDOHAOPMGH = true,
			AHHEGJHDLCE = profile,
			AACGEKCJNAB = CHELPAKEKJD,
			BCGNDGLJCFK = APHNAKNEGED,
			MNKEFIKDDBH = HKEECEAMPNH,
			NLILLFPKAIB = ++CBMGMFCDBLM
		};
		if (!MMLOGNANGML.KHDOHAOPMGH || (ADNMPGIDFIK.KHDOHAOPMGH && MMLOGNANGML.NLILLFPKAIB <= ADNMPGIDFIK.NLILLFPKAIB))
		{
			MMLOGNANGML = gGMKKLALIKE;
		}
		else
		{
			ADNMPGIDFIK = gGMKKLALIKE;
		}
	}

	public bool CHAAPCIDMOP(float CHELPAKEKJD, TimeWeatherSetting NBGDHAAFCFB, AJKDCALCPPN CDHFDBEODBO, float BDMIOOCOHMH, bool DLKJKFDFOJE = false)
	{
		if (GCODIFFJOJB || NBGDHAAFCFB == null)
		{
			return false;
		}
		if (!FICKHHGNEGE(CHELPAKEKJD, CDHFDBEODBO, out var HKEECEAMPNH) || !LMKBOEGBEMK())
		{
			return false;
		}
		BDMIOOCOHMH = Mathf.Clamp01(BDMIOOCOHMH);
		bool dPLGBEHPCFD = DLKJKFDFOJE || !COFJLCJCEGH || !HHPDNNOLIGC || AJKDCALCPPN.IBNIKKECHNI(GEPEOILOMMB, CDHFDBEODBO) || BDMIOOCOHMH >= 1f;
		NCIKBEEOEMC.GLAGAADJGLD(NBGDHAAFCFB, HKEECEAMPNH, BDMIOOCOHMH, EPOIDFODCKK, dPLGBEHPCFD);
		COFJLCJCEGH = true;
		MIGGLIFOFKA = CDHFDBEODBO.BCGNDGLJCFK;
		LMMNHJMMPEB = BDMIOOCOHMH < 1f;
		GLELOFIAJAE = NCIKBEEOEMC.LGBDIGJNPOM(NBGDHAAFCFB, HKEECEAMPNH, BDMIOOCOHMH);
		GEPEOILOMMB = CDHFDBEODBO;
		HHPDNNOLIGC = true;
		return true;
	}

	private void PAHNNOMKAEL()
	{
		if (Application.isPlaying && isActiveAndEnabled && gameObject.scene == SceneManager.GetActiveScene() && GJCACJIPBON != null && PDJNEDBDOEJ == profile)
		{
			GNKJNDFEMFI(GJCACJIPBON);
		}
	}

	private bool LMKBOEGBEMK()
	{
		if (Application.isPlaying && (!isActiveAndEnabled || gameObject.scene != SceneManager.GetActiveScene()))
		{
			MCIEKGMIGMP();
			return false;
		}
		if (MBLKNHLHEDD && KAAJPBGOMAG == Application.isPlaying && HOIJBOOGCFD == profile && (!Application.isPlaying || DLMMJALAOIA.PPGDKONNEKJ == gameObject.scene))
		{
			return true;
		}
		return JPAHLJPGNOP();
	}

	private bool DCOMKGEKNAC(GGMKKLALIKE AKOPIEPIMGE, float CHELPAKEKJD, DGKDAPLGOAK APHNAKNEGED)
	{
		if (AKOPIEPIMGE.KHDOHAOPMGH && AKOPIEPIMGE.AHHEGJHDLCE == profile && AKOPIEPIMGE.AACGEKCJNAB.Equals(CHELPAKEKJD) && AKOPIEPIMGE.BCGNDGLJCFK == APHNAKNEGED)
		{
			return AKOPIEPIMGE.MNKEFIKDDBH != null;
		}
		return false;
	}

	private void GBAOPEGDDPP()
	{
		float oEIDEJDDELJ = OEIDEJDDELJ;
		NCIKBEEOEMC.DDPGACLFKLB(EPOIDFODCKK, oEIDEJDDELJ);
	}

	private ReflectionProbe KHBBFBKCOEE(SharedReflectionProbeDefinition LPKBAELNKLH)
	{
		if (LPKBAELNKLH == null || string.IsNullOrEmpty(LPKBAELNKLH.probeHierarchyPath))
		{
			return null;
		}
		Transform transform = FJJGAIEAPEN(LPKBAELNKLH.probeHierarchyPath);
		if (Application.isPlaying)
		{
			return DLMMJALAOIA.NBEKCGLKCBC<ReflectionProbe>(LPKBAELNKLH.probeHierarchyPath);
		}
		if (!(transform != null))
		{
			return null;
		}
		return transform.GetComponent<ReflectionProbe>();
	}

	public void HDDEHAMNFDA(TimeWeatherSetting ONANDKNGBMI, TimeWeatherSetting CMKDLGINDHH, float GIANBBJADPH)
	{
		HDDEHAMNFDA(ONANDKNGBMI, CMKDLGINDHH, GIANBBJADPH, OKGFJJAIBKN: true);
	}

	private void JBHJGGIIGMD()
	{
		JINKCBNHKGK = 1f;
		DCJBCFONJDB = 1f;
		NBHEDCLDABK = 1f;
		OFLAILOKEPP = 0f;
		CAPFMOAHHDC = 0f;
	}

	public bool JPAHLJPGNOP()
	{
		BCMAAHHCAPP();
		HOIJBOOGCFD = profile;
		if (Application.isPlaying && (!gameObject.scene.IsValid() || !gameObject.scene.isLoaded))
		{
			return false;
		}
		if (Application.isPlaying && (DLMMJALAOIA == null || DLMMJALAOIA.PPGDKONNEKJ != gameObject.scene))
		{
			DLMMJALAOIA = new NCIKBEEOEMC.CCJNJEPHCGK(gameObject.scene);
		}
		DLMMJALAOIA?.OFCHEBBKLAO();
		if (profile == null)
		{
			return false;
		}
		APMIFEENKBM();
		if (EPOIDFODCKK == null)
		{
			EPOIDFODCKK = new NCIKBEEOEMC.JOMBPPCPFCB();
		}
		EPOIDFODCKK.KIJHMPIDDBA = (Application.isPlaying ? DLMMJALAOIA : null);
		NCIKBEEOEMC.OJPABJBHJCC(EPOIDFODCKK, JINKCBNHKGK);
		GBAOPEGDDPP();
		EPOIDFODCKK.NAKDAADJGKN.Clear();
		EPOIDFODCKK.NAKDAADJGKN.AddRange(auxiliaryDirectionalLights);
		EPOIDFODCKK.ODPGAGDPOBB.Clear();
		EPOIDFODCKK.ODPGAGDPOBB.AddRange(auxiliarySpotLights);
		EPOIDFODCKK.COMMLEOLPFF.Clear();
		EPOIDFODCKK.COMMLEOLPFF.AddRange(auxiliaryPointLights);
		EPOIDFODCKK.GMCCEHLPGAF.Clear();
		EPOIDFODCKK.GMCCEHLPGAF.AddRange(reflectionProbes);
		if (Application.isPlaying)
		{
			NCIKBEEOEMC.HCBLGPEFOHA(profile.sharedMaterialTargets, EPOIDFODCKK);
		}
		else
		{
			NCIKBEEOEMC.HCBLGPEFOHA(null, EPOIDFODCKK);
		}
		NCIKBEEOEMC.DMBEPLAIMDO(profile.sharedParticleLightTargets, EPOIDFODCKK.KLFMICJPNHF, EPOIDFODCKK.KIJHMPIDDBA);
		PostEffectVolumeBindings postEffectVolumeBindings = profile.postEffectVolumeBindings;
		string text = ((postEffectVolumeBindings != null) ? postEffectVolumeBindings.vignetteVolumePath : "_PostEffect");
		string text2 = ((postEffectVolumeBindings != null) ? postEffectVolumeBindings.colorLookupVolumePath : "_PostEffect");
		string text3 = ((postEffectVolumeBindings != null) ? postEffectVolumeBindings.colorAdjustmentsVolumePath : "_PostEffect");
		string text4 = ((postEffectVolumeBindings != null) ? postEffectVolumeBindings.shadowsMidtonesHighlightsVolumePath : "_PostEffect");
		string text5 = ((postEffectVolumeBindings != null) ? postEffectVolumeBindings.exponentialHeightFogVolumePath : "_PostEffect");
		string text6 = ((postEffectVolumeBindings != null) ? postEffectVolumeBindings.cloudShadowVolumePath : "_PostEffect");
		string text7 = ((postEffectVolumeBindings != null) ? postEffectVolumeBindings.gameScenePath : "_PostEffect");
		string text8 = ((postEffectVolumeBindings != null) ? postEffectVolumeBindings.weatherManagerPath : "_PostEffect");
		if (string.IsNullOrEmpty(text7))
		{
			text7 = "_PostEffect";
		}
		if (string.IsNullOrEmpty(text8))
		{
			text8 = "_PostEffect";
		}
		if (Application.isPlaying)
		{
			EPOIDFODCKK.GGHNJGDBBDL = DLMMJALAOIA.ECOPIECCHDM<Vignette>(text);
			EPOIDFODCKK.FMCPEALPHOO = DLMMJALAOIA.ECOPIECCHDM<ColorLookup>(text2);
			EPOIDFODCKK.FIKPLDOHGLF = DLMMJALAOIA.ECOPIECCHDM<ColorAdjustments>(text3);
			EPOIDFODCKK.FGNHNAFKGHI = DLMMJALAOIA.ECOPIECCHDM<ShadowsMidtonesHighlights>(text4);
			EPOIDFODCKK.PJCMJIICHCK = DLMMJALAOIA.ECOPIECCHDM<ExponentialHeightFog>(text5);
			EPOIDFODCKK.NBPAKIIFFMI = DLMMJALAOIA.ECOPIECCHDM<CloudShadow>(text6);
			EPOIDFODCKK.PHECHJACMGP = DLMMJALAOIA.NBEKCGLKCBC<GameScene>(text7);
			EPOIDFODCKK.PEHPFJJBHIH = DLMMJALAOIA.NBEKCGLKCBC<WeatherManager>(text8);
			EPOIDFODCKK.CKCGDOKAKCG = DLMMJALAOIA.NBEKCGLKCBC<GFForSkyboxPanoramic>(string.IsNullOrEmpty(profile.skyboxPanoramicPath) ? "Skybox-Panoramic Light" : profile.skyboxPanoramicPath);
			EPOIDFODCKK.JPPMCPNNHDG = DLMMJALAOIA.LIPIPIGODKL<GLC_Controller>();
		}
		else
		{
			NCIKBEEOEMC.DOHGKBPNPAL(text, out EPOIDFODCKK.GGHNJGDBBDL);
			NCIKBEEOEMC.BMIBHCJAPMG(text2, out EPOIDFODCKK.FMCPEALPHOO);
			NCIKBEEOEMC.GMOBDHNFPJG(text3, out EPOIDFODCKK.FIKPLDOHGLF);
			NCIKBEEOEMC.GEHENEMFAGA(text4, out EPOIDFODCKK.FGNHNAFKGHI);
			NCIKBEEOEMC.OHAOIDIOGKK(text5, out EPOIDFODCKK.PJCMJIICHCK);
			NCIKBEEOEMC.DCEPAGCMDGI(text6, out EPOIDFODCKK.NBPAKIIFFMI);
			NCIKBEEOEMC.OJADHIEOLBN(text7, out EPOIDFODCKK.PHECHJACMGP);
			NCIKBEEOEMC.CKPCJDKPNKA(text8, out EPOIDFODCKK.PEHPFJJBHIH);
			NCIKBEEOEMC.HJGFMDPGGBE(profile.skyboxPanoramicPath, out EPOIDFODCKK.CKCGDOKAKCG);
			NCIKBEEOEMC.KGBDFKGFGIG(out EPOIDFODCKK.JPPMCPNNHDG);
		}
		MBLKNHLHEDD = true;
		KAAJPBGOMAG = Application.isPlaying;
		return true;
	}

	public void HDDEHAMNFDA(TimeWeatherSetting ONANDKNGBMI, TimeWeatherSetting CMKDLGINDHH, float GIANBBJADPH, bool OKGFJJAIBKN)
	{
		if (Application.isPlaying)
		{
			if (LMKBOEGBEMK())
			{
				NCIKBEEOEMC.GLAGAADJGLD(ONANDKNGBMI, CMKDLGINDHH, GIANBBJADPH, EPOIDFODCKK, OKGFJJAIBKN);
				GLELOFIAJAE = NCIKBEEOEMC.LGBDIGJNPOM(ONANDKNGBMI, CMKDLGINDHH, GIANBBJADPH);
			}
			return;
		}
		APMIFEENKBM();
		TimeWeatherSetting timeWeatherSetting = NCIKBEEOEMC.LGBDIGJNPOM(ONANDKNGBMI, CMKDLGINDHH, GIANBBJADPH);
		if (timeWeatherSetting != null)
		{
			if (timeWeatherSetting.postEffect == null)
			{
				timeWeatherSetting.postEffect = new PostEffectSettings();
			}
			if (timeWeatherSetting.material == null)
			{
				timeWeatherSetting.material = new WeatherMaterialSettings();
			}
			PostEffectVolumeBindings jFECKPKINIC = ((profile != null) ? profile.postEffectVolumeBindings : null);
			string lPCPLBPEAIK = ((profile != null) ? profile.skyboxPanoramicPath : null);
			NCIKBEEOEMC.HNLBCMJHEBI(timeWeatherSetting.lighting, auxiliaryDirectionalLights, auxiliarySpotLights, auxiliaryPointLights, reflectionProbes);
			NCIKBEEOEMC.CLPKAEHJFGL(timeWeatherSetting.sky, lPCPLBPEAIK);
			NCIKBEEOEMC.NMKCHDBLJEH(timeWeatherSetting.postEffect, jFECKPKINIC);
			NCIKBEEOEMC.OHCPCCJEIKG(timeWeatherSetting.material, (profile != null) ? profile.sharedMaterialTargets : null);
			NCIKBEEOEMC.KEJNPFIGEBD(timeWeatherSetting.grass);
			NCIKBEEOEMC.PFMNELLCLPM(ONANDKNGBMI?.fogVisual, CMKDLGINDHH?.fogVisual, GIANBBJADPH);
			if (LMKBOEGBEMK())
			{
				NCIKBEEOEMC.CNPEDFJOKNP(ONANDKNGBMI?.weatherFx, CMKDLGINDHH?.weatherFx, GIANBBJADPH, EPOIDFODCKK);
			}
			HDFFKKHFHGM();
			NCIKBEEOEMC.FGFAMBECKLC(ONANDKNGBMI?.weatherFx, CMKDLGINDHH?.weatherFx, GIANBBJADPH, EPOIDFODCKK);
			if (OKGFJJAIBKN)
			{
				DynamicGI.UpdateEnvironment();
			}
		}
	}

	public bool FICKHHGNEGE(float CHELPAKEKJD, AJKDCALCPPN IEELGIJIDAL, out TimeWeatherSetting HKEECEAMPNH)
	{
		HKEECEAMPNH = null;
		if (profile == null)
		{
			return false;
		}
		if (IEELGIJIDAL.HHNBHBAAFBK == GPEEPGPCJOE.RegionalPresentation)
		{
			RegionalWeatherPresentationSetting regionalWeatherPresentationSetting = profile.NIMPPLLMNDE(IEELGIJIDAL.AIAPABOHOCK, IEELGIJIDAL.BCGNDGLJCFK);
			if (regionalWeatherPresentationSetting != null)
			{
				HKEECEAMPNH = regionalWeatherPresentationSetting;
				return true;
			}
		}
		return NCGKDCLFBPD(CHELPAKEKJD, IEELGIJIDAL.BCGNDGLJCFK, out HKEECEAMPNH);
	}

	public void APMIFEENKBM()
	{
		if (reflectionProbes == null)
		{
			reflectionProbes = new List<ReflectionProbe>();
		}
		NPMOHCKCJBO((profile != null) ? profile.sharedDirectionalLights : null, auxiliaryDirectionalLights, LightType.Directional);
		NPMOHCKCJBO((profile != null) ? profile.sharedSpotLights : null, auxiliarySpotLights, LightType.Spot);
		NPMOHCKCJBO((profile != null) ? profile.sharedPointLights : null, auxiliaryPointLights, LightType.Point);
		KAKKKHPIOFC((profile != null) ? profile.sharedReflectionProbes : null, reflectionProbes);
	}

	private void OnEnable()
	{
		SceneManager.activeSceneChanged += KJFLBDFGGEG;
		if (Application.isPlaying)
		{
			OEIDEJDDELJ = KGEKNELOPEL;
		}
		JPAHLJPGNOP();
		PAHNNOMKAEL();
	}

	private void MCIEKGMIGMP()
	{
		if (GLELOFIAJAE != null)
		{
			GJCACJIPBON = GLELOFIAJAE;
			PDJNEDBDOEJ = HOIJBOOGCFD;
		}
		BCMAAHHCAPP();
	}

	private bool NCGKDCLFBPD(float CHELPAKEKJD, DGKDAPLGOAK APHNAKNEGED, out TimeWeatherSetting HKEECEAMPNH)
	{
		HKEECEAMPNH = null;
		float cHELPAKEKJD = HGNNBMHDGCO.HDGKHAIIDFN(CHELPAKEKJD);
		if (EGPEACHADAF(cHELPAKEKJD, APHNAKNEGED, out HKEECEAMPNH))
		{
			return true;
		}
		if (!CNLIKIMLMEE(CHELPAKEKJD, APHNAKNEGED, out var ONANDKNGBMI, out var CMKDLGINDHH, out var FOBEPDCLAEP))
		{
			return false;
		}
		HKEECEAMPNH = NCIKBEEOEMC.LGBDIGJNPOM(ONANDKNGBMI, CMKDLGINDHH, FOBEPDCLAEP);
		if (HKEECEAMPNH == null)
		{
			return false;
		}
		PDIKPIHFPKB(cHELPAKEKJD, APHNAKNEGED, HKEECEAMPNH);
		return true;
	}

	private Transform FJJGAIEAPEN(string HMJBFGGCMLI)
	{
		if (Application.isPlaying)
		{
			if (DLMMJALAOIA == null || DLMMJALAOIA.PPGDKONNEKJ != base.gameObject.scene)
			{
				DLMMJALAOIA = new NCIKBEEOEMC.CCJNJEPHCGK(base.gameObject.scene);
			}
			GameObject gameObject = DLMMJALAOIA.JICBBPKPFFC(HMJBFGGCMLI);
			if (!(gameObject != null))
			{
				return null;
			}
			return gameObject.transform;
		}
		GameObject gameObject2 = GameObject.Find(HMJBFGGCMLI);
		if (gameObject2 != null)
		{
			return gameObject2.transform;
		}
		string[] array = HMJBFGGCMLI.Split('/');
		if (array.Length == 0)
		{
			return null;
		}
		GameObject gameObject3 = GameObject.Find(array[0]);
		if (gameObject3 == null)
		{
			return null;
		}
		Transform transform = gameObject3.transform;
		for (int i = 1; i < array.Length; i++)
		{
			transform = transform.Find(array[i]);
			if (transform == null)
			{
				return null;
			}
		}
		return transform;
	}

	public void GPOPCJFLGPF(bool PAKDFHDECHM, float MKLGCENPBKL)
	{
		if (Application.isPlaying)
		{
			float num = (PAKDFHDECHM ? 1f : 0f);
			IFLIFNHKEPJ = OEIDEJDDELJ;
			KGEKNELOPEL = num;
			HEEOKEGNBLI = Mathf.Max(0f, MKLGCENPBKL);
			KOGBCBCLHEJ = 0f;
			if (MKLGCENPBKL <= 0f || Mathf.Approximately(OEIDEJDDELJ, num))
			{
				OEIDEJDDELJ = num;
				NCIKBEEOEMC.DDPGACLFKLB(EPOIDFODCKK, num);
			}
		}
	}

	public bool CFOJIHFFIML(float CHELPAKEKJD, AJKDCALCPPN IEELGIJIDAL, bool DLKJKFDFOJE = false, bool ECGNEKMILKJ = false)
	{
		if (IEELGIJIDAL.HHNBHBAAFBK == GPEEPGPCJOE.GlobalTimeline)
		{
			return CFPPAAHMOCL(CHELPAKEKJD, IEELGIJIDAL.BCGNDGLJCFK, DLKJKFDFOJE, ECGNEKMILKJ);
		}
		if (!ECGNEKMILKJ && GCODIFFJOJB)
		{
			return false;
		}
		if (!FICKHHGNEGE(CHELPAKEKJD, IEELGIJIDAL, out var HKEECEAMPNH) || !LMKBOEGBEMK())
		{
			return false;
		}
		bool dPLGBEHPCFD = DLKJKFDFOJE || !COFJLCJCEGH || !HHPDNNOLIGC || AJKDCALCPPN.IBNIKKECHNI(GEPEOILOMMB, IEELGIJIDAL);
		NCIKBEEOEMC.GLAGAADJGLD(HKEECEAMPNH, HKEECEAMPNH, 0f, EPOIDFODCKK, dPLGBEHPCFD);
		COFJLCJCEGH = true;
		MIGGLIFOFKA = IEELGIJIDAL.BCGNDGLJCFK;
		LMMNHJMMPEB = false;
		GLELOFIAJAE = NCIKBEEOEMC.LGBDIGJNPOM(HKEECEAMPNH, HKEECEAMPNH, 0f);
		GEPEOILOMMB = IEELGIJIDAL;
		HHPDNNOLIGC = true;
		return true;
	}

	private void PGBMKKNBLGJ()
	{
		MMLOGNANGML = default;
		ADNMPGIDFIK = default;
		CBMGMFCDBLM = 0L;
	}

	public bool PHBMGLHMDHG(float CHELPAKEKJD, DGKDAPLGOAK EGDLFOOKHID, DGKDAPLGOAK KGADJJPAPLM, float BDMIOOCOHMH, bool DLKJKFDFOJE = false)
	{
		if (GCODIFFJOJB)
		{
			return false;
		}
		bool flag = BDMIOOCOHMH <= 0f;
		bool flag2 = !LMMNHJMMPEB || IAJECFBDNKO != EGDLFOOKHID || CCCHLGMAJFG != KGADJJPAPLM;
		if (flag | flag2)
		{
			PGBMKKNBLGJ();
		}
		if (!NCGKDCLFBPD(CHELPAKEKJD, EGDLFOOKHID, out var HKEECEAMPNH))
		{
			return false;
		}
		if (!NCGKDCLFBPD(CHELPAKEKJD, KGADJJPAPLM, out var HKEECEAMPNH2))
		{
			return false;
		}
		if (!LMKBOEGBEMK())
		{
			return false;
		}
		bool dPLGBEHPCFD = DLKJKFDFOJE || !COFJLCJCEGH || !LMMNHJMMPEB || IAJECFBDNKO != EGDLFOOKHID || CCCHLGMAJFG != KGADJJPAPLM || BDMIOOCOHMH >= 1f;
		NCIKBEEOEMC.GLAGAADJGLD(HKEECEAMPNH, HKEECEAMPNH2, BDMIOOCOHMH, EPOIDFODCKK, dPLGBEHPCFD);
		COFJLCJCEGH = true;
		MIGGLIFOFKA = KGADJJPAPLM;
		LMMNHJMMPEB = BDMIOOCOHMH < 1f;
		IAJECFBDNKO = EGDLFOOKHID;
		CCCHLGMAJFG = KGADJJPAPLM;
		GLELOFIAJAE = NCIKBEEOEMC.LGBDIGJNPOM(HKEECEAMPNH, HKEECEAMPNH2, BDMIOOCOHMH);
		GEPEOILOMMB = AJKDCALCPPN.KOIIOBGODOE(KGADJJPAPLM);
		HHPDNNOLIGC = true;
		return true;
	}

	public bool CFPPAAHMOCL(float CHELPAKEKJD, DGKDAPLGOAK APHNAKNEGED, bool DLKJKFDFOJE = false, bool ECGNEKMILKJ = false)
	{
		if (!ECGNEKMILKJ && GCODIFFJOJB)
		{
			return false;
		}
		if (!CNLIKIMLMEE(CHELPAKEKJD, APHNAKNEGED, out var ONANDKNGBMI, out var CMKDLGINDHH, out var FOBEPDCLAEP))
		{
			return false;
		}
		if (!LMKBOEGBEMK())
		{
			return false;
		}
		bool dPLGBEHPCFD = DLKJKFDFOJE || !COFJLCJCEGH || MIGGLIFOFKA != APHNAKNEGED || FBIGAKEEDKK != ONANDKNGBMI.phaseId || OAMMHOKPFEO != CMKDLGINDHH.phaseId;
		NCIKBEEOEMC.GLAGAADJGLD(ONANDKNGBMI, CMKDLGINDHH, FOBEPDCLAEP, EPOIDFODCKK, dPLGBEHPCFD);
		COFJLCJCEGH = true;
		MIGGLIFOFKA = APHNAKNEGED;
		FBIGAKEEDKK = ONANDKNGBMI.phaseId;
		OAMMHOKPFEO = CMKDLGINDHH.phaseId;
		LMMNHJMMPEB = false;
		GLELOFIAJAE = NCIKBEEOEMC.LGBDIGJNPOM(ONANDKNGBMI, CMKDLGINDHH, FOBEPDCLAEP);
		GEPEOILOMMB = AJKDCALCPPN.KOIIOBGODOE(APHNAKNEGED);
		HHPDNNOLIGC = true;
		return true;
	}

	private Light NHEEHGLNDCJ(SharedAuxiliaryLightDefinition LPKBAELNKLH, LightType ANOJLEPEKGL)
	{
		if (LPKBAELNKLH == null || string.IsNullOrEmpty(LPKBAELNKLH.lightHierarchyPath))
		{
			return null;
		}
		Transform transform = FJJGAIEAPEN(LPKBAELNKLH.lightHierarchyPath);
		if (transform == null)
		{
			return null;
		}
		Light light = transform.GetComponent<Light>();
		if (Application.isPlaying)
		{
			light = DLMMJALAOIA.NBEKCGLKCBC<Light>(LPKBAELNKLH.lightHierarchyPath);
		}
		if (light == null)
		{
			return null;
		}
		if (!Application.isPlaying && ANOJLEPEKGL != LightType.Directional)
		{
			light.type = ANOJLEPEKGL;
		}
		return light;
	}

	private void OnDestroy()
	{
		SceneManager.activeSceneChanged -= KJFLBDFGGEG;
		BCMAAHHCAPP();
	}

	public void EGGMLHNOKGL()
	{
		NCIKBEEOEMC.EGGMLHNOKGL(EPOIDFODCKK);
	}

	public bool CNLIKIMLMEE(float CHELPAKEKJD, DGKDAPLGOAK APHNAKNEGED, out TimeWeatherSetting ONANDKNGBMI, out TimeWeatherSetting CMKDLGINDHH, out float FOBEPDCLAEP)
	{
		ONANDKNGBMI = null;
		CMKDLGINDHH = null;
		FOBEPDCLAEP = 0f;
		if (profile == null)
		{
			return false;
		}
		profile.CKCALHPMHEC();
		profile.OONHANCLKFK();
		if (!HGNNBMHDGCO.CNLIKIMLMEE(profile, CHELPAKEKJD, APHNAKNEGED, out var PLDNADKNAIA))
		{
			return false;
		}
		ONANDKNGBMI = PLDNADKNAIA.CKNFBMKHKPC;
		CMKDLGINDHH = PLDNADKNAIA.KKHMBLCBNBO;
		FOBEPDCLAEP = PLDNADKNAIA.GKMIOCEDNDN;
		return true;
	}
}
