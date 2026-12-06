using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEGNOOLPMCP
{
	public uint JJDBINEHHEK;

	private AJKNCHEJGEA INAFIINNHDI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PBGOLHPDHPO;

	private LayoutElement FKJFDFELPMJ;

	private Text OMNLJNPKNFG;

	private Animator KNLOEPNJDIK;

	public void MHHAIOOLKFK()
	{
		INAFIINNHDI?.OFCHJEBIIKP();
		INAFIINNHDI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5202314211127145366L;
			/*Error near IL_000b: Read out of bounds.*/;
		});
	}

	public void PKBKGFGNFBL(uint JJDBINEHHEK)
	{
		this.JJDBINEHHEK = JJDBINEHHEK;
		OMNLJNPKNFG.text = JJDBINEHHEK.ToString();
		PBGOLHPDHPO.text = JJDBINEHHEK.ToString();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PBGOLHPDHPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvSelect");
		FKJFDFELPMJ = EBPOFLJGDIC.GMBACJEEACH<LayoutElement>("mLayoutElement_ChrSupportLvUpItem");
		OMNLJNPKNFG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvUnSelect");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public MEGNOOLPMCP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PNKHBCMAHLG(float PPOHPBNCOJC)
	{
		FKJFDFELPMJ.minWidth = PPOHPBNCOJC;
	}

	[CompilerGenerated]
	private void DPBMOMMFCAD(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5202314211127145366L;
		/*Error near IL_000b: Read out of bounds.*/;
	}

	public void DGGKOILCEBJ(float PPOHPBNCOJC)
	{
		CanvasGroup component = IIOABMACGMK.GetComponent<CanvasGroup>();
		if (component != null)
		{
			component.alpha = 0f;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JKDLKCHHEPE()
	{
		KNLOEPNJDIK.SetBool("Lock", value: false);
	}

	public float OIHEOPDMIIO()
	{
		return FKJFDFELPMJ.minWidth;
	}

	public void MHEEICBDOEE()
	{
		INAFIINNHDI?.OFCHJEBIIKP();
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void IJGHNMOIMIA()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5202314211127145366L;
		/*Error near IL_000b: Read out of bounds.*/;
	}
}
