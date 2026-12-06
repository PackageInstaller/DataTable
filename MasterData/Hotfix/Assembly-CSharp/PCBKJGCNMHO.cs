using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PCBKJGCNMHO : Singleton<PCBKJGCNMHO>
{
	private readonly Dictionary<string, string> IMCPPELPMMO = new Dictionary<string, string>
	{
		{ "_morning_a", "GFLMA" },
		{ "_morning_b", "GFLMB" },
		{ "_morning_c", "GFLMC" },
		{ "_noon_a", "GFLNA" },
		{ "_noon_b", "GFLNB" },
		{ "_noon_c", "GFLNC" },
		{ "_dusk_a", "GFLDA" },
		{ "_dusk_b", "GFLDB" },
		{ "_dusk_c", "GFLDC" },
		{ "_night_a", "GFLEA" },
		{ "_night_b", "GFLEB" },
		{ "_night_c", "GFLEC" }
	};

	private const string KFODMNHAGMK = "GFLB";

	private const string AJPADLPLOLN = "GFLG";

	private GameObject HNAHFBODHJJ;

	private ShaderLightSetting BLLFCCBAAOB;

	[CompilerGenerated]
	private GameObject NBBKNJNHFBB__BackingField;

	private ShaderLightSetting EGCAGODPJPM;

	private Camera KPADMDOFCMJ;

	public const string HLLAELKGMCB = "_GlobalSetting";

	public GameObject DACPLDFONFN => HNAHFBODHJJ;

	public GameObject GELHKDNKMGH
	{
		[CompilerGenerated]
		get
		{
			return NBBKNJNHFBB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NBBKNJNHFBB__BackingField = value;
		}
	}

	public void HGDANMFGGKG()
	{
	}

	public void NGDNMHLMPBN(bool IMBDBDFDNLH)
	{
		Camera main = Camera.main;
		if (main != null && main.name == "MainCamera")
		{
			main.GetUniversalAdditionalCameraData().renderPostProcessing = IMBDBDFDNLH;
		}
	}

	public void CCGDLDGJJIA(GameObject HJFNIGHGCKP)
	{
		HNAHFBODHJJ = HJFNIGHGCKP;
	}

	public void OPGNGLKFGIP(bool IMBDBDFDNLH, bool OBGOLFMIBPF = false)
	{
		if (HNAHFBODHJJ != null)
		{
			HNAHFBODHJJ.gameObject.SetActive(!IMBDBDFDNLH);
		}
		Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL();
	}

	public void GMFGCLDBHOH(string IGCJFEMAFAG)
	{
	}

	public void LLLBNLPPAKJ(bool IMBDBDFDNLH)
	{
		if (GELHKDNKMGH != null)
		{
			GELHKDNKMGH.gameObject.SetActive(IMBDBDFDNLH);
		}
		if (HNAHFBODHJJ != null)
		{
			HNAHFBODHJJ.gameObject.SetActive(!IMBDBDFDNLH);
		}
		Singleton<MBHDLHCPHHN>.Instance.EAFKOLJEMLL();
	}

	private GameObject EMKCAPMJAHL(string LPDEJPJJGNE)
	{
		string lJOKKHADJFE = "Assets/ArtsResource/CommonRes/GFLight/" + LPDEJPJJGNE + ".prefab";
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
		if (gameObject != null)
		{
			return Object.Instantiate(gameObject);
		}
		LoggerHelper.Error("Loading GFLight failed:" + LPDEJPJJGNE);
		return null;
	}
}
