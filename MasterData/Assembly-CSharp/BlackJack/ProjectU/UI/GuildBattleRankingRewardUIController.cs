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

	public void InitItemPool(GameObject _1)
	{
		GameObjectUtility.AddControllerToGameObject<GuildBattleScoreRankRewardItemUIController>(_1);
		m_rewardItemPool.Setup(_1, m_rewardRoot);
	}

	public void UpdatePanel(GuildBattleGrade _1)
	{
		List<int> gradeRankRewardDropGroupIdList = GuildBattleUtil.GetGradeRankRewardDropGroupIdList(_1);
		m_rewardItemPool.Deactive();
		for (int i = 0; i < gradeRankRewardDropGroupIdList.Count; i++)
		{
			bool _2 = false;
			GuildBattleScoreRankRewardItemUIController guildBattleScoreRankRewardItemUIController = m_rewardItemPool.Allocate(out _2);
			if (_2)
			{
				guildBattleScoreRankRewardItemUIController.Init();
			}
			guildBattleScoreRankRewardItemUIController.UpdateItem(_1, i, GuildBattleUtil.GetRewardItemList(gradeRankRewardDropGroupIdList.get_Item(i)));
		}
	}
}
