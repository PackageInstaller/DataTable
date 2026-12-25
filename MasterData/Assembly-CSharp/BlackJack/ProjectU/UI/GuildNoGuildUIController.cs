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

	public void PlayShowState(bool p1 = false)
	{
		if (m_stateCtrl != null)
		{
			m_stateCtrl.SetToUIStateExtra("Show", p2: false, p1);
		}
	}

	public UIProcess CreateUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowRecommondList(List<GuildSummaryInfo> p1)
	{
		m_switchCtrl.SetToUIStateExtra("Join");
		m_recommendCtrl.scrollView.content.anchoredPosition = new Vector2(m_recommendCtrl.scrollView.content.anchoredPosition.x, 0f);
		GuildSummaryInfo selectInfo = m_recommendCtrl.selectInfo;
		m_recommendCtrl.ShowList(p1);
		GuildSummaryInfo p2;
		if (p1 == null || p1.Count < 1)
		{
			p2 = null;
		}
		else
		{
			p2 = (p1.Contains(selectInfo) ? selectInfo : p1.get_Item(0));
		}
		m_recommendCtrl.SelectGuild(p2);
		m_goNone.SetActiveSafely(p1 == null || p1.Count <= 0);
	}

	public void ShowCreateGuildPage()
	{
		m_switchCtrl.SetToUIStateExtra("SetUp");
		m_createCtrl.UpdateItemCount();
	}

	public void OnRecommondApplyBtnClick(GuildSummaryInfo p1)
	{
		if (p1 != null && EventOnApplyGuild != null)
		{
			EventOnApplyGuild(p1);
		}
	}

	public void OnRecommondChangeBtnClick()
	{
		if (EventOnChangeRecommondList != null)
		{
			EventOnChangeRecommondList();
		}
	}

	public void OnSearchBtnClick(string p1)
	{
		if (EventOnSearchList != null)
		{
			EventOnSearchList(p1);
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

	public void OnCreateBtnClick(string p1, string p2, bool p3)
	{
		if (EventOnCreateGuild != null)
		{
			EventOnCreateGuild(p1, p2, p3);
		}
	}

	public void OnGuildManifestoBtnClick(GuildSummaryInfo p1)
	{
		if (EventOnGuildManifesto != null)
		{
			EventOnGuildManifesto(p1);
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
