using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoActorCompSoul : FaBaoActorCompBase, IFaBaoActorCompSoul, ICommonActorComp, IFaBaoActorSoul
{
	private readonly IFaBaoActorSoulDataContainer _0024Cab;

	private IFaBaoActorCompBasic _0024dab;

	private ICommonActorCompFaBao _0024Dab;

	public FaBaoActorCompSoul(IFaBaoActorCompOwner p1, IFaBaoActorSoulDataContainer p2)
		: base(p1)
	{
		_0024Cab = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024Dab = m_owner._0024KgC();
		_0024dab = m_owner._0024MQd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	public bool _0024Nqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3)
	{
		p3 = 0;
		p2 = null;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024Dab._0024LOC().GetSoulSlotInfoById(p1);
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024Dab._0024UOC(p1, out var p4);
		if (faBaoSoulSlotInfo == null || soulSlotInfoById == null)
		{
			p3 = 13012;
			return false;
		}
		if (faBaoSoulSlotInfo.Unlock)
		{
			p3 = 13010;
			return false;
		}
		switch (p4)
		{
		case FaBaoSoulType.FaBaoSoulType_Point:
			p2 = soulSlotInfoById.GetPointLevelInfo(1);
			break;
		case FaBaoSoulType.FaBaoSoulType_Linbao:
			p2 = soulSlotInfoById.GetLinbaoSlotExtInfo();
			break;
		}
		if (p2 == null)
		{
			p3 = 13012;
			return false;
		}
		if (p2.UnlockSkillPoint > _0024dab._0024hqd())
		{
			p3 = 13020;
			return false;
		}
		return true;
	}

	public bool _0024oqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3)
	{
		p3 = 0;
		p2 = null;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024Dab._0024LOC().GetSoulSlotInfoById(p1);
		_0024Dab._0024UOC(p1, out var p4);
		switch (p4)
		{
		case FaBaoSoulType.FaBaoSoulType_Point:
			p2 = soulSlotInfoById.GetPointLevelInfo(1);
			break;
		case FaBaoSoulType.FaBaoSoulType_Linbao:
			p2 = soulSlotInfoById.GetLinbaoSlotExtInfo();
			break;
		}
		if (p2 == null)
		{
			p3 = 13012;
			return false;
		}
		if (!_0024Cab._0024Zqd(p1))
		{
			p3 = 13010;
			return false;
		}
		_0024dab._0024Hqd(p2.UnlockSkillPoint);
		_0024Dab._0024NOC(p1);
		return true;
	}

	public bool _0024Oqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3)
	{
		p3 = 0;
		p2 = null;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024Dab._0024LOC().GetSoulSlotInfoById(p1);
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024Dab._0024UOC(p1, out var p4);
		if (faBaoSoulSlotInfo == null || soulSlotInfoById == null || p4 != FaBaoSoulType.FaBaoSoulType_Point)
		{
			p3 = 13012;
			return false;
		}
		if (!faBaoSoulSlotInfo.Unlock)
		{
			p3 = 13011;
			return false;
		}
		int num = faBaoSoulSlotInfo.PointLevel + 1;
		if (num > soulSlotInfoById.GetPointLevelNum())
		{
			p3 = 13015;
			return false;
		}
		p2 = soulSlotInfoById.GetPointLevelInfo(num);
		if (p2 == null)
		{
			p3 = 13012;
			return false;
		}
		if (p2.UnlockSkillPoint > _0024dab._0024hqd())
		{
			p3 = 13020;
			return false;
		}
		return true;
	}

	public bool _0024pqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3)
	{
		p3 = 0;
		p2 = null;
		if (!_0024Oqd(p1, out p2, out p3))
		{
			return false;
		}
		if (!_0024Cab._0024aQd(p1, p2.Level))
		{
			p3 = 13017;
			return false;
		}
		_0024dab._0024Hqd(p2.UnlockSkillPoint);
		_0024Dab._0024oOC(p1, p2.Level);
		return true;
	}

	public bool _0024Pqd(int p1, FaBaoLinbaoHandBookInfo p2, out int p3)
	{
		p3 = 0;
		ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = _0024Dab._0024LOC().GetSoulSlotInfoById(p1);
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024Dab._0024UOC(p1, out var p4);
		if (faBaoSoulSlotInfo == null || soulSlotInfoById == null || p4 != FaBaoSoulType.FaBaoSoulType_Linbao)
		{
			p3 = 13012;
			return false;
		}
		if (!faBaoSoulSlotInfo.Unlock)
		{
			p3 = 13011;
			return false;
		}
		if (p2 == null && faBaoSoulSlotInfo.LinbaoHandBookId <= 0)
		{
			p3 = 13021;
			return false;
		}
		return true;
	}

	public bool _0024qqd(int p1, FaBaoLinbaoHandBookInfo p2, out int p3, out int p4)
	{
		p4 = 0;
		p3 = 0;
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024Dab._0024UOC(p1, out var _);
		p3 = faBaoSoulSlotInfo.LinbaoHandBookId;
		int linbaoId = faBaoSoulSlotInfo.LinbaoId;
		if (!_0024Cab._0024AQd(p1, p2))
		{
			p4 = 13022;
			return false;
		}
		_0024Dab._0024OOC(p1, p3, linbaoId);
		return true;
	}

	public bool _0024Qqd(int p1, int p2, out int p3)
	{
		p3 = 0;
		int p4 = 0;
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = null;
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024Dab._0024LOC().SoulSlotInfos)
		{
			faBaoSoulSlotInfo = _0024Dab._0024UOC(soulSlotInfo.ID, out var p5);
			if (faBaoSoulSlotInfo == null || p5 != FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				faBaoSoulSlotInfo = null;
			}
			else if (faBaoSoulSlotInfo.LinbaoHandBookId == p1)
			{
				p4 = soulSlotInfo.ID;
				break;
			}
		}
		if (faBaoSoulSlotInfo == null)
		{
			p3 = 13012;
			return false;
		}
		int linbaoHandBookId = faBaoSoulSlotInfo.LinbaoHandBookId;
		int linbaoId = faBaoSoulSlotInfo.LinbaoId;
		if (!_0024Cab._0024bQd(p4, p1, p2))
		{
			p3 = 13023;
			return false;
		}
		_0024Dab._0024pOC(p4, linbaoHandBookId, linbaoId);
		return true;
	}

	public bool _0024rqd(int p1)
	{
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024Dab._0024LOC().SoulSlotInfos)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024Dab._0024UOC(soulSlotInfo.ID, out var p2);
			if (faBaoSoulSlotInfo != null && p2 == FaBaoSoulType.FaBaoSoulType_Linbao && faBaoSoulSlotInfo.LinbaoHandBookId == p1)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> _0024Rqd()
	{
		List<int> list = new List<int>();
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024Dab._0024LOC().SoulSlotInfos)
		{
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _0024Dab._0024UOC(soulSlotInfo.ID, out var p);
			if (faBaoSoulSlotInfo != null && p == FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				list.Add(faBaoSoulSlotInfo.LinbaoHandBookId);
			}
		}
		return list;
	}
}
