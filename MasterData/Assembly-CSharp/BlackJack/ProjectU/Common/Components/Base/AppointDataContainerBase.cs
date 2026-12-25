using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class AppointDataContainerBase : IAppointDataContainerBase
{
	private AppointDataSectionBase _0024Asb;

	public virtual void _0024VfD(AppointDataSectionBase p1)
	{
		_0024Asb = p1;
	}

	public void _0024xte(AppointInfo p1)
	{
		_0024Asb.CurAppointInfo = p1;
		_0024Asb._0024wHd();
	}

	public AppointInfo _0024Xte()
	{
		return _0024Asb.CurAppointInfo;
	}

	public void _0024yte(int p1)
	{
		_0024Asb.AutoUseEnergyFishCount = p1;
		_0024Asb._0024wHd();
	}

	public int _0024Yte()
	{
		return _0024Asb.AutoUseEnergyFishCount;
	}

	public void _0024zte(int p1)
	{
		_0024Asb.AutoUseBoxEnergyCount = p1;
		_0024Asb._0024wHd();
	}

	public int _0024Zte()
	{
		return _0024Asb.AutoUseBoxEnergyCount;
	}

	public void _0024aTe(GameFunctionType p1, bool p2)
	{
		if (p2)
		{
			if (!_0024Asb.UseDailyRewardTimesFunctionTypeList.Contains(p1))
			{
				_0024Asb.UseDailyRewardTimesFunctionTypeList.Add(p1);
				_0024Asb._0024wHd();
			}
		}
		else if (_0024Asb.UseDailyRewardTimesFunctionTypeList.Remove(p1))
		{
			_0024Asb._0024wHd();
		}
	}

	public List<GameFunctionType> _0024ATe()
	{
		return _0024Asb.UseDailyRewardTimesFunctionTypeList;
	}

	public void _0024bTe(GameFunctionType p1)
	{
		_0024Asb.PreferUseDailyRewardTimesFunctionType = p1;
		_0024Asb._0024wHd();
	}

	public GameFunctionType _0024BTe()
	{
		return _0024Asb.PreferUseDailyRewardTimesFunctionType;
	}

	public void _0024cTe(GameFunctionType p1, int p2, int p3)
	{
		ulong appointUniqueLevelId = ConfigDataLoader.Instance.GetAppointUniqueLevelId(p1, p2);
		if (!_0024Asb.UniqueLevelId2PassRound.ContainsKey(appointUniqueLevelId) || _0024Asb.UniqueLevelId2PassRound.get_Item(appointUniqueLevelId) > p3)
		{
			_0024Asb.UniqueLevelId2PassRound.set_Item(appointUniqueLevelId, p3);
			_0024Asb._0024wHd();
		}
	}

	public int _0024CTe(GameFunctionType p1, int p2)
	{
		ulong appointUniqueLevelId = ConfigDataLoader.Instance.GetAppointUniqueLevelId(p1, p2);
		if (!_0024Asb.UniqueLevelId2PassRound.ContainsKey(appointUniqueLevelId))
		{
			return int.MaxValue;
		}
		return _0024Asb.UniqueLevelId2PassRound.get_Item(appointUniqueLevelId);
	}
}
