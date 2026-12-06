using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using UnityEngine;

public class IHCLGFGJEKC
{
	private Dictionary<string, Stack<GameObject>> BGIBAOCFLIH = new Dictionary<string, Stack<GameObject>>();

	private Dictionary<string, GameObject> CGHONEFLIDE = new Dictionary<string, GameObject>();

	private Transform BAKMCLGIKOM;

	public GameObject KMELIOFCLEM(LPNFBECFMHC BCMDBALGHBD, bool ECACABAAFDJ = true)
	{
		if (GBDGLEGGDNG.LCHIDNCCMLH.TryGetValue(BCMDBALGHBD, out var value))
		{
			string lJOKKHADJFE = value.LPKNPCOLKDJ;
			return KMELIOFCLEM(lJOKKHADJFE, ECACABAAFDJ);
		}
		return null;
	}

	private Stack<GameObject> EKIFDOHFGPC(string LJOKKHADJFE)
	{
		if (!BGIBAOCFLIH.TryGetValue(LJOKKHADJFE, out var value))
		{
			IFIOFADABNH(LJOKKHADJFE);
			return BGIBAOCFLIH.get_Item(LJOKKHADJFE);
		}
		return value;
	}

	public void JNONLBEGMOG()
	{
		foreach (KeyValuePair<string, Stack<GameObject>> item in BGIBAOCFLIH)
		{
			foreach (GameObject item2 in item.Value)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2);
			}
			Object.Destroy(CGHONEFLIDE.get_Item(item.Key));
			item.Value.Clear();
		}
		CGHONEFLIDE.Clear();
		BGIBAOCFLIH.Clear();
		Object.Destroy(BAKMCLGIKOM.gameObject);
	}

	public void BGEOHDGJPOC(string LJOKKHADJFE)
	{
		if (!BGIBAOCFLIH.TryGetValue(LJOKKHADJFE, out var value))
		{
			return;
		}
		foreach (GameObject item in value)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		value.Clear();
		BGIBAOCFLIH.Remove(LJOKKHADJFE);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CGHONEFLIDE.get_Item(LJOKKHADJFE));
		CGHONEFLIDE.Remove(LJOKKHADJFE);
	}

	public void NALMLFBHNBK(GameObject PJIBLJBPEAO)
	{
		GameObjectPoolInstance component = PJIBLJBPEAO.GetComponent<GameObjectPoolInstance>();
		if (!(component == null))
		{
			string pool = component.pool;
			GameObject gameObject = component.gameObject;
			Stack<GameObject> stack = EKIFDOHFGPC(pool);
			GameObject gameObject2 = CGHONEFLIDE.get_Item(pool);
			gameObject.transform.SetParent(gameObject2.transform);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			stack.Push(gameObject);
		}
	}

	private void IFIOFADABNH(string LJOKKHADJFE, int NIMMBJIINOO = 0)
	{
		if (BGIBAOCFLIH.TryGetValue(LJOKKHADJFE, out var value))
		{
			return;
		}
		value = new Stack<GameObject>(16);
		BGIBAOCFLIH.Add(LJOKKHADJFE, value);
		GameObject gameObject = new GameObject(LJOKKHADJFE, typeof(RectTransform));
		gameObject.transform.SetParent(BAKMCLGIKOM);
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		CGHONEFLIDE.Add(LJOKKHADJFE, gameObject);
		for (int i = 0; i < NIMMBJIINOO; i++)
		{
			GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(LJOKKHADJFE, gameObject.transform);
			gameObject2.transform.localScale = Vector3.one;
			gameObject2.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
			GameObjectPoolInstance gameObjectPoolInstance = gameObject2.GetComponent<GameObjectPoolInstance>();
			if (gameObjectPoolInstance == null)
			{
				gameObjectPoolInstance = gameObject2.AddComponent<GameObjectPoolInstance>();
			}
			gameObjectPoolInstance.pool = LJOKKHADJFE;
			value.Push(gameObject2);
		}
	}

	public GameObject KMELIOFCLEM(string LJOKKHADJFE, bool ECACABAAFDJ = true)
	{
		GameObject gameObject = null;
		Stack<GameObject> stack = EKIFDOHFGPC(LJOKKHADJFE);
		if (stack.Count > 0)
		{
			gameObject = stack.Pop();
			if (gameObject.activeSelf != ECACABAAFDJ)
			{
				gameObject.SetActive(ECACABAAFDJ);
			}
		}
		else
		{
			gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(LJOKKHADJFE);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
			GameObjectPoolInstance gameObjectPoolInstance = gameObject.GetComponent<GameObjectPoolInstance>();
			if (gameObjectPoolInstance == null)
			{
				gameObjectPoolInstance = gameObject.AddComponent<GameObjectPoolInstance>();
			}
			gameObjectPoolInstance.pool = LJOKKHADJFE;
		}
		return gameObject;
	}

	public void BGEOHDGJPOC(LPNFBECFMHC BCMDBALGHBD)
	{
		if (GBDGLEGGDNG.LCHIDNCCMLH.TryGetValue(BCMDBALGHBD, out var value))
		{
			string lJOKKHADJFE = value.LPKNPCOLKDJ;
			BGEOHDGJPOC(lJOKKHADJFE);
		}
	}

	public IHCLGFGJEKC(Transform IIHMKDNGOAA)
	{
		BAKMCLGIKOM = IIHMKDNGOAA;
		foreach (KeyValuePair<LPNFBECFMHC, KKKEHBAKELN> item in GBDGLEGGDNG.LCHIDNCCMLH)
		{
			string lJOKKHADJFE = item.Value.LPKNPCOLKDJ;
			int nIMMBJIINOO = item.Value.EFICINCBBCD;
			IFIOFADABNH(lJOKKHADJFE, nIMMBJIINOO);
		}
	}
}
