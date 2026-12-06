using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;

public class BLIIKKBHHBD
{
	private GameObject AFDEONDFALO;

	private GameObject NJPKFMBCKDO;

	private Animator FCEJDBCHKAI;

	private CanvasGroup GPHDOCNFEGF;

	private bool GNCHFNJNEJA;

	private Material FKJBMCEDDNL;

	private float CDEGFFEEFLB;

	[CompilerGenerated]
	private void EMKHBGHDDMB(object BPHHALPPCME)
	{
		ALKNKBKAPEE();
	}

	private void CIBDOFPFIHI(string MGECHKNIMJO)
	{
		FCEJDBCHKAI?.SetTrigger(MGECHKNIMJO);
	}

	private void KICEIFMDDDD()
	{
		float duration = 0.5f;
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
		DOTween.To(() => GPHDOCNFEGF.alpha, (float IMBDBDFDNLH) =>
		{
			GPHDOCNFEGF.alpha = IMBDBDFDNLH;
		}, 0f, duration).SetEase(Ease.Linear).OnStepComplete(() =>
		{
			GPHDOCNFEGF?.gameObject.SetActive(value: false);
		});
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.NickNamePanelV3);
	}

	public BLIIKKBHHBD()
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

	private void OBBJOINHMHN()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1373u, null);
	}

	private void BKEOFNILIEF()
	{
		NJPKFMBCKDO.transform.DOMove(new Vector3(-0.05f, 0.006f, 0.08f), 1f);
	}

	public void Start()
	{
		NJPKFMBCKDO.SetActive(value: true);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			KICEIFMDDDD();
		});
	}

	private void MBFINPFEJND()
	{
		Transform transform = NJPKFMBCKDO.transform.Find("NameRoot");
		GameObject gameObject = transform.Find("Name")?.gameObject;
		transform.gameObject.SetActive(value: true);
		TextMesh textMesh = gameObject?.GetComponent<TextMesh>();
		string name = Singleton<AccountNetCmdHandler>.Instance.GetName();
		textMesh.text = name;
		textMesh.color = new Color(156f / 255f, 200f / 255f, 206f / 255f, 1f);
		transform.localPosition = new Vector3(gameObject.GetComponent<Renderer>().bounds.size.x / 2f, 0f, 0f);
		Transform transform2 = NJPKFMBCKDO.transform.Find("BirthRoot");
		GameObject gameObject2 = transform2.Find("Birth")?.gameObject;
		transform2.gameObject.SetActive(value: true);
		TextMesh textMesh2 = gameObject2?.GetComponent<TextMesh>();
		uint num = Singleton<AccountNetCmdHandler>.Instance.IBNKKCGBOPB();
		uint num2 = num / 100;
		uint num3 = num - num2 * 100;
		textMesh2.text = ((num2 >= 10) ? num2.ToString() : $"0{num2}") + "." + ((num3 >= 10) ? num3.ToString() : $"0{num3}");
		textMesh2.color = new Color(156f / 255f, 200f / 255f, 206f / 255f, 1f);
		transform2.localPosition = new Vector3(gameObject2.GetComponent<Renderer>().bounds.size.x / 2f, 0f, 0f);
		FKJBMCEDDNL = gameObject.GetComponent<MeshRenderer>().sharedMaterial;
		ALKNKBKAPEE();
	}

	private void ALKNKBKAPEE()
	{
		if (GNCHFNJNEJA)
		{
			return;
		}
		CDEGFFEEFLB += Time.deltaTime * 1.9f;
		FKJBMCEDDNL?.SetFloat("_FadeThreshold", CDEGFFEEFLB);
		if (CDEGFFEEFLB < 2f)
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
			{
				ALKNKBKAPEE();
			});
		}
	}

	public void LPGHBBNLIFA()
	{
		MPOAKOBGLAA();
		GNIJKOPPPNH();
		GIKCKICIJHF();
	}

	public void GCOIBHGFMOC()
	{
		if ((bool)AFDEONDFALO)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AFDEONDFALO);
			AFDEONDFALO = null;
		}
		if ((bool)NJPKFMBCKDO)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NJPKFMBCKDO);
			NJPKFMBCKDO = null;
		}
		PHLHJPABECN();
		GNCHFNJNEJA = true;
	}

	[CompilerGenerated]
	private void NLBOLFEFAEJ()
	{
		GPHDOCNFEGF?.gameObject.SetActive(value: false);
	}

	private void GIKCKICIJHF()
	{
		string lJOKKHADJFE = "Assets/ConfigPrefab/Player/IDCard/IDCard.prefab";
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(lJOKKHADJFE, BNDKBDFOEFA);
	}

	[CompilerGenerated]
	private void LMEOENDJBDN(object BPHHALPPCME)
	{
		KICEIFMDDDD();
	}

	[CompilerGenerated]
	private void BLLPIAEFDCP(object BPHHALPPCME)
	{
		MBFINPFEJND();
	}

	[CompilerGenerated]
	private float MKCBDCKGCNC()
	{
		return GPHDOCNFEGF.alpha;
	}

	private void KFJEBAAEBOP()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.MBBOJKDDNPL(0f);
		Start();
	}

	private void PHLHJPABECN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1370u, CPFJCCFIANF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1371u, CKKEOHPAOHL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1372u, MGELKOEBEEA);
	}

	private void MGELKOEBEEA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CIBDOFPFIHI("Slc_Man");
	}

	private void GNIJKOPPPNH()
	{
		if (AFDEONDFALO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AFDEONDFALO);
		}
		AFDEONDFALO = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("NickName/NickNameCanvas.prefab");
		Transform transform = AFDEONDFALO.transform.Find("UICharacterCamera");
		transform.localPosition = new Vector3(-0.05f, 0.05f, 0.4f);
		transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		if (transform.GetComponent<StreamingController>() == null)
		{
			transform.gameObject.AddComponent<StreamingController>();
		}
		GPHDOCNFEGF = AFDEONDFALO.transform.Find("MaskCanvas/Mask").GetComponent<CanvasGroup>();
		GPHDOCNFEGF.alpha = 1f;
	}

	private void CPFJCCFIANF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CKAPHICAFCE cKAPHICAFCE = Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH();
		string mGECHKNIMJO = "Slc_ManSuc";
		if (cKAPHICAFCE == CKAPHICAFCE.Female)
		{
			mGECHKNIMJO = "Slc_WomanSuc";
		}
		CIBDOFPFIHI(mGECHKNIMJO);
		BKEOFNILIEF();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object BPHHALPPCME) =>
		{
			MBFINPFEJND();
		});
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(2f, OBBJOINHMHN);
		});
	}

	private void BNDKBDFOEFA(string LJOKKHADJFE, Object LJJCHPLFFIB, object LCHDHKPOFMB)
	{
		NJPKFMBCKDO = LJJCHPLFFIB as GameObject;
		Transform parent = AFDEONDFALO.transform.Find("CardRoot");
		NJPKFMBCKDO.transform.SetParent(parent);
		FCEJDBCHKAI = NJPKFMBCKDO.GetComponent<Animator>();
		NJPKFMBCKDO.SetActive(value: false);
		KFJEBAAEBOP();
	}

	[CompilerGenerated]
	private void GAAFOPFNNJN(float IMBDBDFDNLH)
	{
		GPHDOCNFEGF.alpha = IMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void EBBIKCLPNBD(object BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(2f, OBBJOINHMHN);
	}

	private void CKKEOHPAOHL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CIBDOFPFIHI("Slc_Woman");
	}

	private void MPOAKOBGLAA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1370u, CPFJCCFIANF);
		Singleton<MessageSystemEx>.Instance.AddListener(1371u, CKKEOHPAOHL);
		Singleton<MessageSystemEx>.Instance.AddListener(1372u, MGELKOEBEEA);
	}
}
