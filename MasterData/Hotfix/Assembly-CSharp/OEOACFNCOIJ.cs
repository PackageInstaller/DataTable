using System;
using System.Collections.Generic;

public class OEOACFNCOIJ : PJBGCFIAKBK
{
	private List<GKCAJHOMOPH> KLCBNCGKNPH = new List<GKCAJHOMOPH>(2);

	private Dictionary<uint, KEKOLFKLDFI> ABHHDNHGGEH = new Dictionary<uint, KEKOLFKLDFI>(2);

	public override AOGHKBBKKJA.NFJBICJFHHL.DDBAACPNIEC NHAJGCNJCGO => AOGHKBBKKJA.NFJBICJFHHL.DDBAACPNIEC.Quest;

	private int IEHIOEDNFAH(GKCAJHOMOPH ACCGGGPIHAM, GKCAJHOMOPH FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((Array)/*Error near IL_0008: Stack underflow*/).LongLength;
		/*Error near IL_0008: Unknown opcode: 0xB1*/;
	}

	public bool EFEIMEJHMHK(uint MBEJEOAELJK, out KEKOLFKLDFI MJBPMJMNCFF)
	{
		return ABHHDNHGGEH.TryGetValue(MBEJEOAELJK, out MJBPMJMNCFF);
	}

	protected override void DGDDGJEIPNK(bool DKCEDKKJCEL)
	{
		KLCBNCGKNPH.Clear();
		if (OOEIPPGMLKA(ref KLCBNCGKNPH))
		{
			KLCBNCGKNPH.Sort(IEHIOEDNFAH);
		}
		MEIGKFFGNAO.LMDHKHIDHFD.KPOBJBNKLJP();
	}

	private void FHDCIMAHDMP(BDNMKOMGJCE JBMFNALODFH)
	{
		KEKOLFKLDFI MJBPMJMNCFF = null;
		if (!EFEIMEJHMHK(JBMFNALODFH.NIGNAOPNOIE, out MJBPMJMNCFF))
		{
			MJBPMJMNCFF = KEKOLFKLDFI.NFKLMBECEBB(JBMFNALODFH);
			ABHHDNHGGEH.Add(JBMFNALODFH.NIGNAOPNOIE, MJBPMJMNCFF);
		}
		else
		{
			MJBPMJMNCFF.MKMDPCLEGDN(JBMFNALODFH);
		}
	}

	public bool ACPAGIJFMEN(ref List<KEKOLFKLDFI> DMIPNMCOHFF, int CLAJAFLEIKJ = -1)
	{
		if (DMIPNMCOHFF == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("TryGetDetailQuest quests is null");
			return false;
		}
		int num = ABHHDNHGGEH.Count;
		if (CLAJAFLEIKJ > 0)
		{
			num = CLAJAFLEIKJ;
		}
		DMIPNMCOHFF.Clear();
		foreach (KeyValuePair<uint, KEKOLFKLDFI> item in ABHHDNHGGEH)
		{
			if (0 > --num)
			{
				break;
			}
			KEKOLFKLDFI value = item.Value;
			if (value.BFNMHCFDELN == BAICNJEFMEH.Active)
			{
				DMIPNMCOHFF.Add(value);
			}
		}
		return DMIPNMCOHFF.Count > 0;
	}

	protected override bool HLLEEDEAOPA(GKCAJHOMOPH JBMFNALODFH)
	{
		if (JBMFNALODFH is BDNMKOMGJCE bDNMKOMGJCE)
		{
			if (bDNMKOMGJCE.HIFHPLNLIGM != NHAJGCNJCGO)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public bool OOEIPPGMLKA(out GKCAJHOMOPH MDOLILPCBBF)
	{
		if (KLCBNCGKNPH == null || KLCBNCGKNPH.Count <= 0)
		{
			MDOLILPCBBF = null;
			return false;
		}
		MDOLILPCBBF = KLCBNCGKNPH.get_Item(0);
		return true;
	}

	protected override void CCHJCIGJJDH(in HashSet<uint> HKNAGINKEPN, bool DKCEDKKJCEL)
	{
		//Discarded unreachable code: IL_000d, IL_0020, IL_0026, IL_0039, IL_0042
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0021: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ == /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0016: Stack underflow*/ <= 1036521528)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0020: Stack underflow*/ >= 7)
		{
			/*Error: Could not find block for branch target IL_0039*/;
		}
		/*Error: Could not find block for branch target IL_0020*/;
	}

	protected override void ILMDCBKNHNM(in HashSet<uint> NOHAIDDOILG, bool DKCEDKKJCEL)
	{
		//Discarded unreachable code: IL_000d, IL_0020, IL_0026, IL_0039, IL_0042
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0021: Invalid comparison between Unknown and I4
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ == /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0016: Stack underflow*/ <= 1036521528)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0018: Stack underflow*/ < /*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_001d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0020: Stack underflow*/ >= 7)
		{
			/*Error: Could not find block for branch target IL_0039*/;
		}
		/*Error: Could not find block for branch target IL_0020*/;
	}
}
