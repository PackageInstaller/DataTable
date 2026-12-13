using System;
using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ResourceDataSectionBase : DataSection
{
	protected List<MonthCard> m_monthCards = new List<MonthCard>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Resource;
	}

	public override void ClearInitedData()
	{
		m_monthCards.Clear();
	}

	public void _0024urc(int _1, DateTime _1)
	{
		MonthCard monthCard = _0024vrc(_1);
		if (monthCard == null)
		{
			monthCard = new MonthCard();
			monthCard.CardId = _1;
			m_monthCards.Add(monthCard);
		}
		monthCard.ExpiredTime = _1;
		monthCard.IsSendBeforeExpireMail = false;
		monthCard.IsSendAfterExpireMail = false;
		m_monthCards.Sort((MonthCard monthCard2, MonthCard monthCard3) => TimeCaculate.AscendTimeCallBack(monthCard2.ExpiredTime, monthCard3.ExpiredTime));
		_0024scd();
	}

	public void _0024Urc(int _1)
	{
		MonthCard monthCard = _0024vrc(_1);
		if (monthCard != null)
		{
			monthCard.ExpiredTime = DateTime.MinValue;
			m_monthCards.Sort((MonthCard monthCard2, MonthCard monthCard3) => TimeCaculate.AscendTimeCallBack(monthCard2.ExpiredTime, monthCard3.ExpiredTime));
			_0024scd();
		}
	}

	public MonthCard _0024vrc(int _1)
	{
		return m_monthCards.Find((MonthCard monthCard) => monthCard.CardId == _1);
	}

	public List<MonthCard> _0024Vrc()
	{
		return m_monthCards;
	}

	public IEnumerable<MonthCard> _0024wrc(DateTime _1)
	{
		List<MonthCard> list = new List<MonthCard>();
		foreach (MonthCard monthCard in m_monthCards)
		{
			if (monthCard.ExpiredTime > _1)
			{
				list.Add(monthCard);
			}
		}
		return list;
	}
}
