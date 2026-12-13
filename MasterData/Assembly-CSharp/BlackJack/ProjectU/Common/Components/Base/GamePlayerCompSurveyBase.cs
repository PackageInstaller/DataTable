using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSurveyBase : GamePlayerCompBase, IGamePlayerCompSurveyBase, IGamePlayerComp, IGamePlayerSurveyBase
{
	private ISurveyDataContainerBase _0024VMb;

	private IGamePlayerCompBasicCtxBase _0024wMb;

	private IGamePlayerCompBagBase _0024WMb;

	protected GamePlayerCompSurveyBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Survey";
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024VMb = _0024kPB()._0024ELd();
		_0024wMb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024WMb = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		_0024wMb.EventOnPlayerLevelUp += (int num) =>
		{
			List<int> list = new List<int>();
			DateTime dateTime = _0024wMb._0024Jpd();
			foreach (Survey item in _0024VMb._0024LBE())
			{
				if (num > item.EndLevel)
				{
					list.Add(item.Id);
				}
				else
				{
					_0024vGc(item, dateTime);
				}
			}
			foreach (int item2 in list)
			{
				_0024VMb._0024NBE(item2);
				_0024lPB("RemoveSurvey id={0} over endlevel.", item2);
			}
		};
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		List<int> list = new List<int>();
		DateTime dateTime = _0024wMb._0024Jpd();
		foreach (Survey item in _0024VMb._0024LBE())
		{
			if (dateTime > item.EndTime)
			{
				list.Add(item.Id);
			}
			else
			{
				_0024vGc(item, dateTime);
			}
		}
		foreach (int item2 in list)
		{
			_0024VMb._0024NBE(item2);
			_0024lPB("RemoveSurvey id={0} expire.", item2);
		}
	}

	public bool _0024XSD(int _1, out int _1)
	{
		_1 = 0;
		Survey survey = _0024VMb._0024lBE(_1);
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
		if (_0024WMb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public virtual void _0024ySD(int _1, bool _1)
	{
		_0024VMb._0024oBE(_1, _1);
	}

	protected void _0024UGc(int _1)
	{
		_0024VMb._0024nBE(_1);
	}

	protected void _0024vGc(Survey _1, DateTime _1)
	{
		if (_1 != null && _1.Status <= SurveyStatus.Locked)
		{
			int num = _0024wMb._0024VdD();
			if (!(_1 < _1.StartTime) && !(_1 > _1.EndTime) && num >= _1.StartLevel && num <= _1.EndLevel)
			{
				_0024VMb._0024pBE(_1.Id, SurveyStatus.WaitForGetReward);
				_0024lPB("NewSurvey id={0}.", _1.Id);
			}
		}
	}

	protected void _0024VGc(int _1)
	{
		List<int> list = new List<int>();
		DateTime dateTime = _0024wMb._0024Jpd();
		foreach (Survey item in _0024VMb._0024LBE())
		{
			if (_1 > item.EndLevel)
			{
				list.Add(item.Id);
			}
			else
			{
				_0024vGc(item, dateTime);
			}
		}
		foreach (int item2 in list)
		{
			_0024VMb._0024NBE(item2);
			_0024lPB("RemoveSurvey id={0} over endlevel.", item2);
		}
	}
}
