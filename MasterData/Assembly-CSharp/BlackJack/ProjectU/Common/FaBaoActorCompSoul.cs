using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompSoul : FaBaoActorCompBase, IFaBaoActorCompSoul, ICommonActorComp, IFaBaoActorSoul
{
	private readonly IFaBaoActorSoulDataContainer _0024fZA;

	private IFaBaoActorCompBasic _0024FZA;

	private ICommonActorCompFaBao _0024gZA;

	public FaBaoActorCompSoul(IFaBaoActorCompOwner _1, IFaBaoActorSoulDataContainer _1)
		: base(_1)
	{
		_0024fZA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024gZA = m_owner._0024pfC();
		_0024FZA = m_owner._0024KPd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		return true;
	}

	public bool _0024Lpd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024gZA._0024nNC().GetSoulSlotInfoById(_1);
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024gZA._0024wNC(_1, out var _2);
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
		if (_1.UnlockSkillPoint > _0024FZA._0024fpd())
		{
			_1 = 13020;
			return false;
		}
		return true;
	}

	public bool _0024mpd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024gZA._0024nNC().GetSoulSlotInfoById(_1);
		_0024gZA._0024wNC(_1, out var _2);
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
		if (!_0024fZA._0024Xpd(_1))
		{
			_1 = 13010;
			return false;
		}
		_0024FZA._0024Fpd(_1.UnlockSkillPoint);
		_0024gZA._0024pNC(_1);
		return true;
	}

	public bool _0024Mpd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024gZA._0024nNC().GetSoulSlotInfoById(_1);
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024gZA._0024wNC(_1, out var _2);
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
		if (_1.UnlockSkillPoint > _0024FZA._0024fpd())
		{
			_1 = 13020;
			return false;
		}
		return true;
	}

	public bool _0024npd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		if (!_0024Mpd(_1, out _1, out _1))
		{
			return false;
		}
		if (!_0024fZA._0024ypd(_1, _1.Level))
		{
			_1 = 13017;
			return false;
		}
		_0024FZA._0024Fpd(_1.UnlockSkillPoint);
		_0024gZA._0024PNC(_1, _1.Level);
		return true;
	}

	public bool _0024Npd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1)
	{
		_1 = 0;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024gZA._0024nNC().GetSoulSlotInfoById(_1);
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024gZA._0024wNC(_1, out var _2);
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

	public bool _0024opd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024gZA._0024wNC(_1, out var _);
		_1 = faBaoSoulSlotInfo.LinbaoHandBookId;
		int linbaoId = faBaoSoulSlotInfo.LinbaoId;
		if (!_0024fZA._0024Ypd(_1, _1))
		{
			_1 = 13022;
			return false;
		}
		_0024gZA._0024qNC(_1, _1, linbaoId);
		return true;
	}

	public bool _0024Opd(int _1, int _1, out int _1)
	{
		_1 = 0;
		int num = 0;
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = null;
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024gZA._0024nNC().SoulSlotInfos)
		{
			faBaoSoulSlotInfo = _0024gZA._0024wNC(soulSlotInfo.ID, out var _2);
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
		if (!_0024fZA._0024zpd(num, _1, _1))
		{
			_1 = 13023;
			return false;
		}
		_0024gZA._0024QNC(num, linbaoHandBookId, linbaoId);
		return true;
	}

	public bool _0024ppd(int _1)
	{
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024gZA._0024nNC().SoulSlotInfos)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024gZA._0024wNC(soulSlotInfo.ID, out var _2);
			if (faBaoSoulSlotInfo != null && _2 == FaBaoSoulType.FaBaoSoulType_Linbao && faBaoSoulSlotInfo.LinbaoHandBookId == _1)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> _0024Ppd()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024gZA._0024nNC().SoulSlotInfos)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024gZA._0024wNC(soulSlotInfo.ID, out var );
			if (faBaoSoulSlotInfo != null &&  == FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				list.Add(faBaoSoulSlotInfo.LinbaoHandBookId);
			}
		}
		return list;
	}
}
