using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class FDOGFMELLHI : BJMPNDLOEEC
{
	[CompilerGenerated]
	private sealed class HHHMLPBAJHA
	{
		public RectTransform rtContainer;

		public float diffHeight;

		public FDOGFMELLHI _003C_003E4__this;

		public HHHMLPBAJHA()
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

		internal void PAPAMNAEJAP(Vector2 v)
		{
			if (rtContainer.anchoredPosition.y >= diffHeight)
			{
				_003C_003E4__this.CLGEJMJEHAF(CFACBHFGIJJ: true);
				_003C_003E4__this.NHENIBOOJCE(CFACBHFGIJJ: true);
			}
		}
	}

	private TextAnchor AMHLEGOEKPA;

	private bool ABCCBNOMEKH;

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		DGKJMGGELLL();
		KBBDAACIDNN();
	}

	public FDOGFMELLHI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	private void DGKJMGGELLL()
	{
		OPMAMMDJEHN().parent.parent.parent.GetComponent<ScrollRect>().verticalNormalizedPosition = 1f;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JMNHJAGDDFD(AMHLEGOEKPA);
		CLGEJMJEHAF(CFACBHFGIJJ: true);
		NHENIBOOJCE(CFACBHFGIJJ: true);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AMHLEGOEKPA = OPANPMPGBLB();
		JMNHJAGDDFD(TextAnchor.MiddleLeft);
		DGKJMGGELLL();
	}

	private void KBBDAACIDNN()
	{
		HHHMLPBAJHA CS_0024_003C_003E8__locals8 = new HHHMLPBAJHA();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		DGKJMGGELLL();
		if (HCNHCLENAKF.IECHOJDEEBN())
		{
			return;
		}
		RectTransform rectTransform = OPMAMMDJEHN();
		CS_0024_003C_003E8__locals8.rtContainer = rectTransform.parent as RectTransform;
		RectTransform rectTransform2 = (CS_0024_003C_003E8__locals8.rtContainer.parent as RectTransform).parent as RectTransform;
		ScrollRect component = rectTransform2.GetComponent<ScrollRect>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
		if (rectTransform.rect.height <= rectTransform2.rect.height)
		{
			return;
		}
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		CS_0024_003C_003E8__locals8.diffHeight = rectTransform.rect.height - rectTransform2.rect.height;
		CLGEJMJEHAF(CFACBHFGIJJ: false);
		NHENIBOOJCE(CFACBHFGIJJ: false);
		component.onValueChanged.AddListener((Vector2 v) =>
		{
			if (CS_0024_003C_003E8__locals8.rtContainer.anchoredPosition.y >= CS_0024_003C_003E8__locals8.diffHeight)
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.CLGEJMJEHAF(CFACBHFGIJJ: true);
				CS_0024_003C_003E8__locals8._003C_003E4__this.NHENIBOOJCE(CFACBHFGIJJ: true);
			}
		});
	}
}
