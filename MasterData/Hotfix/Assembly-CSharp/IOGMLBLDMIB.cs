using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class IOGMLBLDMIB : global::OPNHILNJIEI<MODBMEKCBGP>
{
	private CarFlashHelper ILDKPILBOAN;

	protected override void CPBMNOHGBKN()
	{
		if (ILDKPILBOAN != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ILDKPILBOAN.gameObject);
			ILDKPILBOAN = null;
		}
	}

	protected override void HPEMFOAJBLD()
	{
		base.HPEMFOAJBLD();
		if (ILDKPILBOAN != null && ILDKPILBOAN.HGOLLIJAOMA)
		{
			MHIOJJOMPLN();
		}
	}

	protected override void HEDCNIKFCDC()
	{
		GameObject gameObject = GFKBKBMMPCO.GIHKAGKCKEL.JILALONNJLE.JLJJLHALGAD as GameObject;
		if (!(gameObject == null))
		{
			CarFlashConfig component = gameObject.GetComponent<CarFlashConfig>();
			if (component == null)
			{
				NKPCJIMOOLG.NHADPLDNKPF("CarFlashActionExecutor: CarFlashConfig not found on " + gameObject.name);
				return;
			}
			GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(component.CarFlashGoPath);
			ILDKPILBOAN = gameObject2.GetComponent<CarFlashHelper>();
			IReadOnlyList<NCNLJOAEJGK> dLAJGIMEIGO = GFKBKBMMPCO.DLAJGIMEIGO;
			Vector3 jFAGHLNODKJ = GLOHNDDICHG.FALOGGGHMHL(dLAJGIMEIGO.get_Item(dLAJGIMEIGO.Count - 2), dLAJGIMEIGO.get_Item(dLAJGIMEIGO.Count - 1));
			ILDKPILBOAN.PADJHECFOCO(gameObject.transform, dLAJGIMEIGO.get_Item(dLAJGIMEIGO.Count - 1).DNDDFBCEICN, GFKBKBMMPCO.DLAJGIMEIGO, jFAGHLNODKJ);
		}
	}
}
