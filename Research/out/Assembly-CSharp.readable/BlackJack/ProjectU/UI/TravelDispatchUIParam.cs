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

	public TravelDispatchUIParam(TravelWayPointView p1, string p2, int p3 = 1)
	{
		WayPoint = p1;
		FromUI = p2;
		EnterPage = ((p3 != 1 && p3 != 2) ? 1 : p3);
	}
}
