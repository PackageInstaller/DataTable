using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDamageUnitResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private int _0024nuA;

	public List<TearlessGateDamageViewInfo> DamageViewInfos = new List<TearlessGateDamageViewInfo>();

	public int DamageId
	{
		[CompilerGenerated]
		get
		{
			return _0024nuA;
		}
		[CompilerGenerated]
		set
		{
			_0024nuA = value;
		}
	}

	public TearlessGateDamageUnitResultInfo()
		: base(TearlessGateResultType.Damage, Grid2D.Null)
	{
	}

	public override string ToString()
	{
		return $"ResultType:{ResultType} Pos:{Pos.ToString()} DamageId:{DamageId}";
	}
}
