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

	public void UpdateView(int p1, BossChallengeExLevelInfo p2, StaticActor p3)
	{
		LevelId = p1;
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1);
		m_difficultyTxt.SetTextSafely(configDataBossChallengeExLevelInfo.LevelDifficulty.ToString());
		m_difficultyCtrl.SetToUIStateExtra((configDataBossChallengeExLevelInfo.LevelType == BossChallengeExLevelType.BossChallengeExLevelType_Easy) ? "Low" : "High");
		m_headCtrl.SetToUIStateExtra((p3 != null) ? "Normal" : "Empty");
		m_completeGroup.SetActiveSafely(p2.State == BossChallengeExLevelSate.Cleared);
		if (p3 != null)
		{
			int p4 = p3._0024IJC();
			UIUtility.SetSmallHeadIcon(m_headIconImage, m_qualityImage, p4);
			ActorSignCareerCtrl.SetInfo(p3, m_propertyDummy);
			m_levelValueText.text = p3._0024WgC().ToString();
			List<int> list = p3._0024TKC();
			if (p3._0024uKC() && list.Count > 0)
			{
				ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(list.get_Item(0));
				m_battleAssitIconImage.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
				m_battleAssitIconImage.SetActiveSafely(p2: true);
			}
			else
			{
				m_battleAssitIconImage.SetActiveSafely(p2: false);
			}
		}
	}

	public void UpdateSelect(int p1)
	{
		m_stateCtrl.SetToUIStateExtra((p1 == LevelId) ? "Select" : "Unselect");
	}
}
