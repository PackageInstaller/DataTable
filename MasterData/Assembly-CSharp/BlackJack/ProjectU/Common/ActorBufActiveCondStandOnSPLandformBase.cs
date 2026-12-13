using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufActiveCondStandOnSPLandformBase : ActorBufActiveCondBase
{
	private readonly int _0024nh;

	private readonly int _0024Nh;

	private readonly int _0024oh;

	private readonly int _0024Oh;

	private readonly int _0024ph;

	protected ActorBufActiveCondStandOnSPLandformBase(ConfigDataActorBufActiveCondInfo _1)
		: this(_1, _1: true)
	{
	}

	protected ActorBufActiveCondStandOnSPLandformBase(ConfigDataActorBufActiveCondInfo _1, bool _1)
		: base(_1)
	{
		_0024nh = _1.CondParam1;
		if (_1)
		{
			if (_1.CondParam2 != 0)
			{
				_0024Nh = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1.CondParam2).CharacterID;
			}
			if (_1.CondParam3 != 0)
			{
				_0024oh = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1.CondParam3).CharacterID;
			}
			if (_1.CondParam4 != 0)
			{
				_0024Oh = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1.CondParam4).CharacterID;
			}
			if (_1.CondParam5 != 0)
			{
				_0024ph = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(_1.CondParam5).CharacterID;
			}
		}
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!(_0024KFC(_1) is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (_0024fJ(battleActorChar._0024pbC(), battleActorChar))
		{
			return true;
		}
		if (battleActorChar._0024LI())
		{
			foreach (BattleGrid item in battleActorChar._0024WbC()._0024lH())
			{
				if (_0024fJ(item._0024dH(), battleActorChar))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024fJ(Grid2D _1, BattleActorChar _1)
	{
		BattleActorGroundBuf battleActorGroundBuf = ((IBattleActorCompOwner)_1)._0024tNC()._0024SqC(_1);
		if (battleActorGroundBuf == null)
		{
			return false;
		}
		if (_0024kFC(battleActorGroundBuf))
		{
			if (_0024nh == 0)
			{
				return true;
			}
			if (_0024nh == 1)
			{
				if (BattleTeamTypeRelationship._0024FyA(_1, battleActorGroundBuf))
				{
					return true;
				}
			}
			else if (_0024nh == 2 && !BattleTeamTypeRelationship._0024FyA(_1, battleActorGroundBuf))
			{
				return true;
			}
		}
		return false;
	}

	protected virtual bool _0024kFC(BattleActorGroundBuf _1)
	{
		if (_1._0024QeC() != _0024Nh && _1._0024QeC() != _0024oh && _1._0024QeC() != _0024Oh)
		{
			return _1._0024QeC() == _0024ph;
		}
		return true;
	}

	protected abstract BattleActorBase _0024KFC(ActorBufBase _1);
}
