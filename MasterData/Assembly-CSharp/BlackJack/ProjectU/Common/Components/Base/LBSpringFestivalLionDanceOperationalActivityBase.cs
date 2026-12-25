using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSpringFestivalLionDanceOperationalActivityBase : LBOperationalActivityBase, ILBSpringFestivalLionDanceOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly LionDanceInfo _0024dob;

	public LBSpringFestivalLionDanceOperationalActivityBase(OperationalActivityInfoBase p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024dob = (LionDanceInfo)p1;
	}

	public override void _0024Nke()
	{
		base._0024Nke();
		m_env._0024tle(this);
	}

	public int _0024Yke()
	{
		if (m_config.OperationalActivityParms.Count > 0)
		{
			return m_config.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public int _0024zke(int p1)
	{
		return _0024dob.LionDanceSongInfos.Find((LionDanceSongInfo lionDanceSongInfo) => lionDanceSongInfo.SongConfId == p1)?.HighestScore ?? 0;
	}

	public int _0024Zke()
	{
		return _0024dob.TodayLionDanceTimes;
	}

	public IEnumerable<int> _0024aKe()
	{
		return _0024dob.LionDanceSongInfos.Select((LionDanceSongInfo p1) => p1.SongConfId);
	}

	public int _0024AKe()
	{
		return _0024dob.AccumulateCompletedCount;
	}

	public IEnumerable<int> _0024bKe()
	{
		Dictionary<int, ConfigDataSpringFestivalLionDanceInfo> allConfigDataSpringFestivalLionDanceInfo = ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalLionDanceInfo();
		if (allConfigDataSpringFestivalLionDanceInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, ConfigDataSpringFestivalLionDanceInfo> item in allConfigDataSpringFestivalLionDanceInfo)
		{
			if (m_env._0024ple() > _0024Gke().AddSeconds(item.Value.UnlockTime))
			{
				yield return item.Value.ID;
			}
		}
	}

	public DateTime _0024BKe(int p1)
	{
		ConfigDataSpringFestivalLionDanceInfo configDataSpringFestivalLionDanceInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalLionDanceInfo(p1);
		if (configDataSpringFestivalLionDanceInfo == null)
		{
			return DateTime.MaxValue;
		}
		return _0024Gke().AddSeconds(configDataSpringFestivalLionDanceInfo.UnlockTime);
	}

	public IEnumerable<int> _0024cKe()
	{
		foreach (LionDanceSongInfo lionDanceSongInfo in _0024dob.LionDanceSongInfos)
		{
			yield return lionDanceSongInfo.SongConfId;
		}
	}
}
