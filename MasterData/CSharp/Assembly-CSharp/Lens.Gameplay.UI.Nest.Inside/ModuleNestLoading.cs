using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.Nest.Inside;

public class ModuleNestLoading : UIModule
{
	private const string ACTIVE_SELF = "activeSelf";

	private const string TXT_INFO = "txt_info";

	private GameObjectBinderWrapBool m_activeSelf;

	private LTextMeshProUGUIBinderWrap<string> m_txtInfo;

	private const string ANI = "ani";

	private Animation m_ani;

	private ulong startTime;

	private ulong endTime;

	private bool playHide;

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ani = bind.GetComponent<Animation>("ani");
		m_activeSelf = new GameObjectBinderWrapBool("activeSelf", bind);
		m_txtInfo = new LTextMeshProUGUIBinderWrap<string>("txt_info", bind);
	}

	public override void Created()
	{
		AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.SyncServerData, OnDataChanged);
		m_timer = AddComponent<TimerComponent>();
		ShowLoading();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.SyncServerData, OnDataChanged);
		m_timer.ClearTimer();
	}

	private void OnDataChanged(ENestCoopEvent e, VarList v)
	{
		ShowLoading();
	}

	private void ShowLoading()
	{
		switch (AzurWorld.NestCoopMgr.GetNestCoopStatus)
		{
		case NestCoopStatus.NccsReady1:
			m_activeSelf.Value = true;
			playHide = false;
			m_timer.RemoveTimer("hide");
			m_timer.AddTimer("update", Update, 0.1f);
			break;
		case NestCoopStatus.NccsReady2:
			m_activeSelf.Value = true;
			playHide = false;
			m_timer.RemoveTimer("hide");
			m_timer.RemoveTimer("update");
			m_txtInfo.Value = TDWordsTable.GetValue("nestcoop_waiting_text_2");
			break;
		default:
			if (!playHide)
			{
				playHide = true;
				m_ani.Play("anim_nest_tip_out");
				m_timer.AddTimerOnce("hide", (float f) =>
				{
					m_activeSelf.Value = false;
				}, 0.4f);
			}
			startTime = 0uL;
			endTime = 0uL;
			m_timer.RemoveTimer("update");
			return;
		}
		startTime = (ulong)AzurWorld.NestCoopMgr.GetStateStartTime;
		endTime = (ulong)AzurWorld.NestCoopMgr.GetStateEndTime;
	}

	public void Update(float time)
	{
		if (startTime != 0L && endTime != 0L)
		{
			ulong num = (ulong)Math.Ceiling(TimeUtility.NowServer);
			ulong val = endTime - num;
			val = Math.Max(0uL, val);
			m_txtInfo.Value = string.Format(TDWordsTable.GetValue("nestcoop_waiting_text_1"), val);
		}
	}
}
