using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;

public class ComScreenItemV2ESFormationGun : ComScreenItemV2Gun
{
	public override string APPKJGCOPBM => "ESFormationGunSortType";

	protected override object EJJBANCKJDH
	{
		get
		{
			/*Error: Read out of bounds.*/;
		}
	}

	protected override List<EOICOPLMKAL> DFJFGFDDBOG(ECELNMCINFH HOIDOONBHGG, List<EOICOPLMKAL> HPGJEDJCMNM)
	{
		return HOIDOONBHGG switch
		{
			ECELNMCINFH.ExpertLevel => (from gunData in HPGJEDJCMNM
				orderby Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(gunData.OMPKIALFHKL)?.CNOHFKPNGPH ?? 0 descending, (uint)(((int?)LKPKEOCIFAI.GEMJPDLAIME.GetDataById(gunData.OMPKIALFHKL)?.HDLBLNMJEIF) ?? (-1))
				select gunData).ToList(), 
			ECELNMCINFH.EsDefault => HPGJEDJCMNM.OrderBy((EOICOPLMKAL gunData) => (uint)(((int?)LKPKEOCIFAI.GEMJPDLAIME.GetDataById(gunData.OMPKIALFHKL)?.HDLBLNMJEIF) ?? (-1))).ToList(), 
			ECELNMCINFH.Rank => ((IEnumerable<EOICOPLMKAL>)HPGJEDJCMNM).OrderByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL gunData) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFF*/;
			})).ThenBy((EOICOPLMKAL gunData) => (uint)(((int?)LKPKEOCIFAI.GEMJPDLAIME.GetDataById(gunData.OMPKIALFHKL)?.HDLBLNMJEIF) ?? (-1))).ToList(), 
			_ => base.DFJFGFDDBOG(HOIDOONBHGG, HPGJEDJCMNM), 
		};
	}

	public ComScreenItemV2ESFormationGun()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xB1*/;
	}

	public override void CJEKKEPDMHJ()
	{
		SortId = 2013052;
		GDHFFAEIJEA oIAPNLFMIFI = DDBAJHNHHDC.Find((GDHFFAEIJEA sort) => sort.ECELNMCINFH == ECELNMCINFH.EsDefault);
		OIBPFMIJDFM(oIAPNLFMIFI);
		LGCNDICBEGJ();
	}

	protected override bool ADHEHCKPEKD(ECELNMCINFH HOIDOONBHGG)
	{
		switch (HOIDOONBHGG)
		{
		case ECELNMCINFH.Level:
		case ECELNMCINFH.FightingCapacity:
		case ECELNMCINFH.Favorability:
			return false;
		default:
			return base.ADHEHCKPEKD(HOIDOONBHGG);
		case ECELNMCINFH.ExpertLevel:
		case ECELNMCINFH.EsDefault:
			return true;
		}
	}

	public override void OBIBHNGNHKN()
	{
		base.OBIBHNGNHKN();
		if (SortId == 101001)
		{
			SortId = 2013052;
		}
		else if (SortId == 101007)
		{
			SortId = 2013051;
		}
	}

	protected override IEnumerable<ECELNMCINFH> PKCGEJBPGGN()
	{
		return new ECELNMCINFH[3]
		{
			ECELNMCINFH.EsDefault,
			ECELNMCINFH.Rank,
			ECELNMCINFH.ExpertLevel
		};
	}
}
