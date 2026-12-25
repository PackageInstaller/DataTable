using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssRankNewHardUIController : SoulAbyssRankUIController
{
	private Dictionary<int, int> m_rankKeyToSceneIdDic;

	public void InitSceneId(Dictionary<int, int> p1)
	{
		m_rankKeyToSceneIdDic = p1;
	}

	public override void BuildToggles(List<int> p1)
	{
		m_toggleList.Clear();
		m_ToggleBtnPool.Deactive();
		for (int i = 0; i < p1.Count && i < p1.Count; i++)
		{
			bool p2 = false;
			SoulAbyssRankLevelToggleCtrl soulAbyssRankLevelToggleCtrl = m_ToggleBtnPool.Allocate(out p2);
			if (p2)
			{
				soulAbyssRankLevelToggleCtrl.Init(OnToggleChange);
			}
			int value = 0;
			m_rankKeyToSceneIdDic.TryGetValue(p1.get_Item(i), out value);
			ConfigDataAbysslChallengeBattleSceneInfo configDataAbysslChallengeBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattleSceneInfo(value);
			soulAbyssRankLevelToggleCtrl.UpdateToggle(i, p1.get_Item(i), (configDataAbysslChallengeBattleSceneInfo != null) ? configDataAbysslChallengeBattleSceneInfo.Name : "");
			m_toggleList.Add(soulAbyssRankLevelToggleCtrl);
		}
	}
}
