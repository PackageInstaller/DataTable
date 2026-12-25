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

	public void ShowChapterItem(ConfigDataWayPointEventInfo p1, ConfigDataWayPointChapterInfo p2, int p3)
	{
		m_wayPointEventConf = p1;
		m_curMode = DiaryUIMode.Chapter;
		SetWayPointEventInfo(p1);
		m_text4.text = p2.ChapterIndex + "-" + p3;
	}

	private void SetWayPointEventInfo(ConfigDataWayPointEventInfo p1, bool p2 = true)
	{
		bool flag = m_playerContext.GamePlayer._0024fXD(p1.ID);
		int p3 = 0;
		bool flag2 = m_playerContext.GamePlayer._0024EXD(p1.ID, out p3);
		m_panelState.SetToUIStateExtra("Chapter");
		m_buttonGroup.SetActiveSafely(p2: false);
		m_chapterNameText.color = m_color1;
		if (flag2)
		{
			m_chapterNameText.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
			m_labelImage.SetToUIStateExtra(p2 ? "Main" : "Branch");
			if (flag)
			{
				m_buttonGroup.SetActiveSafely(p2: true);
				m_buttonGroup.GetComponent<CommonUIStateController>().SetToUIStateExtra("Review");
			}
			int battleSceneId = p1.BattleSceneId;
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(battleSceneId);
			m_rewardBox.SetActiveSafely(p2: false);
			if (configDataBattleSceneInfo == null || configDataBattleSceneInfo.BattleTreasureBoxIds.Count == 0 || m_curMode != DiaryUIMode.Chapter)
			{
				return;
			}
			m_rewardBox.SetActiveSafely(p2: true);
			m_numText.text = m_playerContext.GamePlayer._0024gXD(p1.ID).Count + "/" + configDataBattleSceneInfo.BattleTreasureBoxIds.Count;
			m_rewardBox.onClick.RemoveAllListeners();
			if (m_playerContext.GamePlayer._0024gXD(p1.ID).Count == 0)
			{
				m_rewardBox.onClick.AddListener(() =>
				{
					OnRewardBoxCb(p1);
				});
			}
		}
		else
		{
			m_labelImage.SetToUIStateExtra(p2 ? "MainLock" : "BranchLock");
			m_rewardBox.SetActiveSafely(p2: false);
			m_chapterNameText.text = "----------";
		}
	}

	private void SetCampOperationItem(GroupInfo p1, string p2)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p1.P1);
		if (configDataOperationInCamp == null)
		{
			Debug.LogError("in ShowScenarioGroupItem, camp Conf error !");
			return;
		}
		CommonUIStateController component = m_buttonGroup.GetComponent<CommonUIStateController>();
		m_rewardBox.SetActiveSafely(p2: false);
		m_chapterNameText.text = ConfigDataUtils._0024Shb(configDataOperationInCamp.Title2StrKey);
		m_panelState.SetToUIStateExtra("Chapter");
		if (m_playerContext.GamePlayer._0024CMD(p1.P1))
		{
			m_labelImage.SetToUIStateExtra("Chat");
			component.SetToUIStateExtra("Play");
			m_chapterNameText.color = m_color1;
			return;
		}
		m_chapterNameText.text = "----------";
		m_chapterNameText.color = m_color2;
		int p3 = 0;
		bool flag = m_playerContext.GamePlayer._0024cQD(configDataOperationInCamp.DisappearCondition, out p3);
		component.SetActiveSafely(p2: false);
		if (flag)
		{
			m_labelImage.SetToUIStateExtra("MutuallyExclusive");
		}
		else
		{
			m_labelImage.SetToUIStateExtra("ChatLock");
		}
	}

	public void ShowScenarioGroupItem(GroupInfo p1, string p2)
	{
		m_groupInfo = p1;
		m_curMode = DiaryUIMode.Scenario;
		CampDiaryScenarioType condType = p1.CondType;
		m_text4.text = p2;
		if (condType == CampDiaryScenarioType.CampDiaryScenarioType_Event)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1.P1);
			SetWayPointEventInfo(configDataWayPointEventInfo, p2: false);
		}
		else
		{
			SetCampOperationItem(p1, p2);
		}
	}

	public void ShowTobeContinue()
	{
		m_panelState.SetToUIStateExtra("ToBeContinue");
		m_buttonGroup.SetActiveSafely(p2: false);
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

	private void OnWayPointEventCb(ConfigDataWayPointEventInfo p1)
	{
		int wayPointId = p1.GetWayPointId();
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024eXD(wayPointId);
		WayPointEventInfo info = new WayPointEventInfo(p1.ID, wayPointInfo);
		Singleton<HappeningManager>.Instance.Happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, info, wayPointInfo, null, info.m_battleSceneId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(info.m_battleSceneId);
		string text = ((configDataBattleSceneInfo != null) ? configDataBattleSceneInfo.DefaultNpcLevel.ToString() : "");
		string format;
		if (string.IsNullOrEmpty(text))
		{
			format = ConfigDataUtils._0024thb(StringTableId.StringTableId_EventReviewTip1);
			format = string.Format(format, ConfigDataUtils._0024Shb(p1.NameStrKey));
		}
		else
		{
			format = ConfigDataUtils._0024thb(StringTableId.StringTableId_ReViewWayPointEventTip);
			format = string.Format(format, ConfigDataUtils._0024Shb(p1.NameStrKey), text);
		}
		MessageBox.Show(format, () =>
		{
			Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_WayPointEvent, info.m_battleSceneId, info.m_dialogInfoBefore);
		}, null);
	}

	private void OnOperationCb(ConfigDataOperationInCamp p1)
	{
		if (!m_playerContext.GamePlayer._0024CMD(p1.ID))
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampDiaryTip3);
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(p1.ReCallCurrencyType);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCurrencyInfo.ID);
			string arg = ((configDataItemInfo != null) ? ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey) : "");
			MessageBox.Show(string.Format(format, arg, p1.ReCallCost), () =>
			{
				CheckMoneyOperation(p1);
			}, null);
		}
		else
		{
			CheckMoneyOperation(p1);
		}
	}

	private void CheckMoneyOperation(ConfigDataOperationInCamp p1)
	{
		if (!m_playerContext.GamePlayer._0024CMD(p1.ID))
		{
			if (UIUtility.IsCurrencyEnough(p1.ReCallCurrencyType, p1.ReCallCost))
			{
				if (EventOnOperationCb != null)
				{
					EventOnOperationCb(p1);
				}
				return;
			}
			int arg = (int)Math.Abs(UIUtility.GetCurrencyLeft(p1.ReCallCurrencyType, p1.ReCallCost));
			if (EventShowItemApproach != null)
			{
				EventShowItemApproach(ItemType.ItemType_Currency, (int)p1.ReCallCurrencyType, arg);
			}
		}
		else if (EventOnOperationCb != null)
		{
			EventOnOperationCb(p1);
		}
	}

	private void OnRewardBoxCb(ConfigDataWayPointEventInfo p1)
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CampDiaryTip4);
	}
}
