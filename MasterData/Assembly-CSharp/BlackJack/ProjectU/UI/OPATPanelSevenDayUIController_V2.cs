using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OPATPanelSevenDayUIController_V2 : OPATPanelBaseUIController
{
	private ILBOperationalActivityBase m_info;

	private List<OPATItemSevenDayUIController_V2> m_itemList = new List<OPATItemSevenDayUIController_V2>();

	private Text m_timeText;

	private Text m_signTimeText;

	private ButtonEx m_charDescButton;

	public static bool HasRedPoint(ILBOperationalActivityBase p1)
	{
		if (p1 == null || !p1._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return false;
		}
		foreach (ActivityParam operationalActivityParm in p1._0024Fke().OperationalActivityParms)
		{
			if (OperateActivityUIUtil.CanMissionGetReward(p1, operationalActivityParm))
			{
				return true;
			}
		}
		return false;
	}

	public override void UpdateInfo(ILBOperationalActivityBase p1)
	{
		m_info = p1;
		base.UpdateInfo(p1);
		if (p1 == null)
		{
			return;
		}
		RepeatedField<ActivityParam> operationalActivityParms = p1._0024Fke().OperationalActivityParms;
		for (int i = 0; i < operationalActivityParms.Count; i++)
		{
			if (m_itemList.Count > i)
			{
				m_itemList.get_Item(i).UpdateItem(i, m_info, operationalActivityParms.get_Item(i), p1._0024Fke().Reward.GetValueSafely(i, 0));
			}
		}
		string arg = p1._0024Gke().ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
		string arg2 = p1._0024hke().ToString(ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityDateTimeFormat));
		m_timeText.SetTextSafely(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityTime), arg, arg2));
		List<EmbedMissionInfoForClient> list = (m_info as ILBMissionOperationalActivityBase)._0024Cke();
		string p2 = $"<color=#FB8A36>{list.get_Item(list.Count - 1).Progress}</color><color=#FFFEB9>/{list.get_Item(list.Count - 1).MaxProgress}</color>";
		m_signTimeText.SetTextSafely(p2);
	}

	public override void CloseInfo()
	{
		base.CloseInfo();
	}

	protected override void OnInit()
	{
		base.OnInit();
		m_itemList.Clear();
		m_timeText = base.transform.Find("Below/Text").GetComponent<Text>();
		m_charDescButton = base.transform.Find("CharNameGroup/Button").GetComponent<ButtonEx>();
		Transform transform = base.transform.Find("DayGroup");
		m_signTimeText = base.transform.Find("Text/Text (1)").GetComponent<Text>();
		foreach (GameObject child in transform.gameObject.GetChildren())
		{
			OPATItemSevenDayUIController_V2 oPATItemSevenDayUIController_V = GameObjectUtility.AddControllerToGameObject<OPATItemSevenDayUIController_V2>(child);
			oPATItemSevenDayUIController_V.Init(OnItemIconClick);
			m_itemList.Add(oPATItemSevenDayUIController_V);
		}
		m_charDescButton.onClick.RemoveListener(OnCharDescButtonClick);
		m_charDescButton.onClick.AddListener(OnCharDescButtonClick);
	}

	private void OnItemIconClick(int p1, GameObject p2)
	{
		if (!OperateActivityUIUtil.CanMissionGetReward(m_info, m_info._0024Fke().OperationalActivityParms.GetValueSafely(p1)))
		{
			int valueSafely = m_info._0024Fke().Reward.GetValueSafely(p1, 0);
			List<ItemInfo> list = new List<ItemInfo>();
			UIUtility.AddItemInfoToListByDropGroup(valueSafely, list);
			if (list.Count > 0)
			{
				CommonUITask.Instance.ShowItemDescView(list.get_Item(0).ItemType, list.get_Item(0).ItemId, p2);
			}
			return;
		}
		if (GameStaticVar.gamePlayer._0024TiD())
		{
			TipWindowUITask.ShowTipWindow(3001, TipWindowUITask.TipType.Normal);
			return;
		}
		OperationalActivityGainRewardBatchNetTask operationalActivityGainRewardBatchNetTask = new OperationalActivityGainRewardBatchNetTask(m_info);
		operationalActivityGainRewardBatchNetTask.EventOnStop += (Task task) =>
		{
			if (task is OperationalActivityGainRewardBatchNetTask operationalActivityGainRewardBatchNetTask2)
			{
				if (operationalActivityGainRewardBatchNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(operationalActivityGainRewardBatchNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				if (operationalActivityGainRewardBatchNetTask2.RewardItems.Count > 0)
				{
					ShowRewardUITask.StartUITask(operationalActivityGainRewardBatchNetTask2.RewardItems);
				}
			}
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(m_info._0024eke());
			if (iLBOperationalActivityBase != null)
			{
				OperateActivityUITask.UpdateTask(iLBOperationalActivityBase._0024Eke());
				UpdateInfo(iLBOperationalActivityBase);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
		};
		operationalActivityGainRewardBatchNetTask.Start();
	}

	private void OnCharDescButtonClick()
	{
		ConfigDataOperationalActivityExtension configDataOperationalActivityExtension = ConfigDataLoader.Instance.GetConfigDataOperationalActivityExtension(m_info._0024eke());
		if (configDataOperationalActivityExtension == null)
		{
			return;
		}
		int characterId = 0;
		int.TryParse(configDataOperationalActivityExtension.StrParam1, out characterId);
		OperateActivityUITask activityUITask = UIManager.Instance.FindUITaskWithName(typeof(OperateActivityUITask).Name) as OperateActivityUITask;
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CharacterListUITask.StartTask(activityUITask.CurrentIntent, new List<int> { characterId }, characterId, () =>
			{
				activityUITask.Stop();
				UIUtility.UITaskLoadAllResCompleted(typeof(CharacterListUITask));
			});
		});
	}
}
