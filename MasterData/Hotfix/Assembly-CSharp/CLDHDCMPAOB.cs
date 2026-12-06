using System;
using CommonFrameWork;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;

public class CLDHDCMPAOB
{
	private uint HHHNNEICEBF;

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

	public Action<CLDHDCMPAOB, PointerEventData> KCBJEEABHAM;

	public Action<CLDHDCMPAOB, PointerEventData> HOIFFIIGKMB;

	public Action<CLDHDCMPAOB, PointerEventData> HNHGEIBBBEJ;

	public uint OFKBCACJHNA => HHHNNEICEBF;

	public SkeletonGraphic JOCPKIGPJPO => FFIFHBPPEAO;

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

	public void GCOIBHGFMOC()
	{
		HHHNNEICEBF = 0u;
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

	public void ACCJPAIOENB(bool IADFHFNHAJJ)
	{
		ABMEODLLDJL = IADFHFNHAJJ;
		NIAAADIENAG();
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
		FNMBMMLEPIP fNMBMMLEPIP = LJHBCNFBMFE(HHHNNEICEBF);
		if (!string.IsNullOrEmpty(fNMBMMLEPIP.MFEKAPNJEPA))
		{
			AAFLPOEJELP.transform.SetParent(JMEKFDBFBDE, worldPositionStays: false);
			IPAJGAFJMOD = AAFLPOEJELP.GetComponent<RectTransform>();
			IPAJGAFJMOD.SetAsLastSibling();
			FFIFHBPPEAO = AAFLPOEJELP.GetComponent<SkeletonGraphic>();
			FFIFHBPPEAO.enabled = true;
			MFLMIMKKFHB = AAFLPOEJELP.GetComponent<GFSpineUI>();
			MFLMIMKKFHB.PBEDHJLFBHF(fNMBMMLEPIP.MFEKAPNJEPA);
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

	private void DIHJNMIPNJM(PointerEventData BPNAMLNEDMJ)
	{
		HNHGEIBBBEJ?.Invoke(this, BPNAMLNEDMJ);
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
				MFLMIMKKFHB.PBEDHJLFBHF(LJHBCNFBMFE(HHHNNEICEBF).MFEKAPNJEPA);
			}
		}
	}

	public void BKAIIPJBKLL(Vector2 HIBJHKBGELE)
	{
		if (!(IPAJGAFJMOD == null))
		{
			IPAJGAFJMOD.position = HIBJHKBGELE;
		}
	}

	private FNMBMMLEPIP LJHBCNFBMFE(uint GJJFOJNMLJH)
	{
		FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(GJJFOJNMLJH);
		if (dataById != null)
		{
			return dataById;
		}
		return null;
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

	public bool MMLKGEJFGGL()
	{
		if (KPCEJLCABCI)
		{
			return true;
		}
		FNMBMMLEPIP fNMBMMLEPIP = LJHBCNFBMFE(HHHNNEICEBF);
		if (fNMBMMLEPIP == null)
		{
			return false;
		}
		string text = fNMBMMLEPIP.MFEKAPNJEPA;
		bool flag = !fNMBMMLEPIP.FDHHNNCEOME;
		switch (fNMBMMLEPIP.NMNNDHHFFIC)
		{
		case 3u:
			if (flag)
			{
				if (text.EndsWith("_M"))
				{
					Singleton<JIHMNDGPNMF>.Instance.IPCNIHDMMJP("customer_M", KGNGHEFCHIO);
				}
				else if (text.EndsWith("_F"))
				{
					Singleton<JIHMNDGPNMF>.Instance.IPCNIHDMMJP("customer_F", KGNGHEFCHIO);
				}
			}
			else
			{
				Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(text, KGNGHEFCHIO);
			}
			break;
		case 4u:
		case 5u:
			text = fNMBMMLEPIP.MFEKAPNJEPA;
			Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(text, KGNGHEFCHIO);
			break;
		}
		return true;
	}

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		ICIMEGEECII = NMBFAHLNFFF;
		if (IPAJGAFJMOD != null)
		{
			IPAJGAFJMOD.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	private void OnDrag(PointerEventData BPNAMLNEDMJ)
	{
		HOIFFIIGKMB?.Invoke(this, BPNAMLNEDMJ);
	}

	public void BLKEKEBECPI()
	{
		Vector3 vector = Singleton<LMAIIFAKIDH>.Instance.DNAPMHGODMK();
		BKAIIPJBKLL(vector);
	}

	public void PBEDHJLFBHF(uint PEFADPLBLEE)
	{
		if (ICIMEGEECII && KPCEJLCABCI)
		{
			HHHNNEICEBF = PEFADPLBLEE;
			FNMBMMLEPIP fNMBMMLEPIP = LJHBCNFBMFE(PEFADPLBLEE);
			MFLMIMKKFHB.PBEDHJLFBHF(fNMBMMLEPIP.MFEKAPNJEPA);
		}
	}

	private void BONEDDNPILJ(PointerEventData BPNAMLNEDMJ)
	{
		KCBJEEABHAM?.Invoke(this, BPNAMLNEDMJ);
	}

	public CLDHDCMPAOB(uint GJJFOJNMLJH, RectTransform NMMILDIJDLE = null)
	{
		HHHNNEICEBF = GJJFOJNMLJH;
		JMEKFDBFBDE = NMMILDIJDLE;
		LBIENJNLDJC = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.Default);
		KPCEJLCABCI = false;
		IJJDOOLJLGD = new Material(Singleton<JIHMNDGPNMF>.Instance.AGKKAPCGEOD("UIEffect/UILight/UI_Shadow_Color"));
		ColorUtility.TryParseHtmlString("#6D6262", out FKJAFPOGMGA);
		ABDJHMBFMBN(NMBFAHLNFFF: false);
	}
}
