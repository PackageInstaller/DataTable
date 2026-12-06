using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class KOLEMNJJNGK : Singleton<KOLEMNJJNGK>, FLJEKFHPFPE
{
	[CompilerGenerated]
	private sealed class NMNDELEPLNF
	{
		public string assetName;

		public Queue<GameObject> list;

		public KOLEMNJJNGK _003C_003E4__this;

		public Action<string, UnityEngine.Object, object> _003C_003E9__0;

		internal void EEDIABENEIM(string path, UnityEngine.Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (gameObject != null)
			{
				gameObject.name = assetName;
				gameObject.SetActive(value: false);
				list.Enqueue(gameObject);
				_003C_003E4__this.LOHKMJHPCPK.Add(gameObject);
			}
			else
			{
				Debug.LogError("预载相机预设失败:" + assetName);
			}
		}

		public NMNDELEPLNF()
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
	private sealed class GEBHPEJEGBN
	{
		public string prefab;

		public KOLEMNJJNGK _003C_003E4__this;

		public GEBHPEJEGBN()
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
	private sealed class JPLFJEGFKAN
	{
		public Queue<GameObject> list;

		public GEBHPEJEGBN CS_0024_003C_003E8__locals1;

		public Action<string, UnityEngine.Object, object> _003C_003E9__0;

		public JPLFJEGFKAN()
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
				gameObject.SetActive(value: false);
				list.Enqueue(gameObject);
				CS_0024_003C_003E8__locals1._003C_003E4__this.LOHKMJHPCPK.Add(gameObject);
			}
		}
	}

	private JEDDCELOEPH.CLFPKNOMCEK[] DHENJDAOGOO;

	private JEDDCELOEPH.CLFPKNOMCEK[] OEOJPCJJAAB;

	private JEDDCELOEPH.CLFPKNOMCEK[] CADJKJNNOGN;

	private Dictionary<string, Queue<GameObject>> FIBIHEGNDFO = new Dictionary<string, Queue<GameObject>>();

	private List<GameObject> LOHKMJHPCPK = new List<GameObject>();

	private Dictionary<string, int> HJCHBCBMDMJ = new Dictionary<string, int>();

	[CompilerGenerated]
	private Transform OIPLJEHILEJ__BackingField;

	public JEDDCELOEPH.CLFPKNOMCEK[] DPFLFOIPJMG => DHENJDAOGOO;

	public JEDDCELOEPH.CLFPKNOMCEK[] DAELKFIHHAH => OEOJPCJJAAB;

	public JEDDCELOEPH.CLFPKNOMCEK[] JACMDNJDDGP => CADJKJNNOGN;

	public Transform GLBFMEOGCKC
	{
		[CompilerGenerated]
		get
		{
			return OIPLJEHILEJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OIPLJEHILEJ__BackingField = value;
		}
	}

	protected override void PPDFDNHBAIB()
	{
		base.PPDFDNHBAIB();
		JNCFMOADJPB();
		GLBFMEOGCKC = null;
	}

	public void CKJMPBMDOBD()
	{
		GameObject gameObject = new GameObject("VirtualCameraRoot");
		GLBFMEOGCKC = gameObject.transform;
		GHOIMFHFKNO();
		JEDDCELOEPH.CLFPKNOMCEK[] dHENJDAOGOO = DHENJDAOGOO;
		for (int i = 0; i < dHENJDAOGOO.Length; i++)
		{
			dHENJDAOGOO[i].CKJMPBMDOBD(this);
		}
		dHENJDAOGOO = OEOJPCJJAAB;
		for (int i = 0; i < dHENJDAOGOO.Length; i++)
		{
			dHENJDAOGOO[i].CKJMPBMDOBD(this);
		}
		dHENJDAOGOO = CADJKJNNOGN;
		for (int i = 0; i < dHENJDAOGOO.Length; i++)
		{
			dHENJDAOGOO[i].CKJMPBMDOBD(this);
		}
		foreach (string item in LKPKEOCIFAI.CAHFMCNKGKL.ALGOHPPOPAE)
		{
			GEMNPCKGAIA(item, 1);
		}
	}

	public void JPHJMIGCFAM(APGPNMKLKHB PGNGAOJMPEF, uint NLCJHAFHLMG)
	{
		if (PGNGAOJMPEF.PAPJDGEPNMB == 20)
		{
			GEMNPCKGAIA(PGNGAOJMPEF.JOKHGFMKLHL[0], 3);
		}
	}

	public void IONGHLLKLAC(APGPNMKLKHB PGNGAOJMPEF)
	{
		if (PGNGAOJMPEF == null)
		{
			return;
		}
		int num = ((!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.CameraSystemDebugMode)) ? ((PGNGAOJMPEF.PAPJDGEPNMB != 20) ? 1 : 6) : ((PGNGAOJMPEF.PAPJDGEPNMB != 20) ? 1 : 3));
		using IEnumerator<string> enumerator = PGNGAOJMPEF.JOKHGFMKLHL.GetEnumerator();
		while (enumerator.MoveNext())
		{
			GEBHPEJEGBN gEBHPEJEGBN = new GEBHPEJEGBN();
			gEBHPEJEGBN._003C_003E4__this = this;
			gEBHPEJEGBN.prefab = enumerator.Current;
			JPLFJEGFKAN CS_0024_003C_003E8__locals15 = new JPLFJEGFKAN();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = gEBHPEJEGBN;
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
				Singleton<JIHMNDGPNMF>.Instance.OGJPFMIKDNJ(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab, (string path, UnityEngine.Object o, object u) =>
				{
					GameObject gameObject = (GameObject)o;
					if (gameObject != null)
					{
						gameObject.name = CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab;
						gameObject.SetActive(value: false);
						CS_0024_003C_003E8__locals15.list.Enqueue(gameObject);
						CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.LOHKMJHPCPK.Add(gameObject);
					}
				}, GLBFMEOGCKC);
			}
			HJCHBCBMDMJ.set_Item(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.prefab, num);
		}
	}

	public GameObject MKJAGHBNNEC(string LPDEJPJJGNE, int KLJHBFBJJOE = 3)
	{
		if (FIBIHEGNDFO != null && FIBIHEGNDFO.TryGetValue(LPDEJPJJGNE, out var value) && value != null && (value.Count > KLJHBFBJJOE || (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.CameraSystemDebugMode) && value.Count >= KLJHBFBJJOE)))
		{
			GameObject gameObject = value.Dequeue();
			if (gameObject != null)
			{
				gameObject.SetActive(value: true);
				return gameObject;
			}
		}
		GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.NCMNDICMHNH(LPDEJPJJGNE);
		gameObject2.name = LPDEJPJJGNE;
		gameObject2.transform.SetParent(GLBFMEOGCKC);
		LOHKMJHPCPK?.Add(gameObject2);
		return gameObject2;
	}

	public void GEMNPCKGAIA(string LPDEJPJJGNE, int CCFNJIAIHMB)
	{
		NMNDELEPLNF CS_0024_003C_003E8__locals19 = new NMNDELEPLNF();
		CS_0024_003C_003E8__locals19.assetName = LPDEJPJJGNE;
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.CameraSystemDebugMode))
		{
			CCFNJIAIHMB = ((CCFNJIAIHMB % 2 == 0) ? (CCFNJIAIHMB / 2) : CCFNJIAIHMB);
		}
		if (!FIBIHEGNDFO.TryGetValue(CS_0024_003C_003E8__locals19.assetName, out CS_0024_003C_003E8__locals19.list))
		{
			CS_0024_003C_003E8__locals19.list = new Queue<GameObject>(CCFNJIAIHMB);
			FIBIHEGNDFO.Add(CS_0024_003C_003E8__locals19.assetName, CS_0024_003C_003E8__locals19.list);
		}
		if (!HJCHBCBMDMJ.ContainsKey(CS_0024_003C_003E8__locals19.assetName))
		{
			HJCHBCBMDMJ.Add(CS_0024_003C_003E8__locals19.assetName, CS_0024_003C_003E8__locals19.list.Count);
		}
		int num = HJCHBCBMDMJ.get_Item(CS_0024_003C_003E8__locals19.assetName);
		if (CS_0024_003C_003E8__locals19.list.Count >= CCFNJIAIHMB || num >= CCFNJIAIHMB)
		{
			return;
		}
		for (int i = Mathf.Max(CS_0024_003C_003E8__locals19.list.Count, num); i < CCFNJIAIHMB; i++)
		{
			Singleton<JIHMNDGPNMF>.Instance.OGJPFMIKDNJ(CS_0024_003C_003E8__locals19.assetName, (string path, UnityEngine.Object o, object u) =>
			{
				GameObject gameObject = (GameObject)o;
				if (gameObject != null)
				{
					gameObject.name = CS_0024_003C_003E8__locals19.assetName;
					gameObject.SetActive(value: false);
					CS_0024_003C_003E8__locals19.list.Enqueue(gameObject);
					CS_0024_003C_003E8__locals19._003C_003E4__this.LOHKMJHPCPK.Add(gameObject);
				}
				else
				{
					Debug.LogError("预载相机预设失败:" + CS_0024_003C_003E8__locals19.assetName);
				}
			}, GLBFMEOGCKC);
		}
		HJCHBCBMDMJ.set_Item(CS_0024_003C_003E8__locals19.assetName, CCFNJIAIHMB);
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

	public void JNCFMOADJPB()
	{
		foreach (GameObject item in LOHKMJHPCPK)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		LOHKMJHPCPK.Clear();
		FIBIHEGNDFO.Clear();
		HJCHBCBMDMJ.Clear();
		OEOJPCJJAAB = null;
		CADJKJNNOGN = null;
		DHENJDAOGOO = null;
	}

	public void GHOIMFHFKNO()
	{
		if (DHENJDAOGOO == null)
		{
			DHENJDAOGOO = new JEDDCELOEPH.CLFPKNOMCEK[10]
			{
				new DGFKOJNELBK(),
				new KLLELAAJPNF(),
				new NBINJFGJDEL(),
				new AHAFIMGBKPB(),
				new CODFGICNEBI(),
				new JEFIMNNAGGH(),
				new NEEIMJDCJCB(),
				new MHOKPLGDMPC(),
				new GGFKEGDIFBK(),
				new AFCJLMKLKCL()
			};
		}
		if (OEOJPCJJAAB == null)
		{
			OEOJPCJJAAB = new JEDDCELOEPH.CLFPKNOMCEK[15]
			{
				new DMAJDMHELOE(),
				new CJMCGJGGPPH(),
				new GINJLLNOADE(),
				new EFBHCHDGCBJ(),
				new DKNILAMEKDP(),
				new BMOPCBGBNNN(),
				new CHICICKCCBD(),
				new IEECCBMABFO(),
				new CCMHEHDMOCK(),
				new LELBKOMMBPK(),
				new LMNKOHIPDOK(),
				new NNOFFBCLHDF(),
				new KBKMIAKGLGE(),
				new GGFKEGDIFBK(),
				new HHBMDHMMLHL()
			};
		}
		if (CADJKJNNOGN == null)
		{
			CADJKJNNOGN = new JEDDCELOEPH.CLFPKNOMCEK[11]
			{
				new GJMNOPEPGDJ(),
				new JKIFIJKHENA(),
				new GAJBDBKCINI(),
				new FKAFHNHBGPF(),
				new ELIHFJLBHDM(),
				new JGOCGALNMML(),
				new JPDABBAMAEO(),
				new LJLPBLOEPDE(),
				new HLFBDJHPPAD(),
				new GGFKEGDIFBK(),
				new JDDGBEELFIF()
			};
		}
	}
}
