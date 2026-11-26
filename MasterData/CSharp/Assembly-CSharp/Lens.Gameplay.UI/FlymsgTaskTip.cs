using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgTaskTip : FlymsgModule
{
	private const string imgTaskType = "imgTaskType";

	private const string txtTaskName = "txtTaskName";

	private const string txtTaskState = "txtTaskState";

	private int taskId;

	private bool isOver;

	private string m_animName;

	private int timerHideAnim;

	private int timerClose;

	private Animation anim;

	public override void Created()
	{
		base.Created();
		anim = gameObject.GetComponent<Animation>();
	}

	protected override void SetData(object data)
	{
		gameObject.SetActive(value: false);
		anim.Stop();
		if (data is LuaTable luaTable)
		{
			taskId = luaTable.SafeGet<int>("taskId");
			isOver = luaTable.SafeGet<bool>("isOver");
		}
		else if (data is FlymsgTaskTipParam flymsgTaskTipParam)
		{
			taskId = flymsgTaskTipParam.taskId;
			isOver = flymsgTaskTipParam.isOver;
		}
		else if (data is (int, bool) tuple)
		{
			(taskId, isOver) = tuple;
		}
		TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data2 == null)
		{
			CloseFlymsg();
			return;
		}
		TDTaskType data3 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data2.tabType);
		if (data3 == null)
		{
			CloseFlymsg();
			return;
		}
		bind.SetLangString("txtTaskName", data2.name);
		bind.SetString("txtTaskState", isOver ? TDWordsTable.Get("ui_task_main_finish") : TDWordsTable.Get("ui_task_main_start"));
		InitAsyncImageLoad();
		LImage lImage = bind.Get<LImage>("imgTaskType");
		lImage?.SetSprite(null);
		string[] mapIcon = data3.mapIcon;
		if (mapIcon != null && mapIcon.Length != 0)
		{
			LoadImageAsync(lImage, mapIcon[0]);
		}
		_InitAnim();
		FinishImageLoadSetup(OnAsyncLoadComplete, "moduleTaskTip");
	}

	public override void OnShow()
	{
		base.OnShow();
	}

	public override void OnClose()
	{
		_StopHideTimer();
		_StopCloseTimer();
		anim?.Stop();
		base.OnClose();
	}

	private void _InitAnim()
	{
		m_animName = (isOver ? "anim_maincity_tasktip_complete" : "anim_maincity_tasktip_begin");
		AnimationState animationState = anim.get_Item(m_animName);
		if (animationState != null)
		{
			animationState.enabled = true;
			animationState.weight = 1f;
			animationState.time = 0f;
			anim.Sample();
		}
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		gameObject.SetActive(value: true);
		if (isOver)
		{
			AudioManager.Play("Play_SFX_System_HUD_Mission_Complete");
		}
		else
		{
			AudioManager.Play("Play_SFX_System_HUD_Mission_NewMission");
		}
		anim.Play(m_animName);
		float interval = TDGameTable.QueryFloat(ConstType.TASK_PAGE_AUTO_CLOSE_TIME, 2f);
		_StopHideTimer();
		timerHideAnim = TimerMgr.instance.Once(OnTimerHideAnim, interval, "timerHideAnim");
	}

	private void OnTimerHideAnim(float t)
	{
		anim.Play("anim_maincity_tasktip_out");
		_StopCloseTimer();
		timerClose = TimerMgr.instance.Once(OnTimerClose, 0.433f, "timerClose");
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}

	private void _StopHideTimer()
	{
		if (timerHideAnim > 0)
		{
			TimerMgr.instance.Stop(timerHideAnim);
		}
	}

	private void _StopCloseTimer()
	{
		if (timerClose > 0)
		{
			TimerMgr.instance.Stop(timerClose);
		}
	}

	public override bool OnPause()
	{
		anim?.Stop();
		return base.OnPause();
	}
}
