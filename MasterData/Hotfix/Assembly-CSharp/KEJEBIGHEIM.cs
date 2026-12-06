using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

internal class KEJEBIGHEIM : NOKOHHNNLPO
{
	private readonly List<GameObject> DHMOCKENNLA = new List<GameObject>();

	private readonly List<GameObject> LMLEKOGMKNM = new List<GameObject>();

	private GameObject CLPNILGGHHO;

	private GameObject BFMBNCDJCIE;

	public void LPGHBBNLIFA(GameObject IIHMKDNGOAA, GameObject JOKHGFMKLHL)
	{
		BFMBNCDJCIE = IIHMKDNGOAA;
		CLPNILGGHHO = JOKHGFMKLHL;
	}

	public void FGMPIHLHFMJ(GameObject NLMIOOHPKMM)
	{
		NLMIOOHPKMM.SetActive(value: false);
		DHMOCKENNLA.Add(NLMIOOHPKMM);
		LMLEKOGMKNM.Remove(NLMIOOHPKMM);
	}

	public GameObject HIIHNDCLMKP()
	{
		if (LMLEKOGMKNM.Count > 0)
		{
			return LMLEKOGMKNM.get_Item(LMLEKOGMKNM.Count - 1);
		}
		if (DHMOCKENNLA.Count > 0)
		{
			GameObject gameObject = DHMOCKENNLA.get_Item(DHMOCKENNLA.Count - 1);
			DHMOCKENNLA.RemoveAt(DHMOCKENNLA.Count - 1);
			LMLEKOGMKNM.Add(gameObject);
			return gameObject;
		}
		GameObject cLPNILGGHHO = CLPNILGGHHO;
		if (cLPNILGGHHO == null || BFMBNCDJCIE == null)
		{
			return null;
		}
		GameObject gameObject2 = Object.Instantiate(cLPNILGGHHO);
		gameObject2.transform.SetParent(BFMBNCDJCIE.transform);
		gameObject2.layer = KBEBLHEANKM.HNPNBGMMHPI;
		LMLEKOGMKNM.Add(gameObject2);
		return gameObject2;
	}

	public void NIJCKENBIHJ()
	{
		CPGAAFCMHDA();
		for (int i = 0; i < DHMOCKENNLA.Count; i++)
		{
			Object.Destroy(DHMOCKENNLA.get_Item(i));
		}
		DHMOCKENNLA.Clear();
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CLPNILGGHHO);
		CLPNILGGHHO = null;
	}

	public GameObject AKDOHIKDENN()
	{
		if (DHMOCKENNLA.Count > 0)
		{
			GameObject gameObject = DHMOCKENNLA.get_Item(DHMOCKENNLA.Count - 1);
			DHMOCKENNLA.RemoveAt(DHMOCKENNLA.Count - 1);
			GridBorderCtrl component = gameObject.GetComponent<GridBorderCtrl>();
			if (null == component)
			{
				gameObject.SetActive(value: true);
			}
			LMLEKOGMKNM.Add(gameObject);
			return gameObject;
		}
		GameObject cLPNILGGHHO = CLPNILGGHHO;
		if (cLPNILGGHHO == null || BFMBNCDJCIE == null)
		{
			return null;
		}
		GameObject gameObject2 = Object.Instantiate(cLPNILGGHHO);
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JPAPDACHEFJ.ABAGKGKPCMM == HPAOFLCNNBM.B)
		{
			GridBorderCtrl component2 = gameObject2.GetComponent<GridBorderCtrl>();
			if (component2 != null)
			{
				component2.material.SetFloat("_MainTexBrightness", 3f);
			}
		}
		gameObject2.transform.SetParent(BFMBNCDJCIE.transform);
		gameObject2.layer = KBEBLHEANKM.HNPNBGMMHPI;
		LMLEKOGMKNM.Add(gameObject2);
		return gameObject2;
	}

	public void CPGAAFCMHDA()
	{
		for (int i = 0; i < LMLEKOGMKNM.Count; i++)
		{
			GameObject gameObject = LMLEKOGMKNM.get_Item(i);
			if (gameObject != null)
			{
				gameObject.SetActive(value: false);
				DHMOCKENNLA.Add(gameObject);
			}
		}
		LMLEKOGMKNM.Clear();
	}
}
