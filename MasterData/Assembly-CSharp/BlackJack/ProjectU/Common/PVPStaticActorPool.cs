using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public class PVPStaticActorPool : EquipSeparatorStaticActorPool
{
	private readonly IGamePlayerCompEquipSeparatorBase _0024qab;

	private readonly EquipSeparatorType _0024Qab;

	private readonly bool _0024rab;

	public PVPStaticActorPool(IGamePlayerCompEquipSeparatorBase p1, IGamePlayerCharacterBase p2, BattleType p3, IEnumerable<int> p4)
		: this(p1, p2, _0024Msb(p3), p3 == BattleType.BattleType_PeakArenaOldWorld, p4)
	{
	}

	private PVPStaticActorPool(IGamePlayerCompEquipSeparatorBase p1, IGamePlayerCharacterBase p2, EquipSeparatorType p3, bool p4, IEnumerable<int> p5)
		: base(p1, p2, p3, p5)
	{
		_0024qab = p1;
		_0024Qab = p3;
		_0024rab = p4;
	}

	public override bool _0024rQd(StaticActorPoolType p1)
	{
		return p1 == StaticActorPoolType.StaticActorPoolType_PVP;
	}

	public override IStaticActor _0024RQd(int p1)
	{
		if (_0024rab && !_0024qab._0024ktD(_0024Qab))
		{
			DebugUtility._0024wDb("[ES] PVPStaticActorPool old world esEntity:{0} not initilized.", _0024Qab);
			return null;
		}
		return base._0024RQd(p1);
	}

	private static EquipSeparatorType _0024Msb(BattleType p1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ((p1 == BattleType.BattleType_PeakArenaOldWorld) ? ConfigDataEquipSeparatorTypeInfo.PVPOldWorldConst : ConfigDataEquipSeparatorTypeInfo.PVPConst);
		if (configDataEquipSeparatorTypeInfo == null)
		{
			DebugUtility._0024WDb("PVPStaticActorPool config is null, battleType:{0}", p1);
			return EquipSeparatorType.EquipSeparatorType_Unknow;
		}
		return configDataEquipSeparatorTypeInfo.ESType;
	}
}
