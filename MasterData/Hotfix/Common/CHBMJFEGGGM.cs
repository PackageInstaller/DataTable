using System.Collections.Generic;
using System.Linq;

internal class CHBMJFEGGGM : NDNCLKONPHL, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private Dictionary<int, GEPIOEKDOJK> LBEBACKHDEK = new Dictionary<int, GEPIOEKDOJK>();

	private global::CBJBMMNFNCJ<GEPIOEKDOJK> BMNIKDAFPPK = new global::CBJBMMNFNCJ<GEPIOEKDOJK>(4);

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<LKNMIDBBDLN>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	protected void KDDHKNKGMEJ(in LKNMIDBBDLN EJGDBJFOLAH, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in EJGDBJFOLAH.NDLNINNCHLP, MLJAAIOBKGA);
		Dictionary<int, GEPIOEKDOJK> lBEBACKHDEK = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<int, GEPIOEKDOJK>, int, GEPIOEKDOJK>(EJGDBJFOLAH.LBEBACKHDEK);
		LBEBACKHDEK = lBEBACKHDEK;
	}

	public void ILEJEGMMMJO(int KHHMKPDJKPG)
	{
		if (LBEBACKHDEK.TryGetValue(KHHMKPDJKPG, out var value))
		{
			LBEBACKHDEK.Remove(KHHMKPDJKPG);
			BMNIKDAFPPK.GCOIBHGFMOC(value);
		}
	}

	public int DJCKMENGPFF(int LNOCGAGOMGI, out int PPJJNBDEKCK)
	{
		int num = 0;
		int num2 = 10;
		PPJJNBDEKCK = LNOCGAGOMGI;
		for (int i = 0; i < num2; i++)
		{
			EAEGOBPPEJE eAEGOBPPEJE = LKPKEOCIFAI.OOPEALBMGJO(PPJJNBDEKCK);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			foreach (KeyValuePair<int, GEPIOEKDOJK> item in LBEBACKHDEK)
			{
				GEPIOEKDOJK value = item.Value;
				if (!value.FLMOACNNDKD() && !value.HBDJBDMLAMC.Contains(PPJJNBDEKCK))
				{
					continue;
				}
				flag = true;
				if (value.PMEPHGCLIIO || (value.FBCICPNBOMN & eAEGOBPPEJE.NFFKJPBFJEF) != 0L)
				{
					flag2 = true;
					if (value.LHLPFLCNOEK)
					{
						flag3 = true;
						PPJJNBDEKCK = value.FCHCEDAMCJK;
						break;
					}
					if (LKPKEOCIFAI.EHCEKFPMFGO.GetDataById(value.GHDMDKGPBAF).FHDFDOHJHPE.Contains((uint)LNOCGAGOMGI))
					{
						PPJJNBDEKCK = value.FCHCEDAMCJK;
						flag3 = true;
						break;
					}
				}
			}
			if (!(flag & flag2 & flag3))
			{
				return num;
			}
			num++;
		}
		NKPCJIMOOLG.HCACLDKOOCC($"[BuffSwitchComponent] TryGetIfReplaceableBuffId: 查找buff替换链时第{num2}层失败，inputBuffId={LNOCGAGOMGI}");
		return num;
	}

	public override void GCOIBHGFMOC()
	{
		if (LBEBACKHDEK != null)
		{
			foreach (KeyValuePair<int, GEPIOEKDOJK> item in LBEBACKHDEK)
			{
				BMNIKDAFPPK?.GCOIBHGFMOC(item.Value);
			}
			LBEBACKHDEK.Clear();
			LBEBACKHDEK = null;
		}
		base.GCOIBHGFMOC();
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<int, GEPIOEKDOJK>, int, GEPIOEKDOJK>(LBEBACKHDEK);
		LBEBACKHDEK = null;
	}

	public LKNMIDBBDLN GFICEKONOIA(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new LKNMIDBBDLN
		{
			NDLNINNCHLP = JFIALBFINIP(MLJAAIOBKGA),
			LBEBACKHDEK = MLJAAIOBKGA.LCFLIKEAFNJ(LBEBACKHDEK)
		};
	}

	public override void Clear()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void BKMEOBAKMGL(int KHHMKPDJKPG, GEPIOEKDOJK BHADDPIHBGJ)
	{
		if (!LBEBACKHDEK.ContainsKey(KHHMKPDJKPG))
		{
			GEPIOEKDOJK gEPIOEKDOJK = BMNIKDAFPPK.KIOMHMGBHLJ();
			BHADDPIHBGJ.LAHNGHFCINH(gEPIOEKDOJK);
			LBEBACKHDEK.Add(KHHMKPDJKPG, gEPIOEKDOJK);
		}
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, GFICEKONOIA(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}
}
