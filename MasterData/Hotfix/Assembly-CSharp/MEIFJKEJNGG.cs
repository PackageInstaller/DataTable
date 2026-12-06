using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class MEIFJKEJNGG : JDLFPCJFJHK
{
	private long NDJODELPCEN;

	private GameObject GLJNNIENOBL;

	private Dictionary<Renderer, int> OMPMJHLBFDK = new Dictionary<Renderer, int>();

	private Action<long> ONOBFLGJNAD;

	private AJKNCHEJGEA IGGJIGCDGHA;

	public long FNKDPLCGPCG => NDJODELPCEN;

	private void INABELFAFKF(object LCHDHKPOFMB)
	{
		ONOBFLGJNAD?.OIGDDKFNLFK(FNKDPLCGPCG);
		ONOBFLGJNAD = null;
	}

	public void GCOIBHGFMOC()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
		}
	}

	public void NALMLFBHNBK()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
		}
		OMPMJHLBFDK.Clear();
		if (null != GLJNNIENOBL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GLJNNIENOBL);
		}
		GLJNNIENOBL = null;
		NDJODELPCEN = -1L;
	}

	public void BGELNDOENPH(int CJNEODFGAGP)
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

	public void NPKGGGHLCMF(GameObject NMMILDIJDLE, string OBPFFNOFNIO, float NIIFDJDJMNP, Action<long> LBMGENDDBAI)
	{
		if (!string.IsNullOrEmpty(OBPFFNOFNIO))
		{
			if (IGGJIGCDGHA != null)
			{
				IGGJIGCDGHA.OFCHJEBIIKP();
			}
			if (null == GLJNNIENOBL)
			{
				string lJOKKHADJFE = KNEIEALBCIK.OPGMMCKPDLJ + "/" + OBPFFNOFNIO + ".prefab";
				GLJNNIENOBL = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE);
			}
			PMCPLKKFLPK(NMMILDIJDLE);
			ONOBFLGJNAD = LBMGENDDBAI;
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(NIIFDJDJMNP, INABELFAFKF);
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

	public void LPGHBBNLIFA(long NDJODELPCEN)
	{
		this.NDJODELPCEN = NDJODELPCEN;
	}
}
