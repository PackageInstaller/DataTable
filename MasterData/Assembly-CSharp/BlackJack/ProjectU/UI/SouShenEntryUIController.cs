using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenEntryUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	public Action ActionOnEntrySouShenMap;

	public Action ActionOnQuickEnterClick;

	public Action ActionOnRogueLickClick;

	public Action ActionOnSouShenPVPClick;

	public Action ActionOnSouShenPVPRewardClick;

	public Action ActionOnCardShopClick;

	public Action<int, ItemType> ActionOnCurrencyItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Root/LeftTopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/LeftTopGroup/MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quickMenuBtn;

	[AutoBind("./Root/RightTopGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/EntranceGroup/LeftEntrance", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_pvpBtnState;

	[AutoBind("./Root/EntranceGroup/LeftEntrance", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pvpBtn;

	[AutoBind("./Root/EntranceGroup/LeftEntrance/Infogroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_pvpTimeText;

	[AutoBind("./Root/EntranceGroup/CenterEntrance", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_soushenMapBtn;

	[AutoBind("./Root/EntranceGroup/CenterEntrance/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soushenMapRedMark;

	[AutoBind("./Root/EntranceGroup/RightEntrance", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_roguelikeBtn;

	[AutoBind("./Root/EntranceGroup/RightEntrance/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_roguelikeRedMark;

	[AutoBind("./Root/PlayerCurrencyPanel", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_playerCurrency;

	[AutoBind("./Root/EntranceGroup/LeftEntrance/GetItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardState;

	[AutoBind("./Root/EntranceGroup/LeftEntrance/GetItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_leftRewardBtn;

	[AutoBind("./Root/EntranceGroup/CenterEntrance/RenewGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newMapState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(() =>
		{
			if (ActionOnCloseBtnClick != null)
			{
				ActionOnCloseBtnClick();
			}
		});
		m_quickMenuBtn.AddClickListener(() =>
		{
			if (ActionOnQuickEnterClick != null)
			{
				ActionOnQuickEnterClick();
			}
		});
		m_soushenMapBtn.AddClickListener(() =>
		{
			if (ActionOnEntrySouShenMap != null)
			{
				ActionOnEntrySouShenMap();
			}
		});
		m_roguelikeBtn.AddClickListener(() =>
		{
			if (ActionOnRogueLickClick != null)
			{
				ActionOnRogueLickClick();
			}
		});
		m_pvpBtn.AddClickListener(() =>
		{
			if (ActionOnSouShenPVPClick != null)
			{
				ActionOnSouShenPVPClick();
			}
		});
		m_explainBtn.AddClickListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SouShenEntry);
		});
		m_leftRewardBtn.AddClickListener(() =>
		{
			if (ActionOnSouShenPVPRewardClick != null)
			{
				ActionOnSouShenPVPRewardClick();
			}
		});
	}

	public void ShowUI(bool _1)
	{
		new List<int>
		{
			ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SouShenCardCurrency),
			ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SouShenDustCurrency)
		};
		ConfigDataSouShenPVPConstInfo value = ConfigDataLoader.Instance.GetAllConfigDataSouShenPVPConstInfo().LastOrDefault().Value;
		if (value != null)
		{
			m_pvpTimeText.SetTextSafely(value.MatchDesc);
		}
		bool flag = SouShenPvPUITask.IsPvPFuncOpen() && SouShenPvPUITask.CanPvPMatch();
		m_pvpBtnState.SetToUIStateExtra(flag ? "Normal" : "Grey");
		SouShenGuildHallInfo souShenGuildHallInfo = GameStaticVar.gamePlayer._0024xYD();
		if (souShenGuildHallInfo == null || souShenGuildHallInfo.PVPInfo == null)
		{
			m_rewardState.SetToUIStateExtra("Normal");
		}
		else
		{
			int weekFirstWinState = souShenGuildHallInfo.PVPInfo.WeekFirstWinState;
			DateTime weekFirstWinDate = souShenGuildHallInfo.PVPInfo.WeekFirstWinDate;
			bool flag2 = SouShenUIUtility.IsCrossWeek(weekFirstWinDate, GameStaticVar.playerContext.GetCurrServerTime());
			CommonUIStateController rewardState = m_rewardState;
			string text;
			if (weekFirstWinState == 1)
			{
				text = "CanGet";
			}
			else
			{
				text = ((weekFirstWinDate != DateTime.MinValue && !flag2) ? "Open" : "Normal");
			}
			rewardState.SetToUIStateExtra(text);
		}
		m_newMapState.SetActiveSafely(SouShenUIUtility.ShowNewChapterTag());
		m_roguelikeRedMark.SetActiveSafely(XiYouRogueEnterUIUtil.IsMissionComplete());
		bool flag3 = Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_GuildHall) > 0;
		bool flag4 = Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_MENTORVOLUME) > 0;
		m_soushenMapRedMark.SetActiveSafely(flag3 | flag4);
		if (_1)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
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
}
