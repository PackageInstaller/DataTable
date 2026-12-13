using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildNoGuildUIController : UIControllerBase
{
	private GuildRecommendListUIController m_recommendCtrl;

	private GuildCreateGuildUIController m_createCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/JoinPanel/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtnJoin;

	[AutoBind("./Detail/JoinPanel/NoneGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goNone;

	public event Action<GuildPipelineMask> EventOnChangePage;

	public event Action<GuildSummaryInfo> EventOnApplyGuild;

	public event Action<GuildSummaryInfo> EventOnGuildManifesto;

	public event Action EventOnShowInviteList;

	public event Action EventOnChangeRecommondList;

	public event Action<string, string, bool> EventOnCreateGuild;

	public event Action<string> EventOnSearchList;

	public event Action EventOnTempBlockBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recommendCtrl = gameObject.AddComponent<GuildRecommendListUIController>();
		m_createCtrl = gameObject.AddComponent<GuildCreateGuildUIController>();
	}

	public void PlayShowState(bool _1 = false)
	{
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Show", _1: false, _1);
		}
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowRecommondList(List<GuildSummaryInfo> _1)
	{
		m_switchCtrl.SetToUIStateExtra("Join");
		m_recommendCtrl.scrollView.content.anchoredPosition = new Vector2(m_recommendCtrl.scrollView.content.anchoredPosition.x, 0f);
		GuildSummaryInfo selectInfo = m_recommendCtrl.selectInfo;
		m_recommendCtrl.ShowList(_1);
		GuildSummaryInfo guildSummaryInfo;
		if (_1 == null || _1.Count < 1)
		{
			guildSummaryInfo = null;
		}
		else
		{
			guildSummaryInfo = (_1.Contains(selectInfo) ? selectInfo : _1.get_Item(0));
		}
		m_recommendCtrl.SelectGuild(guildSummaryInfo);
		m_goNone.SetActiveSafely(_1 == null || _1.Count <= 0);
	}

	public void ShowCreateGuildPage()
	{
		m_switchCtrl.SetToUIStateExtra("SetUp");
		m_createCtrl.UpdateItemCount();
	}

	public void OnRecommondApplyBtnClick(GuildSummaryInfo _1)
	{
		if (_1 != null && EventOnApplyGuild != null)
		{
			EventOnApplyGuild(_1);
		}
	}

	public void OnRecommondChangeBtnClick()
	{
		if (EventOnChangeRecommondList != null)
		{
			EventOnChangeRecommondList();
		}
	}

	public void OnSearchBtnClick(string _1)
	{
		if (EventOnSearchList != null)
		{
			EventOnSearchList(_1);
		}
	}

	public void OnShowCreateBtnClick()
	{
		if (EventOnChangePage != null)
		{
			EventOnChangePage(GuildPipelineMask.ShowListCreate);
		}
	}

	public void OnShowRecommondList()
	{
		if (EventOnChangePage != null)
		{
			EventOnChangePage(GuildPipelineMask.ShowListRecommond);
		}
	}

	public void OnCreateBtnClick(string _1, string _1, bool _1)
	{
		if (EventOnCreateGuild != null)
		{
			EventOnCreateGuild(_1, _1, _1);
		}
	}

	public void OnGuildManifestoBtnClick(GuildSummaryInfo _1)
	{
		if (EventOnGuildManifesto != null)
		{
			EventOnGuildManifesto(_1);
		}
	}

	public void OnShowInviteListBtcClick()
	{
		if (EventOnShowInviteList != null)
		{
			EventOnShowInviteList();
		}
	}

	public void OnTempBlockBtnClick()
	{
		if (EventOnTempBlockBtnClick != null)
		{
			EventOnTempBlockBtnClick();
		}
	}
}
