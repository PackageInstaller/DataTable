using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class NEMEANFGFJM : HKFPNDBCMIH, JDLFPCJFJHK
{
	public GameObject GLJNNIENOBL;

	protected Dictionary<Renderer, int> OMPMJHLBFDK = new Dictionary<Renderer, int>();

	public virtual void NPKGGGHLCMF(GameObject NMMILDIJDLE, uint IHCHOJFOAAJ)
	{
		AMBOBCBHDLA dataById = LKPKEOCIFAI.OKHIEEFAALD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"listMonopolyPointResourcesDatas can't find data! id = {IHCHOJFOAAJ}");
		}
		else if (!string.IsNullOrEmpty(dataById.FPGEFLMBLHH))
		{
			if (null == GLJNNIENOBL)
			{
				string lJOKKHADJFE = KNEIEALBCIK.BMJDMJJHGHO + "/" + dataById.FPGEFLMBLHH + ".prefab";
				GLJNNIENOBL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			}
			PMCPLKKFLPK(NMMILDIJDLE);
		}
	}

	protected bool PMCPLKKFLPK(GameObject NMMILDIJDLE)
	{
		if (GLJNNIENOBL == null)
		{
			return false;
		}
		GLJNNIENOBL.SetActive(value: true);
		GLJNNIENOBL.transform.SetParent(NMMILDIJDLE.transform);
		GLJNNIENOBL.transform.localPosition = Vector3.zero;
		GLJNNIENOBL.transform.localRotation = Quaternion.identity;
		return true;
	}

	public virtual void BGELNDOENPH(int CJNEODFGAGP)
	{
		if (null == GLJNNIENOBL)
		{
			return;
		}
		if (OMPMJHLBFDK.Count <= 0)
		{
			Renderer[] componentsInChildren = GLJNNIENOBL.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				OMPMJHLBFDK.Add(renderer, renderer.sortingOrder);
			}
		}
		foreach (KeyValuePair<Renderer, int> item in OMPMJHLBFDK)
		{
			item.Key.sortingOrder = item.Value + CJNEODFGAGP;
		}
	}

	public virtual GameObject GIACDMMGELJ()
	{
		return GLJNNIENOBL;
	}

	public virtual void ODCKELPPMJH(int CJNEODFGAGP)
	{
		if (!(null == GLJNNIENOBL))
		{
			Vector3 localPosition = ((CJNEODFGAGP != 1) ? new Vector3(0f, 0.01f * (float)CJNEODFGAGP, 0f) : new Vector3(0f, 0.001f * (float)CJNEODFGAGP, 0f));
			GLJNNIENOBL.transform.localPosition = localPosition;
		}
	}

	public virtual void NALMLFBHNBK()
	{
		if (null != GLJNNIENOBL)
		{
			GLJNNIENOBL.SetActive(value: false);
		}
	}

	public virtual void GCOIBHGFMOC()
	{
		OMPMJHLBFDK.Clear();
		if (null != GLJNNIENOBL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GLJNNIENOBL);
		}
		GLJNNIENOBL = null;
	}
}
