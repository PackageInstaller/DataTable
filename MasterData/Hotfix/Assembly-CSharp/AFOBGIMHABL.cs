using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class AFOBGIMHABL
{
	[CompilerGenerated]
	private sealed class AOIMIGIHLKJ
	{
		public string prefab;

		public AFOBGIMHABL _003C_003E4__this;

		public AOIMIGIHLKJ()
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
	private sealed class OLLEJEGBHBL
	{
		public Queue<GameObject> list;

		public AOIMIGIHLKJ CS_0024_003C_003E8__locals1;

		public Action<string, UnityEngine.Object, object> _003C_003E9__0;

		public OLLEJEGBHBL()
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

		internal void BEDLLIIMKJI(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (gameObject != null)
			{
				gameObject.name = CS_0024_003C_003E8__locals1.prefab;
				gameObject.transform.SetParent(CS_0024_003C_003E8__locals1._003C_003E4__this.GLBFMEOGCKC);
				gameObject.SetActive(value: false);
				list.Enqueue(gameObject);
			}
		}
	}

	private Dictionary<string, Queue<GameObject>> FIBIHEGNDFO = new Dictionary<string, Queue<GameObject>>();

	private Dictionary<string, int> HJCHBCBMDMJ = new Dictionary<string, int>();

	private Transform GLBFMEOGCKC;

	public void IONGHLLKLAC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.NGKDJOAJPGD is APGPNMKLKHB aPGPNMKLKHB))
		{
			return;
		}
		int num = ((aPGPNMKLKHB.PAPJDGEPNMB != 20) ? 1 : 6);
		using IEnumerator<string> enumerator = aPGPNMKLKHB.JOKHGFMKLHL.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AOIMIGIHLKJ aOIMIGIHLKJ = new AOIMIGIHLKJ();
			aOIMIGIHLKJ._003C_003E4__this = this;
			aOIMIGIHLKJ.prefab = enumerator.Current;
			OLLEJEGBHBL CS_0024_003C_003E8__locals15 = new OLLEJEGBHBL();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = aOIMIGIHLKJ;
			if (!FIBIHEGNDFO.TryGetValue(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab, out CS_0024_003C_003E8__locals15.list))
			{
				CS_0024_003C_003E8__locals15.list = new Queue<GameObject>(num);
				FIBIHEGNDFO.Add(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab, CS_0024_003C_003E8__locals15.list);
			}
			if (!HJCHBCBMDMJ.ContainsKey(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab))
			{
				HJCHBCBMDMJ.Add(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab, CS_0024_003C_003E8__locals15.list.Count);
			}
			int num2 = HJCHBCBMDMJ.get_Item(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab);
			if (num2 >= num)
			{
				continue;
			}
			for (int i = num2; i < num; i++)
			{
				Singleton<JIHMNDGPNMF>.Instance.BOIILBNEIEI(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab, (string path, UnityEngine.Object o, object u) =>
				{
					GameObject gameObject = (GameObject)o;
					if (gameObject != null)
					{
						gameObject.name = CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab;
						gameObject.transform.SetParent(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.GLBFMEOGCKC);
						gameObject.SetActive(value: false);
						CS_0024_003C_003E8__locals15.list.Enqueue(gameObject);
					}
				});
			}
			HJCHBCBMDMJ.set_Item(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab, num);
		}
	}

	public GameObject MKJAGHBNNEC(string GILEJMNNJDD, string AIAFJJENNMK, int KLJHBFBJJOE = 3)
	{
		if (FIBIHEGNDFO.TryGetValue(GILEJMNNJDD, out var value) && value.Count > KLJHBFBJJOE)
		{
			GameObject gameObject = value.Dequeue();
			gameObject.SetActive(value: true);
			return gameObject;
		}
		GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.BNIPOPBOMPI(AIAFJJENNMK);
		gameObject2.name = GILEJMNNJDD;
		gameObject2.transform.SetParent(GLBFMEOGCKC);
		return gameObject2;
	}

	public void GEMNPCKGAIA(string GILEJMNNJDD, string AIAFJJENNMK, int CCFNJIAIHMB)
	{
		if (!FIBIHEGNDFO.TryGetValue(GILEJMNNJDD, out var value))
		{
			value = new Queue<GameObject>(CCFNJIAIHMB);
			FIBIHEGNDFO.Add(GILEJMNNJDD, value);
		}
		if (value.Count >= CCFNJIAIHMB)
		{
			return;
		}
		for (int i = value.Count; i < CCFNJIAIHMB; i++)
		{
			GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.BNIPOPBOMPI(AIAFJJENNMK);
			if (gameObject != null)
			{
				gameObject.name = GILEJMNNJDD;
				gameObject.transform.SetParent(GLBFMEOGCKC);
				gameObject.SetActive(value: false);
				value.Enqueue(gameObject);
			}
			else
			{
				LoggerHelper.Error("预载相机预设失败:" + AIAFJJENNMK);
			}
		}
	}

	public void PHMHPHKHHJD()
	{
		foreach (KeyValuePair<string, Queue<GameObject>> item in FIBIHEGNDFO)
		{
			Queue<GameObject> value = item.Value;
			foreach (GameObject item2 in value)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2);
			}
			value.Clear();
		}
		FIBIHEGNDFO.Clear();
	}

	public void MKPIHHGMKLH(GameObject BPNAMLNEDMJ)
	{
		string name = BPNAMLNEDMJ.name;
		if (!FIBIHEGNDFO.ContainsKey(name))
		{
			FIBIHEGNDFO.Add(name, new Queue<GameObject>());
		}
		FIBIHEGNDFO.get_Item(name).Enqueue(BPNAMLNEDMJ);
		BPNAMLNEDMJ.SetActive(value: false);
	}

	public void FOKKKJPIAMN(Transform DAFGKDADOIJ)
	{
		GLBFMEOGCKC = DAFGKDADOIJ;
	}
}
