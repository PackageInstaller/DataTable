using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampDiaryLevelItemUIController : UIControllerBase
{
	private DiaryUIMode m_curMode;

	private Color m_color1 = Color.white;

	private Color m_color2 = Color.white;

	private ConfigDataWayPointEventInfo m_wayPointEventConf;

	private GroupInfo m_groupInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./LabelImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_labelImage;

	[AutoBind("./ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buttonGroup;

	[AutoBind("./LabelImage/Text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text4;

	[AutoBind("./PlotNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_plotNameText;

	[AutoBind("./ChapterNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterNameText;

	[AutoBind("./RewardBox", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_rewardBox;

	[AutoBind("./RewardBox/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<ConfigDataOperationInCamp> EventOnOperationCb;

	public event Action<ItemType, int, int> EventShowItemApproach;

	public void ShowChapterItem(ConfigDataWayPointEventInfo _1, ConfigDataWayPointChapterInfo _1, int _1)
	{
		m_wayPointEventConf = _1;
		m_curMode = DiaryUIMode.Chapter;
		SetWayPointEventInfo(_1);
		m_text4.text = _1.ChapterIndex + "-" + _1;
	}

	private void SetWayPointEventInfo(ConfigDataWayPointEventInfo _1, bool _1 = true)
	{
		bool flag = m_playerContext.GamePlayer._0024LrD(_1.ID);
		int _2 = 0;
		bool flag2 = m_playerContext.GamePlayer._0024lrD(_1.ID, out _2);
		m_panelState.SetToUIStateExtra("Chapter");
		m_buttonGroup.SetActiveSafely(_1: false);
		m_chapterNameText.color = m_color1;
		if (flag2)
		{
			m_chapterNameText.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
			m_labelImage.SetToUIStateExtra(_1 ? "Main" : "Branch");
			if (flag)
			{
				m_buttonGroup.SetActiveSafely(_1: true);
				m_buttonGroup.GetComponent<CommonUIStateController>().SetToUIStateExtra("Review");
			}
			int battleSceneId = _1.BattleSceneId;
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
			m_rewardBox.SetActiveSafely(_1: false);
			if (configDataBattleSceneInfo == null || configDataBattleSceneInfo.BattleTreasureBoxIds.Count == 0 || m_curMode != DiaryUIMode.Chapter)
			{
				return;
			}
			m_rewardBox.SetActiveSafely(_1: true);
			m_numText.text = m_playerContext.GamePlayer._0024MrD(_1.ID).Count + "/" + configDataBattleSceneInfo.BattleTreasureBoxIds.Count;
			m_rewardBox.onClick.RemoveAllListeners();
			if (m_playerContext.GamePlayer._0024MrD(_1.ID).Count == 0)
			{
				m_rewardBox.onClick.AddListener(() =>
				{
					OnRewardBoxCb(_1);
				});
			}
		}
		else
		{
			m_labelImage.SetToUIStateExtra(_1 ? "MainLock" : "BranchLock");
			m_rewardBox.SetActiveSafely(_1: false);
			m_chapterNameText.text = "----------";
		}
	}

	private void SetCampOperationItem(GroupInfo _1, string _1)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1.P1);
		if (configDataOperationInCamp == null)
		{
			Debug.LogError("in ShowScenarioGroupItem, camp Conf error !");
			return;
		}
		CommonUIStateController component = m_buttonGroup.GetComponent<CommonUIStateController>();
		m_rewardBox.SetActiveSafely(_1: false);
		m_chapterNameText.text = ConfigDataUtils._0024kGb(configDataOperationInCamp.Title2StrKey);
		m_panelState.SetToUIStateExtra("Chapter");
		if (m_playerContext.GamePlayer._0024cGD(_1.P1))
		{
			m_labelImage.SetToUIStateExtra("Chat");
			component.SetToUIStateExtra("Play");
			m_chapterNameText.color = m_color1;
			return;
		}
		m_chapterNameText.text = "----------";
		m_chapterNameText.color = m_color2;
		int _2 = 0;
		bool flag = m_playerContext.GamePlayer._0024kkD(configDataOperationInCamp.DisappearCondition, out _2);
		component.SetActiveSafely(_1: false);
		if (flag)
		{
			m_labelImage.SetToUIStateExtra("MutuallyExclusive");
		}
		else
		{
			m_labelImage.SetToUIStateExtra("ChatLock");
		}
	}

	public void ShowScenarioGroupItem(GroupInfo _1, string _1)
	{
		m_groupInfo = _1;
		m_curMode = DiaryUIMode.Scenario;
		CampDiaryScenarioType condType = _1.CondType;
		m_text4.text = _1;
		if (condType == CampDiaryScenarioType.CampDiaryScenarioType_Event)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.P1);
			SetWayPointEventInfo(configDataWayPointEventInfo, _1: false);
		}
		else
		{
			SetCampOperationItem(_1, _1);
		}
	}

	public void ShowTobeContinue()
	{
		m_panelState.SetToUIStateExtra("ToBeContinue");
		m_buttonGroup.SetActiveSafely(_1: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buttonGroup.onClick.AddListener(OnReviewCb);
		m_color1 = new Color(m_chapterNameText.color.r, m_chapterNameText.color.g, m_chapterNameText.color.b, 1f);
		m_color2 = new Color(m_chapterNameText.color.r, m_chapterNameText.color.g, m_chapterNameText.color.b, 0.65f);
	}

	private void OnReviewCb()
	{
		if (m_curMode == DiaryUIMode.Chapter)
		{
			OnWayPointEventCb(m_wayPointEventConf);
		}
		else if (m_groupInfo.CondType == CampDiaryScenarioType.CampDiaryScenarioType_Event)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(m_groupInfo.P1);
			if (configDataWayPointEventInfo != null)
			{
				OnWayPointEventCb(configDataWayPointEventInfo);
			}
		}
		else
		{
			ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(m_groupInfo.P1);
			if (configDataOperationInCamp != null)
			{
				OnOperationCb(configDataOperationInCamp);
			}
		}
	}

	private void OnWayPointEventCb(ConfigDataWayPointEventInfo _1)
	{
		int wayPointId = _1.GetWayPointId();
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024KrD(wayPointId);
		WayPointEventInfo info = new WayPointEventInfo(_1.ID, wayPointInfo);
		Singleton<HappeningManager>.Instance.Happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, info, wayPointInfo, null, info.m_battleSceneId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(info.m_battleSceneId);
		string text = ((configDataBattleSceneInfo != null) ? configDataBattleSceneInfo.DefaultNpcLevel.ToString() : "");
		string format;
		if (string.IsNullOrEmpty(text))
		{
			format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_EventReviewTip1);
			format = string.Format(format, ConfigDataUtils._0024kGb(_1.NameStrKey));
		}
		else
		{
			format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ReViewWayPointEventTip);
			format = string.Format(format, ConfigDataUtils._0024kGb(_1.NameStrKey), text);
		}
		MessageBox.Show(format, () =>
		{
			Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_WayPointEvent, info.m_battleSceneId, info.m_dialogInfoBefore);
		}, null);
	}

	private void OnOperationCb(ConfigDataOperationInCamp _1)
	{
		if (!m_playerContext.GamePlayer._0024cGD(_1.ID))
		{
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CampDiaryTip3);
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1.ReCallCurrencyType);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCurrencyInfo.ID);
			string arg = ((configDataItemInfo != null) ? ConfigDataUtils._0024kGb(configDataItemInfo.ItemNameStrKey) : "");
			MessageBox.Show(string.Format(format, arg, _1.ReCallCost), () =>
			{
				CheckMoneyOperation(_1);
			}, null);
		}
		else
		{
			CheckMoneyOperation(_1);
		}
	}

	private void CheckMoneyOperation(ConfigDataOperationInCamp _1)
	{
		if (!m_playerContext.GamePlayer._0024cGD(_1.ID))
		{
			if (UIUtility.IsCurrencyEnough(_1.ReCallCurrencyType, _1.ReCallCost))
			{
				if (EventOnOperationCb != null)
				{
					EventOnOperationCb(_1);
				}
				return;
			}
			int arg = (int)Math.Abs(UIUtility.GetCurrencyLeft(_1.ReCallCurrencyType, _1.ReCallCost));
			if (EventShowItemApproach != null)
			{
				EventShowItemApproach(ItemType.ItemType_Currency, (int)_1.ReCallCurrencyType, arg);
			}
		}
		else if (EventOnOperationCb != null)
		{
			EventOnOperationCb(_1);
		}
	}

	private void OnRewardBoxCb(ConfigDataWayPointEventInfo _1)
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CampDiaryTip4);
	}
}
