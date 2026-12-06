using System;
using CommonFrameWork;
using Spine.Unity;
using UnityEngine;

public class FLBEMHJFCPP
{
	private bool KPCEJLCABCI;

	private bool ICIMEGEECII = true;

	private Camera LBIENJNLDJC;

	private GFSpineUI MFLMIMKKFHB;

	private SkeletonGraphic FFIFHBPPEAO;

	private GameObject AAFLPOEJELP;

	private Transform JMEKFDBFBDE;

	private RectTransform IPAJGAFJMOD;

	private bool LIHBOBOLJFO;

	public string EFGBOBEHCGC = "Idle";

	private string JBBKGMEKLMK;

	public bool KHKHBBFHONO;

	private bool IJBFBCOCHDN;

	private Vector2 JKFLDECMCDI;

	private bool KCHDPCNCPNN;

	private Vector2 KIKCOKJIDAA;

	private Material IJJDOOLJLGD;

	private bool ABMEODLLDJL;

	private Color FKJAFPOGMGA;

	public SkeletonGraphic JOCPKIGPJPO => FFIFHBPPEAO;

	public string JOIKMLLLAEF => JBBKGMEKLMK;

	public void ACCJPAIOENB(bool IADFHFNHAJJ)
	{
		ABMEODLLDJL = IADFHFNHAJJ;
		NIAAADIENAG();
	}

	public void BKAIIPJBKLL(Vector2 HIBJHKBGELE)
	{
		if (!(IPAJGAFJMOD == null))
		{
			IPAJGAFJMOD.position = HIBJHKBGELE;
		}
	}

	private void NIAAADIENAG()
	{
		if (KPCEJLCABCI)
		{
			if (ABMEODLLDJL)
			{
				FFIFHBPPEAO.material = IJJDOOLJLGD;
				FFIFHBPPEAO.color = FKJAFPOGMGA;
			}
			else
			{
				FFIFHBPPEAO.material = null;
				FFIFHBPPEAO.color = Color.white;
				MFLMIMKKFHB.PBEDHJLFBHF(JBBKGMEKLMK);
			}
		}
	}

	public void HKFFJMDINEM(int MAPPOCOBJGK, string LNIBCLPDDKN, bool ABIFNFEAIOP)
	{
		if (!ICIMEGEECII || !KPCEJLCABCI)
		{
			return;
		}
		EFGBOBEHCGC = LNIBCLPDDKN;
		try
		{
			MFLMIMKKFHB.PADJHECFOCO(MAPPOCOBJGK, LNIBCLPDDKN, ABIFNFEAIOP);
		}
		catch (Exception)
		{
		}
	}

	public void FMGNAOLGJJO(Vector2 KFLDKEJAGNM)
	{
		if (IPAJGAFJMOD == null)
		{
			KIKCOKJIDAA = KFLDKEJAGNM;
			KCHDPCNCPNN = true;
		}
		else
		{
			IPAJGAFJMOD.anchoredPosition = KFLDKEJAGNM;
		}
	}

	public bool MMLKGEJFGGL()
	{
		if (KPCEJLCABCI)
		{
			return true;
		}
		string jBBKGMEKLMK = JBBKGMEKLMK;
		Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(jBBKGMEKLMK, KGNGHEFCHIO);
		return true;
	}

	public FLBEMHJFCPP(string KABMNOLANPI, string MAMBHNAGHMB, RectTransform NMMILDIJDLE = null, bool EJOBNIPELGF = false, bool ODIGMIPIFMG = true)
	{
		JBBKGMEKLMK = KABMNOLANPI;
		JMEKFDBFBDE = NMMILDIJDLE;
		EFGBOBEHCGC = MAMBHNAGHMB;
		LBIENJNLDJC = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.Default);
		KPCEJLCABCI = false;
		LIHBOBOLJFO = EJOBNIPELGF;
		IJJDOOLJLGD = new Material(Singleton<JIHMNDGPNMF>.Instance.AGKKAPCGEOD("UIEffect/UILight/UI_Shadow_Color"));
		KHKHBBFHONO = ODIGMIPIFMG;
		ColorUtility.TryParseHtmlString("#6D6262", out FKJAFPOGMGA);
		ABDJHMBFMBN(NMBFAHLNFFF: true);
	}

	private void KGNGHEFCHIO(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ == null)
		{
			Debug.LogError("加载" + LJOKKHADJFE + "失败");
			return;
		}
		AAFLPOEJELP = BPNAMLNEDMJ as GameObject;
		if (AAFLPOEJELP == null)
		{
			Debug.LogError("加载" + LJOKKHADJFE + "失败");
		}
		else if (JMEKFDBFBDE == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AAFLPOEJELP);
			Debug.LogError("加载" + LJOKKHADJFE + "失败,父节点不存在");
		}
		else
		{
			if (string.IsNullOrEmpty(JBBKGMEKLMK))
			{
				return;
			}
			AAFLPOEJELP.transform.SetParent(JMEKFDBFBDE, worldPositionStays: false);
			IPAJGAFJMOD = AAFLPOEJELP.GetComponent<RectTransform>();
			IPAJGAFJMOD.SetAsLastSibling();
			FFIFHBPPEAO = AAFLPOEJELP.GetComponent<SkeletonGraphic>();
			FFIFHBPPEAO.enabled = true;
			MFLMIMKKFHB = AAFLPOEJELP.GetComponent<GFSpineUI>();
			MFLMIMKKFHB.PBEDHJLFBHF(JBBKGMEKLMK);
			MFLMIMKKFHB.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Right);
			MFLMIMKKFHB.DFGBMGNIAOB(KHKHBBFHONO);
			MFLMIMKKFHB.DJIOLGHPPHJ = true;
			if (IJBFBCOCHDN)
			{
				BKAIIPJBKLL(JKFLDECMCDI);
				IJBFBCOCHDN = false;
			}
			if (KCHDPCNCPNN)
			{
				FMGNAOLGJJO(KIKCOKJIDAA);
				KCHDPCNCPNN = false;
			}
			ABDJHMBFMBN(ICIMEGEECII);
			KPCEJLCABCI = true;
			if (LIHBOBOLJFO)
			{
				if (EFGBOBEHCGC != "")
				{
					MFLMIMKKFHB.PADJHECFOCO(1, EFGBOBEHCGC, EIJJJNEBLLN: true);
				}
				if (MFLMIMKKFHB.LDLIOMMPMLA("idle") != null)
				{
					HKFFJMDINEM(0, "idle", ABIFNFEAIOP: true);
				}
				else
				{
					HKFFJMDINEM(0, "wait", ABIFNFEAIOP: true);
				}
			}
			else if (EFGBOBEHCGC != "")
			{
				HKFFJMDINEM(0, EFGBOBEHCGC, ABIFNFEAIOP: true);
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		KPCEJLCABCI = false;
		ICIMEGEECII = false;
		LBIENJNLDJC = null;
		FFIFHBPPEAO = null;
		if (AAFLPOEJELP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AAFLPOEJELP);
			AAFLPOEJELP = null;
		}
		JMEKFDBFBDE = null;
		IPAJGAFJMOD = null;
		EFGBOBEHCGC = "";
		JKFLDECMCDI = Vector2.zero;
		KIKCOKJIDAA = Vector2.zero;
		UnityEngine.Object.Destroy(IJJDOOLJLGD);
	}

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		ICIMEGEECII = NMBFAHLNFFF;
		if (IPAJGAFJMOD != null)
		{
			IPAJGAFJMOD.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	public void CDGBJPIFIIN(Transform NMMILDIJDLE)
	{
		if (!(NMMILDIJDLE == null))
		{
			JMEKFDBFBDE = NMMILDIJDLE;
			if (!(IPAJGAFJMOD == null))
			{
				IPAJGAFJMOD.SetParent(NMMILDIJDLE, worldPositionStays: false);
				IPAJGAFJMOD.anchoredPosition = Vector2.zero;
			}
		}
	}

	public void PBEDHJLFBHF()
	{
		if (ICIMEGEECII && KPCEJLCABCI)
		{
			MFLMIMKKFHB.PBEDHJLFBHF(JBBKGMEKLMK);
		}
	}
}
