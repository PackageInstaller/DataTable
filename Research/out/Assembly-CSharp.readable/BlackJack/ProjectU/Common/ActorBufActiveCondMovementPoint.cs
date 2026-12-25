using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMovementPoint : ActorBufActiveCondBase
{
	private readonly int _0024uG;

	private readonly int _0024UG;

	private readonly int _0024vG;

	public ActorBufActiveCondMovementPoint(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024UG = p1.CondParam1;
		_0024uG = p1.CondParam2;
		_0024vG = p1.CondParam3;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		int num = battleActorChar._0024vJC();
		if (_0024UG == 2)
		{
			num = battleActorChar._0024wJC();
		}
		else if (_0024UG == 3)
		{
			num = battleActorChar._0024zJC();
		}
		else if (_0024UG == 4)
		{
			num = battleActorChar._0024VJC();
		}
		if (battleActorChar._0024akC(battleActorChar._0024IJC()) && (_0024wj() == 6001 || _0024wj() == 6007 || _0024wj() == 6008) && battleActorChar._0024cGC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024uIA();
			DebugUtility._0024VDb("PROU-266695 MovementPoint Check, actorId:{0}, count:{1}, m_comparept:{2}, pos:{3}, playerCtx:{4}, condId:{5} ownerBuf={6}", battleActorChar._0024wgC(), num, _0024vG, battleActorChar._0024oGC(), text, _0024wj(), p1._0024wK());
		}
		return _0024uG switch
		{
			1 => num > _0024vG, 
			2 => num < _0024vG, 
			3 => num == _0024vG, 
			_ => false, 
		};
	}
}
