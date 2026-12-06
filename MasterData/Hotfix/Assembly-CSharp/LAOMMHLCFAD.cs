using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LAOMMHLCFAD
{
	[CompilerGenerated]
	private sealed class MKLFDBNDKJE
	{
		public Action callback;

		internal void LGDMDGOEGFB(GameObject o)
		{
			callback?.Invoke();
		}

		public MKLFDBNDKJE()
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

	private Transform HOODHEPCCMM;

	private LuaBindingNew JPMCONNBFOB;

	private Text DCLHIBHKHKB;

	private Button FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private Image GEJDEBKKECA;

	private Image NGKIBKOPKND;

	public int JGHOMMNALCB;

	public bool AMFNIIKCKLC;

	public bool CJDBGAAANPA;

	public bool KOCAECOMMGN;

	public Transform OHFHGEIBEFP => HOODHEPCCMM;

	public void NKKEJDKGIKJ(bool DOPNDNCHIAB)
	{
		FFMKONOGMHJ.interactable = DOPNDNCHIAB;
	}

	public void COCJLJIOFAD(bool LLADJKGLLGC)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(HCCCMKBBEIF, KOCAECOMMGN & LLADJKGLLGC);
		HNPDKPBBNJF.EJIOKCJNFOL(HCCCMKBBEIF.transform.parent.gameObject, KOCAECOMMGN & LLADJKGLLGC);
	}

	public void MJOIJDPOCHK(Image HOLIGFLIEDK, bool HAGLNLAFGNA)
	{
		Color color = HOLIGFLIEDK.color;
		int num = 0;
		if (HAGLNLAFGNA)
		{
			num = 1;
		}
		color.a = num;
		HOLIGFLIEDK.color = color;
	}

	public void BIPHEMFGAFD(GameObject NMMILDIJDLE, int JFDBEBMJNEE, Action JJKNCOLEFOO, Transform BPNAMLNEDMJ = null)
	{
		MKLFDBNDKJE CS_0024_003C_003E8__locals2 = new MKLFDBNDKJE();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		if ((bool)NMMILDIJDLE)
		{
			ScrollListChild component = NMMILDIJDLE.GetComponent<ScrollListChild>();
			Transform iIHMKDNGOAA = (BPNAMLNEDMJ ? BPNAMLNEDMJ : UnityEngine.Object.Instantiate(component.childItem, NMMILDIJDLE.transform));
			CABFAEFNFJI(iIHMKDNGOAA);
			JGHOMMNALCB = JFDBEBMJNEE;
			ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject o) =>
			{
				CS_0024_003C_003E8__locals2.callback?.Invoke();
			};
		}
	}

	public void PKBKGFGNFBL(ushort LLAAIHEOMDD)
	{
		AMFNIIKCKLC = JGHOMMNALCB <= LLAAIHEOMDD;
		CJDBGAAANPA = JGHOMMNALCB > LLAAIHEOMDD + 1;
		KOCAECOMMGN = JGHOMMNALCB == LLAAIHEOMDD + 1;
		MJOIJDPOCHK(NGKIBKOPKND, CJDBGAAANPA);
		MJOIJDPOCHK(GEJDEBKKECA, !CJDBGAAANPA);
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(170000 + JGHOMMNALCB);
	}

	public void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		JPMCONNBFOB = IIHMKDNGOAA.gameObject.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = JPMCONNBFOB.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = JPMCONNBFOB.GMBACJEEACH<Button>("mBtn_Root");
		HCCCMKBBEIF = JPMCONNBFOB.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		GEJDEBKKECA = JPMCONNBFOB.GMBACJEEACH<Image>("mImg_Line");
		NGKIBKOPKND = JPMCONNBFOB.GMBACJEEACH<Image>("mImg_Locked");
	}

	public LAOMMHLCFAD()
	{
		JGHOMMNALCB = 0;
		AMFNIIKCKLC = false;
		CJDBGAAANPA = false;
		KOCAECOMMGN = false;
	}
}
