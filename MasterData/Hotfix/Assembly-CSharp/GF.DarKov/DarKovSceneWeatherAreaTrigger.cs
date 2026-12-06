using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public class DarKovSceneWeatherAreaTrigger : MonoBehaviour, GBKHGKCNLLH.MOPJFGBPHHK
{
	public JBFKEDDAKLI areaMode;

	public uint weatherId;

	public string regionalPresentationId;

	public int priority;

	public float transitionDuration = 2f;

	public JJHIGFGHGMP shape;

	public Vector3 center = Vector3.zero;

	public Vector3 size = Vector3.one;

	public bool showWireframe = true;

	private GBKHGKCNLLH PJJNOGMNMOP;

	private GBKHGKCNLLH.DDMOFGMNPKJ KHLHPLBANHB;

	private bool GGPCNLGBNII;

	private bool AHHMLLKOCAH;

	private bool OAIANFEJFIL;

	public int DECAHODEMEC => gameObject.GetInstanceID();

	public NOIBENINIII EGPOKHLBGIN
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	public Vector3 BMPKMJAHGJB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xBB*/;
		}
	}

	private bool IFCGLEEKIGI => areaMode == JBFKEDDAKLI.FixedWeather;

	private bool JOKIIPNLJJB => areaMode == JBFKEDDAKLI.RegionalPresentation;

	private static Vector3 BKEOBGHMKFC(JJHIGFGHGMP GHHOFHFLCIP, Vector3 EAKAAOOLPJD)
	{
		Vector3 result = new Vector3(Mathf.Max(0f, EAKAAOOLPJD.x), Mathf.Max(0f, EAKAAOOLPJD.y), Mathf.Max(0f, EAKAAOOLPJD.z));
		switch (GHHOFHFLCIP)
		{
		case JJHIGFGHGMP.Sphere:
			result.y = 0f;
			result.z = 0f;
			break;
		case JJHIGFGHGMP.Cylinder:
		case JJHIGFGHGMP.Capsule:
			result.z = 0f;
			break;
		}
		return result;
	}

	private void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (!GGPCNLGBNII || KHLHPLBANHB == null || KHLHPLBANHB.BJHIGAPDGBP == 0 || PJJNOGMNMOP == null || AHHMLLKOCAH == ECACABAAFDJ)
		{
			return;
		}
		AHHMLLKOCAH = ECACABAAFDJ;
		if (ECACABAAFDJ)
		{
			PJJNOGMNMOP.CHEOANDAGAM(KHLHPLBANHB.BJHIGAPDGBP, KHLHPLBANHB.MPGDGALNHOB);
			return;
		}
		PJJNOGMNMOP.GGNIPKNAHKJ(KHLHPLBANHB.BJHIGAPDGBP, KHLHPLBANHB.MPGDGALNHOB);
		if (OAIANFEJFIL)
		{
			HIAGBFGFGBP();
		}
	}

	private void OnTriggerEnter(GBKHGKCNLLH.DKKMBKINGGB DHCKIBLEHKN)
	{
		if (!OAIANFEJFIL && ABJIJPPLLHJ(DHCKIBLEHKN))
		{
			NNPMFOJLHLO nNPMFOJLHLO = DMAIBPDOCDD.NLLDHFAACJG;
			if (nNPMFOJLHLO != null && ((areaMode == JBFKEDDAKLI.RegionalPresentation) ? nNPMFOJLHLO.FCFOKFJNABI(DECAHODEMEC, regionalPresentationId, priority, transitionDuration) : nNPMFOJLHLO.NLDFCIFGDMG(DECAHODEMEC, weatherId, priority, transitionDuration)))
			{
				OAIANFEJFIL = true;
			}
		}
	}

	private void GCOIBHGFMOC()
	{
		if (OAIANFEJFIL)
		{
			HIAGBFGFGBP();
		}
		if (KHLHPLBANHB != null && KHLHPLBANHB.BJHIGAPDGBP != 0)
		{
			PJJNOGMNMOP?.FIBAAEDGHFC(KHLHPLBANHB.BJHIGAPDGBP);
		}
		KHLHPLBANHB = null;
		PJJNOGMNMOP = null;
		GGPCNLGBNII = false;
		AHHMLLKOCAH = false;
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	private void LPGHBBNLIFA()
	{
		if (!GGPCNLGBNII)
		{
			PJJNOGMNMOP = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
			if (PJJNOGMNMOP != null)
			{
				KHLHPLBANHB = new GBKHGKCNLLH.DDMOFGMNPKJ
				{
					HCGOICAFHMJ = new GBKHGKCNLLH.ICBOBKCDFBF[1] { GIOCHPNHOIL() },
					MPGDGALNHOB = 12u,
					HNMCDKGMOMG = true,
					GIHKAGKCKEL = this,
					BMPKMJAHGJB = transform.position,
					MBBACMGANGM = transform.rotation,
					AJDDJIHICGJ = true,
					IILIILDOLFG = true,
					CCCHFBOLFLI = OnTriggerEnter,
					JCOAMDGMPGJ = OnTriggerExit
				};
				PJJNOGMNMOP.HAPGGBKAPNI(KHLHPLBANHB);
				GGPCNLGBNII = true;
			}
		}
	}

	private void OnDisable()
	{
		FPNPPHIPMGF(ECACABAAFDJ: false);
	}

	private void Awake()
	{
		LPGHBBNLIFA();
	}

	private static bool ABJIJPPLLHJ(GBKHGKCNLLH.DKKMBKINGGB DHCKIBLEHKN)
	{
		if (DHCKIBLEHKN?.KKGEHCPMFDC == null)
		{
			return false;
		}
		if (DHCKIBLEHKN.KKGEHCPMFDC.EGPOKHLBGIN != null)
		{
			return DHCKIBLEHKN.KKGEHCPMFDC.EGPOKHLBGIN == DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		}
		return false;
	}

	private void HIAGBFGFGBP()
	{
		DMAIBPDOCDD.NLLDHFAACJG?.HIAGBFGFGBP(DECAHODEMEC);
		OAIANFEJFIL = false;
	}

	private void OnTriggerExit(GBKHGKCNLLH.DKKMBKINGGB DHCKIBLEHKN)
	{
		if (OAIANFEJFIL && ABJIJPPLLHJ(DHCKIBLEHKN))
		{
			HIAGBFGFGBP();
		}
	}

	private void OnEnable()
	{
		LPGHBBNLIFA();
		FPNPPHIPMGF(ECACABAAFDJ: true);
	}

	private void Update()
	{
		if (!GGPCNLGBNII)
		{
			LPGHBBNLIFA();
			FPNPPHIPMGF(isActiveAndEnabled);
		}
		if (KHLHPLBANHB != null && transform.hasChanged)
		{
			KHLHPLBANHB.BMPKMJAHGJB = transform.position;
			KHLHPLBANHB.MBBACMGANGM = transform.rotation;
			KHLHPLBANHB.AJDDJIHICGJ = true;
			transform.hasChanged = false;
		}
	}

	private GBKHGKCNLLH.ICBOBKCDFBF GIOCHPNHOIL()
	{
		return new GBKHGKCNLLH.ICBOBKCDFBF
		{
			NLCEOGLCJCH = shape,
			LLNFIDOBHCG = center,
			OCIPEFDNGOB = BKEOBGHMKFC(shape, size)
		};
	}
}
