using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufActiveCondStandOnSPLandformBase : ActorBufActiveCondBase
{
	private readonly int _0024nh;

	private readonly int _0024Nh;

	private readonly int _0024oh;

	private readonly int _0024Oh;

	private readonly int _0024ph;

	protected ActorBufActiveCondStandOnSPLandformBase(ConfigDataActorBufActiveCondInfo p1)
		: this(p1, p2: true)
	{
	}

	protected ActorBufActiveCondStandOnSPLandformBase(ConfigDataActorBufActiveCondInfo p1, bool p2)
		: base(p1)
	{
		_0024nh = p1.CondParam1;
		if (p2)
		{
			if (p1.CondParam2 != 0)
			{
				_0024Nh = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(p1.CondParam2).CharacterID;
			}
			if (p1.CondParam3 != 0)
			{
				_0024oh = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(p1.CondParam3).CharacterID;
			}
			if (p1.CondParam4 != 0)
			{
				_0024Oh = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(p1.CondParam4).CharacterID;
			}
			if (p1.CondParam5 != 0)
			{
				_0024ph = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(p1.CondParam5).CharacterID;
			}
		}
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!(_0024ElC(p1) is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (_0024fJ(battleActorChar._0024GGC(), battleActorChar))
		{
			return true;
		}
		if (battleActorChar._0024LI())
		{
			foreach (BattleGrid item in battleActorChar._0024oGC()._0024LH())
			{
				if (_0024fJ(item._0024DH(), battleActorChar))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024fJ(Grid2D p1, BattleActorChar p2)
	{
		BattleActorGroundBuf battleActorGroundBuf = ((IBattleActorCompOwner)p2)._0024OtC()._0024VVC(p1);
		if (battleActorGroundBuf == null)
		{
			return false;
		}
		if (_0024elC(battleActorGroundBuf))
		{
			if (_0024nh == 0)
			{
				return true;
			}
			if (_0024nh == 1)
			{
				if (BattleTeamTypeRelationship._0024bYA(p2, battleActorGroundBuf))
				{
					return true;
				}
			}
			else if (_0024nh == 2 && !BattleTeamTypeRelationship._0024bYA(p2, battleActorGroundBuf))
			{
				return true;
			}
		}
		return false;
	}

	protected virtual bool _0024elC(BattleActorGroundBuf p1)
	{
		if (p1._0024IJC() != _0024Nh && p1._0024IJC() != _0024oh && p1._0024IJC() != _0024Oh)
		{
			return p1._0024IJC() == _0024ph;
		}
		return true;
	}

	protected abstract BattleActorBase _0024ElC(ActorBufBase p1);
}
