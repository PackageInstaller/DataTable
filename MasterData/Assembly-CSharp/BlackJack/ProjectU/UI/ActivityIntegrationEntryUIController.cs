using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ActivityIntegrationEntryUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	public Action<JumpInfo> ActionOnGotoBtnClick;

	public Action ActionOnGamePlotEntryBtnClick;

	private ILBOperationalActivityBase m_entryActivity;

	private ConfigDataIntegrationActivityJump m_jumpConf;

	private List<ButtonEx> m_bottomJumpBtns = new List<ButtonEx>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/Detail/MainJumpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_mainJumpBtn;

	[AutoBind("./Root/Detail/ShopButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_shopBtn;

	[AutoBind("./Root/Detail/ShopButton/RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_shopRedPoint;

	[AutoBind("./Root/Detail/BottomJumpButtons", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomJumpBtnRoot;

	[AutoBind("./Root/Detail/ShiLunButton", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_shiLunButton;

	[AutoBind("./Root/Detail/ShiLunButton/RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_shiLunRedMark;

	[AutoBind("./Root/Detail/EventTextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTime;

	[AutoBind("./Root/Detail/PermanentGroup", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_gamePlotEntryState;

	[AutoBind("./Root/Detail/PermanentGroup", AutoBindAttribute.InitState.NotInit, true)]
	public RedPointComponent m_gamePlotEntryRed;

	[AutoBind("./Root/Detail/PermanentGroup", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_gamePlotEntryBtn;

	[AutoBind("./Root/Detail/PermanentGroup/icon", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_gamePlotEntryIcon;

	[AutoBind("./Root/Detail/PermanentGroup/GameObject", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_gamePlotReward;

	[AutoBind("./Root/Detail/PermanentGroup/GameObject/Text (1)", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_gamePlotRewardProgress;

	[AutoBind("./Root/Detail/ShiWanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_preBattleBtn;

	[AutoBind("./Root/Detail/ShiWanButton/IconButton/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_preBattleRewardTxt;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_bottomJumpBtnRoot != null)
		{
			m_bottomJumpBtns = m_bottomJumpBtnRoot.transform.GetComponentsInChildren<ButtonEx>().ToList();
			for (int i = 0; i < m_bottomJumpBtns.Count; i++)
			{
				int bottomIdx = i;
				m_bottomJumpBtns.get_Item(i).AddClickListener(() =>
				{
					OnBottomBtnClick(bottomIdx);
				});
			}
		}
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		m_mainJumpBtn.AddClickListener(OnMainGotoBtnClick);
		m_gamePlotEntryBtn.AddClickListener(OnGamePlotEntryBtnClick);
		Singleton<RedPointSystem>.Instance._0024wPb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_ShiLun, OnShiLunRedPointChanged);
	}

	public override void Clear()
	{
		Singleton<RedPointSystem>.Instance._0024VPb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_ShiLun, OnShiLunRedPointChanged);
		base.Clear();
	}

	private void OnShiLunRedPointChanged(RedPointNode p1)
	{
		m_shiLunRedMark.SetActiveSafely(p1.PointNum > 0);
	}

	public void ShowUI(ConfigDataIntegrationActivityJump p1, int p2, List<UTuple<int, int>> p3)
	{
		m_jumpConf = p1;
		m_activityTime.SetActiveSafely(p2: false);
		m_gamePlotRewardProgress.SetTextSafely(StringTableId.StringTableId_GamePlotRewardStatisticNotReady.GetString());
		if (m_jumpConf != null)
		{
			m_entryActivity = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry);
			if (m_entryActivity == null)
			{
				m_activityTime.SetActiveSafely(p2: false);
			}
			else
			{
				m_activityTime.SetActiveSafely(p2: true);
				string timeStr = OperateActivityUIUtil.GetTimeStr(m_entryActivity._0024Gke(), m_entryActivity._0024hke());
				m_activityTime.SetTextSafely(timeStr);
			}
			if (m_bottomJumpBtnRoot != null)
			{
				GameObjectUtility.SetGameObjectChildrenActiveCount(m_bottomJumpBtnRoot, m_jumpConf.BottomJump.Count);
				for (int i = 0; i < m_bottomJumpBtns.Count; i++)
				{
					if (p1.BottomJump.Count > i)
					{
						JumpInfo jumpInfo = m_jumpConf.BottomJump.get_Item(i);
						ButtonEx buttonEx = m_bottomJumpBtns.get_Item(i);
						RedPointComponent component = buttonEx.gameObject.GetComponent<RedPointComponent>();
						component?._0024OPb(0, jumpInfo.JumpId);
						component?._0024nPb();
						if (!UpdateJumpActivityTime(jumpInfo, buttonEx, m_entryActivity) && (object)component != null)
						{
							component.mRedpoint.SetActiveSafely(p2: false);
						}
					}
				}
			}
		}
		m_mainState.SetToUIStateExtra("Show");
		m_gamePlotEntryIcon.SetActiveSafely(p2: false);
		m_gamePlotReward.SetActiveSafely(p2: false);
		UpdatePreBattleInfo(p3);
		m_gamePlotEntryRed?._0024nPb();
		m_shopRedPoint.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGoodByStoreId(m_jumpConf.StoreID));
		bool flag = ArenaHelper._0024Qeb();
		m_shiLunButton.SetActiveSafely(flag);
		if (flag)
		{
			m_shiLunRedMark.SetActiveSafely(ArenaHelper._0024Reb(GameStaticVar.gamePlayer._0024lHD()));
		}
	}

	public void UpdateProgress(int p1, int p2)
	{
		m_gamePlotEntryIcon.SetActiveSafely(p2: true);
		m_gamePlotRewardProgress.SetTextSafely(p1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
		if (configDataItemInfo != null)
		{
			m_gamePlotEntryIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		if (m_gamePlotEntryState != null)
		{
			m_gamePlotReward.SetActiveSafely(p2: true);
			m_gamePlotEntryState.SetToUIStateExtra((p1 > 0) ? "Normal" : "Got");
		}
	}

	private static bool UpdateJumpActivityTime(JumpInfo p1, ButtonEx p2, ILBOperationalActivityBase p3)
	{
		Transform p4 = p2.transform.Find("TimeGroup");
		p4.SetActiveSafely(p2: false);
		bool flag = ActivityIntegrationEntryUtility.IsJumpActivityUnlock(p1, out var p5, out var p6);
		CommonUIStateController component = p2.GetComponent<CommonUIStateController>();
		if (component == null)
		{
			return flag;
		}
		component.SetToUIStateExtra(flag ? "Normal" : "Lock");
		if (flag)
		{
			if (p3 == null || p6 == DateTime.MinValue)
			{
				return true;
			}
			if (p3._0024hke() < GameStaticVar.playerContext.GetCurrServerTime())
			{
				return true;
			}
			Transform transform = p2.transform.Find("TimeGroup/Text");
			if (!transform)
			{
				return true;
			}
			Text component2 = transform.GetComponent<Text>();
			if (!component2)
			{
				return true;
			}
			if (p3._0024hke() > p6)
			{
				TimeSpan p7 = p6 - GameStaticVar.playerContext.GetCurrServerTime();
				string arg;
				if (p7.Days > 0)
				{
					arg = UIUtility.TimeSpanToStringJustDay(p7, p2: false);
				}
				else
				{
					arg = ((p7.Hours >= 1) ? UIUtility.TimeSpanToStringJustHour(p7, p2: false) : UIUtility.TimeSpanToStringJustMinu(p7));
				}
				component2.SetTextSafely(string.Format(StringTableId.StringTableId_CommonEndTimeTip.GetString(), arg));
				p4.SetActiveSafely(p2: true);
			}
			return true;
		}
		Transform transform2 = p2.transform.Find("Lock/TimeText");
		if (transform2 == null)
		{
			return flag;
		}
		Text component3 = transform2.GetComponent<Text>();
		if (component3 == null)
		{
			return flag;
		}
		if (p5 <= GameStaticVar.playerContext.GetCurrServerTime())
		{
			component3.SetTextSafely(StringTableId.StringTableId_NotUnlocked.GetString());
		}
		else
		{
			TimeSpan p8 = p5 - GameStaticVar.playerContext.GetCurrServerTime();
			string arg2;
			if (p8.Days > 0)
			{
				arg2 = UIUtility.TimeSpanToStringJustDay(p8, p2: false);
			}
			else
			{
				arg2 = ((p8.Hours >= 1) ? UIUtility.TimeSpanToStringJustHour(p8, p2: false) : UIUtility.TimeSpanToStringJustMinu(p8));
			}
			component3.SetTextSafely(string.Format(StringTableId.StringTableId_CommonUnlockTimeTip.GetString(), arg2));
		}
		return flag;
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnMainGotoBtnClick()
	{
		if (m_jumpConf != null && m_jumpConf.MainJump.Count != 0 && ActionOnGotoBtnClick != null)
		{
			ActionOnGotoBtnClick(m_jumpConf.MainJump.get_Item(0));
		}
	}

	private void OnBottomBtnClick(int p1)
	{
		if (m_jumpConf != null && m_jumpConf.BottomJump.Count > p1 && ActionOnGotoBtnClick != null)
		{
			ActionOnGotoBtnClick(m_jumpConf.BottomJump.get_Item(p1));
		}
	}

	private void OnGamePlotEntryBtnClick()
	{
		ActionOnGamePlotEntryBtnClick?.Invoke();
	}

	private void UpdatePreBattleInfo(List<UTuple<int, int>> p1)
	{
		int num = 0;
		int num2 = 0;
		foreach (UTuple<int, int> item in p1)
		{
			PreviewLevelUIUtility.GetPreviewLevelRewardCount(item.Item2, out var p2, out var p3);
			num += p2;
			num2 += p3;
		}
		if (num == num2)
		{
			m_preBattleBtn.SetActiveSafely(p2: false);
			return;
		}
		m_preBattleBtn.SetActiveSafely(p2: true);
		m_preBattleRewardTxt.SetTextSafely($"{num2}/{num}");
	}
}
