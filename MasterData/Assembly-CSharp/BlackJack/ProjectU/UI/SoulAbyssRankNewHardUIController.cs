using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssRankNewHardUIController : SoulAbyssRankUIController
{
	private Dictionary<int, int> m_rankKeyToSceneIdDic;

	public void InitSceneId(Dictionary<int, int> _1)
	{
		m_rankKeyToSceneIdDic = _1;
	}

	public override void BuildToggles(List<int> _1)
	{
		m_toggleList.Clear();
		m_ToggleBtnPool.Deactive();
		for (int i = 0; i < _1.Count && i < _1.Count; i++)
		{
			bool _2 = false;
			SoulAbyssRankLevelToggleCtrl soulAbyssRankLevelToggleCtrl = m_ToggleBtnPool.Allocate(out _2);
			if (_2)
			{
				soulAbyssRankLevelToggleCtrl.Init(OnToggleChange);
			}
			int value = 0;
			m_rankKeyToSceneIdDic.TryGetValue(_1.get_Item(i), out value);
			ConfigDataAbysslChallengeBattleSceneInfo configDataAbysslChallengeBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeBattleSceneInfo(value);
			soulAbyssRankLevelToggleCtrl.UpdateToggle(i, _1.get_Item(i), (configDataAbysslChallengeBattleSceneInfo != null) ? configDataAbysslChallengeBattleSceneInfo.Name : "");
			m_toggleList.Add(soulAbyssRankLevelToggleCtrl);
		}
	}
}
