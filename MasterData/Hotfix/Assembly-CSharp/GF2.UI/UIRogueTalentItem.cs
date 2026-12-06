using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace GF2.UI;

public class UIRogueTalentItem : MonoBehaviour
{
	private const string CGOPBPLHCMB = "Switch";

	private Animator IOLNINABNNA;

	private Image KIAGIHBDFLH;

	private Button GKALHOKINIG;

	private RectTransform AGDFMIPGEHJ;

	private uint FFEKBIMOLKK;

	private Action<uint> JKEHPFJFLLO;

	private int IAOGLLPHLGP;

	private RectTransform ECKKFNNPDFE;

	public void FNOENKPNKHI(uint IHCHOJFOAAJ)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
		APGPALLHILI aPGPALLHILI = PBHNNFLPLEH.GMBACJEEACH().NJJMPIFMEFB(FFEKBIMOLKK);
		KIAGIHBDFLH.sprite = APCFNMEIDEM.DJPIJMGCPPB("Rogue/" + aPGPALLHILI.AEBKKCMDGII);
	}

	public void LPGHBBNLIFA(Action<uint> JJKNCOLEFOO)
	{
		ECKKFNNPDFE = GetComponent<RectTransform>();
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		if (component != null)
		{
			KIAGIHBDFLH = component.GMBACJEEACH<Image>("mImgIcon");
			IOLNINABNNA = component.GMBACJEEACH<Animator>("mAnimator");
			GKALHOKINIG = component.GMBACJEEACH<GFButton>("mBtn");
			AGDFMIPGEHJ = component.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
			GKALHOKINIG.onClick.AddListener(LFOBCGNGCPB);
		}
		JKEHPFJFLLO = JJKNCOLEFOO;
	}

	private void OnEnable()
	{
		if (!(IOLNINABNNA == null) && IOLNINABNNA.GetInteger("Switch") != IAOGLLPHLGP)
		{
			IOLNINABNNA.SetInteger("Switch", IAOGLLPHLGP);
		}
	}

	public void GCOIBHGFMOC()
	{
	}

	public void OBOONDNMPED(NodeTree.FEOOLECBNMD DCNCKLOKFJM)
	{
		AGDFMIPGEHJ.gameObject.SetActive(value: false);
		switch (DCNCKLOKFJM)
		{
		case NodeTree.FEOOLECBNMD.CostRequire:
			IAOGLLPHLGP = 1;
			break;
		case NodeTree.FEOOLECBNMD.Activatable:
			IAOGLLPHLGP = 1;
			AGDFMIPGEHJ.gameObject.SetActive(value: true);
			break;
		case NodeTree.FEOOLECBNMD.Activated:
			IAOGLLPHLGP = 3;
			break;
		default:
			IAOGLLPHLGP = 0;
			break;
		}
		IOLNINABNNA.SetInteger("Switch", IAOGLLPHLGP);
	}

	public void IKFEKJOELCN(Vector2Int OPADFCOKLIM)
	{
		ECKKFNNPDFE.localPosition = OPADFCOKLIM.DABFGEAIMIC();
	}

	private void LFOBCGNGCPB()
	{
		JKEHPFJFLLO?.Invoke(FFEKBIMOLKK);
	}

	public void LPPAJJGAGKC(NodeTree.FEOOLECBNMD DCNCKLOKFJM)
	{
		AGDFMIPGEHJ.gameObject.SetActive(value: false);
		switch (DCNCKLOKFJM)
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

	public void GHFBIPNAGJM(bool IMBDBDFDNLH)
	{
		GKALHOKINIG.interactable = IMBDBDFDNLH;
	}

	private void OnDisable()
	{
		if (!(IOLNINABNNA == null))
		{
			IAOGLLPHLGP = 0;
			IOLNINABNNA.SetInteger("Switch", IAOGLLPHLGP);
		}
	}

	public UIRogueTalentItem()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
