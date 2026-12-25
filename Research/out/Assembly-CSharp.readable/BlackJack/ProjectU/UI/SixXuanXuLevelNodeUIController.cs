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

public class SixXuanXuLevelNodeUIController : UIControllerBase
{
	private ConfigDataSixXuanXuLevelInfo m_levelInfo;

	private const string ShowStateName = "Show";

	private readonly List<SixXuanXuLevelNodeRewardItemUIController> m_rewardCtrls = new List<SixXuanXuLevelNodeRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_showCtrl;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_titleText;

	[AutoBind("./MaxDamage/Text (1)", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_damageText;

	[AutoBind("./TextGroup/LingMai/Scroll View/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_mutationDescText;

	[AutoBind("./RewardGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardGroup;

	[AutoBind("./RewardGroup/Item_01", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardItem01;

	[AutoBind("./RewardGroup/Item_02", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardItem02;

	[AutoBind("./RewardGroup/Item_03", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardItem03;

	public event Action<ConfigDataSixXuanXuLevelInfo> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnButtonClick);
		InitRewardCtrls();
	}

	public override void Clear()
	{
		SetButtonClickListener("m_button", null);
		EventOnClick = null;
		m_rewardCtrls.Clear();
		base.Clear();
	}

	public void UpdateView(int p1, ConfigDataSixXuanXuLevelInfo p2)
	{
		m_levelInfo = p2;
		gameObject.SetActiveSafely(p2 != null);
		if (p2 == null)
		{
			return;
		}
		bool flag = SixXuanXuUtil.IsLevelLocked(p1, p2);
		bool flag2 = SixXuanXuUtil.IsLevelUnlockTimeLocked(p1, p2);
		bool flag3 = flag | flag2;
		bool flag4 = SixXuanXuUtil.IsLevelCompleted(p1, p2.ID);
		bool flag5 = SixXuanXuUtil.IsChallengeLevel(p2);
		if (m_stateCtrl != null)
		{
			CommonUIStateController stateCtrl = m_stateCtrl;
			string p3;
			if (flag3)
			{
				p3 = "Locked";
			}
			else
			{
				p3 = (flag4 ? "Done" : "Challenging");
			}
			stateCtrl.SetToUIStateExtra(p3);
		}
		m_titleText.SetTextSafely(p2.LayerName);
		m_mutationDescText.SetTextSafely((p2.MutationId <= 0) ? p2.MutationDes : ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(p2.MutationId)?.Desc);
		UpdateRewardGroup(p2, flag5, flag4);
		if (flag5)
		{
			m_damageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(SixXuanXuUtil.GetChallengeLevelDamage(p1, p2.ID), p2: false, p3: false));
		}
	}

	public UIPlayingEffectInfo GetShowUIPlayingEffectInfo()
	{
		if (m_showCtrl == null || !gameObject.activeInHierarchy || m_showCtrl.GetUIStateDescByName("Show") == null)
		{
			return null;
		}
		return new UIPlayingEffectInfo(m_showCtrl, "Show", p3: false, p4: true);
	}

	private void InitRewardCtrls()
	{
		m_rewardCtrls.Clear();
		AddRewardCtrl(m_rewardItem01);
		AddRewardCtrl(m_rewardItem02);
		AddRewardCtrl(m_rewardItem03);
	}

	private void AddRewardCtrl(GameObject p1)
	{
		SixXuanXuLevelNodeRewardItemUIController sixXuanXuLevelNodeRewardItemUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuLevelNodeRewardItemUIController>(p1);
		if (sixXuanXuLevelNodeRewardItemUIController != null)
		{
			m_rewardCtrls.Add(sixXuanXuLevelNodeRewardItemUIController);
		}
	}

	private void UpdateRewardGroup(ConfigDataSixXuanXuLevelInfo p1, bool p2, bool p3)
	{
		if (!(m_rewardGroup == null) && m_rewardCtrls.Count > 0 && !((p1 == null) | p2))
		{
			if (SixXuanXuUtil.IsSmallLevel(p1))
			{
				List<BagItem> firstRewardItems = SixXuanXuUtil.GetFirstRewardItems(p1);
				m_rewardGroup.SetActiveSafely(firstRewardItems != null && firstRewardItems.Count > 0);
				UpdateRewardItems(firstRewardItems, p3);
			}
			else
			{
				List<SixXuanXuAchievementRewardInfo> achievementRewardInfos = SixXuanXuUtil.GetAchievementRewardInfos(p1);
				m_rewardGroup.SetActiveSafely(achievementRewardInfos != null && achievementRewardInfos.Count > 0);
				UpdateAchievementRewardItems(achievementRewardInfos);
			}
		}
	}

	private void UpdateRewardItems(IList<BagItem> p1, bool p2)
	{
		int num = p1?.Count ?? 0;
		for (int i = 0; i < m_rewardCtrls.Count; i++)
		{
			SixXuanXuLevelNodeRewardItemUIController sixXuanXuLevelNodeRewardItemUIController = m_rewardCtrls.get_Item(i);
			if (sixXuanXuLevelNodeRewardItemUIController != null)
			{
				sixXuanXuLevelNodeRewardItemUIController.UpdateView((i < num) ? p1.get_Item(i) : null, p2);
			}
		}
	}

	private void UpdateAchievementRewardItems(IList<SixXuanXuAchievementRewardInfo> p1)
	{
		int num = p1?.Count ?? 0;
		for (int i = 0; i < m_rewardCtrls.Count; i++)
		{
			SixXuanXuLevelNodeRewardItemUIController sixXuanXuLevelNodeRewardItemUIController = m_rewardCtrls.get_Item(i);
			if (!(sixXuanXuLevelNodeRewardItemUIController == null))
			{
				SixXuanXuAchievementRewardInfo p2 = ((i < num) ? p1.get_Item(i) : null);
				sixXuanXuLevelNodeRewardItemUIController.UpdateView(p2);
			}
		}
	}

	private void OnButtonClick(UIControllerBase p1)
	{
		if (m_levelInfo != null && EventOnClick != null)
		{
			EventOnClick(m_levelInfo);
		}
	}
}
