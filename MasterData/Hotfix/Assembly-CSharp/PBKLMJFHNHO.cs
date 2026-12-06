using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class PBKLMJFHNHO
{
	private static readonly string ALJILIAMCJM = "CommanderInfoCardItem.prefab";

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	public static int POOBFLGNCPM = 5;

	private readonly Transform IIHMKDNGOAA;

	private readonly Dictionary<uint, AIJPLFMPJCI> HKENGIGEICB = new Dictionary<uint, AIJPLFMPJCI>();

	private readonly List<uint> BJEPOCLBJLL = new List<uint>();

	private readonly Dictionary<string, uint> LPHCCDOJIHL = new Dictionary<string, uint>();

	private uint OMEFEKJMIHO;

	private uint FMNCDOFANMD;

	private uint KICBAOAFELD = JEPOOGBMJDN.OCGFEFHBPFH;

	private bool AFOLELIKMCF;

	private void IDIOFKHEBOL(string LJOKKHADJFE, Object PLDNADKNAIA, object LCHDHKPOFMB)
	{
		if (!LPHCCDOJIHL.TryGetValue(LJOKKHADJFE, out var value))
		{
			if (PLDNADKNAIA is GameObject bJNGHCLFJAL)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(bJNGHCLFJAL);
			}
			return;
		}
		LPHCCDOJIHL.Remove(LJOKKHADJFE);
		if (!(PLDNADKNAIA is GameObject gameObject))
		{
			Debug.LogError($"[UICommanderPlayerCardBackgroundTheme] 主题资源加载失败: themeId={value}, path={LJOKKHADJFE}");
			if (value == FMNCDOFANMD)
			{
				FMNCDOFANMD = OMEFEKJMIHO;
			}
			return;
		}
		if (AFOLELIKMCF)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			return;
		}
		if (gameObject.transform.parent != IIHMKDNGOAA)
		{
			gameObject.transform.SetParent(IIHMKDNGOAA, worldPositionStays: false);
		}
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		HGCEBOIIFHP();
		AIJPLFMPJCI value2 = new AIJPLFMPJCI(gameObject.transform);
		HKENGIGEICB.set_Item(value, value2);
		AEEPDDGIMAK(value);
		if (value == FMNCDOFANMD)
		{
			EBBFEKPMODD(value);
		}
	}

	public void HBHNKIMMHJF(uint IACBOPKHPAB)
	{
		if (!AFOLELIKMCF)
		{
			KICBAOAFELD = IACBOPKHPAB;
			if (OMEFEKJMIHO != 0 && HKENGIGEICB.TryGetValue(OMEFEKJMIHO, out var value))
			{
				value.HBHNKIMMHJF(IACBOPKHPAB);
			}
		}
	}

	private void EBBFEKPMODD(uint LCHBIFICKIB)
	{
		if (HKENGIGEICB.TryGetValue(LCHBIFICKIB, out var value))
		{
			GameObject gameObject = value.IIOABMACGMK.gameObject;
			if (OMEFEKJMIHO != 0 && OMEFEKJMIHO != LCHBIFICKIB && HKENGIGEICB.TryGetValue(OMEFEKJMIHO, out var value2))
			{
				value2.IIOABMACGMK.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			OMEFEKJMIHO = LCHBIFICKIB;
			AEEPDDGIMAK(LCHBIFICKIB);
			value.HBHNKIMMHJF(KICBAOAFELD);
		}
	}

	private void AEEPDDGIMAK(uint LCHBIFICKIB)
	{
		BJEPOCLBJLL.Remove(LCHBIFICKIB);
		BJEPOCLBJLL.Add(LCHBIFICKIB);
	}

	public void AKPGFBCHOBE()
	{
		if (HKENGIGEICB.TryGetValue(OMEFEKJMIHO, out var value))
		{
			Animator component = value.IIOABMACGMK.GetComponent<Animator>();
			if (component != null)
			{
				component.SetTrigger(JFDGPGHLCKL);
			}
		}
	}

	public void CCCEDIBMMAM()
	{
		if (HKENGIGEICB.TryGetValue(OMEFEKJMIHO, out var value))
		{
			Animator component = value.IIOABMACGMK.GetComponent<Animator>();
			if (component != null)
			{
				component.SetTrigger(EKPALGJNNIE);
			}
		}
	}

	public void PKMBMEGGPAJ(uint LCHBIFICKIB)
	{
		if (AFOLELIKMCF || LCHBIFICKIB == FMNCDOFANMD)
		{
			return;
		}
		IKHLLNMKHGP dataById = LKPKEOCIFAI.CENANFMKJCH.GetDataById(LCHBIFICKIB);
		if (dataById == null)
		{
			return;
		}
		FMNCDOFANMD = LCHBIFICKIB;
		if (HKENGIGEICB.TryGetValue(LCHBIFICKIB, out var _))
		{
			EBBFEKPMODD(LCHBIFICKIB);
			return;
		}
		string text = string.Format("{0}{1}/{2}", "Assets/_UI/CommanderInfo/CardTheme/", dataById.DHFDLIIJLKP, ALJILIAMCJM);
		if (!LPHCCDOJIHL.ContainsKey(text))
		{
			LPHCCDOJIHL.set_Item(text, LCHBIFICKIB);
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(text, IDIOFKHEBOL, null, IIHMKDNGOAA);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<uint, AIJPLFMPJCI> item in HKENGIGEICB)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.IIOABMACGMK.gameObject);
		}
		HKENGIGEICB.Clear();
		BJEPOCLBJLL.Clear();
		LPHCCDOJIHL.Clear();
		OMEFEKJMIHO = 0u;
		FMNCDOFANMD = 0u;
		KICBAOAFELD = JEPOOGBMJDN.OCGFEFHBPFH;
		AFOLELIKMCF = true;
	}

	private void HGCEBOIIFHP()
	{
		int num = Mathf.Max(1, POOBFLGNCPM);
		while (HKENGIGEICB.Count >= num && BJEPOCLBJLL.Count > 0)
		{
			uint key = BJEPOCLBJLL.get_Item(0);
			BJEPOCLBJLL.RemoveAt(0);
			if (HKENGIGEICB.TryGetValue(key, out var value))
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value.IIOABMACGMK.gameObject);
			}
			HKENGIGEICB.Remove(key);
		}
	}

	public PBKLMJFHNHO(Transform IIHMKDNGOAA)
	{
		this.IIHMKDNGOAA = IIHMKDNGOAA;
	}
}
