using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSurveyBase : GamePlayerCompBase, IGamePlayerCompSurveyBase, IGamePlayerComp, IGamePlayerSurveyBase
{
	private ISurveyDataContainerBase _0024TPb;

	private IGamePlayerCompBasicCtxBase _0024uPb;

	private IGamePlayerCompBagBase _0024UPb;

	protected GamePlayerCompSurveyBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "Survey";
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024TPb = _0024NrB()._0024Jrd();
		_0024uPb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024UPb = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		_0024uPb.EventOnPlayerLevelUp += (int p1) =>
		{
			List<int> list = new List<int>();
			DateTime p2 = _0024uPb._0024PUd();
			foreach (Survey item in _0024TPb._0024KJE())
			{
				if (p1 > item.EndLevel)
				{
					list.Add(item.Id);
				}
				else
				{
					_0024Ikc(item, p2);
				}
			}
			foreach (int item2 in list)
			{
				_0024TPb._0024MJE(item2);
				_0024OrB("RemoveSurvey id={0} over endlevel.", item2);
			}
		};
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		List<int> list = new List<int>();
		DateTime dateTime = _0024uPb._0024PUd();
		foreach (Survey item in _0024TPb._0024KJE())
		{
			if (dateTime > item.EndTime)
			{
				list.Add(item.Id);
			}
			else
			{
				_0024Ikc(item, dateTime);
			}
		}
		foreach (int item2 in list)
		{
			_0024TPb._0024MJE(item2);
			_0024OrB("RemoveSurvey id={0} expire.", item2);
		}
	}

	public bool _0024rzD(int p1, out int p2)
	{
		p2 = 0;
		Survey survey = _0024TPb._0024kJE(p1);
		if (survey == null)
		{
			p2 = 5301;
			return false;
		}
		if (survey.Status != SurveyStatus.WaitForGetReward)
		{
			p2 = 5304;
			return false;
		}
		if (_0024UPb._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		return true;
	}

	public virtual void _0024RzD(int p1, bool p2)
	{
		_0024TPb._0024nJE(p1, p2);
	}

	protected void _0024ikc(int p1)
	{
		_0024TPb._0024mJE(p1);
	}

	protected void _0024Ikc(Survey p1, DateTime p2)
	{
		if (p1 != null && p1.Status <= SurveyStatus.Locked)
		{
			int num = _0024uPb._0024wjD();
			if (!(p2 < p1.StartTime) && !(p2 > p1.EndTime) && num >= p1.StartLevel && num <= p1.EndLevel)
			{
				_0024TPb._0024oJE(p1.Id, SurveyStatus.WaitForGetReward);
				_0024OrB("NewSurvey id={0}.", p1.Id);
			}
		}
	}

	protected void _0024jkc(int p1)
	{
		List<int> list = new List<int>();
		DateTime p2 = _0024uPb._0024PUd();
		foreach (Survey item in _0024TPb._0024KJE())
		{
			if (p1 > item.EndLevel)
			{
				list.Add(item.Id);
			}
			else
			{
				_0024Ikc(item, p2);
			}
		}
		foreach (int item2 in list)
		{
			_0024TPb._0024MJE(item2);
			_0024OrB("RemoveSurvey id={0} over endlevel.", item2);
		}
	}
}
