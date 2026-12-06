using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

internal class DEKMCPFEJHP : CJJDIKOABOG
{
	[CompilerGenerated]
	private sealed class BIJJDEKAKNF
	{
		public int id;

		public JBPLNLBAALL uiOption;

		public DEKMCPFEJHP _003C_003E4__this;

		internal void CFHGGGFCCGC(float ptc)
		{
			_003C_003E4__this.FLEJLHAHOMO(id, uiOption.EDIICGIBCKP, ptc);
		}

		public BIJJDEKAKNF()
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

	private readonly List<JBPLNLBAALL> EEEOPGBBDAD = new List<JBPLNLBAALL>();

	private ScrollListChild FAALMOIFKAC;

	private readonly ScrollRect CAIECOMPLCA;

	protected override UniTask HAPIHHEIADM()
	{
		return base.HAPIHHEIADM();
	}

	public void LIBJFNOMMCE(bool NMBFAHLNFFF)
	{
		CAIECOMPLCA.enabled = NMBFAHLNFFF;
	}

	private void FLEJLHAHOMO(int IHCHOJFOAAJ, EDIICGIBCKP OIAPNLFMIFI, float IMBDBDFDNLH)
	{
		switch (IHCHOJFOAAJ)
		{
		case 11:
			DOIAAKIFOEE.BEKFODABDDP = IMBDBDFDNLH;
			break;
		case 12:
			DOIAAKIFOEE.LFAJGENDKND = IMBDBDFDNLH;
			break;
		case 13:
			DOIAAKIFOEE.BFGNNBJIFNA = IMBDBDFDNLH;
			break;
		case 14:
			DOIAAKIFOEE.OHMCGEGGBBE = IMBDBDFDNLH;
			break;
		case 118018:
			DOIAAKIFOEE.IJBCNLAHKKD = IMBDBDFDNLH;
			break;
		}
	}

	protected override void IBFLLHDMMKE()
	{
		EEEOPGBBDAD.HIBOLFFMMNI();
		base.IBFLLHDMMKE();
	}

	protected override UniTask ABFGFMNBKDO()
	{
		OOBMAFNFHCM();
		return base.ABFGFMNBKDO();
	}

	public DEKMCPFEJHP(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>();
		FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CAIECOMPLCA = componentInChildren.GMBACJEEACH<ScrollRect>("mScrollRect");
		OOKFJGMHLJB cNMMPAFFMMD = CIKOMNEDFOD as OOKFJGMHLJB;
		int[] array = new int[5] { 14, 13, 11, 12, 118018 };
		for (int i = 0; i < array.Length; i++)
		{
			BIJJDEKAKNF CS_0024_003C_003E8__locals16 = new BIJJDEKAKNF();
			CS_0024_003C_003E8__locals16._003C_003E4__this = this;
			CS_0024_003C_003E8__locals16.id = array[i];
			CS_0024_003C_003E8__locals16.uiOption = new JBPLNLBAALL(null);
			MIPGMOJKKFA.GJLHJGOCJNJ gJLHJGOCJNJ = new MIPGMOJKKFA.GJLHJGOCJNJ
			{
				IHCHOJFOAAJ = CS_0024_003C_003E8__locals16.id,
				LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(103998 + CS_0024_003C_003E8__locals16.id),
				PAPJDGEPNMB = 1,
				FGNENDIPBHM = (float ptc) =>
				{
					CS_0024_003C_003E8__locals16._003C_003E4__this.FLEJLHAHOMO(CS_0024_003C_003E8__locals16.id, CS_0024_003C_003E8__locals16.uiOption.EDIICGIBCKP, ptc);
				}
			};
			if (CS_0024_003C_003E8__locals16.id == 11)
			{
				gJLHJGOCJNJ.IMBDBDFDNLH = DOIAAKIFOEE.LNPBNIKKHLI;
			}
			else if (CS_0024_003C_003E8__locals16.id == 12)
			{
				gJLHJGOCJNJ.IMBDBDFDNLH = DOIAAKIFOEE.FFGBBDDCILB;
			}
			else if (CS_0024_003C_003E8__locals16.id == 13)
			{
				gJLHJGOCJNJ.IMBDBDFDNLH = DOIAAKIFOEE.OHDOFCPBNLE;
			}
			else if (CS_0024_003C_003E8__locals16.id == 14)
			{
				gJLHJGOCJNJ.LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(104051);
				gJLHJGOCJNJ.IMBDBDFDNLH = DOIAAKIFOEE.PJGLKFAMJJI;
			}
			else if (CS_0024_003C_003E8__locals16.id == 118018)
			{
				gJLHJGOCJNJ.IMBDBDFDNLH = DOIAAKIFOEE.JCEPCLHGDFG;
			}
			CS_0024_003C_003E8__locals16.uiOption.CDGBJPIFIIN(FAALMOIFKAC.transform, cNMMPAFFMMD);
			CS_0024_003C_003E8__locals16.uiOption.PKBKGFGNFBL(gJLHJGOCJNJ);
			EEEOPGBBDAD.Add(CS_0024_003C_003E8__locals16.uiOption);
		}
		if (JNPNBDMGFKB.MJHMIHKLABF != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			return;
		}
		JBPLNLBAALL jBPLNLBAALL = new JBPLNLBAALL(null);
		MIPGMOJKKFA.GJLHJGOCJNJ dMLAAAJAFLL = new MIPGMOJKKFA.GJLHJGOCJNJ
		{
			IHCHOJFOAAJ = 15,
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(399005),
			IMBDBDFDNLH = (DOIAAKIFOEE.PCAKKGEOIDP ? 1 : 0),
			PAPJDGEPNMB = 2,
			JPFCMHEDDEJ = new List<string>
			{
				HOMJKCMHFCE.OEFJKLGKDEC(399006),
				HOMJKCMHFCE.OEFJKLGKDEC(399007)
			},
			FGNENDIPBHM = (float v) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0006: Unknown opcode: 0xCF*/;
			}
		};
		jBPLNLBAALL.CDGBJPIFIIN(FAALMOIFKAC.transform, cNMMPAFFMMD);
		jBPLNLBAALL.PKBKGFGNFBL(dMLAAAJAFLL);
		jBPLNLBAALL.JIKNGEPLDOD(KIDPAOEFEMC);
		jBPLNLBAALL.ACKGHGKFJDJ();
		EEEOPGBBDAD.Add(jBPLNLBAALL);
	}

	public override void OOBMAFNFHCM()
	{
		EEEOPGBBDAD.HDHBFBKEMND();
	}

	public override void PHJNOONAKID(DNPKFIHHJJF DONIJOKCEHD)
	{
	}

	private void KIDPAOEFEMC(JBPLNLBAALL BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}
}
