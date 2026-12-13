using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MonthCardTipUIController : MonoBehaviour
{
	private const int m_monthCardId = 2;

	public void Update()
	{
		if (GameStaticVar.gamePlayer != null)
		{
			MonthCard monthCard = GameStaticVar.gamePlayer._0024aZD(2);
			if (monthCard != null)
			{
				gameObject.SetActiveSafely(monthCard.ExpiredTime >= GameStaticVar.playerContext.GetCurrServerTime());
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}
}
