using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSurvey : GamePlayerCompSurveyBase, IGamePlayerCompSurvey, IGamePlayerCompSurveyBase, IGamePlayerComp, IGamePlayerSurveyBase, IGamePlayerSurvey
{
	private ISurveyDataContainer _0024Sfb;

	public GamePlayerCompSurvey(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024Sfb = _0024fQB()._0024Hqd() as ISurveyDataContainer;
		return true;
	}

	public void _0024ycD(int _1)
	{
		_0024ujc(_1);
	}

	public void _0024YcD(Survey _1)
	{
		_0024Sfb._0024UiE(_1);
	}

	public void _0024zcD(Survey _1)
	{
		_0024Sfb._0024UiE(_1);
	}

	public void _0024ZcD(int _1, bool _1)
	{
		_0024Sfb._0024WiE(_1, _1);
	}

	public Survey _0024aCD()
	{
		List<Survey> list = _0024Sfb._0024uiE();
		list.Sort((Survey survey, Survey survey2) => survey.Id.CompareTo(survey2.Id));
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
