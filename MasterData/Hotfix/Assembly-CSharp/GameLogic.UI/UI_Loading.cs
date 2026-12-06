using System;
using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Loading : UIBase
{
	public UIPanel uiPanel_prog;

	public GameObject uiObj_sd;

	private float _prog;

	private Action _finish;

	private float _max = 1080f;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__AutoLoadingProg>(Callback_AutoProgUpdate);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__ManualLoadingProg>(Callback_ManualProgUpdate);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__CombatLoadingStart>(Callback_CombatLoadingStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__CombatLoadingEnd>(Callback_CombatLoadingEnd);
		_max = MonoSingleton<UIMgr>.Get().GetScreenSize().x;
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__AutoLoadingProg>(Callback_AutoProgUpdate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__ManualLoadingProg>(Callback_ManualProgUpdate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__CombatLoadingStart>(Callback_CombatLoadingStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__CombatLoadingEnd>(Callback_CombatLoadingEnd);
		CleanUp();
	}

	private void Callback_AutoProgUpdate(Action finish)
	{
		CleanUp();
		_finish = finish;
		Vector2 clipOffset = uiPanel_prog.clipOffset;
		clipOffset.x = 0f - _max;
		uiPanel_prog.clipOffset = clipOffset;
		float num = 1.6f;
		float speed = _max / num;
		GameTimer.CreateOnce("CommonLoading", num, (float pass, float delta) =>
		{
			if (uiPanel_prog != null)
			{
				Vector2 clipOffset2 = uiPanel_prog.clipOffset;
				clipOffset2.x = speed * pass - _max;
				uiPanel_prog.clipOffset = clipOffset2;
			}
		}, () =>
		{
			if (uiPanel_prog != null)
			{
				Vector2 clipOffset2 = uiPanel_prog.clipOffset;
				clipOffset2.x = 0f;
				uiPanel_prog.clipOffset = clipOffset2;
			}
			_finish?.Invoke();
			_finish = null;
		});
	}

	private void Callback_ManualProgUpdate(float prog)
	{
		Refresh(prog);
	}

	private void Callback_CombatLoadingStart(Action start)
	{
	}

	private void Callback_CombatLoadingEnd(Action end)
	{
	}

	private void Refresh(float prog)
	{
		_prog = Mathf.Clamp(prog + 0.06f, 0f, 1f);
		Vector2 clipOffset = uiPanel_prog.clipOffset;
		clipOffset.x = (_prog - 1f) * _max;
		uiPanel_prog.clipOffset = clipOffset;
	}

	private void CleanUp()
	{
		if (_finish != null)
		{
			GameTimer.ClearOnce("CommonLoading", ignoreAction: true);
			_finish();
			_finish = null;
		}
	}
}
