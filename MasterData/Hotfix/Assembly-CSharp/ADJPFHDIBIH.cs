using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ADJPFHDIBIH : DBNIBECPPNB
{
	private float PDKKNHPGPGE = 1.3f;

	private float IKALFBEIPAJ = 1f;

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "UICommonFramework/ComTips2ItemV2.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
	}

	public ADJPFHDIBIH(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	[CompilerGenerated]
	private void LEMPCJGILGN(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF4*/;
	}

	public override void BCHALHMDDGC()
	{
		((NLJBOOFEOFO)(JHCEICKGPPH = new NLJBOOFEOFO(HKHNLOMKDMN))).ACFOOOIEFCO.text = JPCDKDEOKMG.ENMNKBIPHDM;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(IKALFBEIPAJ + PDKKNHPGPGE, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF4*/;
		});
	}
}
