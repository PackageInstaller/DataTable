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

public class BotGameMissionDetailUIController : UIControllerBase
{
	public Action ActionOnQuitBtnClick;

	public Action<UserSummary> ActionOnPlayerItemBtnClick;

	private readonly GameObjectPool<BotGameMissionDetailRewardUICtrl> m_rwdCtrlPool = new GameObjectPool<BotGameMissionDetailRewardUICtrl>();

	private readonly GameObjectPool<BotGameMissionRankItemUICtrl> m_rankCtrlPool = new GameObjectPool<BotGameMissionRankItemUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/LeftGroup/Reward", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rwdState;

	[AutoBind("./Detail/LeftGroup/Progress", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rankListState;

	[AutoBind("./Detail/LeftGroup/Reward/RewardGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rwdRoot;

	[AutoBind("./Detail/LeftGroup/Reward/RewardGroup/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rwdRootProto;

	[AutoBind("./Detail/LeftGroup/Progress/TitleGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionProgressText;

	[AutoBind("./Detail/LeftGroup/Progress/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionListRoot;

	[AutoBind("./Detail/LeftGroup/Progress/ScrollView/Viewport/Content/PlayerItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_missionItemProto;

	[AutoBind("./Detail/RightGroup/Detail/Badge/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_missionIcon;

	[AutoBind("./Detail/RightGroup/Detail/DescriptionTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionTitle;

	[AutoBind("./Detail/RightGroup/Detail/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionDesc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgBtn.AddClickListener(() =>
		{
			ActionOnQuitBtnClick?.Invoke();
		});
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnQuitBtnClick?.Invoke();
		});
		m_rwdCtrlPool.Setup(m_rwdRootProto, m_rwdRoot);
		m_rankCtrlPool.Setup(m_missionItemProto, m_missionListRoot);
	}

	public void ShowUI(bool _1, int _1, List<UserSummary> _1 = null, int _1 = 0, bool _1 = true)
	{
		if (_1)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
		m_rwdCtrlPool.Deactive();
		m_rankCtrlPool.Deactive();
		bool value = false;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024wfD();
		List<BagItem> _2;
		if (_1)
		{
			ConfigDataBotGameMissionInfo configDataBotGameMissionInfo = ConfigDataLoader.Instance.GetConfigDataBotGameMissionInfo(_1);
			if (configDataBotGameMissionInfo == null)
			{
				return;
			}
			m_missionIcon.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(configDataBotGameMissionInfo.MissionIcon));
			m_missionTitle.SetTextSafely(configDataBotGameMissionInfo.MissionTitle);
			m_missionDesc.SetTextSafely(configDataBotGameMissionInfo.MissionDesc);
			int num = ((_1 > configDataBotGameMissionInfo.RewardCond2) ? configDataBotGameMissionInfo.RewardCond2 : _1);
			m_missionProgressText.SetTextSafely($"{num}/{configDataBotGameMissionInfo.RewardCond2}");
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataBotGameMissionInfo.RewardDropId, out _2);
			botGameGSEntryInfo.MissionRewardGet.TryGetValue(_1, out value);
		}
		else
		{
			ConfigDataBotGameBattleMissionInfo configDataBotGameBattleMissionInfo = ConfigDataLoader.Instance.GetConfigDataBotGameBattleMissionInfo(_1);
			if (configDataBotGameBattleMissionInfo == null)
			{
				return;
			}
			m_missionIcon.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(configDataBotGameBattleMissionInfo.Icon));
			m_missionTitle.SetTextSafely(configDataBotGameBattleMissionInfo.MissionTitle);
			m_missionDesc.SetTextSafely(configDataBotGameBattleMissionInfo.MissionDesc);
			int num2 = ((_1 > configDataBotGameBattleMissionInfo.ArchCond2) ? configDataBotGameBattleMissionInfo.ArchCond2 : _1);
			m_missionProgressText.SetTextSafely($"{num2}/{configDataBotGameBattleMissionInfo.ArchCond2}");
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataBotGameBattleMissionInfo.RewardDropId, out _2);
			botGameGSEntryInfo.BattleMissionRewardGet.TryGetValue(_1, out value);
		}
		foreach (BagItem item in _2)
		{
			m_rwdCtrlPool.Allocate().FillInfo(item, value);
		}
		if (_1 != null && _1.Count > 0)
		{
			foreach (UserSummary item2 in _1)
			{
				BotGameMissionRankItemUICtrl botGameMissionRankItemUICtrl = m_rankCtrlPool.Allocate();
				botGameMissionRankItemUICtrl.FillInfo(item2);
				botGameMissionRankItemUICtrl.ActionOnPreviewBtnClick = OnPlayerItemBtnClick;
			}
		}
		m_rwdState.SetToUIStateExtra((_2 != null && _2.Count > 0) ? "Normal" : "None");
		m_rankListState.SetToUIStateExtra((_1 != null && _1.Count > 0) ? "Normal" : "None");
	}

	public void Close(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	private void OnPlayerItemBtnClick(UserSummary _1)
	{
		ActionOnPlayerItemBtnClick?.Invoke(_1);
	}
}
