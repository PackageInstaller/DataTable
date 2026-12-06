using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CombatTimeCountDownItem : MonoBehaviour
{
	protected CanvasGroup MKFKLGALEKF;

	private Text AGJPLNGDACD;

	private Image PEGODDADFAO;

	private Image MAGHBPFGFOD;

	private Animator EOBHELMIIEL;

	private bool PJNEOMIAOBP;

	public void Reset()
	{
		EOBHELMIIEL.SetTrigger("FadeIn");
	}

	private void Awake()
	{
		FAGHHFMMNLH();
	}

	public void FAGHHFMMNLH()
	{
		LuaBindingNew component = GetComponent<LuaBindingNew>();
		MKFKLGALEKF = GetComponent<CanvasGroup>();
		AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
		PEGODDADFAO = component.GMBACJEEACH<Image>("mImgBar");
		MAGHBPFGFOD = component.GMBACJEEACH<Image>("mImgBorder");
		EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimatorSelf");
	}

	public void FCJDEAAHIDN()
	{
		FPNPPHIPMGF(JLDANEKNAAH: true);
		EOBHELMIIEL.SetTrigger("FadeOut");
	}

	public CombatTimeCountDownItem()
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

	public void FANJFGBMDJN(Camera NKAPEHMHMDB, bool AMFOGCOALCN)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0x24*/;
		}
		/*Error near IL_001b: Invalid branch target*/;
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		transform.name = LOFOELMBDBM;
	}

	public void AJFGHIAABOI(StageSide ECPLMNIMDGH)
	{
		string text = JCDJGMKHCPD.AKKLJJFFNLF(ECPLMNIMDGH);
		ColorUtility.TryParseHtmlString("#" + text, out var color);
		MAGHBPFGFOD.color = color;
		color.a = PEGODDADFAO.color.a;
		PEGODDADFAO.color = color;
	}

	public void FPNPPHIPMGF(bool JLDANEKNAAH)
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

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		MKFKLGALEKF.alpha = NCAKKBGLALN;
	}

	public void JABFPDMNMGJ(int IMBDBDFDNLH)
	{
		AGJPLNGDACD.text = IMBDBDFDNLH.ToString();
	}
}
