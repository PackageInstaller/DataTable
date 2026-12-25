using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleRankingRewardUIController : UIControllerBase
{
	private GameObjectPool<GuildBattleScoreRankRewardItemUIController> m_rewardItemPool = new GameObjectPool<GuildBattleScoreRankRewardItemUIController>();

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void InitItemPool(GameObject p1)
	{
		GameObjectUtility.AddControllerToGameObject<GuildBattleScoreRankRewardItemUIController>(p1);
		m_rewardItemPool.Setup(p1, m_rewardRoot);
	}

	public void UpdatePanel(GuildBattleGrade p1)
	{
		List<int> gradeRankRewardDropGroupIdList = GuildBattleUtil.GetGradeRankRewardDropGroupIdList(p1);
		m_rewardItemPool.Deactive();
		for (int i = 0; i < gradeRankRewardDropGroupIdList.Count; i++)
		{
			bool p2 = false;
			GuildBattleScoreRankRewardItemUIController guildBattleScoreRankRewardItemUIController = m_rewardItemPool.Allocate(out p2);
			if (p2)
			{
				guildBattleScoreRankRewardItemUIController.Init();
			}
			guildBattleScoreRankRewardItemUIController.UpdateItem(p1, i, GuildBattleUtil.GetRewardItemList(gradeRankRewardDropGroupIdList.get_Item(i)));
		}
	}
}
