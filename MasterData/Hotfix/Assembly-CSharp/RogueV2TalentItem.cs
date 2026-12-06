using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class RogueV2TalentItem : MonoBehaviour
{
	private const string CGOPBPLHCMB = "Switch";

	private RectTransform ECKKFNNPDFE;

	private ScrollListChild PBAAFPHBJAC;

	private ScrollListChild LCMPOPJEPJJ;

	private Animator IOLNINABNNA;

	private Image KIAGIHBDFLH;

	private Button GKALHOKINIG;

	private RectTransform AGDFMIPGEHJ;

	private Action<uint> JKEHPFJFLLO;

	private uint FFEKBIMOLKK;

	private int IAOGLLPHLGP = -1;

	private NodeTree.FEOOLECBNMD AGJGCDIDOIH;

	public void GCOIBHGFMOC()
	{
	}

	public void LPPAJJGAGKC(NodeTree.FEOOLECBNMD DCNCKLOKFJM)
	{
		AGDFMIPGEHJ.gameObject.SetActive(value: false);
		AGJGCDIDOIH = DCNCKLOKFJM;
		switch (AGJGCDIDOIH)
		{
		case NodeTree.FEOOLECBNMD.CostRequire:
			IAOGLLPHLGP = 2;
			break;
		case NodeTree.FEOOLECBNMD.Activatable:
			IAOGLLPHLGP = 2;
			AGDFMIPGEHJ.gameObject.SetActive(value: true);
			break;
		case NodeTree.FEOOLECBNMD.Activated:
			IAOGLLPHLGP = 4;
			break;
		default:
			IAOGLLPHLGP = 0;
			break;
		}
		IOLNINABNNA.SetInteger("Switch", IAOGLLPHLGP);
	}

	private void LFOBCGNGCPB()
	{
		JKEHPFJFLLO?.Invoke(FFEKBIMOLKK);
	}

	private void OnEnable()
	{
		if (!(IOLNINABNNA == null) && IOLNINABNNA.GetInteger("Switch") != IAOGLLPHLGP)
		{
			IOLNINABNNA.SetInteger("Switch", IAOGLLPHLGP);
		}
	}

	public void OBOONDNMPED(NodeTree.FEOOLECBNMD DCNCKLOKFJM)
	{
		if (AGJGCDIDOIH != DCNCKLOKFJM)
		{
			AGJGCDIDOIH = DCNCKLOKFJM;
			AGDFMIPGEHJ.gameObject.SetActive(value: false);
			int num = 0;
			switch (DCNCKLOKFJM)
			{
			case NodeTree.FEOOLECBNMD.CostRequire:
				num = 1;
				break;
			case NodeTree.FEOOLECBNMD.Activatable:
				num = 1;
				AGDFMIPGEHJ.gameObject.SetActive(value: true);
				break;
			case NodeTree.FEOOLECBNMD.Activated:
				num = 3;
				break;
			default:
				num = 0;
				break;
			}
			if (IAOGLLPHLGP != num)
			{
				IAOGLLPHLGP = num;
				IOLNINABNNA.SetInteger("Switch", IAOGLLPHLGP);
			}
		}
	}

	public void GHFBIPNAGJM(bool IMBDBDFDNLH)
	{
		GKALHOKINIG.interactable = IMBDBDFDNLH;
	}

	public void FNOENKPNKHI(uint IHCHOJFOAAJ)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
		OBOENNOBDPO oBOENNOBDPO = IKNJDCOHGPN.GMBACJEEACH().CEFEFBPFNEF.NJJMPIFMEFB(FFEKBIMOLKK);
		PBAAFPHBJAC.PNIJEOPHBEE();
		LCMPOPJEPJJ.PNIJEOPHBEE();
		if (oBOENNOBDPO.PAPJDGEPNMB == 1)
		{
			PBAAFPHBJAC.gameObject.SetActive(value: true);
			LCMPOPJEPJJ.gameObject.SetActive(value: false);
			CABFAEFNFJI(PBAAFPHBJAC.JBJILGPFMHJ());
		}
		else
		{
			PBAAFPHBJAC.gameObject.SetActive(value: false);
			LCMPOPJEPJJ.gameObject.SetActive(value: true);
			CABFAEFNFJI(LCMPOPJEPJJ.JBJILGPFMHJ());
		}
		KIAGIHBDFLH.sprite = APCFNMEIDEM.INFDKHBCLGO(oBOENNOBDPO.AEBKKCMDGII);
	}

	public void LPGHBBNLIFA(Action<uint> JJKNCOLEFOO)
	{
		ECKKFNNPDFE = GetComponent<RectTransform>();
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		PBAAFPHBJAC = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Normal");
		LCMPOPJEPJJ = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Core");
		JKEHPFJFLLO = JJKNCOLEFOO;
	}

	private void OnDisable()
	{
		if (!(IOLNINABNNA == null))
		{
			IAOGLLPHLGP = 0;
			IOLNINABNNA.SetInteger("Switch", IAOGLLPHLGP);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KIAGIHBDFLH = component.GMBACJEEACH<Image>("mImgIcon");
		IOLNINABNNA = component.GMBACJEEACH<Animator>("mAnimator");
		GKALHOKINIG = component.GMBACJEEACH<GFButton>("mBtn");
		AGDFMIPGEHJ = component.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		GKALHOKINIG.onClick.AddListener(LFOBCGNGCPB);
	}

	public void IKFEKJOELCN(Vector2Int OPADFCOKLIM)
	{
		ECKKFNNPDFE.localPosition = OPADFCOKLIM.DABFGEAIMIC();
	}
}
