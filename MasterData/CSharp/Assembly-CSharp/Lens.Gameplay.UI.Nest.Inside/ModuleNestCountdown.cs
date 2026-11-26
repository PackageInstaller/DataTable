using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.Nest.Inside;

public class ModuleNestCountdown : UIModule
{
	private const string TXT_TIME = "txt_time";

	private const string ACTIVE_SELF = "activeSelf";

	private const string ACTIVE_POS = "activePos";

	private LTextMeshProUGUIBinderWrap<string> m_txtTime;

	private GameObjectBinderWrapBool m_activeSelf;

	private RectTransformBinderWrapVector2 m_activePos;

	private TimerComponent m_timer;

	private int startTime;

	private int endTime;

	private NestCoopStatus curStatus;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_activeSelf = new GameObjectBinderWrapBool("activeSelf", bind);
		m_activePos = new RectTransformBinderWrapVector2("activePos", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_activePos.Value = (AppConfigManager.IsPcPlatformForUI ? new Vector2(0f, -134f) : new Vector2(0f, -160f));
		ShowLoading();
		AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.SyncServerData, OnDataChanged);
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
		if (AzurWorld.NestCoopMgr.GetNestCoopStatus == NestCoopStatus.NccsStart)
		{
			m_activeSelf.Value = true;
			m_timer.AddTimer("update", Update, 0.1f);
			startTime = AzurWorld.NestCoopMgr.GetStateStartTime;
			endTime = AzurWorld.NestCoopMgr.GetStateEndTime;
		}
		else
		{
			m_activeSelf.Value = false;
			startTime = 0;
			endTime = 0;
			m_timer.RemoveTimer("update");
		}
	}

	private void Update(float time)
	{
		if (startTime != 0 && endTime != 0)
		{
			int num = (int)Math.Ceiling(TimeUtility.NowServer);
			int val = endTime - num;
			val = Math.Max(0, val);
			double num2 = Math.Floor((float)val / 60f);
			int num3 = val % 60;
			string value = $"{num2:00}:{num3:00}";
			m_txtTime.Value = value;
		}
	}
}
