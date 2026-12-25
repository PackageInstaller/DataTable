using System;
using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ResourceDataSectionBase : DataSection
{
	protected List<MonthCard> m_monthCards = new List<MonthCard>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Resource;
	}

	public override void ClearInitedData()
	{
		m_monthCards.Clear();
	}

	public void _0024kWc(int p1, DateTime p2)
	{
		MonthCard monthCard = _0024lWc(p1);
		if (monthCard == null)
		{
			monthCard = new MonthCard();
			monthCard.CardId = p1;
			m_monthCards.Add(monthCard);
		}
		monthCard.ExpiredTime = p2;
		monthCard.IsSendBeforeExpireMail = false;
		monthCard.IsSendAfterExpireMail = false;
		m_monthCards.Sort((MonthCard monthCard2, MonthCard monthCard3) => TimeCaculate.AscendTimeCallBack(monthCard2.ExpiredTime, monthCard3.ExpiredTime));
		_0024wHd();
	}

	public void _0024KWc(int p1)
	{
		MonthCard monthCard = _0024lWc(p1);
		if (monthCard != null)
		{
			monthCard.ExpiredTime = DateTime.MinValue;
			m_monthCards.Sort((MonthCard monthCard2, MonthCard monthCard3) => TimeCaculate.AscendTimeCallBack(monthCard2.ExpiredTime, monthCard3.ExpiredTime));
			_0024wHd();
		}
	}

	public MonthCard _0024lWc(int p1)
	{
		return m_monthCards.Find((MonthCard monthCard) => monthCard.CardId == p1);
	}

	public List<MonthCard> _0024LWc()
	{
		return m_monthCards;
	}

	public IEnumerable<MonthCard> _0024mWc(DateTime p1)
	{
		List<MonthCard> list = new List<MonthCard>();
		foreach (MonthCard monthCard in m_monthCards)
		{
			if (monthCard.ExpiredTime > p1)
			{
				list.Add(monthCard);
			}
		}
		return list;
	}
}
