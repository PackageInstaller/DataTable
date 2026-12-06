using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF.DarKov;
using SuperScrollView;
using UnityEngine;

public sealed class OCFIBOPBMCG
{
	private string[] JEGOECCOGEA;

	private int[] KHKCPCAPLJB;

	private Transform[] KBEKMMLKAJF;

	private string IFJJCFMFHBH;

	private LECJFHMHIPM AHMGPKAPFCA;

	private bool OBGEIGEMFLM;

	private RectTransform JFDKOFBMICI;

	private float GEDAODAJCOP;

	private bool GMIMFANJOFF;

	private int OKFJCHPBJAF;

	private int AIPEOHPGGNN;

	private string FEJKCJOEMFL;

	private Transform BMNDFBCPIDB;

	[CompilerGenerated]
	private bool DBKKABKDAAI__BackingField;

	public RectTransform KLDHFPLHPAN => JFDKOFBMICI;

	public int JGBGAHPIIAB => OKFJCHPBJAF;

	public bool ALEHMCKKKPN
	{
		[CompilerGenerated]
		get
		{
			return DBKKABKDAAI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DBKKABKDAAI__BackingField = value;
		}
	}

	public bool FHIOGJLKMNK
	{
		get
		{
			if (!OBGEIGEMFLM)
			{
				if (JEGOECCOGEA != null)
				{
					return JEGOECCOGEA.Length != 0;
				}
				return false;
			}
			return true;
		}
	}

	public bool CPOICHDEKBF
	{
		get
		{
			if (!OBGEIGEMFLM && JFDKOFBMICI == null && FEJKCJOEMFL != null)
			{
				return AIPEOHPGGNN >= 2;
			}
			return false;
		}
	}

	public void IOHODPBFPGF(string LJOKKHADJFE)
	{
		GGMBBFPLMHH();
		IFJJCFMFHBH = LJOKKHADJFE;
		if (!string.IsNullOrEmpty(LJOKKHADJFE))
		{
			JEGOECCOGEA = LJOKKHADJFE.Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			KHKCPCAPLJB = new int[JEGOECCOGEA.Length];
			for (int i = 0; i < JEGOECCOGEA.Length; i++)
			{
				JEGOECCOGEA[i] = JLLFEHGJNDH(JEGOECCOGEA[i], out KHKCPCAPLJB[i]);
			}
			LPBNEBENDHG();
			KBEKMMLKAJF = new Transform[JEGOECCOGEA.Length];
		}
	}

	public string DAADPIEDJAJ()
	{
		if (FEJKCJOEMFL == null)
		{
			return string.Empty;
		}
		return $"断在第 {AIPEOHPGGNN + 1} 段\"{FEJKCJOEMFL}\";该层实际子节点:{NPGPOHMNLCM(BMNDFBCPIDB)}";
	}

	private RectTransform IBOACLPDJAP()
	{
		AIPEOHPGGNN = 0;
		FEJKCJOEMFL = null;
		BMNDFBCPIDB = null;
		Array.Clear(KBEKMMLKAJF, 0, KBEKMMLKAJF.Length);
		Transform transform = JBLAHNGFBCC();
		if (!NFPCBJLKFBL(transform))
		{
			return null;
		}
		for (int i = 0; i < JEGOECCOGEA.Length; i++)
		{
			string text = JEGOECCOGEA[i];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			int pCNIMDBJBDF = ((KHKCPCAPLJB != null) ? KHKCPCAPLJB[i] : 0);
			if (JJEKILGEMJF(transform, text, pCNIMDBJBDF, out var OIAPNLFMIFI))
			{
				KBEKMMLKAJF[i] = transform;
				if (OIAPNLFMIFI == null)
				{
					return null;
				}
			}
			else
			{
				OIAPNLFMIFI = FJLJHJKBIBM(transform, text, pCNIMDBJBDF);
			}
			if (OIAPNLFMIFI == null)
			{
				FEJKCJOEMFL = text;
				BMNDFBCPIDB = transform;
				return null;
			}
			transform = OIAPNLFMIFI;
			if (!NFPCBJLKFBL(transform))
			{
				return null;
			}
			AIPEOHPGGNN++;
		}
		if (AIPEOHPGGNN == 0)
		{
			return null;
		}
		return transform as RectTransform;
	}

	public void KIOJCEMKLMO(LECJFHMHIPM FEEFMPNHIOM)
	{
		GGMBBFPLMHH();
		OBGEIGEMFLM = true;
		AHMGPKAPFCA = FEEFMPNHIOM;
	}

	private bool FBGCGDKBBOI(int JFDBEBMJNEE, string LOFOELMBDBM)
	{
		if (KHKCPCAPLJB[JFDBEBMJNEE] <= 1)
		{
			if (!string.Equals(JEGOECCOGEA[JFDBEBMJNEE], LOFOELMBDBM, StringComparison.Ordinal))
			{
				return LFGAMNGCJEL(JEGOECCOGEA[JFDBEBMJNEE], LOFOELMBDBM);
			}
			return true;
		}
		return false;
	}

	public OCFIBOPBMCG()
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

	public void GGMBBFPLMHH()
	{
		JEGOECCOGEA = null;
		KHKCPCAPLJB = null;
		KBEKMMLKAJF = null;
		IFJJCFMFHBH = null;
		OBGEIGEMFLM = false;
		AHMGPKAPFCA = LECJFHMHIPM.MoveStick;
		JFDKOFBMICI = null;
		GEDAODAJCOP = 0f;
		GMIMFANJOFF = false;
		OKFJCHPBJAF = 0;
		AIPEOHPGGNN = 0;
		FEJKCJOEMFL = null;
		BMNDFBCPIDB = null;
		ALEHMCKKKPN = false;
	}

	private static string JLLFEHGJNDH(string OCMBBOHMIPN, out int JFDBEBMJNEE)
	{
		JFDBEBMJNEE = 0;
		if (string.IsNullOrEmpty(OCMBBOHMIPN))
		{
			return OCMBBOHMIPN;
		}
		int num = OCMBBOHMIPN.LastIndexOf(':');
		if (num <= 0 || num >= OCMBBOHMIPN.Length - 1)
		{
			return OCMBBOHMIPN;
		}
		if (!int.TryParse(OCMBBOHMIPN.Substring(num + 1), NumberStyles.None, CultureInfo.InvariantCulture, out var result) || result < 1)
		{
			return OCMBBOHMIPN;
		}
		JFDBEBMJNEE = result;
		return OCMBBOHMIPN.Substring(0, num);
	}

	private void LPBNEBENDHG()
	{
		if (JEGOECCOGEA.Length >= 5 && FBGCGDKBBOI(0, "Default") && FBGCGDKBBOI(1, "ESPlayerDetailsPanel") && FBGCGDKBBOI(2, "Root") && FBGCGDKBBOI(3, "Trans_Package_1") && FBGCGDKBBOI(4, "ESPlayerDetailsPackageItem"))
		{
			string[] array = new string[JEGOECCOGEA.Length - 2];
			int[] array2 = new int[array.Length];
			array[0] = JEGOECCOGEA[0];
			array2[0] = KHKCPCAPLJB[0];
			array[1] = "DarKovResidentBag";
			Array.Copy(JEGOECCOGEA, 4, array, 2, JEGOECCOGEA.Length - 4);
			Array.Copy(KHKCPCAPLJB, 4, array2, 2, KHKCPCAPLJB.Length - 4);
			JEGOECCOGEA = array;
			KHKCPCAPLJB = array2;
		}
	}

	public string LOBBEKICANH()
	{
		if (OBGEIGEMFLM)
		{
			return JLJOHKJLELI.ENFJAGDPNLN(AHMGPKAPFCA);
		}
		if (!string.IsNullOrEmpty(IFJJCFMFHBH))
		{
			return IFJJCFMFHBH;
		}
		return "(空)";
	}

	private static Transform FJLJHJKBIBM(Transform NMMILDIJDLE, string LOFOELMBDBM, int PCNIMDBJBDF)
	{
		Transform transform = null;
		int num = 0;
		int childCount = NMMILDIJDLE.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = NMMILDIJDLE.GetChild(i);
			string name = child.name;
			if (!string.Equals(name, LOFOELMBDBM, StringComparison.Ordinal) && !LFGAMNGCJEL(name, LOFOELMBDBM))
			{
				continue;
			}
			if (PCNIMDBJBDF > 0)
			{
				num++;
				if (num == PCNIMDBJBDF)
				{
					return child;
				}
				continue;
			}
			if (NFPCBJLKFBL(child))
			{
				return child;
			}
			if (transform == null)
			{
				transform = child;
			}
		}
		if (PCNIMDBJBDF <= 0)
		{
			return transform;
		}
		return null;
	}

	private static Transform JBLAHNGFBCC()
	{
		try
		{
			KOOODOBOGBA kOOODOBOGBA = Singleton<KOOODOBOGBA>.Instance;
			if (kOOODOBOGBA == null || kOOODOBOGBA.PKOABFKOMGC == null)
			{
				return null;
			}
			return kOOODOBOGBA.PKOABFKOMGC.transform;
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] ui root unavailable err=" + ex.Message);
			return null;
		}
	}

	private static bool JJEKILGEMJF(Transform NMMILDIJDLE, string LOFOELMBDBM, int PCNIMDBJBDF, out Transform OIAPNLFMIFI)
	{
		OIAPNLFMIFI = null;
		int num = ((PCNIMDBJBDF > 0) ? (PCNIMDBJBDF - 1) : 0);
		BagVirtualItemSource bagVirtualItemSource = NMMILDIJDLE.GetComponent<BagVirtualItemSource>();
		BagVirtualSlotLayout component = NMMILDIJDLE.GetComponent<BagVirtualSlotLayout>();
		if (bagVirtualItemSource == null && component != null)
		{
			bagVirtualItemSource = component.BLJPNBFNBPB;
		}
		if (bagVirtualItemSource != null && bagVirtualItemSource.HHFCJAAJMJI != null && HFDNILIJAJC(bagVirtualItemSource.IIHONMJGNGD, LOFOELMBDBM))
		{
			OIAPNLFMIFI = bagVirtualItemSource.HHFCJAAJMJI(num);
			return true;
		}
		NAAEKJCOIAI component2 = NMMILDIJDLE.GetComponent<NAAEKJCOIAI>();
		if (component2 == null || !HFDNILIJAJC(component2.BJPHPFFLPPA, LOFOELMBDBM))
		{
			return false;
		}
		LoopGridView componentInParent = NMMILDIJDLE.GetComponentInParent<LoopGridView>();
		if (componentInParent != null && componentInParent.DKCGJFAINGC == NMMILDIJDLE)
		{
			LoopGridViewItem loopGridViewItem = componentInParent.HLGHJGFADJB(num);
			OIAPNLFMIFI = ((loopGridViewItem != null) ? loopGridViewItem.transform : null);
			return true;
		}
		VirtualListEx componentInParent2 = NMMILDIJDLE.GetComponentInParent<VirtualListEx>();
		if (componentInParent2 == null || componentInParent2.content != NMMILDIJDLE)
		{
			return false;
		}
		if (componentInParent2.ABEOKLHACPO == null && componentInParent2.PLPAJEHLGFB == null)
		{
			return false;
		}
		if (componentInParent2.GMIFFEBCJFO(num, out var OIAPNLFMIFI2))
		{
			OIAPNLFMIFI = OIAPNLFMIFI2.transform;
		}
		return true;
	}

	public RectTransform JLMICOGNMBA(float MDIJHOFAPFM)
	{
		if ((object)JFDKOFBMICI != null)
		{
			if (NFPCBJLKFBL(JFDKOFBMICI) && (OBGEIGEMFLM || CEJBOAINJJA()))
			{
				return JFDKOFBMICI;
			}
			GEDAODAJCOP = 0f;
		}
		JFDKOFBMICI = null;
		if (!FHIOGJLKMNK)
		{
			return null;
		}
		GEDAODAJCOP -= MDIJHOFAPFM;
		if (GEDAODAJCOP > 0f)
		{
			return null;
		}
		GEDAODAJCOP = 0.5f;
		OKFJCHPBJAF++;
		JFDKOFBMICI = (OBGEIGEMFLM ? FGNJBKBKFCI() : IBOACLPDJAP());
		if (!NFPCBJLKFBL(JFDKOFBMICI))
		{
			JFDKOFBMICI = null;
		}
		if (JFDKOFBMICI == null)
		{
			LBOINKDCMBH();
		}
		return JFDKOFBMICI;
	}

	private static string NPGPOHMNLCM(Transform NMMILDIJDLE)
	{
		if (NMMILDIJDLE == null)
		{
			return "(取不到父节点)";
		}
		int childCount = NMMILDIJDLE.childCount;
		if (childCount == 0)
		{
			return "(该节点没有子节点)";
		}
		StringBuilder stringBuilder = new StringBuilder(128);
		int num = ((childCount < 12) ? childCount : 12);
		for (int i = 0; i < num; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(" / ");
			}
			stringBuilder.Append(NMMILDIJDLE.GetChild(i).name);
		}
		if (num < childCount)
		{
			stringBuilder.Append(" …共 ").Append(childCount).Append(" 个");
		}
		return stringBuilder.ToString();
	}

	private static bool NFPCBJLKFBL(Transform NMHIDLMLBHE)
	{
		if (NMHIDLMLBHE == null || !NMHIDLMLBHE.gameObject.activeInHierarchy)
		{
			return false;
		}
		Vector3 lossyScale = NMHIDLMLBHE.lossyScale;
		if (lossyScale.x != 0f)
		{
			return lossyScale.y != 0f;
		}
		return false;
	}

	private bool CEJBOAINJJA()
	{
		Transform transform = JFDKOFBMICI;
		for (int num = JEGOECCOGEA.Length - 1; num >= 0; num--)
		{
			string text = JEGOECCOGEA[num];
			if (!string.IsNullOrEmpty(text))
			{
				Transform transform2 = KBEKMMLKAJF[num];
				if ((object)transform2 != null)
				{
					if (!NFPCBJLKFBL(transform2) || !JJEKILGEMJF(transform2, text, KHKCPCAPLJB[num], out var OIAPNLFMIFI) || OIAPNLFMIFI == null || OIAPNLFMIFI != transform)
					{
						return false;
					}
					transform = transform2;
				}
				else
				{
					if (transform == null || (!string.Equals(transform.name, text, StringComparison.Ordinal) && !LFGAMNGCJEL(transform.name, text)))
					{
						return false;
					}
					int num2 = KHKCPCAPLJB[num];
					if (num2 > 0 && (transform.parent == null || FJLJHJKBIBM(transform.parent, text, num2) != transform))
					{
						return false;
					}
					transform = transform.parent;
				}
			}
		}
		if (transform != null)
		{
			return transform == JBLAHNGFBCC();
		}
		return false;
	}

	private RectTransform FGNJBKBKFCI()
	{
		if (!PEKGHIGIIFC.NNBDGEFNIIM(AHMGPKAPFCA, out var NMHIDLMLBHE))
		{
			return null;
		}
		RectTransform rectTransform = NMHIDLMLBHE as RectTransform;
		if (rectTransform == null && !GMIMFANJOFF)
		{
			GMIMFANJOFF = true;
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] hud element is not a rect target=" + LOBBEKICANH() + " node=" + NMHIDLMLBHE.name + "(该元素不是界面矩形节点,界面出现条件永不满足、挖洞高亮会退化成纯变暗,请换一个界面矩形元素或改用界面路径)");
		}
		return rectTransform;
	}

	private void LBOINKDCMBH()
	{
		if (!GMIMFANJOFF && !ALEHMCKKKPN)
		{
			GMIMFANJOFF = true;
			string text = DAADPIEDJAJ();
			if (string.IsNullOrEmpty(text))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] ui target unresolved target=" + LOBBEKICANH() + "(界面尚未打开或路径与实际层级不符,已按目标缺失降级,不影响引导推进)");
				return;
			}
			ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] ui target unresolved target=" + LOBBEKICANH() + " " + text + "(界面尚未打开或路径与实际层级不符,已按目标缺失降级)");
		}
	}

	private static bool LFGAMNGCJEL(string AHEIGFLMOBP, string LOFOELMBDBM)
	{
		int length = "(Clone)".Length;
		if (AHEIGFLMOBP.Length != LOFOELMBDBM.Length + length)
		{
			return false;
		}
		if (string.CompareOrdinal(AHEIGFLMOBP, 0, LOFOELMBDBM, 0, LOFOELMBDBM.Length) != 0)
		{
			return false;
		}
		return string.CompareOrdinal(AHEIGFLMOBP, LOFOELMBDBM.Length, "(Clone)", 0, length) == 0;
	}

	private static bool HFDNILIJAJC(GameObject JOKHGFMKLHL, string LOFOELMBDBM)
	{
		if (JOKHGFMKLHL != null)
		{
			if (!string.Equals(JOKHGFMKLHL.name, LOFOELMBDBM, StringComparison.Ordinal) && !LFGAMNGCJEL(LOFOELMBDBM, JOKHGFMKLHL.name))
			{
				return LFGAMNGCJEL(JOKHGFMKLHL.name, LOFOELMBDBM);
			}
			return true;
		}
		return false;
	}
}
