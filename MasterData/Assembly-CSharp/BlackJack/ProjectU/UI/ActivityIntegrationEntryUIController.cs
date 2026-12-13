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
		Singleton<RedPointSystem>.Instance._0024lpb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_ShiLun, OnShiLunRedPointChanged);
	}

	public override void Clear()
	{
		Singleton<RedPointSystem>.Instance._0024Kpb(RedPointSystem.E_UIList.E_MAIN_ActivityIntegrationEntry_ShiLun, OnShiLunRedPointChanged);
		base.Clear();
	}

	private void OnShiLunRedPointChanged(RedPointNode _1)
	{
		m_shiLunRedMark.SetActiveSafely(_1.PointNum > 0);
	}

	public void ShowUI(ConfigDataIntegrationActivityJump _1, int _1, List<UTuple<int, int>> _1)
	{
		m_jumpConf = _1;
		m_activityTime.SetActiveSafely(_1: false);
		m_gamePlotRewardProgress.SetTextSafely(StringTableId.StringTableId_GamePlotRewardStatisticNotReady.GetString());
		if (m_jumpConf != null)
		{
			m_entryActivity = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry);
			if (m_entryActivity == null)
			{
				m_activityTime.SetActiveSafely(_1: false);
			}
			else
			{
				m_activityTime.SetActiveSafely(_1: true);
				string timeStr = OperateActivityUIUtil.GetTimeStr(m_entryActivity._0024FCe(), m_entryActivity._0024gCe());
				m_activityTime.SetTextSafely(timeStr);
			}
			if (m_bottomJumpBtnRoot != null)
			{
				GameObjectUtility.SetGameObjectChildrenActiveCount(m_bottomJumpBtnRoot, m_jumpConf.BottomJump.Count);
				for (int i = 0; i < m_bottomJumpBtns.Count; i++)
				{
					if (_1.BottomJump.Count > i)
					{
						JumpInfo jumpInfo = m_jumpConf.BottomJump.get_Item(i);
						ButtonEx buttonEx = m_bottomJumpBtns.get_Item(i);
						RedPointComponent component = buttonEx.gameObject.GetComponent<RedPointComponent>();
						component?._0024Dpb(0, jumpInfo.JumpId);
						component?._0024cpb();
						if (!UpdateJumpActivityTime(jumpInfo, buttonEx, m_entryActivity) && (object)component != null)
						{
							component.mRedpoint.SetActiveSafely(_1: false);
						}
					}
				}
			}
		}
		m_mainState.SetToUIStateExtra("Show");
		m_gamePlotEntryIcon.SetActiveSafely(_1: false);
		m_gamePlotReward.SetActiveSafely(_1: false);
		UpdatePreBattleInfo(_1);
		m_gamePlotEntryRed?._0024cpb();
		m_shopRedPoint.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGoodByStoreId(m_jumpConf.StoreID));
		bool flag = ArenaHelper._0024JDb();
		m_shiLunButton.SetActiveSafely(flag);
		if (flag)
		{
			m_shiLunRedMark.SetActiveSafely(ArenaHelper._0024KDb(GameStaticVar.gamePlayer._0024KBD()));
		}
	}

	public void UpdateProgress(int _1, int _1)
	{
		m_gamePlotEntryIcon.SetActiveSafely(_1: true);
		m_gamePlotRewardProgress.SetTextSafely(_1);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			m_gamePlotEntryIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
		}
		if (m_gamePlotEntryState != null)
		{
			m_gamePlotReward.SetActiveSafely(_1: true);
			m_gamePlotEntryState.SetToUIStateExtra((_1 > 0) ? "Normal" : "Got");
		}
	}

	private static bool UpdateJumpActivityTime(JumpInfo _1, ButtonEx _1, ILBOperationalActivityBase _1)
	{
		Transform transform = _1.transform.Find("TimeGroup");
		transform.SetActiveSafely(_1: false);
		bool flag = ActivityIntegrationEntryUtility.IsJumpActivityUnlock(_1, out var _2, out var _3);
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		if (component == null)
		{
			return flag;
		}
		component.SetToUIStateExtra(flag ? "Normal" : "Lock");
		if (flag)
		{
			if (_1 == null || _3 == DateTime.MinValue)
			{
				return true;
			}
			if (_1._0024gCe() < GameStaticVar.playerContext.GetCurrServerTime())
			{
				return true;
			}
			Transform transform2 = _1.transform.Find("TimeGroup/Text");
			if (!transform2)
			{
				return true;
			}
			Text component2 = transform2.GetComponent<Text>();
			if (!component2)
			{
				return true;
			}
			if (_1._0024gCe() > _3)
			{
				TimeSpan timeSpan = _3 - GameStaticVar.playerContext.GetCurrServerTime();
				string arg;
				if (timeSpan.Days > 0)
				{
					arg = UIUtility.TimeSpanToStringJustDay(timeSpan, _1: false);
				}
				else
				{
					arg = ((timeSpan.Hours >= 1) ? UIUtility.TimeSpanToStringJustHour(timeSpan, _1: false) : UIUtility.TimeSpanToStringJustMinu(timeSpan));
				}
				component2.SetTextSafely(string.Format(StringTableId.StringTableId_CommonEndTimeTip.GetString(), arg));
				transform.SetActiveSafely(_1: true);
			}
			return true;
		}
		Transform transform3 = _1.transform.Find("Lock/TimeText");
		if (transform3 == null)
		{
			return flag;
		}
		Text component3 = transform3.GetComponent<Text>();
		if (component3 == null)
		{
			return flag;
		}
		if (_2 <= GameStaticVar.playerContext.GetCurrServerTime())
		{
			component3.SetTextSafely(StringTableId.StringTableId_NotUnlocked.GetString());
		}
		else
		{
			TimeSpan timeSpan2 = _2 - GameStaticVar.playerContext.GetCurrServerTime();
			string arg2;
			if (timeSpan2.Days > 0)
			{
				arg2 = UIUtility.TimeSpanToStringJustDay(timeSpan2, _1: false);
			}
			else
			{
				arg2 = ((timeSpan2.Hours >= 1) ? UIUtility.TimeSpanToStringJustHour(timeSpan2, _1: false) : UIUtility.TimeSpanToStringJustMinu(timeSpan2));
			}
			component3.SetTextSafely(string.Format(StringTableId.StringTableId_CommonUnlockTimeTip.GetString(), arg2));
		}
		return flag;
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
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

	private void OnBottomBtnClick(int _1)
	{
		if (m_jumpConf != null && m_jumpConf.BottomJump.Count > _1 && ActionOnGotoBtnClick != null)
		{
			ActionOnGotoBtnClick(m_jumpConf.BottomJump.get_Item(_1));
		}
	}

	private void OnGamePlotEntryBtnClick()
	{
		ActionOnGamePlotEntryBtnClick?.Invoke();
	}

	private void UpdatePreBattleInfo(List<UTuple<int, int>> _1)
	{
		int num = 0;
		int num2 = 0;
		foreach (UTuple<int, int> item in _1)
		{
			PreviewLevelUIUtility.GetPreviewLevelRewardCount(item.Item2, out var _2, out var _3);
			num += _2;
			num2 += _3;
		}
		if (num == num2)
		{
			m_preBattleBtn.SetActiveSafely(_1: false);
			return;
		}
		m_preBattleBtn.SetActiveSafely(_1: true);
		m_preBattleRewardTxt.SetTextSafely($"{num2}/{num}");
	}
}
