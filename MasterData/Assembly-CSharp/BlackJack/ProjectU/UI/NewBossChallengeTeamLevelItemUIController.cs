using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeTeamLevelItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_headCtrl;

	[AutoBind("./Detail/CompletedGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_completeGroup;

	[AutoBind("./Detail/DifficultyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyCtrl;

	[AutoBind("./Detail/DifficultyGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyTxt;

	[AutoBind("./Detail/HeadGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Detail/HeadGroup/HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIconImage;

	[AutoBind("./Detail/HeadGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./Detail/HeadGroup/BattleAsssitIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_battleAssitIconImage;

	[AutoBind("./Detail/HeadGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	public int LevelId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(int _1, BossChallengeExLevelInfo _1, StaticActor _1)
	{
		LevelId = _1;
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1);
		m_difficultyTxt.SetTextSafely(configDataBossChallengeExLevelInfo.LevelDifficulty.ToString());
		m_difficultyCtrl.SetToUIStateExtra((configDataBossChallengeExLevelInfo.LevelType == BossChallengeExLevelType.BossChallengeExLevelType_Easy) ? "Low" : "High");
		m_headCtrl.SetToUIStateExtra((_1 != null) ? "Normal" : "Empty");
		m_completeGroup.SetActiveSafely(_1.State == BossChallengeExLevelSate.Cleared);
		if (_1 != null)
		{
			int num = _1._0024MIC();
			UIUtility.SetSmallHeadIcon(m_headIconImage, m_qualityImage, num);
			ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
			m_levelValueText.text = _1._0024bFC().ToString();
			List<int> list = _1._0024wJC();
			if (_1._0024WJC() && list.Count > 0)
			{
				ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(list.get_Item(0));
				m_battleAssitIconImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
				m_battleAssitIconImage.SetActiveSafely(_1: true);
			}
			else
			{
				m_battleAssitIconImage.SetActiveSafely(_1: false);
			}
		}
	}

	public void UpdateSelect(int _1)
	{
		m_stateCtrl.SetToUIStateExtra((_1 == LevelId) ? "Select" : "Unselect");
	}
}
