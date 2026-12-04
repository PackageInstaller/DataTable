using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMCond_Level_Logic_Monster_IsReturningToPost : CFSMConditionFunc<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	protected override void OnInit()
	{
	}

	public bool GetValue()
	{
		return data.isReturningToPost;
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
