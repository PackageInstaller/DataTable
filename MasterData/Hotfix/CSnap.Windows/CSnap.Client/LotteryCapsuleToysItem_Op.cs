using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class LotteryCapsuleToysItem_Op : APanelController
{
	private Animation _anim;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (_anim == null)
		{
			_anim = GetComponent<Animation>();
		}
		_anim.Play();
		MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeInAnimEnd, 0.875f);
	}

	private void OnTimeInAnimEnd()
	{
		CloseUI();
	}
}
