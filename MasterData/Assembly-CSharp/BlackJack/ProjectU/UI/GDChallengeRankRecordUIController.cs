using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDChallengeRankRecordUIController : UIControllerBase
{
	public Action ActionOnBGBtnClick;

	public Action<int> ActionOnHeroHeadClick;

	private GameObjectPool<GDChallengeRankCompleteTeamUICtrl> m_teamPool = new GameObjectPool<GDChallengeRankCompleteTeamUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/HeroScrollView/Viewport/Content/HeroGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_teamPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_teamPool.Setup(m_teamPrefab, m_teamPrefab.transform.parent.gameObject);
		m_blackBGButton.AddClickListener(OnBGBtnClick);
	}

	public void ShowUI(GDTribulationBossBattleCompletedInfo p1, int p2, bool p3 = true)
	{
		if (p3)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
		if (p1 == null || p1.LevelRecordInfos.Count == 0)
		{
			return;
		}
		ConfigDataGDTribulationChallengeBattleInfo configDataGDTribulationChallengeBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeBattleInfo(p2);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationChallengeBattleInfo.BattleSceneIDS.get_Item(0).BattleSceneId);
		m_titleText.SetTextSafely(configDataBattleSceneInfo.SceneName);
		m_teamPool.Deactive();
		if (p1.LevelRecordInfos.TryGetValue(p2, out var value))
		{
			value = value.OrderBy((GDTribulationBattleRecordInfo gDTribulationBattleRecordInfo) => gDTribulationBattleRecordInfo.Difficulty).ToList();
			for (int num = 0; num < value.Count; num++)
			{
				GDChallengeRankCompleteTeamUICtrl gDChallengeRankCompleteTeamUICtrl = m_teamPool.Allocate();
				gDChallengeRankCompleteTeamUICtrl.UpdateView(value.get_Item(num), num + 1);
				gDChallengeRankCompleteTeamUICtrl.ActionOnHeroHeadClick = OnHeroHeadClick;
			}
		}
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag)
			{
				p1?.Invoke();
			}
		});
	}

	private void OnHeroHeadClick(int p1)
	{
		ActionOnHeroHeadClick?.Invoke(p1);
	}

	private void OnBGBtnClick()
	{
		ActionOnBGBtnClick?.Invoke();
	}
}
