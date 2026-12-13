using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuLevelDetailUIController : UIControllerBase
{
	private ConfigDataSixXuanXuLevelInfo m_levelInfo;

	private readonly List<SixXuanXuRankTeamDamageHeroUIController> m_heroCtrls = new List<SixXuanXuRankTeamDamageHeroUIController>();

	private readonly List<SixXuanXuLevelDetailRewardItemUIController> m_rewardCtrls = new List<SixXuanXuLevelDetailRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController StateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/FightButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_fightButton;

	[AutoBind("./Detail/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_resetButton;

	[AutoBind("./Detail/FetterGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fetterStateCtrl;

	[AutoBind("./Detail/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./Detail/ConditionGroup/WinConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winConditionText;

	[AutoBind("./Detail/ConditionGroup/DamageText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_damageText;

	[AutoBind("./Detail/ConditionGroup/DesText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lingMaiText;

	[AutoBind("./Detail/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_minMapImage;

	[AutoBind("./Detail/BossImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossImage;

	[AutoBind("./Detail/FetterGroup/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup;

	[AutoBind("./Detail/FetterGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemGroup;

	public event Action<CharSimpleInfo> EventOnHeroItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_heroGroup.transform.childCount; i++)
		{
			Transform child = m_heroGroup.transform.GetChild(i);
			AddHeroCtrl(child.gameObject);
		}
		for (int j = 0; j < m_rewardItemGroup.transform.childCount; j++)
		{
			Transform child2 = m_rewardItemGroup.transform.GetChild(j);
			AddRewardCtrl(child2.gameObject);
		}
	}

	public override void Clear()
	{
		foreach (SixXuanXuRankTeamDamageHeroUIController heroCtrl in m_heroCtrls)
		{
			if (heroCtrl != null)
			{
				heroCtrl.EventOnHeroItemClick -= OnHeroItemClick;
			}
		}
		EventOnHeroItemClick = null;
		m_heroCtrls.Clear();
		m_rewardCtrls.Clear();
		base.Clear();
	}

	public void UpdateView(int _1, ConfigDataSixXuanXuLevelInfo _1, SixXuanXuLevelRecordInfo _1)
	{
		m_levelInfo = _1;
		if (_1 != null)
		{
			ConfigDataBattleSceneInfo battleSceneConfig = SixXuanXuUtil.GetBattleSceneConfig(_1);
			m_titleText.SetTextSafely(SixXuanXuUtil.GetLevelName(_1));
			m_levelText.SetTextSafely((battleSceneConfig != null) ? battleSceneConfig.DefaultNpcLevel.ToString() : "");
			m_winConditionText.SetTextSafely(SixXuanXuUtil.GetWinCondition(_1));
			if (SixXuanXuUtil.IsChallengeLevel(_1))
			{
				UpdateChallengeView(_1?.ChallengeRecord);
			}
			else
			{
				UpdateMapView(_1, _1);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, _1 ? "Show" : "Close", false, true));
	}

	private void AddHeroCtrl(GameObject _1)
	{
		if (!(_1 == null))
		{
			SixXuanXuRankTeamDamageHeroUIController sixXuanXuRankTeamDamageHeroUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageHeroUIController>(_1);
			sixXuanXuRankTeamDamageHeroUIController.EventOnHeroItemClick += OnHeroItemClick;
			m_heroCtrls.Add(sixXuanXuRankTeamDamageHeroUIController);
		}
	}

	private void AddRewardCtrl(GameObject _1)
	{
		if (!(_1 == null))
		{
			SixXuanXuLevelDetailRewardItemUIController item = GameObjectUtility.AddControllerToGameObject<SixXuanXuLevelDetailRewardItemUIController>(_1);
			m_rewardCtrls.Add(item);
		}
	}

	private void UpdateChallengeView(SixXuanXuChallengeRecordInfo _1)
	{
		m_fetterStateCtrl.SetToUIStateExtra("Boss");
		int num = _1?.Damage ?? 0;
		m_damageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(num, false, false));
		m_bossImage.SetSpriteSafely(AssetUtility.GetSprite(m_levelInfo.BossIcon));
		SetResetButtonVisible(_1 != null);
		UpdateHeroes(_1?.CharInfos);
	}

	private void UpdateMapView(ConfigDataSixXuanXuLevelInfo _1, SixXuanXuLevelRecordInfo _1)
	{
		m_fetterStateCtrl.SetToUIStateExtra("Map");
		ConfigDataBattleSceneInfo battleSceneConfig = SixXuanXuUtil.GetBattleSceneConfig(_1);
		m_minMapImage.SetSpriteSafely(AssetUtility.GetSprite(battleSceneConfig?.MinMap));
		m_lingMaiText.SetTextSafely((_1.MutationId <= 0) ? _1.MutationDes : ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(_1.MutationId)?.Desc);
		bool flag = _1?.Completed ?? false;
		if (SixXuanXuUtil.IsSmallLevel(_1))
		{
			UpdateRewards(SixXuanXuUtil.GetFirstRewardItems(_1), null, flag);
		}
		else
		{
			UpdateAchievementRewards(SixXuanXuUtil.GetAchievementRewardInfos(_1));
		}
	}

	private void UpdateHeroes(IList<CharSimpleInfo> _1)
	{
		for (int i = 0; i < m_heroCtrls.Count; i++)
		{
			CharSimpleInfo charSimpleInfo = ((_1 != null && i < _1.Count) ? _1.get_Item(i) : null);
			m_heroCtrls.get_Item(i).UpdateView(charSimpleInfo);
		}
	}

	private void UpdateRewards(IList<BagItem> _1, string _1, bool _1)
	{
		for (int i = 0; i < m_rewardCtrls.Count; i++)
		{
			BagItem bagItem = ((_1 != null && i < _1.Count) ? _1.get_Item(i) : null);
			m_rewardCtrls.get_Item(i).UpdateView(bagItem, _1, _1);
		}
	}

	private void UpdateAchievementRewards(IList<SixXuanXuAchievementRewardInfo> _1)
	{
		for (int i = 0; i < m_rewardCtrls.Count; i++)
		{
			SixXuanXuAchievementRewardInfo sixXuanXuAchievementRewardInfo = ((_1 != null && i < _1.Count) ? _1.get_Item(i) : null);
			m_rewardCtrls.get_Item(i).UpdateView(sixXuanXuAchievementRewardInfo?.Reward, (sixXuanXuAchievementRewardInfo != null) ? sixXuanXuAchievementRewardInfo.Title : string.Empty, sixXuanXuAchievementRewardInfo?.IsComplete ?? false);
		}
	}

	private void SetResetButtonVisible(bool _1)
	{
		if (m_resetButton != null)
		{
			m_resetButton.gameObject.SetActiveSafely(_1);
		}
	}

	private void OnHeroItemClick(CharSimpleInfo _1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(_1);
		}
	}
}
