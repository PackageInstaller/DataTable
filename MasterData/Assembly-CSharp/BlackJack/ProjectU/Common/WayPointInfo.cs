using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class WayPointInfo
{
	public WayPointState m_state;

	public int m_id;

	public List<int> m_completeEvents = new List<int>();

	[CompilerGenerated]
	private ConfigDataWayPointInfo _0024DwA;

	public bool m_needReUpdateState;

	public List<WorldWayPointEventInfo> OpeningEvents = new List<WorldWayPointEventInfo>();

	public ConfigDataWayPointInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024DwA;
		}
		[CompilerGenerated]
		set
		{
			_0024DwA = value;
		}
	}

	public WayPointInfo(int _1)
	{
		m_id = _1;
		m_state = WayPointState.Hide;
		Config = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
	}
}
