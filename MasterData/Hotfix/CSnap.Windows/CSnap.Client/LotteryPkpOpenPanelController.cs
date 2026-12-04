using System;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class LotteryPkpOpenPanelController : APanelController
{
	private MonoLotteryPkpOpenPanelController monoData;

	private Animation _anim;

	private Action closeCallback;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_anim == null)
		{
			_anim = GetComponent<Animation>();
		}
		_anim.Play();
		MonoSingleton<TimerManager>.Instance.AddTimer(PlayOutAnim, 1.3f);
	}

	private void PlayOutAnim()
	{
		MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeInAnimEnd, 0.2f);
	}

	private void OnTimeInAnimEnd()
	{
		CloseUI();
		closeCallback?.Invoke();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryPkpOpenPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
