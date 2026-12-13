using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSurveyBase : GamePlayerCompBase, IGamePlayerCompSurveyBase, IGamePlayerComp, IGamePlayerSurveyBase
{
	private ISurveyDataContainerBase _0024wpb;

	private IGamePlayerCompBasicCtxBase _0024Wpb;

	private IGamePlayerCompBagBase _0024xpb;

	protected GamePlayerCompSurveyBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Survey";
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024wpb = _0024fQB()._0024Hqd();
		_0024Wpb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024xpb = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		_0024Wpb.EventOnPlayerLevelUp += (int num) =>
		{
			List<int> list = new List<int>();
			DateTime dateTime = _0024Wpb._0024NTd();
			foreach (Survey item in _0024wpb._0024uiE())
			{
				if (num > item.EndLevel)
				{
					list.Add(item.Id);
				}
				else
				{
					_0024Ujc(item, dateTime);
				}
			}
			foreach (int item2 in list)
			{
				_0024wpb._0024wiE(item2);
				_0024gQB("RemoveSurvey id={0} over endlevel.", item2);
			}
		};
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		List<int> list = new List<int>();
		DateTime dateTime = _0024Wpb._0024NTd();
		foreach (Survey item in _0024wpb._0024uiE())
		{
			if (dateTime > item.EndTime)
			{
				list.Add(item.Id);
			}
			else
			{
				_0024Ujc(item, dateTime);
			}
		}
		foreach (int item2 in list)
		{
			_0024wpb._0024wiE(item2);
			_0024gQB("RemoveSurvey id={0} expire.", item2);
		}
	}

	public bool _0024pyD(int _1, out int _1)
	{
		_1 = 0;
		Survey survey = _0024wpb._0024TiE(_1);
		if (survey == null)
		{
			_1 = 5301;
			return false;
		}
		if (survey.Status != SurveyStatus.WaitForGetReward)
		{
			_1 = 5304;
			return false;
		}
		if (_0024xpb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public virtual void _0024PyD(int _1, bool _1)
	{
		_0024wpb._0024WiE(_1, _1);
	}

	protected void _0024ujc(int _1)
	{
		_0024wpb._0024ViE(_1);
	}

	protected void _0024Ujc(Survey _1, DateTime _1)
	{
		if (_1 != null && _1.Status <= SurveyStatus.Locked)
		{
			int num = _0024Wpb._0024uiD();
			if (!(_1 < _1.StartTime) && !(_1 > _1.EndTime) && num >= _1.StartLevel && num <= _1.EndLevel)
			{
				_0024wpb._0024XiE(_1.Id, SurveyStatus.WaitForGetReward);
				_0024gQB("NewSurvey id={0}.", _1.Id);
			}
		}
	}

	protected void _0024vjc(int _1)
	{
		List<int> list = new List<int>();
		DateTime dateTime = _0024Wpb._0024NTd();
		foreach (Survey item in _0024wpb._0024uiE())
		{
			if (_1 > item.EndLevel)
			{
				list.Add(item.Id);
			}
			else
			{
				_0024Ujc(item, dateTime);
			}
		}
		foreach (int item2 in list)
		{
			_0024wpb._0024wiE(item2);
			_0024gQB("RemoveSurvey id={0} over endlevel.", item2);
		}
	}
}
