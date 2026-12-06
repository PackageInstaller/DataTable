using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class HAEDMBAKLOB<T> : GFFDOHOHKHK
{
	private class ADPAHNEKJNP
	{
		public int ECIOFHBIDMF;

		public GameObject BPNAMLNEDMJ;

		public ADPAHNEKJNP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	protected Dictionary<T, Queue<GameObject>> LGBJBDMLAIP = new Dictionary<T, Queue<GameObject>>();

	protected IJGCLMAMKNJ NPMFPKDGFEK;

	private List<ADPAHNEKJNP> CNIHAMACHHJ = new List<ADPAHNEKJNP>();

	private Vector3 LOGNNNBCDAH = new Vector3(-1000f, -1000f, -1000f);

	public void NIJCKENBIHJ()
	{
		foreach (KeyValuePair<T, Queue<GameObject>> item in LGBJBDMLAIP)
		{
			foreach (GameObject item2 in item.Value)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2);
			}
			item.Value.Clear();
		}
		LGBJBDMLAIP.Clear();
		CNIHAMACHHJ.Clear();
	}

	public GameObject EEHDNOKMDPB(T LOFOELMBDBM)
	{
		if (!LGBJBDMLAIP.ContainsKey(LOFOELMBDBM))
		{
			return null;
		}
		Queue<GameObject> queue = LGBJBDMLAIP.get_Item(LOFOELMBDBM);
		if (queue.Count == 0)
		{
			return null;
		}
		GameObject gameObject = queue.Dequeue();
		for (int i = 0; i < CNIHAMACHHJ.Count; i++)
		{
			if (CNIHAMACHHJ.get_Item(i).BPNAMLNEDMJ.Equals(gameObject))
			{
				CNIHAMACHHJ.RemoveAt(i);
				break;
			}
		}
		return gameObject;
	}

	public void LJILDLGPBCJ()
	{
		if (CNIHAMACHHJ == null)
		{
			return;
		}
		for (int num = CNIHAMACHHJ.Count - 1; num >= 0; num--)
		{
			ADPAHNEKJNP aDPAHNEKJNP = CNIHAMACHHJ.get_Item(num);
			if (--aDPAHNEKJNP.ECIOFHBIDMF <= 0)
			{
				if (aDPAHNEKJNP.BPNAMLNEDMJ != null)
				{
					aDPAHNEKJNP.BPNAMLNEDMJ.transform.gameObject.SetActive(value: false);
					KLAOMICEDPK(aDPAHNEKJNP.BPNAMLNEDMJ);
				}
				CNIHAMACHHJ.RemoveAt(num);
			}
		}
	}

	private void KLAOMICEDPK(GameObject BPNAMLNEDMJ)
	{
		IJGCLMAMKNJ nPMFPKDGFEK = NPMFPKDGFEK;
		if (nPMFPKDGFEK != IJGCLMAMKNJ.Hide && nPMFPKDGFEK == IJGCLMAMKNJ.Move2Zero)
		{
			BPNAMLNEDMJ.transform.position = LOGNNNBCDAH;
		}
		else
		{
			BPNAMLNEDMJ.transform.gameObject.SetActive(value: false);
		}
	}

	public void GDIGCLFMLID(Action<T, GameObject> EKKHGACDHMG)
	{
		if (LGBJBDMLAIP == null)
		{
			return;
		}
		foreach (KeyValuePair<T, Queue<GameObject>> item in LGBJBDMLAIP)
		{
			foreach (GameObject item2 in item.Value)
			{
				try
				{
					EKKHGACDHMG?.Invoke(item.Key, item2);
				}
				catch (Exception ex)
				{
					LoggerHelper.Error(ex.ToString());
				}
			}
			item.Value.Clear();
		}
		LGBJBDMLAIP.Clear();
		CNIHAMACHHJ.Clear();
	}

	public virtual void EDLJJHODPGI(T LOFOELMBDBM, GameObject BPNAMLNEDMJ, int NGCGOAEMBAC = 0)
	{
		if (!LGBJBDMLAIP.ContainsKey(LOFOELMBDBM))
		{
			LGBJBDMLAIP.Add(LOFOELMBDBM, new Queue<GameObject>());
		}
		Queue<GameObject> queue = LGBJBDMLAIP.get_Item(LOFOELMBDBM);
		if (NGCGOAEMBAC > 0)
		{
			CNIHAMACHHJ.Add(new ADPAHNEKJNP
			{
				ECIOFHBIDMF = NGCGOAEMBAC,
				BPNAMLNEDMJ = BPNAMLNEDMJ
			});
		}
		else
		{
			KLAOMICEDPK(BPNAMLNEDMJ);
		}
		if (!queue.Contains(BPNAMLNEDMJ))
		{
			queue.Enqueue(BPNAMLNEDMJ);
		}
		else
		{
			Debug.LogError($"重复回收对象{BPNAMLNEDMJ},请检查一下！");
		}
	}

	public HAEDMBAKLOB(IJGCLMAMKNJ HEONMOOMAGA = IJGCLMAMKNJ.Hide)
	{
		NPMFPKDGFEK = HEONMOOMAGA;
	}
}
