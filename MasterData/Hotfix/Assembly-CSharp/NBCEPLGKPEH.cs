using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class NBCEPLGKPEH : KNOADMABPCE
{
	private Vector3 NOKKGPADENC;

	private Vector3 AABJGNKLGGG;

	private int ENEJFIMLGDD;

	private int ECEPGJFBIHL;

	private string BGACDMALGBP;

	private ALMAEPFPMNA CCAHDMJKLIO;

	private float DCDOJKCHEIA;

	protected override void HEDCNIKFCDC()
	{
		FADFKMOAJAG fADFKMOAJAG = ((CAPOIBMIJAF != null) ? CAPOIBMIJAF.LFNEJHCPPCK : null);
		if (fADFKMOAJAG != null)
		{
			Vector3 FACMABGMPMI;
			Transform PAHPBBBPIBC;
			if (CCAHDMJKLIO == ALMAEPFPMNA.Free)
			{
				BICDGNHAPOH(fADFKMOAJAG);
			}
			else if (GEIAIDAGODN(out FACMABGMPMI, out PAHPBBBPIBC))
			{
				fADFKMOAJAG.LOIIOBLCEGL(FACMABGMPMI, PAHPBBBPIBC);
				fADFKMOAJAG.NFOIIMBNDPP(DCDOJKCHEIA);
				CAPOIBMIJAF.LBMEHMLLPGF(FACMABGMPMI);
			}
		}
	}

	private void BICDGNHAPOH(FADFKMOAJAG EEHIEJOBAEC)
	{
		if (DMAOAHJAFDP.LJOPGANNILO(BGACDMALGBP, GetType().Name, out var HIBJHKBGELE, out var NHLPKFFGLCK))
		{
			NOKKGPADENC = HIBJHKBGELE;
			AABJGNKLGGG = NHLPKFFGLCK;
		}
		EEHIEJOBAEC.KIOMHMGBHLJ(NOKKGPADENC, Quaternion.Euler(AABJGNKLGGG));
		EEHIEJOBAEC.MLCBIPNBJLE(BHKKDPGDJIB(ENEJFIMLGDD), BHKKDPGDJIB(ECEPGJFBIHL));
		EEHIEJOBAEC.NFOIIMBNDPP(DCDOJKCHEIA);
		CAPOIBMIJAF.LBMEHMLLPGF(NOKKGPADENC);
	}

	private Transform BHKKDPGDJIB(int PPOBNPLCMNF)
	{
		if (PPOBNPLCMNF == 0 || CAPOIBMIJAF == null)
		{
			return null;
		}
		ONCCJEMAPMK oNCCJEMAPMK = CAPOIBMIJAF.PJOPLFMLOPC(PPOBNPLCMNF);
		if (oNCCJEMAPMK == null || !oNCCJEMAPMK.CBMHAIPELEG)
		{
			return null;
		}
		return oNCCJEMAPMK.MEEDMDMIPFM;
	}

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		NOKKGPADENC = BLBAOLKJKLI.position.ToVector3();
		AABJGNKLGGG = BLBAOLKJKLI.euler.ToVector3();
		ENEJFIMLGDD = BLBAOLKJKLI.followCastId;
		ECEPGJFBIHL = BLBAOLKJKLI.lookAtCastId;
		BGACDMALGBP = BLBAOLKJKLI.anchorName;
		CCAHDMJKLIO = (ALMAEPFPMNA)BLBAOLKJKLI.cameraMode;
		DCDOJKCHEIA = BLBAOLKJKLI.fov;
	}

	private bool GEIAIDAGODN(out Vector3 FACMABGMPMI, out Transform PAHPBBBPIBC)
	{
		PAHPBBBPIBC = null;
		FACMABGMPMI = NOKKGPADENC;
		switch (CCAHDMJKLIO)
		{
		case ALMAEPFPMNA.Focus:
		{
			if (DMAOAHJAFDP.LJOPGANNILO(BGACDMALGBP, GetType().Name, out var HIBJHKBGELE, out var _))
			{
				FACMABGMPMI = HIBJHKBGELE;
			}
			return true;
		}
		case ALMAEPFPMNA.LookAtActor:
		case ALMAEPFPMNA.FollowActor:
		{
			int num = ((CCAHDMJKLIO == ALMAEPFPMNA.LookAtActor) ? ECEPGJFBIHL : ENEJFIMLGDD);
			Transform transform = BHKKDPGDJIB(num);
			if (transform == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] camera {CCAHDMJKLIO} actor unresolved castId={num},本节点不接管镜头");
				return false;
			}
			FACMABGMPMI = transform.position;
			PAHPBBBPIBC = ((CCAHDMJKLIO == ALMAEPFPMNA.FollowActor) ? transform : null);
			return true;
		}
		default:
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] camera mode unknown mode={(int)CCAHDMJKLIO},本节点不接管镜头");
			return false;
		}
	}
}
