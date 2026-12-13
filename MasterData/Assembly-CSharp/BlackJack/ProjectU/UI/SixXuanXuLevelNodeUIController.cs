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

	public void UpdateView(int _1, ConfigDataSixXuanXuLevelInfo _1)
	{
		m_levelInfo = _1;
		gameObject.SetActiveSafely(_1 != null);
		if (_1 == null)
		{
			return;
		}
		bool flag = SixXuanXuUtil.IsLevelLocked(_1, _1);
		bool flag2 = SixXuanXuUtil.IsLevelUnlockTimeLocked(_1, _1);
		bool flag3 = flag | flag2;
		bool flag4 = SixXuanXuUtil.IsLevelCompleted(_1, _1.ID);
		bool flag5 = SixXuanXuUtil.IsChallengeLevel(_1);
		if (m_stateCtrl != null)
		{
			CommonUIStateController stateCtrl = m_stateCtrl;
			string text;
			if (flag3)
			{
				text = "Locked";
			}
			else
			{
				text = (flag4 ? "Done" : "Challenging");
			}
			stateCtrl.SetToUIStateExtra(text);
		}
		m_titleText.SetTextSafely(_1.LayerName);
		m_mutationDescText.SetTextSafely((_1.MutationId <= 0) ? _1.MutationDes : ConfigDataLoader.Instance.GetConfigDataSixXuanXuMutationInfo(_1.MutationId)?.Desc);
		UpdateRewardGroup(_1, flag5, flag4);
		if (flag5)
		{
			m_damageText.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(SixXuanXuUtil.GetChallengeLevelDamage(_1, _1.ID), false, false));
		}
	}

	public UIPlayingEffectInfo GetShowUIPlayingEffectInfo()
	{
		if (m_showCtrl == null || !gameObject.activeInHierarchy || m_showCtrl.GetUIStateDescByName("Show") == null)
		{
			return null;
		}
		return new UIPlayingEffectInfo(m_showCtrl, "Show", false, true);
	}

	private void InitRewardCtrls()
	{
		m_rewardCtrls.Clear();
		AddRewardCtrl(m_rewardItem01);
		AddRewardCtrl(m_rewardItem02);
		AddRewardCtrl(m_rewardItem03);
	}

	private void AddRewardCtrl(GameObject _1)
	{
		SixXuanXuLevelNodeRewardItemUIController sixXuanXuLevelNodeRewardItemUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuLevelNodeRewardItemUIController>(_1);
		if (sixXuanXuLevelNodeRewardItemUIController != null)
		{
			m_rewardCtrls.Add(sixXuanXuLevelNodeRewardItemUIController);
		}
	}

	private void UpdateRewardGroup(ConfigDataSixXuanXuLevelInfo _1, bool _1, bool _1)
	{
		if (!(m_rewardGroup == null) && m_rewardCtrls.Count > 0 && !((_1 == null) | _1))
		{
			if (SixXuanXuUtil.IsSmallLevel(_1))
			{
				List<BagItem> firstRewardItems = SixXuanXuUtil.GetFirstRewardItems(_1);
				m_rewardGroup.SetActiveSafely(firstRewardItems != null && firstRewardItems.Count > 0);
				UpdateRewardItems(firstRewardItems, _1);
			}
			else
			{
				List<SixXuanXuAchievementRewardInfo> achievementRewardInfos = SixXuanXuUtil.GetAchievementRewardInfos(_1);
				m_rewardGroup.SetActiveSafely(achievementRewardInfos != null && achievementRewardInfos.Count > 0);
				UpdateAchievementRewardItems(achievementRewardInfos);
			}
		}
	}

	private void UpdateRewardItems(IList<BagItem> _1, bool _1)
	{
		int num = _1?.Count ?? 0;
		for (int i = 0; i < m_rewardCtrls.Count; i++)
		{
			SixXuanXuLevelNodeRewardItemUIController sixXuanXuLevelNodeRewardItemUIController = m_rewardCtrls.get_Item(i);
			if (sixXuanXuLevelNodeRewardItemUIController != null)
			{
				sixXuanXuLevelNodeRewardItemUIController.UpdateView((i < num) ? _1.get_Item(i) : null, _1);
			}
		}
	}

	private void UpdateAchievementRewardItems(IList<SixXuanXuAchievementRewardInfo> _1)
	{
		int num = _1?.Count ?? 0;
		for (int i = 0; i < m_rewardCtrls.Count; i++)
		{
			SixXuanXuLevelNodeRewardItemUIController sixXuanXuLevelNodeRewardItemUIController = m_rewardCtrls.get_Item(i);
			if (!(sixXuanXuLevelNodeRewardItemUIController == null))
			{
				SixXuanXuAchievementRewardInfo sixXuanXuAchievementRewardInfo = ((i < num) ? _1.get_Item(i) : null);
				sixXuanXuLevelNodeRewardItemUIController.UpdateView(sixXuanXuAchievementRewardInfo);
			}
		}
	}

	private void OnButtonClick(UIControllerBase _1)
	{
		if (m_levelInfo != null && EventOnClick != null)
		{
			EventOnClick(m_levelInfo);
		}
	}
}
