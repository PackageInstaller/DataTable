using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSpringFestivalLionDanceOperationalActivityBase : LBOperationalActivityBase, ILBSpringFestivalLionDanceOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly LionDanceInfo _0024flb;

	public LBSpringFestivalLionDanceOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024flb = (LionDanceInfo)_1;
	}

	public override void _0024MCe()
	{
		base._0024MCe();
		m_env._0024sDe(this);
	}

	public int _0024XCe()
	{
		if (m_config.OperationalActivityParms.Count > 0)
		{
			return m_config.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public int _0024yCe(int _1)
	{
		return _0024flb.LionDanceSongInfos.Find((LionDanceSongInfo lionDanceSongInfo) => lionDanceSongInfo.SongConfId == _1)?.HighestScore ?? 0;
	}

	public int _0024YCe()
	{
		return _0024flb.TodayLionDanceTimes;
	}

	public IEnumerable<int> _0024zCe()
	{
		return _0024flb.LionDanceSongInfos.Select((LionDanceSongInfo lionDanceSongInfo) => lionDanceSongInfo.SongConfId);
	}

	public int _0024ZCe()
	{
		return _0024flb.AccumulateCompletedCount;
	}

	public IEnumerable<int> _0024ade()
	{
		Dictionary<int, ConfigDataSpringFestivalLionDanceInfo> allConfigDataSpringFestivalLionDanceInfo = ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalLionDanceInfo();
		if (allConfigDataSpringFestivalLionDanceInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, ConfigDataSpringFestivalLionDanceInfo> item in allConfigDataSpringFestivalLionDanceInfo)
		{
			if (m_env._0024oDe() > _0024FCe().AddSeconds(item.Value.UnlockTime))
			{
				yield return item.Value.ID;
			}
		}
	}

	public DateTime _0024Ade(int _1)
	{
		ConfigDataSpringFestivalLionDanceInfo configDataSpringFestivalLionDanceInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalLionDanceInfo(_1);
		if (configDataSpringFestivalLionDanceInfo == null)
		{
			return DateTime.MaxValue;
		}
		return _0024FCe().AddSeconds(configDataSpringFestivalLionDanceInfo.UnlockTime);
	}

	public IEnumerable<int> _0024bde()
	{
		foreach (LionDanceSongInfo lionDanceSongInfo in _0024flb.LionDanceSongInfos)
		{
			yield return lionDanceSongInfo.SongConfId;
		}
	}
}
