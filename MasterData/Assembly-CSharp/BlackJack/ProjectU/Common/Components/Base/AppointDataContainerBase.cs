using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class AppointDataContainerBase : IAppointDataContainerBase
{
	private AppointDataSectionBase _0024eRb;

	public virtual void _0024TeD(AppointDataSectionBase _1)
	{
		_0024eRb = _1;
	}

	public void _0024ise(AppointInfo _1)
	{
		_0024eRb.CurAppointInfo = _1;
		_0024eRb._0024uGd();
	}

	public AppointInfo _0024Ise()
	{
		return _0024eRb.CurAppointInfo;
	}

	public void _0024jse(int _1)
	{
		_0024eRb.AutoUseEnergyFishCount = _1;
		_0024eRb._0024uGd();
	}

	public int _0024Jse()
	{
		return _0024eRb.AutoUseEnergyFishCount;
	}

	public void _0024kse(int _1)
	{
		_0024eRb.AutoUseBoxEnergyCount = _1;
		_0024eRb._0024uGd();
	}

	public int _0024Kse()
	{
		return _0024eRb.AutoUseBoxEnergyCount;
	}

	public void _0024lse(GameFunctionType _1, bool _1)
	{
		if (_1)
		{
			if (!_0024eRb.UseDailyRewardTimesFunctionTypeList.Contains(_1))
			{
				_0024eRb.UseDailyRewardTimesFunctionTypeList.Add(_1);
				_0024eRb._0024uGd();
			}
		}
		else if (_0024eRb.UseDailyRewardTimesFunctionTypeList.Remove(_1))
		{
			_0024eRb._0024uGd();
		}
	}

	public List<GameFunctionType> _0024Lse()
	{
		return _0024eRb.UseDailyRewardTimesFunctionTypeList;
	}

	public void _0024mse(GameFunctionType _1)
	{
		_0024eRb.PreferUseDailyRewardTimesFunctionType = _1;
		_0024eRb._0024uGd();
	}

	public GameFunctionType _0024Mse()
	{
		return _0024eRb.PreferUseDailyRewardTimesFunctionType;
	}

	public void _0024nse(GameFunctionType _1, int _1, int _1)
	{
		ulong appointUniqueLevelId = ConfigDataLoader.Instance.GetAppointUniqueLevelId(_1, _1);
		if (!_0024eRb.UniqueLevelId2PassRound.ContainsKey(appointUniqueLevelId) || _0024eRb.UniqueLevelId2PassRound.get_Item(appointUniqueLevelId) > _1)
		{
			_0024eRb.UniqueLevelId2PassRound.set_Item(appointUniqueLevelId, _1);
			_0024eRb._0024uGd();
		}
	}

	public int _0024Nse(GameFunctionType _1, int _1)
	{
		ulong appointUniqueLevelId = ConfigDataLoader.Instance.GetAppointUniqueLevelId(_1, _1);
		if (!_0024eRb.UniqueLevelId2PassRound.ContainsKey(appointUniqueLevelId))
		{
			return int.MaxValue;
		}
		return _0024eRb.UniqueLevelId2PassRound.get_Item(appointUniqueLevelId);
	}
}
