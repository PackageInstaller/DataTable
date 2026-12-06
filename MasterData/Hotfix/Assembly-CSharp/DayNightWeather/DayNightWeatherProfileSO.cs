using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DayNightWeather;

[CreateAssetMenu(menuName = "Tools/DayNightWeather/Profile", fileName = "DayNightWeatherProfile")]
public class DayNightWeatherProfileSO : ScriptableObject
{
	[CompilerGenerated]
	private sealed class APCCLOIOJNG
	{
		public string areaId;

		public APCCLOIOJNG()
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

		internal bool JEAPEIGPHNL(RegionalWeatherPresentationSetting setting)
		{
			if (setting != null)
			{
				return setting.areaId == areaId;
			}
			return false;
		}

		internal bool OAPLMFNDIKO(RegionalWeatherPresentationDefinition definition)
		{
			if (definition != null)
			{
				return definition.id == areaId;
			}
			return false;
		}
	}

	public List<PhaseDefinition> phaseDefinitions = new List<PhaseDefinition>();

	public List<TimeWeatherSetting> settings = new List<TimeWeatherSetting>();

	public List<RegionalWeatherPresentationDefinition> regionalPresentationDefinitions = new List<RegionalWeatherPresentationDefinition>();

	public List<RegionalWeatherPresentationSetting> regionalPresentationSettings = new List<RegionalWeatherPresentationSetting>();

	public PostEffectVolumeBindings postEffectVolumeBindings = new PostEffectVolumeBindings();

	public string skyboxPanoramicPath = "Skybox-Panoramic Light";

	[HideInInspector]
	public string skyboxPanoramicGlobalObjectId;

	public List<SharedAuxiliaryLightDefinition> sharedSpotLights = new List<SharedAuxiliaryLightDefinition>();

	public List<SharedAuxiliaryLightDefinition> sharedPointLights = new List<SharedAuxiliaryLightDefinition>();

	public List<SharedAuxiliaryLightDefinition> sharedDirectionalLights = new List<SharedAuxiliaryLightDefinition>();

	public List<SharedReflectionProbeDefinition> sharedReflectionProbes = new List<SharedReflectionProbeDefinition>();

	public List<SharedWeatherMaterialDefinition> sharedMaterialTargets = new List<SharedWeatherMaterialDefinition>();

	public List<SharedParticleLightDefinition> sharedParticleLightTargets = new List<SharedParticleLightDefinition>();

	public string defaultPhaseId = "Morning";

	public DGKDAPLGOAK defaultWeather = DGKDAPLGOAK.Sunny;

	[Min(0f)]
	public float globalWeatherTransitionDurationSeconds = 5f;

	public bool useTransitionCurve = true;

	[Min(0f)]
	public float transitionDurationMinutes = 3f;

	public AnimationCurve transitionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[HideInInspector]
	public GCALHAPBPOD defaultPhase;

	public bool IFJABGMAMOB(string AMBEGJFIDFJ, DGKDAPLGOAK APHNAKNEGED)
	{
		return JFEMOLAGPKP(AMBEGJFIDFJ, APHNAKNEGED) != null;
	}

	public bool NBBJDGEBFCI(string PCBGAALPLEI, DGKDAPLGOAK APHNAKNEGED)
	{
		return NIMPPLLMNDE(PCBGAALPLEI, APHNAKNEGED) != null;
	}

	public RegionalWeatherPresentationSetting NIMPPLLMNDE(string PCBGAALPLEI, DGKDAPLGOAK APHNAKNEGED)
	{
		if (regionalPresentationSettings == null || string.IsNullOrEmpty(PCBGAALPLEI))
		{
			return null;
		}
		for (int i = 0; i < regionalPresentationSettings.Count; i++)
		{
			RegionalWeatherPresentationSetting regionalWeatherPresentationSetting = regionalPresentationSettings.get_Item(i);
			if (regionalWeatherPresentationSetting != null && regionalWeatherPresentationSetting.areaId == PCBGAALPLEI && regionalWeatherPresentationSetting.weather == APHNAKNEGED)
			{
				return regionalWeatherPresentationSetting;
			}
		}
		return null;
	}

	public void DKPBAJIDDHA()
	{
		CKCALHPMHEC();
		settings.Sort((TimeWeatherSetting ACCGGGPIHAM, TimeWeatherSetting FMDHHEJLPML) =>
		{
			if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
			{
				return 0;
			}
			if (ACCGGGPIHAM == null)
			{
				return 1;
			}
			if (FMDHHEJLPML == null)
			{
				return -1;
			}
			int num = ADGFALBDAHF(ACCGGGPIHAM.phaseId);
			int value = ADGFALBDAHF(FMDHHEJLPML.phaseId);
			int num2 = num.CompareTo(value);
			return (num2 != 0) ? num2 : ACCGGGPIHAM.weather.CompareTo(FMDHHEJLPML.weather);
		});
	}

	private void GNLOAAOOBNM()
	{
		CKCALHPMHEC();
		OONHANCLKFK();
		globalWeatherTransitionDurationSeconds = Mathf.Max(0f, globalWeatherTransitionDurationSeconds);
		transitionDurationMinutes = Mathf.Max(0f, transitionDurationMinutes);
		if (transitionCurve == null)
		{
			transitionCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
		}
		BIOPJCABBDF();
	}

	private static void KJFDBHACDGP<T>(List<T> KDIONDFHKEA, int PFJKICMJHLE, int IEBKLELCPED, int JCJAKHHLHJP, int INBCMGALCBC, int IPLFDMFLGMO, int JIIIKJFEAFC) where T : TimeWeatherSetting
	{
		if (KDIONDFHKEA == null)
		{
			return;
		}
		for (int i = 0; i < KDIONDFHKEA.Count; i++)
		{
			TimeWeatherSetting timeWeatherSetting = KDIONDFHKEA.get_Item(i);
			if (timeWeatherSetting != null)
			{
				if (timeWeatherSetting.lighting == null)
				{
					timeWeatherSetting.lighting = new LightingSettings();
				}
				if (timeWeatherSetting.sky == null)
				{
					timeWeatherSetting.sky = new SkySettings();
				}
				if (timeWeatherSetting.weatherFx == null)
				{
					timeWeatherSetting.weatherFx = new WeatherFxSettings();
				}
				if (timeWeatherSetting.material == null)
				{
					timeWeatherSetting.material = new WeatherMaterialSettings();
				}
				if (timeWeatherSetting.grass == null)
				{
					timeWeatherSetting.grass = new GrassSettings();
				}
				if (timeWeatherSetting.fogVisual == null)
				{
					timeWeatherSetting.fogVisual = new FogVisualSettings();
				}
				if (timeWeatherSetting.postEffect == null)
				{
					timeWeatherSetting.postEffect = new PostEffectSettings();
				}
				if (timeWeatherSetting.postEffect.weatherManager == null)
				{
					timeWeatherSetting.postEffect.weatherManager = new WeatherManagerSettings();
				}
				timeWeatherSetting.weatherFx.FEDFGGNNPLL();
				timeWeatherSetting.weatherFx.IDAPAECMMPG(JIIIKJFEAFC);
				timeWeatherSetting.lighting.KPIGNJEPNJN(PFJKICMJHLE, IEBKLELCPED, JCJAKHHLHJP, INBCMGALCBC);
				timeWeatherSetting.material.KPIGNJEPNJN(IPLFDMFLGMO);
			}
		}
	}

	public void ALCBNLALAGH()
	{
		CKCALHPMHEC();
		OONHANCLKFK();
		NGJMMMIEIIC();
		for (int i = 0; i < phaseDefinitions.Count; i++)
		{
			PhaseDefinition phaseDefinition = phaseDefinitions.get_Item(i);
			if (phaseDefinition == null || string.IsNullOrEmpty(phaseDefinition.id))
			{
				continue;
			}
			foreach (DGKDAPLGOAK item in JFPDOEMPBPM())
			{
				if (!IFJABGMAMOB(phaseDefinition.id, item))
				{
					TimeWeatherSetting timeWeatherSetting = new TimeWeatherSetting();
					timeWeatherSetting.phaseId = phaseDefinition.id;
					timeWeatherSetting.weather = item;
					settings.Add(timeWeatherSetting);
				}
			}
		}
		for (int j = 0; j < regionalPresentationDefinitions.Count; j++)
		{
			RegionalWeatherPresentationDefinition regionalWeatherPresentationDefinition = regionalPresentationDefinitions.get_Item(j);
			if (regionalWeatherPresentationDefinition == null)
			{
				continue;
			}
			if (string.IsNullOrEmpty(regionalWeatherPresentationDefinition.id))
			{
				regionalWeatherPresentationDefinition.id = HJOAIGKOHOI();
			}
			foreach (DGKDAPLGOAK item2 in JFPDOEMPBPM())
			{
				if (!NBBJDGEBFCI(regionalWeatherPresentationDefinition.id, item2))
				{
					RegionalWeatherPresentationSetting regionalWeatherPresentationSetting = new RegionalWeatherPresentationSetting();
					regionalWeatherPresentationSetting.areaId = regionalWeatherPresentationDefinition.id;
					regionalWeatherPresentationSetting.weather = item2;
					regionalPresentationSettings.Add(regionalWeatherPresentationSetting);
				}
			}
		}
		DKPBAJIDDHA();
		EPOOAAPMIJL();
		BIOPJCABBDF();
	}

	public bool IFJABGMAMOB(GCALHAPBPOD GEGHENLENEF, DGKDAPLGOAK APHNAKNEGED)
	{
		return IFJABGMAMOB(MBCHPAPOIBP(GEGHENLENEF), APHNAKNEGED);
	}

	[CompilerGenerated]
	private int BEOONHGHFEK(TimeWeatherSetting ACCGGGPIHAM, TimeWeatherSetting FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return 0;
		}
		if (ACCGGGPIHAM == null)
		{
			return 1;
		}
		if (FMDHHEJLPML == null)
		{
			return -1;
		}
		int num = ADGFALBDAHF(ACCGGGPIHAM.phaseId);
		int value = ADGFALBDAHF(FMDHHEJLPML.phaseId);
		int num2 = num.CompareTo(value);
		if (num2 != 0)
		{
			return num2;
		}
		return ACCGGGPIHAM.weather.CompareTo(FMDHHEJLPML.weather);
	}

	public void BIOPJCABBDF()
	{
		if (settings == null)
		{
			settings = new List<TimeWeatherSetting>();
		}
		NGJMMMIEIIC();
		if (sharedDirectionalLights == null)
		{
			sharedDirectionalLights = new List<SharedAuxiliaryLightDefinition>();
		}
		if (sharedReflectionProbes == null)
		{
			sharedReflectionProbes = new List<SharedReflectionProbeDefinition>();
		}
		int pFJKICMJHLE = ((sharedSpotLights != null) ? sharedSpotLights.Count : 0);
		int iEBKLELCPED = ((sharedPointLights != null) ? sharedPointLights.Count : 0);
		int count = sharedDirectionalLights.Count;
		int count2 = sharedReflectionProbes.Count;
		int iPLFDMFLGMO = ((sharedMaterialTargets != null) ? sharedMaterialTargets.Count : 0);
		int jIIIKJFEAFC = ((sharedParticleLightTargets != null) ? sharedParticleLightTargets.Count : 0);
		KJFDBHACDGP(settings, pFJKICMJHLE, iEBKLELCPED, count, count2, iPLFDMFLGMO, jIIIKJFEAFC);
		KJFDBHACDGP(regionalPresentationSettings, pFJKICMJHLE, iEBKLELCPED, count, count2, iPLFDMFLGMO, jIIIKJFEAFC);
	}

	public static string HJOAIGKOHOI()
	{
		return Guid.NewGuid().ToString("N");
	}

	[CompilerGenerated]
	private int HEOILHKJGKN(RegionalWeatherPresentationSetting ACCGGGPIHAM, RegionalWeatherPresentationSetting FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
		{
			return 0;
		}
		if (ACCGGGPIHAM == null)
		{
			return 1;
		}
		if (FMDHHEJLPML == null)
		{
			return -1;
		}
		int num = KLOABGBAIIA(ACCGGGPIHAM.areaId).CompareTo(KLOABGBAIIA(FMDHHEJLPML.areaId));
		if (num != 0)
		{
			return num;
		}
		return ACCGGGPIHAM.weather.CompareTo(FMDHHEJLPML.weather);
	}

	private int ADGFALBDAHF(string AMBEGJFIDFJ)
	{
		for (int i = 0; i < phaseDefinitions.Count; i++)
		{
			if (phaseDefinitions.get_Item(i) != null && phaseDefinitions.get_Item(i).id == AMBEGJFIDFJ)
			{
				return i;
			}
		}
		return int.MaxValue;
	}

	private void NGJMMMIEIIC()
	{
		if (regionalPresentationDefinitions == null)
		{
			regionalPresentationDefinitions = new List<RegionalWeatherPresentationDefinition>();
		}
		if (regionalPresentationSettings == null)
		{
			regionalPresentationSettings = new List<RegionalWeatherPresentationSetting>();
		}
	}

	public TimeWeatherSetting JFEMOLAGPKP(string AMBEGJFIDFJ, DGKDAPLGOAK APHNAKNEGED)
	{
		for (int i = 0; i < settings.Count; i++)
		{
			TimeWeatherSetting timeWeatherSetting = settings.get_Item(i);
			if (timeWeatherSetting != null && timeWeatherSetting.phaseId == AMBEGJFIDFJ && timeWeatherSetting.weather == APHNAKNEGED)
			{
				return timeWeatherSetting;
			}
		}
		return null;
	}

	public TimeWeatherSetting JFEMOLAGPKP(GCALHAPBPOD GEGHENLENEF, DGKDAPLGOAK APHNAKNEGED)
	{
		return JFEMOLAGPKP(MBCHPAPOIBP(GEGHENLENEF), APHNAKNEGED);
	}

	private int KLOABGBAIIA(string PCBGAALPLEI)
	{
		if (regionalPresentationDefinitions == null)
		{
			return int.MaxValue;
		}
		for (int i = 0; i < regionalPresentationDefinitions.Count; i++)
		{
			RegionalWeatherPresentationDefinition regionalWeatherPresentationDefinition = regionalPresentationDefinitions.get_Item(i);
			if (regionalWeatherPresentationDefinition != null && regionalWeatherPresentationDefinition.id == PCBGAALPLEI)
			{
				return i;
			}
		}
		return int.MaxValue;
	}

	public float LPICDJDFNIM(float IFAGJKJMGBH)
	{
		if (!useTransitionCurve || IFAGJKJMGBH <= 0.0001f)
		{
			return 0f;
		}
		return Mathf.Max(0f, IFAGJKJMGBH - GMIHIIAOHFF(IFAGJKJMGBH));
	}

	public RegionalWeatherPresentationDefinition BJPPOHLJGON(string CDDHFHBBCMD)
	{
		NGJMMMIEIIC();
		RegionalWeatherPresentationDefinition regionalWeatherPresentationDefinition = new RegionalWeatherPresentationDefinition(HJOAIGKOHOI(), string.IsNullOrEmpty(CDDHFHBBCMD) ? "新区域" : CDDHFHBBCMD);
		regionalPresentationDefinitions.Add(regionalWeatherPresentationDefinition);
		foreach (DGKDAPLGOAK item in JFPDOEMPBPM())
		{
			RegionalWeatherPresentationSetting regionalWeatherPresentationSetting = new RegionalWeatherPresentationSetting();
			regionalWeatherPresentationSetting.areaId = regionalWeatherPresentationDefinition.id;
			regionalWeatherPresentationSetting.weather = item;
			regionalPresentationSettings.Add(regionalWeatherPresentationSetting);
		}
		EPOOAAPMIJL();
		BIOPJCABBDF();
		return regionalWeatherPresentationDefinition;
	}

	private static void HDEJLJOEGDK(TimeWeatherSetting OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			if (OIAPNLFMIFI.weatherFx == null)
			{
				OIAPNLFMIFI.weatherFx = new WeatherFxSettings();
			}
			if (OIAPNLFMIFI.grass == null)
			{
				OIAPNLFMIFI.grass = new GrassSettings();
			}
			if (OIAPNLFMIFI.fogVisual == null)
			{
				OIAPNLFMIFI.fogVisual = new FogVisualSettings();
			}
			if (OIAPNLFMIFI.postEffect == null)
			{
				OIAPNLFMIFI.postEffect = new PostEffectSettings();
			}
			if (OIAPNLFMIFI.postEffect.weatherManager == null)
			{
				OIAPNLFMIFI.postEffect.weatherManager = new WeatherManagerSettings();
			}
			OIAPNLFMIFI.weatherFx.FEDFGGNNPLL();
		}
	}

	public bool MHPLDBBLPMA(out string BICCLELBBHF)
	{
		BICCLELBBHF = null;
		if (regionalPresentationDefinitions == null)
		{
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < regionalPresentationDefinitions.Count; i++)
		{
			RegionalWeatherPresentationDefinition regionalWeatherPresentationDefinition = regionalPresentationDefinitions.get_Item(i);
			if (regionalWeatherPresentationDefinition != null && !string.IsNullOrEmpty(regionalWeatherPresentationDefinition.id) && !hashSet.Add(regionalWeatherPresentationDefinition.id))
			{
				BICCLELBBHF = regionalWeatherPresentationDefinition.id;
				return true;
			}
		}
		return false;
	}

	public void CKCALHPMHEC()
	{
		if (phaseDefinitions == null)
		{
			phaseDefinitions = new List<PhaseDefinition>();
		}
		if (phaseDefinitions.Count == 0)
		{
			phaseDefinitions.Add(new PhaseDefinition("Morning", "早晨", 6f));
			phaseDefinitions.Add(new PhaseDefinition("Noon", "中午", 12f));
			phaseDefinitions.Add(new PhaseDefinition("Evening", "傍晚", 18f));
			phaseDefinitions.Add(new PhaseDefinition("Night", "夜晚", 20f));
		}
	}

	private float GMIHIIAOHFF(float IFAGJKJMGBH)
	{
		return Mathf.Min(Mathf.Max(0f, transitionDurationMinutes) / 60f, Mathf.Max(0f, IFAGJKJMGBH));
	}

	public void EPOOAAPMIJL()
	{
		NGJMMMIEIIC();
		regionalPresentationSettings.Sort((RegionalWeatherPresentationSetting ACCGGGPIHAM, RegionalWeatherPresentationSetting FMDHHEJLPML) =>
		{
			if (ACCGGGPIHAM == null && FMDHHEJLPML == null)
			{
				return 0;
			}
			if (ACCGGGPIHAM == null)
			{
				return 1;
			}
			if (FMDHHEJLPML == null)
			{
				return -1;
			}
			int num = KLOABGBAIIA(ACCGGGPIHAM.areaId).CompareTo(KLOABGBAIIA(FMDHHEJLPML.areaId));
			return (num != 0) ? num : ACCGGGPIHAM.weather.CompareTo(FMDHHEJLPML.weather);
		});
	}

	public bool EECHLAAOMHH(string PCBGAALPLEI)
	{
		APCCLOIOJNG CS_0024_003C_003E8__locals3 = new APCCLOIOJNG();
		CS_0024_003C_003E8__locals3.areaId = PCBGAALPLEI;
		NGJMMMIEIIC();
		int num = regionalPresentationDefinitions.RemoveAll((RegionalWeatherPresentationDefinition definition) => definition != null && definition.id == CS_0024_003C_003E8__locals3.areaId);
		regionalPresentationSettings.RemoveAll((RegionalWeatherPresentationSetting setting) => setting != null && setting.areaId == CS_0024_003C_003E8__locals3.areaId);
		return num > 0;
	}

	public static string MBCHPAPOIBP(GCALHAPBPOD GEGHENLENEF)
	{
		return GEGHENLENEF switch
		{
			GCALHAPBPOD.Morning => "Morning", 
			GCALHAPBPOD.Noon => "Noon", 
			GCALHAPBPOD.Night => "Night", 
			_ => GEGHENLENEF.ToString(), 
		};
	}

	public void OONHANCLKFK()
	{
		if (settings == null)
		{
			settings = new List<TimeWeatherSetting>();
		}
		for (int i = 0; i < settings.Count; i++)
		{
			TimeWeatherSetting timeWeatherSetting = settings.get_Item(i);
			if (timeWeatherSetting != null)
			{
				if (string.IsNullOrEmpty(timeWeatherSetting.phaseId))
				{
					timeWeatherSetting.phaseId = MBCHPAPOIBP(timeWeatherSetting.phase);
				}
				HDEJLJOEGDK(timeWeatherSetting);
			}
		}
		NGJMMMIEIIC();
		for (int j = 0; j < regionalPresentationSettings.Count; j++)
		{
			HDEJLJOEGDK(regionalPresentationSettings.get_Item(j));
		}
	}

	public static IEnumerable<DGKDAPLGOAK> JFPDOEMPBPM()
	{
		Array weatherArray = Enum.GetValues(typeof(DGKDAPLGOAK));
		for (int i = 0; i < weatherArray.Length; i++)
		{
			DGKDAPLGOAK dGKDAPLGOAK = (DGKDAPLGOAK)weatherArray.GetValue(i);
			if (dGKDAPLGOAK != DGKDAPLGOAK.None)
			{
				yield return dGKDAPLGOAK;
			}
		}
	}

	public float NJIBNOIJJDH(float KNMCGJAEHNB, float IFAGJKJMGBH)
	{
		if (IFAGJKJMGBH <= 0.0001f)
		{
			return 0f;
		}
		KNMCGJAEHNB = Mathf.Clamp(KNMCGJAEHNB, 0f, IFAGJKJMGBH);
		float result = Mathf.Clamp01(KNMCGJAEHNB / IFAGJKJMGBH);
		if (!useTransitionCurve)
		{
			return result;
		}
		float num = GMIHIIAOHFF(IFAGJKJMGBH);
		if (num <= 0.0001f)
		{
			if (!(KNMCGJAEHNB >= IFAGJKJMGBH))
			{
				return 0f;
			}
			return 1f;
		}
		float num2 = IFAGJKJMGBH - num;
		if (KNMCGJAEHNB < num2)
		{
			return 0f;
		}
		float time = Mathf.Clamp01((KNMCGJAEHNB - num2) / num);
		return Mathf.Clamp01((transitionCurve ?? AnimationCurve.Linear(0f, 0f, 1f, 1f)).Evaluate(time));
	}

	public RegionalWeatherPresentationDefinition HEEPOIEGKJG(string PCBGAALPLEI)
	{
		if (regionalPresentationDefinitions == null || string.IsNullOrEmpty(PCBGAALPLEI))
		{
			return null;
		}
		for (int i = 0; i < regionalPresentationDefinitions.Count; i++)
		{
			RegionalWeatherPresentationDefinition regionalWeatherPresentationDefinition = regionalPresentationDefinitions.get_Item(i);
			if (regionalWeatherPresentationDefinition != null && regionalWeatherPresentationDefinition.id == PCBGAALPLEI)
			{
				return regionalWeatherPresentationDefinition;
			}
		}
		return null;
	}
}
