using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExResultScoreInfo
{
	[CompilerGenerated]
	private int _0024RaA;

	[CompilerGenerated]
	private int _0024saA;

	[JsonIgnore]
	public int Score => (Difficulty << 16) | (65535 - (ushort)RoundCount);

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024RaA;
		}
		[CompilerGenerated]
		set
		{
			_0024RaA = value;
		}
	}

	public int RoundCount
	{
		[CompilerGenerated]
		get
		{
			return _0024saA;
		}
		[CompilerGenerated]
		set
		{
			_0024saA = value;
		}
	}

	public static BossChallengeExResultScoreInfo _0024kfb(int _1)
	{
		return new BossChallengeExResultScoreInfo
		{
			Difficulty = _1 >> 16,
			RoundCount = ((65535 - _1) & 0xFFFF)
		};
	}
}
