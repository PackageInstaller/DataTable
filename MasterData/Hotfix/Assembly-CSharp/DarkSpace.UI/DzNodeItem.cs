using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

namespace DarkSpace.UI;

public class DzNodeItem : MonoBehaviour
{
	private const string CGOPBPLHCMB = "Switch";

	private Animator IOLNINABNNA;

	private Image KIAGIHBDFLH;

	private GFButton GKALHOKINIG;

	private RectTransform HJIHOFIPEFG;

	private uint FFEKBIMOLKK;

	private Action<uint> JKEHPFJFLLO;

	private bool PBAOIGLGPJG;

	private bool JNBBMKAMGOP;

	private int IAOGLLPHLGP;

	private void OnDisable()
	{
		if (!(IOLNINABNNA == null))
		{
			IAOGLLPHLGP = 0;
			IOLNINABNNA.SetInteger("Switch", IAOGLLPHLGP);
		}
	}

	public DzNodeItem()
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

	public void LPPAJJGAGKC(NodeTree.FEOOLECBNMD DCNCKLOKFJM)
	{
		switch (DCNCKLOKFJM)
		{
		case NodeTree.FEOOLECBNMD.CostRequire:
			IAOGLLPHLGP = 2;
			break;
		case NodeTree.FEOOLECBNMD.Activatable:
			if (PBAOIGLGPJG)
			{
				IAOGLLPHLGP = 2;
			}
			else
			{
				IAOGLLPHLGP = 3;
			}
			break;
		case NodeTree.FEOOLECBNMD.Activated:
			IAOGLLPHLGP = 5;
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

	public void GCOIBHGFMOC()
	{
	}

	public void OBOONDNMPED(NodeTree.FEOOLECBNMD DCNCKLOKFJM)
	{
		switch (DCNCKLOKFJM)
		{
		case NodeTree.FEOOLECBNMD.CostRequire:
			IAOGLLPHLGP = 1;
			break;
		case NodeTree.FEOOLECBNMD.Activatable:
			IAOGLLPHLGP = 3;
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

	public void LPGHBBNLIFA(Action<uint> JJKNCOLEFOO, bool OOFNKNIGGKG)
	{
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		if (component != null)
		{
			KIAGIHBDFLH = component.GMBACJEEACH<Image>("mImgIcon");
			IOLNINABNNA = component.GMBACJEEACH<Animator>("mAnimator");
			GKALHOKINIG = component.GMBACJEEACH<GFButton>("mBtn");
			HJIHOFIPEFG = component.GMBACJEEACH<RectTransform>("mTrans_Unusable");
			GKALHOKINIG.onClick.AddListener(LFOBCGNGCPB);
		}
		JKEHPFJFLLO = JJKNCOLEFOO;
		PBAOIGLGPJG = OOFNKNIGGKG;
	}

	public void GHFBIPNAGJM(bool IMBDBDFDNLH)
	{
		GKALHOKINIG.interactable = IMBDBDFDNLH;
	}

	private void OnEnable()
	{
		if (!(IOLNINABNNA == null) && IOLNINABNNA.GetInteger("Switch") != IAOGLLPHLGP)
		{
			IOLNINABNNA.SetInteger("Switch", IAOGLLPHLGP);
		}
	}

	public void FNOENKPNKHI(uint IHCHOJFOAAJ)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
		BNAJOHABKEA dataById = LKPKEOCIFAI.BDHPLKNKBMB.GetDataById(IHCHOJFOAAJ);
		KIAGIHBDFLH.sprite = APCFNMEIDEM.DJPIJMGCPPB("DarkzoneExplore/" + dataById.HJANMMINPGN);
		JNBBMKAMGOP = dataById.PJLOEAEJMFH == 1;
	}

	public void JMJEHEBOOJI(bool IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH)
		{
			HJIHOFIPEFG?.gameObject.SetActive(!JNBBMKAMGOP);
		}
		else
		{
			HJIHOFIPEFG?.gameObject.SetActive(value: false);
		}
	}
}
