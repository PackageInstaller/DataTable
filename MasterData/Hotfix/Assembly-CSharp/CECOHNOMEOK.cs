using System;
using System.Collections.Generic;

public static class CECOHNOMEOK
{
	private static readonly Dictionary<Type, NHMIALIMBEH> FOMPKJJJEJM = OANDMHCJDJK();

	private static Dictionary<Type, NHMIALIMBEH> OANDMHCJDJK()
	{
		return new Dictionary<Type, NHMIALIMBEH>
		{
			{
				typeof(LHHDMCOMBJK),
				NHMIALIMBEH.Aim
			},
			{
				typeof(BEJFNMADAMM),
				NHMIALIMBEH.Shoot
			},
			{
				typeof(APFPGDBLMJN),
				NHMIALIMBEH.Reload
			},
			{
				typeof(PKFHFKAJLGN),
				NHMIALIMBEH.Skill
			},
			{
				typeof(DBDPMMOBAGN),
				NHMIALIMBEH.Skill
			},
			{
				typeof(JIDOCOOGHGE),
				NHMIALIMBEH.Throw
			},
			{
				typeof(IAAJCMKPMCF),
				NHMIALIMBEH.Move
			},
			{
				typeof(MKKCPIMKFAE),
				NHMIALIMBEH.Run
			},
			{
				typeof(JHPDECCACKH),
				NHMIALIMBEH.Run
			},
			{
				typeof(EDBJFAFNMGL),
				NHMIALIMBEH.Roll
			},
			{
				typeof(CDCLGCKOLNM),
				NHMIALIMBEH.Interact
			},
			{
				typeof(FDBDCLMCAII),
				NHMIALIMBEH.None
			},
			{
				typeof(DIPCPDBNNKN),
				NHMIALIMBEH.None
			},
			{
				typeof(JFKKIDAJIKA),
				NHMIALIMBEH.None
			},
			{
				typeof(OKHOOPKBFJE),
				NHMIALIMBEH.None
			},
			{
				typeof(GEBJIEOECGK),
				NHMIALIMBEH.None
			},
			{
				typeof(IEMCNMIAAIK),
				NHMIALIMBEH.None
			},
			{
				typeof(MALLPOLEHNJ),
				NHMIALIMBEH.None
			},
			{
				typeof(BNALGCDBNCJ),
				NHMIALIMBEH.None
			},
			{
				typeof(JMOHJJLKKHH),
				NHMIALIMBEH.None
			},
			{
				typeof(IDJNLLHBIFB),
				NHMIALIMBEH.None
			},
			{
				typeof(KFJPCJNMCBK),
				NHMIALIMBEH.None
			},
			{
				typeof(BJNOKDDDHEB),
				NHMIALIMBEH.None
			},
			{
				typeof(BDOGCMEMMFB),
				NHMIALIMBEH.None
			},
			{
				typeof(AAFNKFPBLPG),
				NHMIALIMBEH.None
			}
		};
	}

	public static bool JBLDDGMMPIC(Type NFJGKJEPKJG)
	{
		if (NFJGKJEPKJG != null)
		{
			return FOMPKJJJEJM.ContainsKey(NFJGKJEPKJG);
		}
		return false;
	}

	public static NHMIALIMBEH BHEOKIBOMJF<T>(in T DMLAAAJAFLL) where T : HAJKBPMKPKJ
	{
		if (global::NPCIHGBKAKA<T>.NPJCMFDMJKB)
		{
			return global::NPCIHGBKAKA<T>.HPJHGCMDJAB;
		}
		return JLMICOGNMBA(DMLAAAJAFLL.GetType());
	}

	public static NHMIALIMBEH JLMICOGNMBA(Type NFJGKJEPKJG)
	{
		if (NFJGKJEPKJG != null && FOMPKJJJEJM.TryGetValue(NFJGKJEPKJG, out var value))
		{
			return value;
		}
		return NHMIALIMBEH.None;
	}
}
