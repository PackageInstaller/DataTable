using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class PVPStaticActorPool : EquipSeparatorStaticActorPool
{
	private readonly IGamePlayerCompEquipSeparatorBase _0024SZA;

	private readonly EquipSeparatorType _0024tZA;

	private readonly bool _0024TZA;

	public PVPStaticActorPool(IGamePlayerCompEquipSeparatorBase _1, IGamePlayerCharacterBase _1, BattleType _1, IEnumerable<int> _1)
		: this(_1, _1, _0024fRb(_1), _1 == BattleType.BattleType_PeakArenaOldWorld, _1)
	{
	}

	private PVPStaticActorPool(IGamePlayerCompEquipSeparatorBase _1, IGamePlayerCharacterBase _1, EquipSeparatorType _1, bool _1, IEnumerable<int> _1)
		: base(_1, _1, _1, _1)
	{
		_0024SZA = _1;
		_0024tZA = _1;
		_0024TZA = _1;
	}

	public override bool _0024pPd(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_PVP;
	}

	public override IStaticActor _0024PPd(int _1)
	{
		if (_0024TZA && !_0024SZA._0024isD(_0024tZA))
		{
			DebugUtility._0024Qdb("[ES] PVPStaticActorPool old world esEntity:{0} not initilized.", _0024tZA);
			return null;
		}
		return base._0024PPd(_1);
	}

	private static EquipSeparatorType _0024fRb(BattleType _1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ((_1 == BattleType.BattleType_PeakArenaOldWorld) ? ConfigDataEquipSeparatorTypeInfo.PVPOldWorldConst : ConfigDataEquipSeparatorTypeInfo.PVPConst);
		if (configDataEquipSeparatorTypeInfo == null)
		{
			DebugUtility._0024rdb("PVPStaticActorPool config is null, battleType:{0}", _1);
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		return configDataEquipSeparatorTypeInfo.ESType;
	}
}
