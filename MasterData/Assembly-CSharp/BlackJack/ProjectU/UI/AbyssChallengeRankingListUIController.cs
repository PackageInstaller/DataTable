using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AbyssChallengeRankingListUIController : RankingListUIController
{
	public event Action<RankingListPlayerInfo> EventOnSelfStrongCharClick;

	protected override void InitOnBindFieldsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<AbyssChallengeRankingListItemController>(ScrollPool.poolInfo[0].prefab);
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		m_selfItemCtrl = GameObjectUtility.AddControllerToGameObject<AbyssChallengeRankingListItemController>(SelfItem);
		m_selfItemCtrl.EventOnPlayerStrongCharClick = OnSelfStrongCharBtnClick;
	}

	protected void OnSelfStrongCharBtnClick(UIControllerBase _1)
	{
		if (EventOnSelfStrongCharClick != null && m_rankingListInfo != null && m_rankingListInfo.PlayerList != null)
		{
			RankingListPlayerInfo rankingListPlayerInfo = m_rankingListInfo.PlayerList.FirstOrDefault((RankingListPlayerInfo rankingListPlayerInfo2) => rankingListPlayerInfo2.UserSummary != null && rankingListPlayerInfo2.UserSummary.UserId == GameStaticVar.gamePlayer._0024PeD());
			if (rankingListPlayerInfo == null)
			{
				rankingListPlayerInfo = new RankingListPlayerInfo
				{
					UserSummary = new UserSummary
					{
						UserId = GameStaticVar.gamePlayer._0024PeD()
					}
				};
			}
			EventOnSelfStrongCharClick(rankingListPlayerInfo);
		}
	}
}
