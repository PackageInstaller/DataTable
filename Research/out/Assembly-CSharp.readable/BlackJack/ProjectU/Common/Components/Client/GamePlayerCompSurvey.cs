using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSurvey : GamePlayerCompSurveyBase, IGamePlayerCompSurvey, IGamePlayerCompSurveyBase, IGamePlayerComp, IGamePlayerSurveyBase, IGamePlayerSurvey
{
	private ISurveyDataContainer _0024qFb;

	public GamePlayerCompSurvey(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024qFb = _0024NrB()._0024Jrd() as ISurveyDataContainer;
		return true;
	}

	public void _0024aDD(int p1)
	{
		_0024ikc(p1);
	}

	public void _0024ADD(Survey p1)
	{
		_0024qFb._0024lJE(p1);
	}

	public void _0024bDD(Survey p1)
	{
		_0024qFb._0024lJE(p1);
	}

	public void _0024BDD(int p1, bool p2)
	{
		_0024qFb._0024nJE(p1, p2);
	}

	public Survey _0024cDD()
	{
		List<Survey> list = _0024qFb._0024KJE();
		list.Sort((Survey p1, Survey p2) => p1.Id.CompareTo(p2.Id));
		foreach (Survey item in list)
		{
			if (!item.IsHide && item.Status == SurveyStatus.WaitForGetReward)
			{
				return item;
			}
		}
		return null;
	}
}
