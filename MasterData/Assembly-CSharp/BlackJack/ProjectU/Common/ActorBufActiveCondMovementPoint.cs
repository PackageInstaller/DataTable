using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMovementPoint : ActorBufActiveCondBase
{
	private readonly int _0024uG;

	private readonly int _0024UG;

	private readonly int _0024vG;

	public ActorBufActiveCondMovementPoint(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024UG = _1.CondParam1;
		_0024uG = _1.CondParam2;
		_0024vG = _1.CondParam3;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		int num = battleActorChar._0024dEC();
		if (_0024UG == 2)
		{
			num = battleActorChar._0024eEC();
		}
		else if (_0024UG == 3)
		{
			num = battleActorChar._0024hEC();
		}
		else if (_0024UG == 4)
		{
			num = battleActorChar._0024DEC();
		}
		if (battleActorChar._0024iEC(battleActorChar._0024QeC()) && (_0024wj() == 6001 || _0024wj() == 6007 || _0024wj() == 6008) && battleActorChar._0024KbC() is BattleTeamPlayer battleTeamPlayer)
		{
			string text = battleTeamPlayer._0024IIA();
			DebugUtility._0024Odb("PROU-266695 MovementPoint Check, actorId:{0}, count:{1}, m_comparept:{2}, pos:{3}, playerCtx:{4}, condId:{5} ownerBuf={6}", battleActorChar._0024EbC(), num, _0024vG, battleActorChar._0024WbC(), text, _0024wj(), _1._0024wK());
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
