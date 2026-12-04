using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMCond_Level_Logic_Monster_SqrDisToChaseStart : CFSMConditionFunc<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	protected override void OnInit()
	{
	}

	public int GetValue()
	{
		if (!data.isOutOfPost)
		{
			return int.MaxValue;
		}
		return (int)(entity.position - data.chaseStartPos).sqrMagnitude;
	}

	public override bool Check()
	{
		return Compare(GetValue());
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
