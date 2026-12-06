using UnityEngine;

public static class GEGBAJKNHMG
{
	private const string CCCCPMDKJKL = "_WeatherType";

	private const string CGOLHBFHNEI = "GF_WEATHER_V2";

	private const string PGKMPLGEAJG = "GF_ENV_SNOW";

	private const string POEBKLHIBPL = "GF_ENV_SAND";

	private const string MLCPLPOIPMN = "_RainWetness";

	private const string JNLLKCMDBDK = "_RainPuddleAmount";

	private const string IHBNIHMIOHE = "_RainHeightThreshold";

	private const string HPFPNLICHDC = "_RainDampGap";

	private const string OFOKGAMHLKM = "_RainDropDensity";

	private const string FJNEODFPPFF = "_RainDropSize";

	private const string OBGOMDNCAMJ = "_RainDropSpeed";

	private const string PLPMOALMNIG = "_RainNoiseOffset";

	private const string ODBBAHAFAAO = "_RainSlopeThreshold";

	private const string HPJHDHOEMPK = "_RainWaterReflectMip";

	private const string GDGOJDKKMAD = "_RainWaterReflectIntensity";

	private const string EIHPIALILKA = "_RainWaterMicroRipple";

	private const string JBEDAKNBNJG = "_RainWaterMicroRippleSpeeds";

	private const string IPLGNGDGKAN = "_RainWaterMicroRippleScale";

	private const string KFJKKOIDKJM = "_RainDampRippleStrength";

	private const string JGGCLOGCPDD = "_WeatherTexBase";

	private const string CHGMEICDMNP = "_WeatherColorThin";

	private const string DLDEDEFNEPB = "_WeatherColorThick";

	private const string PEKCDEGILMG = "_WeatherRoughness";

	private const string LMONHBNPPMJ = "_WeatherMicroNormal";

	private const string NGGPEDFLFPO = "_WeatherMicroNormalScale";

	private const string LDNLAPEIEIM = "_WeatherSubsurfaceColor";

	private const string OJKOCJIOAIH = "_WeatherSSSAmount";

	public static void NALANBAKCDM(float NGEBMHEGFIL, float GOELBNKHALN, float KEGEEBNOKOF, float EPKMLCDKFHK, float KPKIAMFOBEI, float JECNGOGPGFK, Vector2 JKPLLICJLPN, float PLLIOJFFHIH)
	{
		Shader.SetGlobalFloat("_RainWetness", NGEBMHEGFIL);
		Shader.SetGlobalFloat("_RainPuddleAmount", GOELBNKHALN);
		Shader.SetGlobalFloat("_RainDampGap", KEGEEBNOKOF);
		Shader.SetGlobalFloat("_RainDropDensity", EPKMLCDKFHK);
		Shader.SetGlobalFloat("_RainDropSize", KPKIAMFOBEI);
		Shader.SetGlobalFloat("_RainDropSpeed", JECNGOGPGFK);
		Shader.SetGlobalVector("_RainNoiseOffset", JKPLLICJLPN);
		Shader.SetGlobalFloat("_RainSlopeThreshold", PLLIOJFFHIH);
	}

	public static void NALANBAKCDM(float NGEBMHEGFIL, float GOELBNKHALN, float KEGEEBNOKOF, float EPKMLCDKFHK, float KPKIAMFOBEI, float JECNGOGPGFK, Vector2 JKPLLICJLPN, float PLLIOJFFHIH, float BFGHKPPPIIB, float FBGCBCOBBBL, float CIMFNCCEEGL, Vector4 GIOMMBAOIEL, float OKPLMOEGIIB, float OKFCGBKLJCH, Texture2D PHEJAONDIDH)
	{
		NALANBAKCDM(NGEBMHEGFIL, GOELBNKHALN, KEGEEBNOKOF, EPKMLCDKFHK, KPKIAMFOBEI, JECNGOGPGFK, JKPLLICJLPN, PLLIOJFFHIH);
		Shader.SetGlobalFloat("_RainWaterReflectMip", BFGHKPPPIIB);
		Shader.SetGlobalFloat("_RainWaterReflectIntensity", FBGCBCOBBBL);
		Shader.SetGlobalFloat("_RainWaterMicroRipple", CIMFNCCEEGL);
		Shader.SetGlobalVector("_RainWaterMicroRippleSpeeds", GIOMMBAOIEL);
		Shader.SetGlobalFloat("_RainWaterMicroRippleScale", OKPLMOEGIIB);
		Shader.SetGlobalFloat("_RainDampRippleStrength", OKFCGBKLJCH);
		Shader.SetGlobalTexture("_WeatherTexBase", PHEJAONDIDH);
	}

	public static void DKIJDAEMNPA(Color BMJOMFLEDKJ, Color BNNIOPCGHJP, float ACAMNEKLPIN, float MMFLHMKKEMA, float LIKNLCPDMFG, Color OHBNPDOHJNJ, float NCLAJPGMNBE)
	{
		Shader.SetGlobalVector("_WeatherColorThin", BMJOMFLEDKJ);
		Shader.SetGlobalVector("_WeatherColorThick", BNNIOPCGHJP);
		Shader.SetGlobalFloat("_WeatherRoughness", ACAMNEKLPIN);
		Shader.SetGlobalFloat("_WeatherMicroNormal", MMFLHMKKEMA);
		Shader.SetGlobalFloat("_WeatherMicroNormalScale", LIKNLCPDMFG);
		Shader.SetGlobalVector("_WeatherSubsurfaceColor", OHBNPDOHJNJ);
		Shader.SetGlobalFloat("_WeatherSSSAmount", NCLAJPGMNBE);
	}

	public static void PBMBPODGJGJ(APGFDOLCLKN PAPJDGEPNMB)
	{
		float num = 0f;
		num = PAPJDGEPNMB switch
		{
			APGFDOLCLKN.eLightRain => 1f, 
			APGFDOLCLKN.eSnow => 3f, 
			APGFDOLCLKN.eSand => 4f, 
			_ => 0f, 
		};
		if (PAPJDGEPNMB == APGFDOLCLKN.eNormal)
		{
			Shader.DisableKeyword("GF_WEATHER_V2");
		}
		else
		{
			Shader.EnableKeyword("GF_WEATHER_V2");
			Shader.DisableKeyword("GF_ENV_SNOW");
			Shader.DisableKeyword("GF_ENV_SAND");
		}
		Shader.SetGlobalFloat("_WeatherType", num);
	}
}
