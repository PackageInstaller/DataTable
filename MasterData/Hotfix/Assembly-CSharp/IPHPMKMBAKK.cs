using System;
using System.Collections.Generic;

public class IPHPMKMBAKK : PJBGCFIAKBK, IOKHNIIABBP
{
	protected List<GKCAJHOMOPH> KLCBNCGKNPH = new List<GKCAJHOMOPH>(2);

	public override AOGHKBBKKJA.NFJBICJFHHL.DDBAACPNIEC NHAJGCNJCGO
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	protected override void DGDDGJEIPNK(bool DKCEDKKJCEL)
	{
		KLCBNCGKNPH.Clear();
		if (OOEIPPGMLKA(ref KLCBNCGKNPH))
		{
			KLCBNCGKNPH.Sort(IEHIOEDNFAH);
		}
		MEIGKFFGNAO.HFGKANEJKOM.KPOBJBNKLJP();
	}

	protected override void CKDIBEAAFOJ()
	{
		MEIGKFFGNAO.HBFIJKNMOIC.BKLNOBHICGJ(BIBGNMFMCPK);
	}

	public bool ACPAGIJFMEN(ref List<BDNMKOMGJCE> DMIPNMCOHFF, int CLAJAFLEIKJ = -1)
	{
		if (DMIPNMCOHFF == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("DzRoomQuestMark TryGetDetailQuest quests is null");
			return false;
		}
		int num = KLCBNCGKNPH.Count;
		if (CLAJAFLEIKJ > 0)
		{
			num = CLAJAFLEIKJ;
		}
		DMIPNMCOHFF.Clear();
		foreach (GKCAJHOMOPH item2 in KLCBNCGKNPH)
		{
			if (0 > --num)
			{
				break;
			}
			if (MIKMBKCGIDC(item2) && item2 is BDNMKOMGJCE item)
			{
				DMIPNMCOHFF.Add(item);
			}
		}
		return DMIPNMCOHFF.Count > 0;
	}

	protected int IEHIOEDNFAH(GKCAJHOMOPH ACCGGGPIHAM, GKCAJHOMOPH FMDHHEJLPML)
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

	protected override bool HLLEEDEAOPA(GKCAJHOMOPH JBMFNALODFH)
	{
		if (JBMFNALODFH is BDNMKOMGJCE bDNMKOMGJCE)
		{
			if (bDNMKOMGJCE.HIFHPLNLIGM != NHAJGCNJCGO)
			{
				return false;
			}
			KMBIIMNIHCA kMBIIMNIHCA = JBMFNALODFH.ICELJPLCFOI<KMBIIMNIHCA>();
			if (kMBIIMNIHCA == null)
			{
				return false;
			}
			if (kMBIIMNIHCA.POBADBOHDDD())
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private void BIBGNMFMCPK(int MCOEEHEPCGM, int BPCMDAONJHP)
	{
		BNKCAOJEJLI(DKCEDKKJCEL: false);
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

	public virtual bool MIKMBKCGIDC(GKCAJHOMOPH JBMFNALODFH)
	{
		KMBIIMNIHCA kMBIIMNIHCA = JBMFNALODFH.ICELJPLCFOI<KMBIIMNIHCA>();
		if (kMBIIMNIHCA == null)
		{
			return false;
		}
		return kMBIIMNIHCA.DNFLJBBMKBJ == BADMHDJFNBB.NJDAHKKCOKB.IPHNMIEDLEA.COAJIAIFHLN.DNFLJBBMKBJ;
	}

	protected override void KBJIKMKBKNJ()
	{
		MEIGKFFGNAO.HBFIJKNMOIC.MODICEEOPPK(BIBGNMFMCPK);
	}
}
