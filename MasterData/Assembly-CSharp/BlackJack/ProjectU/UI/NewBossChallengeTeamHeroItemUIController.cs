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

	public void UpdateView(StaticActor _1, BossChallengeExLevelInfo _1)
	{
		Actor = _1;
		m_stateCtrl.SetToUIStateExtra((_1 != null) ? "Locking" : "Normal");
		if (_1 != null)
		{
			m_levelDifficultyTxt.SetTextSafely(_1.ConfExLevelInfo.LevelDifficulty.ToString());
			m_lockTrans.SetActiveSafely(_1.State == BossChallengeExLevelSate.Cleared);
		}
		UIUtility.SetSmallHeadIcon(m_headIconImage, m_qualityImage, _1._0024QeC());
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		m_levelValueText.text = _1._0024fbC().ToString();
		List<int> list = _1._0024ZfC();
		if (_1._0024aFC() && list.Count > 0)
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

	public void UpdateSelect(int _1)
	{
	}
}
