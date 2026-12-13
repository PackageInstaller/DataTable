using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BossChallengePassTeamItemUIController : UIControllerBase
{
	private GameObjectPool<JiuRuTowerHeroIconUIController> m_passItemPool = new GameObjectPool<JiuRuTowerHeroIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollCtrl;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./RoundsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundText;

	[AutoBind("./ItemGroup/CharImage1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconObj;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconContent;

	private event Action<CharSimpleInfo> EventOnHeroItemClick;

	public void Init(Action<UIControllerBase> _1, Action<CharSimpleInfo> _1)
	{
		m_scrollCtrl.Init(this, _1: false);
		ScrollItemBaseUIController scrollCtrl = m_scrollCtrl;
		scrollCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollCtrl.EventOnUIItemNeedFill, _1);
		EventOnHeroItemClick = null;
		EventOnHeroItemClick += _1;
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerHeroIconUIController>(m_heroIconObj);
		m_heroIconObj.SetActiveSafely(_1: false);
		m_passItemPool.Setup(m_heroIconObj, m_heroIconContent);
	}

	public void UpdateItem(object _1)
	{
		if (_1 is BossChallengeExResultLevelInfo bossChallengeExResultLevelInfo)
		{
			UpdateBossChallengeExItem(bossChallengeExResultLevelInfo);
		}
		if (_1 is CliqueChallengeLevelInfo cliqueChallengeLevelInfo)
		{
			UpdateCliqueChallengeItem(cliqueChallengeLevelInfo);
		}
		m_stateCtrl.SetToUIStateExtra((m_scrollCtrl.ItemIndex % 2 == 0) ? "White" : "Normal");
	}

	private void UpdateBossChallengeExItem(BossChallengeExResultLevelInfo _1)
	{
		ConfigDataBossChallengeExLevelInfo configDataBossChallengeExLevelInfo = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1.Id);
		m_levelText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XuanYuanSwordDifficulty), configDataBossChallengeExLevelInfo?.LevelDifficulty ?? 0);
		m_roundText.text = $"{_1.RoundCount}{ConfigDataUtils._0024nGb(StringTableId.StringTableId_TurnTip)}";
		UpdateHeroList(_1.UsedCharSimpleInfos);
	}

	private void UpdateCliqueChallengeItem(CliqueChallengeLevelInfo _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1.Id);
		m_levelText.text = ConfigDataUtils._0024MGb(configDataCliqueChallengeLevelInfo.NameStrKey);
		m_roundText.text = $"{_1.RoundNum}{ConfigDataUtils._0024nGb(StringTableId.StringTableId_TurnTip)}";
		UpdateHeroList(_1.UsedCharSimpleInfos);
	}

	private void UpdateHeroList(List<CharSimpleInfo> _1)
	{
		m_passItemPool.Deactive();
		foreach (CharSimpleInfo item in _1)
		{
			JiuRuTowerHeroIconUIController jiuRuTowerHeroIconUIController = m_passItemPool.Allocate();
			jiuRuTowerHeroIconUIController.UpdateHeroIcon(item);
			Button button = jiuRuTowerHeroIconUIController.gameObject.GetComponent<Button>();
			if (button == null)
			{
				jiuRuTowerHeroIconUIController.gameObject.AddComponent<EmptyImage>();
				button = jiuRuTowerHeroIconUIController.gameObject.AddComponent<Button>();
			}
			if (button == null)
			{
				continue;
			}
			button.onClick.RemoveAllListeners();
			CharSimpleInfo info = item;
			button.onClick.AddListener(() =>
			{
				if (EventOnHeroItemClick != null)
				{
					EventOnHeroItemClick(info);
				}
			});
		}
	}
}
