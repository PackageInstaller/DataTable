using System;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public sealed class LPJAHLFOKKI
{
	private object CMCCEGGMFCK;

	[CompilerGenerated]
	private float BJNCKDJAGFJ__BackingField;

	private Vector2 PEIBFJALOLD;

	private int DEKOGNPEGBF;

	private bool FLCCBIHEJGG;

	private float HILDFJLHKBI;

	private readonly ANEALKHNPPN OMHOGKLABNG = new ANEALKHNPPN();

	private float ABFDOGEFJGF = 120f;

	private bool LIFEPACBBMN;

	private Vector3 MHICEOENJKH = Vector3.forward;

	private const float MEPJDAJNCHJ = 100000f;

	private bool DJIFAANKCEM;

	public Vector2 PKIKAJDBNDI => PEIBFJALOLD;

	public bool DODMLHDFPMJ => CMCCEGGMFCK != null;

	public float LPPLBFNMPFE
	{
		[CompilerGenerated]
		get
		{
			return BJNCKDJAGFJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BJNCKDJAGFJ__BackingField = value;
		}
	}

	public Vector2 EHBEDJCDHMO
	{
		get
		{
			if (!DODMLHDFPMJ)
			{
				return Vector2.zero;
			}
			return OMHOGKLABNG.DNGNPJEANNK;
		}
	}

	public bool KKNGBKKCPIP => FLCCBIHEJGG;

	public bool CGDPAIKEONP => DJIFAANKCEM;

	public event Action BFDKKLINPIL;

	public bool FFDBFFIJAAC(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF != null)
		{
			return CMCCEGGMFCK == AGFOOEIJDHF;
		}
		return false;
	}

	public void MNDAGNFFEAF(object AGFOOEIJDHF, Vector2 KJFHGALPJLK, float BHECLCBJIPI)
	{
		if (FFDBFFIJAAC(AGFOOEIJDHF))
		{
			LPPLBFNMPFE = BHECLCBJIPI;
			LJLPKEDMAOL(KJFHGALPJLK);
		}
	}

	public void CBGDHLBGMIP()
	{
		FLCCBIHEJGG = true;
		HILDFJLHKBI = 0f;
	}

	private void NLBIFMJOKIM()
	{
		LPPLBFNMPFE = 0f;
		PEIBFJALOLD = Vector2.zero;
		OMHOGKLABNG.CAOBCPPNBNB();
	}

	public void DNJHHHCFIOA(float JOFGNIHJJCK)
	{
		if (JOFGNIHJJCK > 1f)
		{
			ABFDOGEFJGF = JOFGNIHJJCK;
		}
	}

	public void JODINOIJJAI()
	{
		OMHOGKLABNG.CAOBCPPNBNB();
		OMHOGKLABNG.HEPPKGJEBMI(PEIBFJALOLD);
	}

	private bool PICLJMHLDGC(Camera NBKOHMKKJII, Vector2 HOCCILHDMBC, float AOMJJCKADHJ, out Vector3 OKEJNPGHLKM)
	{
		OKEJNPGHLKM = default;
		Ray ray = NBKOHMKKJII.ScreenPointToRay(HOCCILHDMBC);
		if (new Plane(Vector3.up, new Vector3(0f, AOMJJCKADHJ, 0f)).Raycast(ray, out var enter))
		{
			OKEJNPGHLKM = ray.GetPoint(enter);
			return true;
		}
		return false;
	}

	public Vector2 IMPOAGJNHJG(float PHLIBECGKMO)
	{
		KLBAAGEOABG(out var FLIFMCGHNJD, out var NBKOHMKKJII, out var EPHLMOAEEOJ, out var FDPFCOKGBLC);
		if (!DJIFAANKCEM)
		{
			OMHOGKLABNG.OJDNFCKCJAG(FLIFMCGHNJD);
			DJIFAANKCEM = true;
		}
		PGHHGJOBJIC(NBKOHMKKJII, EPHLMOAEEOJ, FDPFCOKGBLC, FLIFMCGHNJD);
		Vector2 vector = OMHOGKLABNG.JLDEADOIBLM(PEIBFJALOLD, PHLIBECGKMO, ABFDOGEFJGF, 100000f);
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe) && (vector.x < 0f || vector.x > (float)Screen.width || vector.y < 0f || vector.y > (float)Screen.height))
		{
			LoggerHelper.Info($"[AimTurnProbe] t={DateTime.Now:HH:mm:ss.fff} f={Time.frameCount} stage=clamp kind=screen" + $" raw=({vector.x:F0},{vector.y:F0}) screen=({Screen.width},{Screen.height})");
		}
		vector.x = Mathf.Clamp(vector.x, 0f, Screen.width);
		vector.y = Mathf.Clamp(vector.y, 0f, Screen.height);
		if (NBKOHMKKJII != null && FDPFCOKGBLC > 0f && PICLJMHLDGC(NBKOHMKKJII, vector, EPHLMOAEEOJ.y, out var OKEJNPGHLKM))
		{
			Vector3 vector2 = OKEJNPGHLKM - EPHLMOAEEOJ;
			vector2.y = 0f;
			if (vector2.sqrMagnitude > FDPFCOKGBLC * FDPFCOKGBLC)
			{
				Vector3 vector3 = NBKOHMKKJII.WorldToScreenPoint(EPHLMOAEEOJ + vector2.normalized * FDPFCOKGBLC);
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AimTurnProbe))
				{
					LoggerHelper.Info($"[AimTurnProbe] t={DateTime.Now:HH:mm:ss.fff} f={Time.frameCount} stage=clamp kind=range" + $" raw=({vector.x:F0},{vector.y:F0}) out=({vector3.x:F0},{vector3.y:F0})" + $" groundDist={vector2.magnitude:F2} fireRange={FDPFCOKGBLC:F1}");
				}
				vector = new Vector2(vector3.x, vector3.y);
			}
		}
		OMHOGKLABNG.OJDNFCKCJAG(vector);
		return vector;
	}

	public void JCNNPBMFDKC(Vector3 NPGHEPHNCFE)
	{
		if (NPGHEPHNCFE.sqrMagnitude > 1E-06f)
		{
			MHICEOENJKH = NPGHEPHNCFE;
		}
	}

	public bool HDHDEBPBKIC(object AGFOOEIJDHF, float KKLLNAOJDIL, bool NBAGLKOAJLE = false)
	{
		if (AGFOOEIJDHF == null || FFDBFFIJAAC(AGFOOEIJDHF))
		{
			return false;
		}
		if (NBAGLKOAJLE)
		{
			FPNIDKLCPGK();
			FNAFFKAEOHB(CMCCEGGMFCK);
		}
		if (DODMLHDFPMJ)
		{
			return false;
		}
		CMCCEGGMFCK = AGFOOEIJDHF;
		NLBIFMJOKIM();
		DNJHHHCFIOA(KKLLNAOJDIL);
		DNPMINPKMFK(ECACABAAFDJ: true);
		return true;
	}

	private void KLBAAGEOABG(out Vector2 FLIFMCGHNJD, out Camera NBKOHMKKJII, out Vector3 EPHLMOAEEOJ, out float FDPFCOKGBLC)
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		NBKOHMKKJII = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		EPHLMOAEEOJ = Vector3.zero;
		FDPFCOKGBLC = 0f;
		if (nOIBENINIII != null)
		{
			EPHLMOAEEOJ = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
			FDPFCOKGBLC = nOIBENINIII.EMNDFIBKDBE(KPNIDJECOML.FireRange) / 1000f;
		}
		if (nOIBENINIII != null && NBKOHMKKJII != null)
		{
			Vector3 vector = NBKOHMKKJII.WorldToScreenPoint(EPHLMOAEEOJ);
			FLIFMCGHNJD = new Vector2(vector.x, vector.y);
		}
		else
		{
			FLIFMCGHNJD = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		}
	}

	public void HBHNKGAMEMK(bool PHMPAFCIINF, float PHLIBECGKMO)
	{
		if (!FLCCBIHEJGG)
		{
			return;
		}
		if (DEKOGNPEGBF > 0)
		{
			HILDFJLHKBI = 0f;
		}
		else if (PHMPAFCIINF)
		{
			HILDFJLHKBI += PHLIBECGKMO;
			if (HILDFJLHKBI >= OBBEBPICOBA.CAHKLHHFMDM)
			{
				FLCCBIHEJGG = false;
				LIFEPACBBMN = true;
			}
		}
		else
		{
			HILDFJLHKBI = 0f;
		}
	}

	public void PNKLKFHEFHJ(bool EKBIBJCHAGN = false)
	{
		CMCCEGGMFCK = null;
		NLBIFMJOKIM();
		DEKOGNPEGBF = 0;
		HILDFJLHKBI = 0f;
		if (EKBIBJCHAGN)
		{
			OMHOGKLABNG.CAOBCPPNBNB();
			return;
		}
		FLCCBIHEJGG = false;
		LIFEPACBBMN = false;
		DJIFAANKCEM = false;
		OMHOGKLABNG.CNMIIGPMJFL();
	}

	public void LJLPKEDMAOL(Vector2 KJFHGALPJLK)
	{
		PEIBFJALOLD = KJFHGALPJLK;
		FLCCBIHEJGG = true;
		OMHOGKLABNG.HEPPKGJEBMI(PEIBFJALOLD);
	}

	public void FNAFFKAEOHB(object AGFOOEIJDHF)
	{
		if (FFDBFFIJAAC(AGFOOEIJDHF))
		{
			CMCCEGGMFCK = null;
			DNPMINPKMFK(ECACABAAFDJ: false);
			NLBIFMJOKIM();
		}
	}

	public void FIFBMCFKCDI()
	{
		HILDFJLHKBI = 0f;
	}

	public void FPNIDKLCPGK()
	{
		BFDKKLINPIL?.Invoke();
	}

	public void DNPMINPKMFK(bool ECACABAAFDJ)
	{
		if (ECACABAAFDJ)
		{
			DEKOGNPEGBF++;
			FLCCBIHEJGG = true;
			HILDFJLHKBI = 0f;
			OMHOGKLABNG.CAOBCPPNBNB();
		}
		else
		{
			DEKOGNPEGBF = Mathf.Max(0, DEKOGNPEGBF - 1);
		}
	}

	public void HIGCGLIAOEN(Vector2 HBNPAMGDNCB)
	{
		DJIFAANKCEM = true;
		LIFEPACBBMN = false;
		OMHOGKLABNG.CAOBCPPNBNB();
		OMHOGKLABNG.OJDNFCKCJAG(HBNPAMGDNCB);
	}

	public void IJGODDBHMDF(Vector2 HBNPAMGDNCB)
	{
		OMHOGKLABNG.OJDNFCKCJAG(HBNPAMGDNCB);
	}

	private void PGHHGJOBJIC(Camera NBKOHMKKJII, Vector3 EPHLMOAEEOJ, float FDPFCOKGBLC, Vector2 FLIFMCGHNJD)
	{
		if (!LIFEPACBBMN)
		{
			return;
		}
		LIFEPACBBMN = false;
		Vector3 mHICEOENJKH = MHICEOENJKH;
		mHICEOENJKH.y = 0f;
		if (NBKOHMKKJII != null && FDPFCOKGBLC > 0f && mHICEOENJKH.sqrMagnitude > 1E-06f)
		{
			Vector3 position = EPHLMOAEEOJ + mHICEOENJKH.normalized * Mathf.Min(OBBEBPICOBA.MJJOAGDOENI, FDPFCOKGBLC);
			NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
			Transform transform = ((nOIBENINIII?.MNBPAODDDJG != null) ? nOIBENINIII.MNBPAODDDJG.AEDJMLFFOEH : null);
			if (transform != null)
			{
				position.y = transform.position.y;
			}
			Vector3 vector = NBKOHMKKJII.WorldToScreenPoint(position);
			OMHOGKLABNG.OJDNFCKCJAG(new Vector2(vector.x, vector.y));
		}
		else
		{
			OMHOGKLABNG.OJDNFCKCJAG(FLIFMCGHNJD);
		}
		DJIFAANKCEM = true;
	}
}
