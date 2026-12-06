using System;
using CommonFrameWork;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;

public class DEBDEJBLFDG
{
	private uint IGOGFNALFKJ;

	private bool KPCEJLCABCI;

	private bool ICIMEGEECII;

	private Camera LBIENJNLDJC;

	private GFSpineUI MFLMIMKKFHB;

	private SkeletonGraphic FFIFHBPPEAO;

	private GameObject AAFLPOEJELP;

	private Transform JMEKFDBFBDE;

	private RectTransform IPAJGAFJMOD;

	public string EFGBOBEHCGC = MFACDEPEBID.MOAPPNEMJEO;

	private bool IJBFBCOCHDN;

	private Vector2 JKFLDECMCDI;

	private bool KCHDPCNCPNN;

	private Vector2 KIKCOKJIDAA;

	private Material IJJDOOLJLGD;

	private bool ABMEODLLDJL;

	private Color FKJAFPOGMGA;

	public Action<DEBDEJBLFDG, PointerEventData> KCBJEEABHAM;

	public Action<DEBDEJBLFDG, PointerEventData> HOIFFIIGKMB;

	public Action<DEBDEJBLFDG, PointerEventData> HNHGEIBBBEJ;

	public uint KPNKJDAOFJN => IGOGFNALFKJ;

	public SkeletonGraphic JOCPKIGPJPO => FFIFHBPPEAO;

	public DEBDEJBLFDG(uint LIBHHKGMPDG, RectTransform NMMILDIJDLE = null)
	{
		IGOGFNALFKJ = LIBHHKGMPDG;
		JMEKFDBFBDE = NMMILDIJDLE;
		LBIENJNLDJC = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.Default);
		KPCEJLCABCI = false;
		IJJDOOLJLGD = new Material(Singleton<JIHMNDGPNMF>.Instance.AGKKAPCGEOD("UIEffect/UILight/UI_Shadow_Color"));
		ColorUtility.TryParseHtmlString("#6D6262", out FKJAFPOGMGA);
		ABDJHMBFMBN(NMBFAHLNFFF: false);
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
			return;
		}
		if (JMEKFDBFBDE == null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AAFLPOEJELP);
			Debug.LogError("加载" + LJOKKHADJFE + "失败,父节点不存在");
			return;
		}
		string text = LJHBCNFBMFE(IGOGFNALFKJ);
		if (!string.IsNullOrEmpty(text))
		{
			AAFLPOEJELP.transform.SetParent(JMEKFDBFBDE, worldPositionStays: false);
			IPAJGAFJMOD = AAFLPOEJELP.GetComponent<RectTransform>();
			IPAJGAFJMOD.SetAsLastSibling();
			FFIFHBPPEAO = AAFLPOEJELP.GetComponent<SkeletonGraphic>();
			MFLMIMKKFHB = AAFLPOEJELP.GetComponent<GFSpineUI>();
			MFLMIMKKFHB.PBEDHJLFBHF(text);
			MFLMIMKKFHB.GCOMOJDHOPL(IGFSpine.PPLAIOHHFIO.Left);
			MFLMIMKKFHB.DFGBMGNIAOB(NMBFAHLNFFF: true);
			MFLMIMKKFHB.DJIOLGHPPHJ = true;
			MFLMIMKKFHB.onBeginDrag = BONEDDNPILJ;
			MFLMIMKKFHB.onDrag = OnDrag;
			MFLMIMKKFHB.onEndDrag = DIHJNMIPNJM;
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
			if (EFGBOBEHCGC != "")
			{
				HKFFJMDINEM(EFGBOBEHCGC, ABIFNFEAIOP: true);
			}
			NIAAADIENAG();
		}
	}

	public void HKFFJMDINEM(string LNIBCLPDDKN, bool ABIFNFEAIOP)
	{
		if (!ICIMEGEECII || !KPCEJLCABCI)
		{
			return;
		}
		EFGBOBEHCGC = LNIBCLPDDKN;
		try
		{
			MFLMIMKKFHB.PADJHECFOCO(LNIBCLPDDKN, ABIFNFEAIOP);
		}
		catch (Exception)
		{
		}
	}

	private void OnDrag(PointerEventData BPNAMLNEDMJ)
	{
		HOIFFIIGKMB?.Invoke(this, BPNAMLNEDMJ);
	}

	public bool MMLKGEJFGGL()
	{
		if (KPCEJLCABCI)
		{
			return true;
		}
		Singleton<JIHMNDGPNMF>.Instance.IPCNIHDMMJP("Cat", KGNGHEFCHIO);
		return true;
	}

	public void PBEDHJLFBHF(uint PJMBHGEABBN)
	{
		if (ICIMEGEECII && KPCEJLCABCI)
		{
			IGOGFNALFKJ = PJMBHGEABBN;
			string oAJMKJOAHPO = LJHBCNFBMFE(IGOGFNALFKJ);
			MFLMIMKKFHB.PBEDHJLFBHF(oAJMKJOAHPO);
		}
	}

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		ICIMEGEECII = NMBFAHLNFFF;
		if (IPAJGAFJMOD != null)
		{
			IPAJGAFJMOD.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	public void ACCJPAIOENB(bool IADFHFNHAJJ)
	{
		ABMEODLLDJL = IADFHFNHAJJ;
		NIAAADIENAG();
	}

	public void BLKEKEBECPI()
	{
		Vector3 vector = Singleton<LMAIIFAKIDH>.Instance.DNAPMHGODMK();
		BKAIIPJBKLL(vector);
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

	private string LJHBCNFBMFE(uint LIBHHKGMPDG)
	{
		FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(LIBHHKGMPDG);
		if (dataById != null)
		{
			return dataById.MFEKAPNJEPA;
		}
		return string.Empty;
	}

	public void GCOIBHGFMOC()
	{
		IGOGFNALFKJ = 0u;
		KPCEJLCABCI = false;
		ICIMEGEECII = false;
		LBIENJNLDJC = null;
		if (MFLMIMKKFHB != null)
		{
			MFLMIMKKFHB.onBeginDrag = null;
			MFLMIMKKFHB.onDrag = null;
			MFLMIMKKFHB.onEndDrag = null;
		}
		FFIFHBPPEAO = null;
		if (AAFLPOEJELP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AAFLPOEJELP);
			AAFLPOEJELP = null;
		}
		JMEKFDBFBDE = null;
		IPAJGAFJMOD = null;
		EFGBOBEHCGC = "";
		KCBJEEABHAM = null;
		HOIFFIIGKMB = null;
		HNHGEIBBBEJ = null;
		JKFLDECMCDI = Vector2.zero;
		KIKCOKJIDAA = Vector2.zero;
		UnityEngine.Object.Destroy(IJJDOOLJLGD);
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
				MFLMIMKKFHB.PBEDHJLFBHF(LJHBCNFBMFE(IGOGFNALFKJ));
			}
		}
	}

	private void BONEDDNPILJ(PointerEventData BPNAMLNEDMJ)
	{
		KCBJEEABHAM?.Invoke(this, BPNAMLNEDMJ);
	}

	public void BKAIIPJBKLL(Vector2 HIBJHKBGELE)
	{
		if (!(IPAJGAFJMOD == null))
		{
			IPAJGAFJMOD.position = HIBJHKBGELE;
		}
	}

	private void DIHJNMIPNJM(PointerEventData BPNAMLNEDMJ)
	{
		HNHGEIBBBEJ?.Invoke(this, BPNAMLNEDMJ);
	}
}
