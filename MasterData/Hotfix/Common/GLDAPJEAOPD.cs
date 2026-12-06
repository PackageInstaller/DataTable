using System.Collections.Generic;

public static class GLDAPJEAOPD
{
	public static int HBADCEFODGB(List<KFHECLBJDFD> KCFPHCCKLHD, KFHECLBJDFD PBDLEPADONJ)
	{
		int num = KCFPHCCKLHD.IndexOf(PBDLEPADONJ);
		if (num < 0)
		{
			num = KCFPHCCKLHD.Count;
			if (num == 32)
			{
				NKPCJIMOOLG.HCACLDKOOCC("StayStageCell rules exceed 32 per battle side, extra rules ignored");
			}
			KCFPHCCKLHD.Add(PBDLEPADONJ);
		}
		if (num >= 32)
		{
			return -1;
		}
		return num;
	}

	public static bool IFFPPDILBLP(KFHECLBJDFD PBDLEPADONJ, int OFOAMMBLHFG, StageSide GKCKKLAFABL, StageSide DKBPEMPKJMD)
	{
		switch (PBDLEPADONJ.APPDBAJLLFG)
		{
		case 1:
			if (!FEIGEFKHBMM.KNHLHBEEDKK(GKCKKLAFABL, DKBPEMPKJMD))
			{
				return false;
			}
			break;
		case 2:
			if (!FEIGEFKHBMM.OOGGGLJHJKG(GKCKKLAFABL, DKBPEMPKJMD))
			{
				return false;
			}
			break;
		default:
			return false;
		case 3:
			break;
		}
		return PBDLEPADONJ.NHMNKCHKFHM(OFOAMMBLHFG);
	}

	public static bool KFABCIHDBBH(in PHDNKNBCDJM HIKFOFOOKDP, uint ADGAEJOCILH)
	{
		BFEBHFECLJD lBHIOOGDMHL = HIKFOFOOKDP.LBHIOOGDMHL;
		List<KFHECLBJDFD> list = lBHIOOGDMHL.FEDFOKDBFLM;
		uint aPDJDOLPMLI = HIKFOFOOKDP.APDJDOLPMLI;
		for (int i = 0; i < 32 && aPDJDOLPMLI >> i != 0; i++)
		{
			if ((aPDJDOLPMLI & (uint)(1 << i)) != 0)
			{
				bool flag = false;
				int num = 0;
				int OFOAMMBLHFG;
				StageSide JHFANBOIACB;
				while (!flag && lBHIOOGDMHL.KANJAFGJGAI(ADGAEJOCILH, num, out OFOAMMBLHFG, out JHFANBOIACB))
				{
					flag = IFFPPDILBLP(list.get_Item(i), OFOAMMBLHFG, JHFANBOIACB, lBHIOOGDMHL.HPMLIOLJFFH);
					num++;
				}
				if (!flag)
				{
					return false;
				}
			}
		}
		return true;
	}
}
