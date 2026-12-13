using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorFaBaoDataContainer : IBattleActorFaBaoDataContainer, ICommonActorFaBaoDataContainer, ICommonActorFaBaoBasicDataContainer, ICommonActorFaBaoForgeDataContainer, ICommonActorFaBaoSoulDataContainer, ICommonActorSkillDataContainer, ICommonActorBattlePowerDataContainer
{
	private readonly FaBaoInstanceInfo _0024Ho;

	private readonly ConfigDataFaBaoInfo _0024io;

	private int _0024Io;

	public BattleActorFaBaoDataContainer(FaBaoInstanceInfo _1, int _1)
	{
		_0024Ho = _1;
		_0024io = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_0024Ho.FaBaoId);
		_0024Io = _1;
	}

	public ConfigDataFaBaoInfo _0024hNC()
	{
		return _0024io;
	}

	public int _0024HNC()
	{
		return _0024Ho.FaBaoId;
	}

	public bool _0024iNC()
	{
		return true;
	}

	public int _0024INC()
	{
		if (_0024Ho.CurLevel == null)
		{
			return 0;
		}
		return _0024Ho.CurLevel.Level;
	}

	public bool _0024jNC(int _1)
	{
		if (_0024Ho.CurLevel == null)
		{
			return false;
		}
		FaBaoForgeSlotInfo value = null;
		if (!_0024Ho.CurLevel.ForgeSlotInfos.TryGetValue(_1, out value))
		{
			return false;
		}
		return value.Actived;
	}

	public FaBaoForgeSlotInfo _0024JNC(int _1)
	{
		if (_0024Ho.CurLevel == null)
		{
			return null;
		}
		FaBaoForgeSlotInfo value = null;
		if (!_0024Ho.CurLevel.ForgeSlotInfos.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public bool _0024kNC(int _1, out FaBaoSoulSlotInfo _1, out FaBaoSoulType _1)
	{
		_1 = null;
		_1 = FaBaoSoulType.FaBaoSoulType_Linbao;
		if (!_0024Ho.SoulSlotInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024io.GetSoulSlotInfoById(_1);
		if (soulSlotInfoById == null)
		{
			return false;
		}
		_1 = value;
		_1 = soulSlotInfoById.SlotType;
		return true;
	}

	public FaBaoInstanceInfo _0024KNC()
	{
		return _0024Ho;
	}

	public int _0024lNC()
	{
		return _0024Io;
	}

	public string _0024LNC()
	{
		return _0024Ho.BtName;
	}

	public IEnumerable<int> _0024TnC()
	{
		return _0024Ho.SkillIds;
	}

	public IEnumerable<int> _0024unC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024UnC(int _1)
	{
	}

	public void _0024vnC(int _1)
	{
	}

	public bool _0024VnC(int _1, int _1)
	{
		return true;
	}

	public void _0024wnC(int _1)
	{
	}

	public void _0024WnC(int _1)
	{
	}

	public bool _0024xnC(int _1, int _1)
	{
		return true;
	}

	public List<int> _0024XnC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024ynC(int _1)
	{
	}

	public int _0024FnC()
	{
		return 0;
	}

	public void _0024gnC(int _1)
	{
	}
}
