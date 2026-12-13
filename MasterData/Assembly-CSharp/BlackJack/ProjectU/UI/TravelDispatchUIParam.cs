using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TravelDispatchUIParam
{
	public TravelWayPointView WayPoint;

	public string FromUI;

	public int EnterPage;

	public ConfigDataHomeTravelCityInfo CityVO => WayPoint.m_cityInfo;

	public RectTransform FocusTarget => WayPoint.BelongDummyPoint;

	public TravelWayPointViewBillboardSetting ViewSetting => WayPoint.m_viewSetting;

	public TravelDispatchUIParam(TravelWayPointView _1, string _1, int _1 = 1)
	{
		WayPoint = _1;
		FromUI = _1;
		EnterPage = ((_1 != 1 && _1 != 2) ? 1 : _1);
	}
}
