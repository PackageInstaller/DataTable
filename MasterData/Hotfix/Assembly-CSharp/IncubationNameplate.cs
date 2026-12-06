using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IncubationNameplate : MonoBehaviour
{
	protected Transform EANLGNOHIBE;

	protected CanvasGroup MKFKLGALEKF;

	private Text OJEAMNBLNJG;

	private Image CCHKLPOODEA;

	private Animator OKFLJFIDGIM;

	private bool PJNEOMIAOBP;

	private bool PIIBKCOIONI;

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		MKFKLGALEKF.alpha = NCAKKBGLALN;
	}

	public void Reset()
	{
		OKFLJFIDGIM.SetTrigger("FadeIn");
	}

	public void FANJFGBMDJN(Camera NKAPEHMHMDB, bool AMFOGCOALCN)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}
		/*Error near IL_001b: Invalid branch target*/;
	}

	public void FAGHHFMMNLH()
	{
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		EANLGNOHIBE = component.GMBACJEEACH<Transform>("mRoot");
		MKFKLGALEKF = GetComponent<CanvasGroup>();
		OJEAMNBLNJG = component.GMBACJEEACH<Text>("mText_Num");
		CCHKLPOODEA = component.GMBACJEEACH<Image>("mImg_Bar");
		OKFLJFIDGIM = component.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	public void JABFPDMNMGJ(int IMBDBDFDNLH)
	{
		OJEAMNBLNJG.text = IMBDBDFDNLH.ToString();
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH, bool GJNONNLBMBE = false)
	{
		if (JLDANEKNAAH != PJNEOMIAOBP)
		{
			PJNEOMIAOBP = JLDANEKNAAH;
			if (!JLDANEKNAAH)
			{
				MKFKLGALEKF.alpha = 0f;
				PJNEOMIAOBP = JLDANEKNAAH;
			}
			else
			{
				MKFKLGALEKF.alpha = 1f;
			}
		}
	}

	public void JIECJAGAGBC(float IMBDBDFDNLH)
	{
		CCHKLPOODEA.fillAmount = IMBDBDFDNLH;
	}

	public IncubationNameplate()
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

	public void FCJDEAAHIDN()
	{
		FPNPPHIPMGF(JLDANEKNAAH: true);
		OKFLJFIDGIM.SetTrigger("FadeOut");
	}

	private void Awake()
	{
		FAGHHFMMNLH();
	}

	public void CGANCIBEJML(bool JMIBAFKJDJF)
	{
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		transform.name = LOFOELMBDBM;
	}
}
