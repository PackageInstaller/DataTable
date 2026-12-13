using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnchartedTrainActivityItemUIController : UnchartedTrainItemUIController
{
	protected UnchartedActivityButtonConfig m_config;

	public Action<int> actionOnPastActivityUnlock;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_timeText;

	[AutoBind("./RewardCountText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_titleText;

	[AutoBind("./BottomText", AutoBindAttribute.InitState.NotInit, false)]
	protected new Text m_bottomText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_config = GetComponent<UnchartedActivityButtonConfig>();
	}

	public override void UpdateView(ConfigDataSecretsInfo _1)
	{
		m_isUnlocked = false;
		if (!(m_config != null))
		{
			return;
		}
		if (OperateActivityUIUtil.IsPastActivity(m_config.activityId))
		{
			m_timeText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnChartedPastActivityTip));
			if (OperateActivityUIUtil.IsPastActivityUnlocked(m_config.activityId))
			{
				m_isUnlocked = true;
				m_highLightStateCtrl.SetToUIStateExtra("UnLockFlowing");
				m_titleText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityOpenTip));
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(m_config.activityId);
				m_bottomText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnChartedPastActivityRewardTip), ConfigDataUtils._0024MGb(configDataOperationalActivityInfo.ResidentRewardStrKey)).Replace("\\n", "\n"));
			}
			else
			{
				m_isUnlocked = false;
				m_highLightStateCtrl.SetToUIStateExtra("Hide");
				m_titleText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_LockedTip));
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo2 = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(m_config.activityId);
				if (configDataOperationalActivityInfo2.ResidentUnlockItem.Count == 0)
				{
					Debug.LogWarning("activityConfig.ResidentUnlockItem.Count == 0: " + configDataOperationalActivityInfo2.ID);
					return;
				}
				ItemInfo itemInfo = configDataOperationalActivityInfo2.ResidentUnlockItem.get_Item(0);
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
				m_bottomText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_UnChartedPastActivityUnlockTip), itemInfo.Count, ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey)));
			}
		}
		else
		{
			m_isUnlocked = m_config.isFuncOpened;
			m_highLightStateCtrl.SetToUIStateExtra("Hide");
			m_timeText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_LimitTimeTip));
			m_titleText.SetTextSafely(ConfigDataUtils._0024nGb(StringTableId.StringTableId_OpenTimeTip));
		}
		m_greyStateCtrl.SetToUIStateExtra(m_isUnlocked ? "Normal" : "Grey", true);
	}

	public override bool CheckActive()
	{
		if (m_config != null)
		{
			return UnchartedUIUtility.NeedShowUnchartedItemByActivity(m_config.activityId);
		}
		return false;
	}

	public override bool CheckTopType(SecretsTopType _1)
	{
		if (m_config != null && _1 == SecretsTopType.SecretsTopType_Past && OperateActivityUIUtil.IsPastActivity(m_config.activityId))
		{
			return true;
		}
		if (m_config != null && _1 == SecretsTopType.SecretsTopType_DailyLimit && !OperateActivityUIUtil.IsPastActivity(m_config.activityId))
		{
			return true;
		}
		return false;
	}

	public override void UpdateRedMark()
	{
		bool flag = false;
		if (m_config != null)
		{
			flag = UnchartedUIUtility.NeedShowRootRedMarkByActivity(m_config.activityType, m_config.activityId, OperateActivityUIUtil.IsPastActivity(m_config.activityId)) || UnchartedUIUtility.IsNewPastActivity(m_config.activityId);
		}
		m_redMark.SetActiveSafely(flag);
	}

	protected override void OnBtnClicked()
	{
		if (m_config == null)
		{
			return;
		}
		if (OperateActivityUIUtil.IsPastActivity(m_config.activityId))
		{
			if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_PreviousActivity, out var ))
			{
				TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
				return;
			}
			if (!OperateActivityUIUtil.IsPastActivityGameFuncOpen(m_config.activityId, _1: true))
			{
				return;
			}
		}
		if (!m_isUnlocked)
		{
			if (OperateActivityUIUtil.IsPastActivity(m_config.activityId) && actionOnPastActivityUnlock != null)
			{
				actionOnPastActivityUnlock(m_config.activityId);
			}
			else
			{
				CommonUtility.ShoGameFunctionOpenMessage(m_config.gameFuncType);
			}
		}
		else if (actionOnActivityBtnClicked != null)
		{
			actionOnActivityBtnClicked(m_config.activityId);
		}
	}
}
