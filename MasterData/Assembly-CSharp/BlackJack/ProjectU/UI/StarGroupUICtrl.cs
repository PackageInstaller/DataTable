using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class StarGroupUICtrl : UIControllerBase
{
	[AutoBind("./Star/StarImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_star0;

	[AutoBind("./Star01/StarImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_star1;

	[AutoBind("./Star02/StarImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_star2;

	[AutoBind("./Star03/StarImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_star3;

	[AutoBind("./Star04/StarImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_star4;

	[AutoBind("./Star05/StarImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_star5;

	public void UpdateStar(int _1)
	{
		m_star5.SetActiveSafely(_1 > 5);
		m_star4.SetActiveSafely(_1 > 4);
		m_star3.SetActiveSafely(_1 > 3);
		m_star2.SetActiveSafely(_1 > 2);
		m_star1.SetActiveSafely(_1 > 1);
		m_star0.SetActiveSafely(_1 > 0);
	}
}
