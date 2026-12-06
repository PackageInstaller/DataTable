using System;
using System.Collections.Generic;

internal static class HOGBOOEPBKP
{
	private static readonly Dictionary<BMNPEGGKJAM, Func<DHNNPHNHDEF, HJBJPIDPOJE>> ECCMCODBJLM = new Dictionary<BMNPEGGKJAM, Func<DHNNPHNHDEF, HJBJPIDPOJE>>
	{
		{
			BMNPEGGKJAM.TimedShootStart,
			(DHNNPHNHDEF ctx) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE9*/;
			}
		},
		{
			BMNPEGGKJAM.StepStone,
			(DHNNPHNHDEF ctx) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBE*/;
			}
		},
		{
			BMNPEGGKJAM.MonitoringAlarm,
			(DHNNPHNHDEF ctx) => new CKCLKFJKOLF(ctx)
		},
		{
			BMNPEGGKJAM.AirdropDefense,
			(DHNNPHNHDEF ctx) => new JAGOIJIALMP(ctx)
		},
		{
			BMNPEGGKJAM.MonsterOutpost,
			(DHNNPHNHDEF ctx) => new NGINPADKJEJ(ctx)
		},
		{
			BMNPEGGKJAM.DefenseQuest,
			(DHNNPHNHDEF ctx) => new HCNDCLLPMBE(ctx)
		},
		{
			BMNPEGGKJAM.OccupyQuest,
			(DHNNPHNHDEF ctx) => new IGPGDONJMEO(ctx)
		},
		{
			BMNPEGGKJAM.TimedShootStartCanRepeat,
			(DHNNPHNHDEF ctx) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE9*/;
			}
		},
		{
			BMNPEGGKJAM.StepStoneCanRepeat,
			(DHNNPHNHDEF ctx) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xBE*/;
			}
		}
	};

	public static IReadOnlyDictionary<BMNPEGGKJAM, Func<DHNNPHNHDEF, HJBJPIDPOJE>> DHDFHEONFNF => ECCMCODBJLM;

	public static bool HLCMLHODOEA(BMNPEGGKJAM PAPJDGEPNMB, DHNNPHNHDEF LBAGFFMFJLC, out HJBJPIDPOJE LPBELFMCEEJ)
	{
		if (ECCMCODBJLM.TryGetValue(PAPJDGEPNMB, out var value))
		{
			LPBELFMCEEJ = value(LBAGFFMFJLC);
			return LPBELFMCEEJ != null;
		}
		LPBELFMCEEJ = null;
		return false;
	}

	public static void HBADCEFODGB(BMNPEGGKJAM PAPJDGEPNMB, Func<DHNNPHNHDEF, HJBJPIDPOJE> BKBECJGLENL)
	{
		ECCMCODBJLM.set_Item(PAPJDGEPNMB, BKBECJGLENL);
	}
}
