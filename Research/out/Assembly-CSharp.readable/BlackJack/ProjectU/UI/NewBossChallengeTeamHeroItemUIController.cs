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

public class NewBossChallengeTeamHeroItemUIController : ScrollItemBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_headIconImage;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./BattleAsssitIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_battleAssitIconImage;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./NumberGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelDifficultyTxt;

	[AutoBind("./NumberGroup/GlowImage3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_lockTrans;

	public StaticActor Actor { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(StaticActor p1, BossChallengeExLevelInfo p2)
	{
		Actor = p1;
		m_stateCtrl.SetToUIStateExtra((p2 != null) ? "Locking" : "Normal");
		if (p2 != null)
		{
			m_levelDifficultyTxt.SetTextSafely(p2.ConfExLevelInfo.LevelDifficulty.ToString());
			m_lockTrans.SetActiveSafely(p2.State == BossChallengeExLevelSate.Cleared);
		}
		UIUtility.SetSmallHeadIcon(m_headIconImage, m_qualityImage, p1._0024IJC());
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		m_levelValueText.text = p1._0024WgC().ToString();
		List<int> list = p1._0024TKC();
		if (p1._0024uKC() && list.Count > 0)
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

	public void UpdateSelect(int p1)
	{
	}
}
