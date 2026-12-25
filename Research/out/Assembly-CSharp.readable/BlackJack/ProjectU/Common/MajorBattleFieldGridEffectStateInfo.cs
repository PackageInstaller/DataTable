using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldGridEffectStateInfo
{
	[CompilerGenerated]
	private int _0024aKA;

	[CompilerGenerated]
	private int _0024AKA;

	[CompilerGenerated]
	private long _0024bKA;

	public int SourceGridId
	{
		[CompilerGenerated]
		get
		{
			return _0024aKA;
		}
		[CompilerGenerated]
		set
		{
			_0024aKA = value;
		}
	}

	public int GridEffectConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024AKA;
		}
		[CompilerGenerated]
		set
		{
			_0024AKA = value;
		}
	}

	public long ActivationOrder
	{
		[CompilerGenerated]
		get
		{
			return _0024bKA;
		}
		[CompilerGenerated]
		set
		{
			_0024bKA = value;
		}
	}

	public MajorBattleFieldGridEffectStateInfo _0024VJb()
	{
		return new MajorBattleFieldGridEffectStateInfo
		{
			SourceGridId = SourceGridId,
			GridEffectConfId = GridEffectConfId,
			ActivationOrder = ActivationOrder
		};
	}
}
