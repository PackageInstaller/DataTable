using CSnap.Math;
using CSnapCheat;

namespace CustomGamePlay;

public struct RankFactor
{
	private ObscuredInt _rankFactorThousand = default;

	public const int DefaultRankFactorThousand = 1000;

	public static RankFactor Default = new RankFactor(1000);

	public int RankFactorThousand
	{
		get
		{
			return _rankFactorThousand;
		}
		private set
		{
			_rankFactorThousand = value;
		}
	}

	public float Modify(int old)
	{
		return (float)RankFactorThousand * 0.001f * (float)old;
	}

	public float Modify(float old)
	{
		return (float)RankFactorThousand * 0.001f * old;
	}

	public float3 Modify(float3 old)
	{
		return (float)RankFactorThousand * 0.001f * old;
	}

	public RankFactor(int rankFactorThousand)
	{
		RankFactorThousand = rankFactorThousand;
	}
}
