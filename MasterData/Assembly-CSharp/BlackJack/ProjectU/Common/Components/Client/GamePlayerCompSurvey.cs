using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSurvey : GamePlayerCompSurveyBase, IGamePlayerCompSurvey, IGamePlayerCompSurveyBase, IGamePlayerComp, IGamePlayerSurveyBase, IGamePlayerSurvey
{
	private ISurveyDataContainer _0024wdb;

	public GamePlayerCompSurvey(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024wdb = _0024kPB()._0024ELd() as ISurveyDataContainer;
		return true;
	}

	public void _0024oXd(int _1)
	{
		_0024UGc(_1);
	}

	public void _0024OXd(Survey _1)
	{
		_0024wdb._0024mBE(_1);
	}

	public void _0024pXd(Survey _1)
	{
		_0024wdb._0024mBE(_1);
	}

	public void _0024PXd(int _1, bool _1)
	{
		_0024wdb._0024oBE(_1, _1);
	}

	public Survey _0024qXd()
	{
		List<Survey> list = _0024wdb._0024LBE();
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
