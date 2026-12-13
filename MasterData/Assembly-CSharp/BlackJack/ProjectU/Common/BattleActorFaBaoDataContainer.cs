using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorFaBaoDataContainer : IBattleActorFaBaoDataContainer, ICommonActorFaBaoDataContainer, ICommonActorFaBaoBasicDataContainer, ICommonActorFaBaoForgeDataContainer, ICommonActorFaBaoSoulDataContainer, ICommonActorSkillDataContainer, ICommonActorBattlePowerDataContainer
{
	private readonly FaBaoInstanceInfo _0024do;

	private readonly ConfigDataFaBaoInfo _0024Do;

	private int _0024eo;

	public BattleActorFaBaoDataContainer(FaBaoInstanceInfo _1, int _1)
	{
		_0024do = _1;
		_0024Do = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_0024do.FaBaoId);
		_0024eo = _1;
	}

	public ConfigDataFaBaoInfo _0024esC()
	{
		return _0024Do;
	}

	public int _0024EsC()
	{
		return _0024do.FaBaoId;
	}

	public bool _0024fsC()
	{
		return true;
	}

	public int _0024FsC()
	{
		if (_0024do.CurLevel == null)
		{
			return 0;
		}
		return _0024do.CurLevel.Level;
	}

	public bool _0024gsC(int _1)
	{
		if (_0024do.CurLevel == null)
		{
			return false;
		}
		FaBaoForgeSlotInfo value = null;
		if (!_0024do.CurLevel.ForgeSlotInfos.TryGetValue(_1, out value))
		{
			return false;
		}
		return value.Actived;
	}

	public FaBaoForgeSlotInfo _0024GsC(int _1)
	{
		if (_0024do.CurLevel == null)
		{
			return null;
		}
		FaBaoForgeSlotInfo value = null;
		if (!_0024do.CurLevel.ForgeSlotInfos.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public bool _0024hsC(int _1, out FaBaoSoulSlotInfo _1, out FaBaoSoulType _1)
	{
		_1 = null;
		_1 = FaBaoSoulType.FaBaoSoulType_Linbao;
		if (!_0024do.SoulSlotInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024Do.GetSoulSlotInfoById(_1);
		if (soulSlotInfoById == null)
		{
			return false;
		}
		_1 = value;
		_1 = soulSlotInfoById.SlotType;
		return true;
	}

	public FaBaoInstanceInfo _0024HsC()
	{
		return _0024do;
	}

	public int _0024isC()
	{
		return _0024eo;
	}

	public string _0024IsC()
	{
		return _0024do.BtName;
	}

	public IEnumerable<int> _0024QRC()
	{
		return _0024do.SkillIds;
	}

	public IEnumerable<int> _0024rRC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024RRC(int _1)
	{
	}

	public void _0024sRC(int _1)
	{
	}

	public bool _0024SRC(int _1, int _1)
	{
		return true;
	}

	public void _0024tRC(int _1)
	{
	}

	public void _0024TRC(int _1)
	{
	}

	public bool _0024uRC(int _1, int _1)
	{
		return true;
	}

	public List<int> _0024URC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public void _0024vRC(int _1)
	{
	}

	public int _0024CRC()
	{
		return 0;
	}

	public void _0024dRC(int _1)
	{
	}
}
