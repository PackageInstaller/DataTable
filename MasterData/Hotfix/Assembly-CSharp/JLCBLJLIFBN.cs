using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class JLCBLJLIFBN : DBNIBECPPNB
{
	private float PDKKNHPGPGE = 1f;

	private float IKALFBEIPAJ = 2.2f;

	private Animator PGNPNGPIKJE;

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "DarkzoneMode/DarkzoneModeQusetCompleteDialog.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		PGNPNGPIKJE = HKHNLOMKDMN.transform.Find("Root")?.GetComponent<Animator>();
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
	}

	protected void PAJNMFIIMOE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA6*/;
	}

	public override void BCHALHMDDGC()
	{
		((JCEKFPCPCPG)(JHCEICKGPPH = new JCEKFPCPCPG(HKHNLOMKDMN))).ACFOOOIEFCO.text = JPCDKDEOKMG.ENMNKBIPHDM;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(IKALFBEIPAJ, (object BPHHALPPCME) =>
		{
			PGNPNGPIKJE.ResetTrigger("FadeOut");
			PGNPNGPIKJE.SetTrigger("FadeOut");
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PDKKNHPGPGE, (object PPOHPBNCOJC) =>
			{
				PAJNMFIIMOE();
			});
		});
	}

	public override void MHEEICBDOEE()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	public JLCBLJLIFBN(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	[CompilerGenerated]
	private void MOADJBIPKLB(object BPHHALPPCME)
	{
		PGNPNGPIKJE.ResetTrigger("FadeOut");
		PGNPNGPIKJE.SetTrigger("FadeOut");
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(PDKKNHPGPGE, (object PPOHPBNCOJC) =>
		{
			PAJNMFIIMOE();
		});
	}

	[CompilerGenerated]
	private void AGCPBENDBMJ(object PPOHPBNCOJC)
	{
		PAJNMFIIMOE();
	}
}
