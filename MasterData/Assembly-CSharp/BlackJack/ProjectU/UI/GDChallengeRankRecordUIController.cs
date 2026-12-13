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

	public void ShowUI(GDTribulationBossBattleCompletedInfo _1, int _1, bool _1 = true)
	{
		if (_1)
		{
			m_mainStateCtrl.SetToUIStateExtra("Show");
		}
		if (_1 == null || _1.LevelRecordInfos.Count == 0)
		{
			return;
		}
		ConfigDataGDTribulationChallengeBattleInfo configDataGDTribulationChallengeBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeBattleInfo(_1);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationChallengeBattleInfo.BattleSceneIDS.get_Item(0).BattleSceneId);
		m_titleText.SetTextSafely(configDataBattleSceneInfo.SceneName);
		m_teamPool.Deactive();
		if (_1.LevelRecordInfos.TryGetValue(_1, out var value))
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

	public void CloseUI(Action _1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	private void OnHeroHeadClick(int _1)
	{
		ActionOnHeroHeadClick?.Invoke(_1);
	}

	private void OnBGBtnClick()
	{
		ActionOnBGBtnClick?.Invoke();
	}
}
