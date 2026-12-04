using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;

namespace CSnap.Client;

public class LotteryCapsuleToysItem_Gacha : APanelController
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
		MonoSingleton<TimerManager>.Instance.AddTimer(OnTimeInAnimEnd, 0.75f);
	}

	private void OnTimeInAnimEnd()
	{
		ModelFacade4All.GetModel<ModelItem>().SetQueuePopShow(needSuspend: false, ITEM_POPSHOW_REASON.Lottery);
		CloseUI();
	}
}
