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

	public void UpdateView(int p1, ConfigDataSixXuanXuLevelInfo p2, SixXuanXuLevelRecordInfo p3)
	{
		m_levelInfo = p2;
		if (p2 != null)
		{
			ConfigDataBattleSceneInfo battleSceneConfig = SixXuanXuUtil.GetBattleSceneConfig(p2);
			m_titleText.SetTextSafely(SixXuanXuUtil.GetLevelName(p2));
			m_levelText.SetTextSafely((battleSceneConfig != null) ? battleSceneConfig.DefaultNpcLevel.ToString() : "");
			m_winConditionText.SetTextSafely(SixXuanXuUtil.GetWinCondition(p2));
			if (SixXuanXuUtil.IsChallengeLevel(p2))
			{
				UpdateChallengeView(p3?.ChallengeRecord);
			}
			else
			{
				UpdateMapView(p2, p3);
			}
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	private void AddHeroCtrl(GameObject p1)
	{
		if (!(p1 == null))
		{
			SixXuanXuRankTeamDamageHeroUIController sixXuanXuRankTeamDamageHeroUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageHeroUIController>(p1);
			sixXuanXuRankTeamDamageHeroUIController.EventOnHeroItemClick += OnHeroItemClick;
			m_heroCtrls.Add(sixXuanXuRankTeamDamageHeroUIController);
		}
	}

	private void AddRewardCtrl(GameObject p1)
	{
		if (!(p1 == null))
		{
			SixXuanXuLevelDetailRewardItemUIController item = GameObjectUtility.AddControllerToGameObject<SixXuanXuLevelDetailRewardItemUIController>(p1);
			m_rewardCtrls.Add(item);
		}
	}

	private void UpdateChallengeView(SixXuanXuChallengeRecordInfo p1)
	{
		m_fetterStateCtrl.SetToUIStateExtra("Boss");
		int p2 = p1?.Damage ?? 0;
		m_damageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(p2, p2: false, p3: false));
		m_bossImage.SetSpriteSafely(AssetUtility.GetSprite(m_levelInfo.BossIcon));
		SetResetButtonVisible(p1 != null);
		UpdateHeroes(p1?.CharInfos);
	}

	private void UpdateMapView(ConfigDataSixXuanXuLevelInfo p1, SixXuanXuLevelRecordInfo p2)
	{
		m_fetterStateCtrl.SetToUIStateExtra("Map");
		ConfigDataBattleSceneInfo battleSceneConfig = SixXuanXuUtil.GetBattleSceneConfig(p1);
		m_minMapImage.SetSpriteSafely(AssetUtility.GetSprite(battleSceneConfig?.MinMap));
		m_lingMaiText.SetTextSafely((p1.MutationId <= 0) ? p1.MutationDes : ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(p1.MutationId)?.Desc);
		bool p3 = p2?.Completed ?? false;
		if (SixXuanXuUtil.IsSmallLevel(p1))
		{
			UpdateRewards(SixXuanXuUtil.GetFirstRewardItems(p1), null, p3);
		}
		else
		{
			UpdateAchievementRewards(SixXuanXuUtil.GetAchievementRewardInfos(p1));
		}
	}

	private void UpdateHeroes(IList<CharSimpleInfo> p1)
	{
		for (int i = 0; i < m_heroCtrls.Count; i++)
		{
			CharSimpleInfo p2 = ((p1 != null && i < p1.Count) ? p1.get_Item(i) : null);
			m_heroCtrls.get_Item(i).UpdateView(p2);
		}
	}

	private void UpdateRewards(IList<BagItem> p1, string p2, bool p3)
	{
		for (int i = 0; i < m_rewardCtrls.Count; i++)
		{
			BagItem p4 = ((p1 != null && i < p1.Count) ? p1.get_Item(i) : null);
			m_rewardCtrls.get_Item(i).UpdateView(p4, p2, p3);
		}
	}

	private void UpdateAchievementRewards(IList<SixXuanXuAchievementRewardInfo> p1)
	{
		for (int i = 0; i < m_rewardCtrls.Count; i++)
		{
			SixXuanXuAchievementRewardInfo sixXuanXuAchievementRewardInfo = ((p1 != null && i < p1.Count) ? p1.get_Item(i) : null);
			m_rewardCtrls.get_Item(i).UpdateView(sixXuanXuAchievementRewardInfo?.Reward, (sixXuanXuAchievementRewardInfo != null) ? sixXuanXuAchievementRewardInfo.Title : string.Empty, sixXuanXuAchievementRewardInfo?.IsComplete ?? false);
		}
	}

	private void SetResetButtonVisible(bool p1)
	{
		if (m_resetButton != null)
		{
			m_resetButton.gameObject.SetActiveSafely(p1);
		}
	}

	private void OnHeroItemClick(CharSimpleInfo p1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(p1);
		}
	}
}
