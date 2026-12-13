using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class PVPStaticActorPool : EquipSeparatorStaticActorPool
{
	private readonly IGamePlayerCompEquipSeparatorBase _0024ZXA;

	private readonly EquipSeparatorType _0024ayA;

	private readonly bool _0024AyA;

	public PVPStaticActorPool(IGamePlayerCompEquipSeparatorBase _1, IGamePlayerCharacterBase _1, BattleType _1, IEnumerable<int> _1)
		: this(_1, _1, _0024BRb(_1), _1 == BattleType.BattleType_PeakArenaOldWorld, _1)
	{
	}

	private PVPStaticActorPool(IGamePlayerCompEquipSeparatorBase _1, IGamePlayerCharacterBase _1, EquipSeparatorType _1, bool _1, IEnumerable<int> _1)
		: base(_1, _1, _1, _1)
	{
		_0024ZXA = _1;
		_0024ayA = _1;
		_0024AyA = _1;
	}

	public override bool _0024mld(StaticActorPoolType _1)
	{
		return _1 == StaticActorPoolType.StaticActorPoolType_PVP;
	}

	public override IStaticActor _0024Mld(int _1)
	{
		if (_0024AyA && !_0024ZXA._0024sMD(_0024ayA))
		{
			DebugUtility._0024pdb("[ES] PVPStaticActorPool old world esEntity:{0} not initilized.", _0024ayA);
			return null;
		}
		return base._0024Mld(_1);
	}

	private static EquipSeparatorType _0024BRb(BattleType _1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ((_1 == BattleType.BattleType_PeakArenaOldWorld) ? ConfigDataEquipSeparatorTypeInfo.PVPOldWorldConst : ConfigDataEquipSeparatorTypeInfo.PVPConst);
		if (configDataEquipSeparatorTypeInfo == null)
		{
			DebugUtility._0024Pdb("PVPStaticActorPool config is null, battleType:{0}", _1);
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		return configDataEquipSeparatorTypeInfo.ESType;
	}
}
