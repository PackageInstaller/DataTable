using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class CFSMCond_Level_Logic_Monster_AlertValue : CFSMConditionFunc<LevelEntity, CFSMLevel_Logic_MonsterData>
{
	public override uint MaxStore => 75u;

	protected override void OnInit()
	{
	}

	public int GetValue()
	{
		return (int)data.alertValue;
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
