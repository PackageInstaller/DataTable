using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompSoul : FaBaoActorCompBase, IFaBaoActorCompSoul, ICommonActorComp, IFaBaoActorSoul
{
	private readonly IFaBaoActorSoulDataContainer _0024oXA;

	private IFaBaoActorCompBasic _0024OXA;

	private ICommonActorCompFaBao _0024pXA;

	public FaBaoActorCompSoul(IFaBaoActorCompOwner _1, IFaBaoActorSoulDataContainer _1)
		: base(_1)
	{
		_0024oXA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024pXA = m_owner._0024tAC();
		_0024OXA = m_owner._0024Hld();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		return true;
	}

	public bool _0024IKd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024pXA._0024QjC().GetSoulSlotInfoById(_1);
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024pXA._0024ZjC(_1, out var _2);
		if (faBaoSoulSlotInfo == null || soulSlotInfoById == null)
		{
			_1 = 13012;
			return false;
		}
		if (faBaoSoulSlotInfo.Unlock)
		{
			_1 = 13010;
			return false;
		}
		switch (_2)
		{
		case FaBaoSoulType.FaBaoSoulType_Point:
			_1 = soulSlotInfoById.GetPointLevelInfo(1);
			break;
		case FaBaoSoulType.FaBaoSoulType_Linbao:
			_1 = soulSlotInfoById.GetLinbaoSlotExtInfo();
			break;
		}
		if (_1 == null)
		{
			_1 = 13012;
			return false;
		}
		if (_1.UnlockSkillPoint > _0024OXA._0024cKd())
		{
			_1 = 13020;
			return false;
		}
		return true;
	}

	public bool _0024jKd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024pXA._0024QjC().GetSoulSlotInfoById(_1);
		_0024pXA._0024ZjC(_1, out var _2);
		switch (_2)
		{
		case FaBaoSoulType.FaBaoSoulType_Point:
			_1 = soulSlotInfoById.GetPointLevelInfo(1);
			break;
		case FaBaoSoulType.FaBaoSoulType_Linbao:
			_1 = soulSlotInfoById.GetLinbaoSlotExtInfo();
			break;
		}
		if (_1 == null)
		{
			_1 = 13012;
			return false;
		}
		if (!_0024oXA._0024UKd(_1))
		{
			_1 = 13010;
			return false;
		}
		_0024OXA._0024CKd(_1.UnlockSkillPoint);
		_0024pXA._0024SjC(_1);
		return true;
	}

	public bool _0024JKd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024pXA._0024QjC().GetSoulSlotInfoById(_1);
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024pXA._0024ZjC(_1, out var _2);
		if (faBaoSoulSlotInfo == null || soulSlotInfoById == null || _2 != FaBaoSoulType.FaBaoSoulType_Point)
		{
			_1 = 13012;
			return false;
		}
		if (!faBaoSoulSlotInfo.Unlock)
		{
			_1 = 13011;
			return false;
		}
		int num = faBaoSoulSlotInfo.PointLevel + 1;
		if (num > soulSlotInfoById.GetPointLevelNum())
		{
			_1 = 13015;
			return false;
		}
		_1 = soulSlotInfoById.GetPointLevelInfo(num);
		if (_1 == null)
		{
			_1 = 13012;
			return false;
		}
		if (_1.UnlockSkillPoint > _0024OXA._0024cKd())
		{
			_1 = 13020;
			return false;
		}
		return true;
	}

	public bool _0024kKd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024JKd(_1, out _1, out _1))
		{
			return false;
		}
		if (!_0024oXA._0024vKd(_1, _1.Level))
		{
			_1 = 13017;
			return false;
		}
		_0024OXA._0024CKd(_1.UnlockSkillPoint);
		_0024pXA._0024tjC(_1, _1.Level);
		return true;
	}

	public bool _0024KKd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1)
	{
		_1 = 0;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024pXA._0024QjC().GetSoulSlotInfoById(_1);
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024pXA._0024ZjC(_1, out var _2);
		if (faBaoSoulSlotInfo == null || soulSlotInfoById == null || _2 != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			_1 = 13012;
			return false;
		}
		if (!faBaoSoulSlotInfo.Unlock)
		{
			_1 = 13011;
			return false;
		}
		if (_1 == null && faBaoSoulSlotInfo.LinbaoHandBookId <= 0)
		{
			_1 = 13021;
			return false;
		}
		return true;
	}

	public bool _0024lKd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024pXA._0024ZjC(_1, out var _);
		_1 = faBaoSoulSlotInfo.LinbaoHandBookId;
		int linbaoId = faBaoSoulSlotInfo.LinbaoId;
		if (!_0024oXA._0024VKd(_1, _1))
		{
			_1 = 13022;
			return false;
		}
		_0024pXA._0024TjC(_1, _1, linbaoId);
		return true;
	}

	public bool _0024LKd(int _1, int _1, out int _1)
	{
		_1 = 0;
		int num = 0;
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = null;
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024pXA._0024QjC().SoulSlotInfos)
		{
			faBaoSoulSlotInfo = _0024pXA._0024ZjC(soulSlotInfo.ID, out var _2);
			if (faBaoSoulSlotInfo == null || _2 != FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				faBaoSoulSlotInfo = null;
			}
			else if (faBaoSoulSlotInfo.LinbaoHandBookId == _1)
			{
				num = soulSlotInfo.ID;
				break;
			}
		}
		if (faBaoSoulSlotInfo == null)
		{
			_1 = 13012;
			return false;
		}
		int linbaoHandBookId = faBaoSoulSlotInfo.LinbaoHandBookId;
		int linbaoId = faBaoSoulSlotInfo.LinbaoId;
		if (!_0024oXA._0024wKd(num, _1, _1))
		{
			_1 = 13023;
			return false;
		}
		_0024pXA._0024ujC(num, linbaoHandBookId, linbaoId);
		return true;
	}

	public bool _0024mKd(int _1)
	{
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024pXA._0024QjC().SoulSlotInfos)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024pXA._0024ZjC(soulSlotInfo.ID, out var _2);
			if (faBaoSoulSlotInfo != null && _2 == FaBaoSoulType.FaBaoSoulType_Linbao && faBaoSoulSlotInfo.LinbaoHandBookId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> _0024MKd()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024pXA._0024QjC().SoulSlotInfos)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024pXA._0024ZjC(soulSlotInfo.ID, out var );
			if (faBaoSoulSlotInfo != null &&  == FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				list.Add(faBaoSoulSlotInfo.LinbaoHandBookId);
			}
		}
		return list;
	}
}
