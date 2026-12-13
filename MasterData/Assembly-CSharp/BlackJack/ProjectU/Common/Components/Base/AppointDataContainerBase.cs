using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class AppointDataContainerBase : IAppointDataContainerBase
{
	private AppointDataSectionBase _0024HOb;

	public virtual void _0024wzd(AppointDataSectionBase _1)
	{
		_0024HOb = _1;
	}

	public void _0024oLe(AppointInfo _1)
	{
		_0024HOb.CurAppointInfo = _1;
		_0024HOb._0024scd();
	}

	public AppointInfo _0024OLe()
	{
		return _0024HOb.CurAppointInfo;
	}

	public void _0024pLe(int _1)
	{
		_0024HOb.AutoUseEnergyFishCount = _1;
		_0024HOb._0024scd();
	}

	public int _0024PLe()
	{
		return _0024HOb.AutoUseEnergyFishCount;
	}

	public void _0024qLe(int _1)
	{
		_0024HOb.AutoUseBoxEnergyCount = _1;
		_0024HOb._0024scd();
	}

	public int _0024QLe()
	{
		return _0024HOb.AutoUseBoxEnergyCount;
	}

	public void _0024rLe(GameFunctionType _1, bool _1)
	{
		if (_1)
		{
			if (!_0024HOb.UseDailyRewardTimesFunctionTypeList.Contains(_1))
			{
				_0024HOb.UseDailyRewardTimesFunctionTypeList.Add(_1);
				_0024HOb._0024scd();
			}
		}
		else if (_0024HOb.UseDailyRewardTimesFunctionTypeList.Remove(_1))
		{
			_0024HOb._0024scd();
		}
	}

	public List<GameFunctionType> _0024RLe()
	{
		return _0024HOb.UseDailyRewardTimesFunctionTypeList;
	}

	public void _0024sLe(GameFunctionType _1)
	{
		_0024HOb.PreferUseDailyRewardTimesFunctionType = _1;
		_0024HOb._0024scd();
	}

	public GameFunctionType _0024SLe()
	{
		return _0024HOb.PreferUseDailyRewardTimesFunctionType;
	}

	public void _0024tLe(GameFunctionType _1, int _1, int _1)
	{
		ulong appointUniqueLevelId = ConfigDataLoader.Instance.GetAppointUniqueLevelId(_1, _1);
		if (!_0024HOb.UniqueLevelId2PassRound.ContainsKey(appointUniqueLevelId) || _0024HOb.UniqueLevelId2PassRound.get_Item(appointUniqueLevelId) > _1)
		{
			_0024HOb.UniqueLevelId2PassRound.set_Item(appointUniqueLevelId, _1);
			_0024HOb._0024scd();
		}
	}

	public int _0024TLe(GameFunctionType _1, int _1)
	{
		ulong appointUniqueLevelId = ConfigDataLoader.Instance.GetAppointUniqueLevelId(_1, _1);
		if (!_0024HOb.UniqueLevelId2PassRound.ContainsKey(appointUniqueLevelId))
		{
			return int.MaxValue;
		}
		return _0024HOb.UniqueLevelId2PassRound.get_Item(appointUniqueLevelId);
	}
}
