using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSpringFestivalLionDanceOperationalActivityBase : LBOperationalActivityBase, ILBSpringFestivalLionDanceOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly LionDanceInfo _0024FNb;

	public LBSpringFestivalLionDanceOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024FNb = (LionDanceInfo)_1;
	}

	public override void _0024YIe()
	{
		base._0024YIe();
		m_env._0024eke(this);
	}

	public int _0024Jje()
	{
		if (m_config.OperationalActivityParms.Count > 0)
		{
			return m_config.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public int _0024kje(int _1)
	{
		return _0024FNb.LionDanceSongInfos.Find((LionDanceSongInfo lionDanceSongInfo) => lionDanceSongInfo.SongConfId == _1)?.HighestScore ?? 0;
	}

	public int _0024Kje()
	{
		return _0024FNb.TodayLionDanceTimes;
	}

	public IEnumerable<int> _0024lje()
	{
		return _0024FNb.LionDanceSongInfos.Select((LionDanceSongInfo lionDanceSongInfo) => lionDanceSongInfo.SongConfId);
	}

	public int _0024Lje()
	{
		return _0024FNb.AccumulateCompletedCount;
	}

	public IEnumerable<int> _0024mje()
	{
		Dictionary<int, ConfigDataSpringFestivalLionDanceInfo> allConfigDataSpringFestivalLionDanceInfo = ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalLionDanceInfo();
		if (allConfigDataSpringFestivalLionDanceInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<int, ConfigDataSpringFestivalLionDanceInfo> item in allConfigDataSpringFestivalLionDanceInfo)
		{
			if (m_env._0024ake() > _0024RIe().AddSeconds(item.Value.UnlockTime))
			{
				yield return item.Value.ID;
			}
		}
	}

	public DateTime _0024Mje(int _1)
	{
		ConfigDataSpringFestivalLionDanceInfo configDataSpringFestivalLionDanceInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalLionDanceInfo(_1);
		if (configDataSpringFestivalLionDanceInfo == null)
		{
			return DateTime.MaxValue;
		}
		return _0024RIe().AddSeconds(configDataSpringFestivalLionDanceInfo.UnlockTime);
	}

	public IEnumerable<int> _0024nje()
	{
		foreach (LionDanceSongInfo lionDanceSongInfo in _0024FNb.LionDanceSongInfos)
		{
			yield return lionDanceSongInfo.SongConfId;
		}
	}
}
