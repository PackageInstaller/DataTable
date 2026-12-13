using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExResultScoreInfo
{
	[CompilerGenerated]
	private int _0024OaA;

	[CompilerGenerated]
	private int _0024paA;

	[JsonIgnore]
	public int Score => (Difficulty << 16) | (65535 - (ushort)RoundCount);

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024OaA;
		}
		[CompilerGenerated]
		set
		{
			_0024OaA = value;
		}
	}

	public int RoundCount
	{
		[CompilerGenerated]
		get
		{
			return _0024paA;
		}
		[CompilerGenerated]
		set
		{
			_0024paA = value;
		}
	}

	public static BossChallengeExResultScoreInfo _0024Ifb(int _1)
	{
		return new BossChallengeExResultScoreInfo
		{
			Difficulty = _1 >> 16,
			RoundCount = ((65535 - _1) & 0xFFFF)
		};
	}
}
