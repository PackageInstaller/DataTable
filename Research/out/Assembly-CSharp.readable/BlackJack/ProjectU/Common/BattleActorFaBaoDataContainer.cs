using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorFaBaoDataContainer : IBattleActorFaBaoDataContainer, ICommonActorFaBaoDataContainer, ICommonActorFaBaoBasicDataContainer, ICommonActorFaBaoForgeDataContainer, ICommonActorFaBaoSoulDataContainer, ICommonActorSkillDataContainer, ICommonActorBattlePowerDataContainer
{
	private readonly FaBaoInstanceInfo _0024Io;

	private readonly ConfigDataFaBaoInfo _0024jo;

	private int _0024Jo;

	public BattleActorFaBaoDataContainer(FaBaoInstanceInfo p1, int p2)
	{
		_0024Io = p1;
		_0024jo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_0024Io.FaBaoId);
		_0024Jo = p2;
	}

	public ConfigDataFaBaoInfo _0024CtC()
	{
		return _0024jo;
	}

	public int _0024dtC()
	{
		return _0024Io.FaBaoId;
	}

	public bool _0024DtC()
	{
		return true;
	}

	public int _0024etC()
	{
		if (_0024Io.CurLevel == null)
		{
			return 0;
		}
		return _0024Io.CurLevel.Level;
	}

	public bool _0024EtC(int p1)
	{
		if (_0024Io.CurLevel == null)
		{
			return false;
		}
		FaBaoForgeSlotInfo value = null;
		if (!_0024Io.CurLevel.ForgeSlotInfos.TryGetValue(p1, out value))
		{
			return false;
		}
		return value.Actived;
	}

	public FaBaoForgeSlotInfo _0024ftC(int p1)
	{
		if (_0024Io.CurLevel == null)
		{
			return null;
		}
		FaBaoForgeSlotInfo value = null;
		if (!_0024Io.CurLevel.ForgeSlotInfos.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public bool _0024FtC(int p1, out FaBaoSoulSlotInfo p2, out FaBaoSoulType p3)
	{
		p2 = null;
		p3 = FaBaoSoulType.FaBaoSoulType_Linbao;
		if (!_0024Io.SoulSlotInfos.TryGetValue(p1, out var value))
		{
			return false;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024jo.GetSoulSlotInfoById(p1);
		if (soulSlotInfoById == null)
		{
			return false;
		}
		p2 = value;
		p3 = soulSlotInfoById.SlotType;
		return true;
	}

	public FaBaoInstanceInfo _0024gtC()
	{
		return _0024Io;
	}

	public int _0024GtC()
	{
		return _0024Jo;
	}

	public string _0024htC()
	{
		return _0024Io.BtName;
	}

	public IEnumerable<int> _0024pSC()
	{
		return _0024Io.SkillIds;
	}

	public IEnumerable<int> _0024PSC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024qSC(int p1)
	{
	}

	public void _0024QSC(int p1)
	{
	}

	public bool _0024rSC(int p1, int p2)
	{
		return true;
	}

	public void _0024RSC(int p1)
	{
	}

	public void _0024sSC(int p1)
	{
	}

	public bool _0024SSC(int p1, int p2)
	{
		return true;
	}

	public List<int> _0024tSC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024TSC(int p1)
	{
	}

	public int _0024bSC()
	{
		return 0;
	}

	public void _0024BSC(int p1)
	{
	}
}
