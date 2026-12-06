using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ONKDMFNPBJA
{
	[CompilerGenerated]
	private sealed class JBCLNHAOGEO
	{
		public KeyValuePair<string, List<GameObject>> piar;

		internal bool ADHDCMDDKOM(GameObject x, int i)
		{
			EKHGGKNDOLO CS_0024_003C_003E8__locals2 = new EKHGGKNDOLO();
			CS_0024_003C_003E8__locals2.x = x;
			return piar.Value.FindIndex((GameObject z) => z.GetInstanceID() == CS_0024_003C_003E8__locals2.x.GetInstanceID()) == i;
		}

		public JBCLNHAOGEO()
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

	[CompilerGenerated]
	private sealed class EKHGGKNDOLO
	{
		public GameObject x;

		internal bool IDADEFIFNBO(GameObject z)
		{
			return z.GetInstanceID() == x.GetInstanceID();
		}

		public EKHGGKNDOLO()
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

	protected Dictionary<string, List<GameObject>> CHOFFPGEOAG = new Dictionary<string, List<GameObject>>();

	public void NIJCKENBIHJ()
	{
		using (Dictionary<string, List<GameObject>>.Enumerator enumerator = CHOFFPGEOAG.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				JBCLNHAOGEO CS_0024_003C_003E8__locals6 = new JBCLNHAOGEO();
				CS_0024_003C_003E8__locals6.piar = enumerator.Current;
				foreach (GameObject item in CS_0024_003C_003E8__locals6.piar.Value.Where((GameObject x, int i) =>
				{
					EKHGGKNDOLO CS_0024_003C_003E8__locals7 = new EKHGGKNDOLO();
					CS_0024_003C_003E8__locals7.x = x;
					return CS_0024_003C_003E8__locals6.piar.Value.FindIndex((GameObject z) => z.GetInstanceID() == CS_0024_003C_003E8__locals7.x.GetInstanceID()) == i;
				}).ToList())
				{
					if (item != null)
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
					}
				}
				CS_0024_003C_003E8__locals6.piar.Value.Clear();
			}
		}
		CHOFFPGEOAG.Clear();
	}

	public virtual void EDLJJHODPGI(string LOFOELMBDBM, GameObject BPNAMLNEDMJ)
	{
		if (!CHOFFPGEOAG.ContainsKey(LOFOELMBDBM))
		{
			CHOFFPGEOAG.Add(LOFOELMBDBM, new List<GameObject>());
		}
		List<GameObject> list = CHOFFPGEOAG.get_Item(LOFOELMBDBM);
		BPNAMLNEDMJ.transform.gameObject.SetActive(value: false);
		list.Add(BPNAMLNEDMJ);
	}

	public void EOOMCHGMCGI(GameObject BPNAMLNEDMJ)
	{
		foreach (KeyValuePair<string, List<GameObject>> item in CHOFFPGEOAG)
		{
			if (item.Value.Contains(BPNAMLNEDMJ))
			{
				item.Value.Remove(BPNAMLNEDMJ);
			}
		}
	}

	public GameObject EEHDNOKMDPB(string LOFOELMBDBM)
	{
		if (!CHOFFPGEOAG.ContainsKey(LOFOELMBDBM))
		{
			return null;
		}
		List<GameObject> list = CHOFFPGEOAG.get_Item(LOFOELMBDBM);
		if (list.Count == 0)
		{
			return null;
		}
		GameObject result = list.get_Item(list.Count - 1);
		list.RemoveAt(list.Count - 1);
		return result;
	}
}
