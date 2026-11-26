using Azur.Gameplay;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgMainCityMsg : FlymsgModule
{
	private const string txtMsg = "txtMsg";

	private int timer;

	protected override void SetData(object data)
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		(gameObject.transform as RectTransform).anchoredPosition3D = new Vector3(0f, -110.5f, 0f);
		int areaId = AzurWorld.MultiPlayerCityMgr.GetAreaId();
		if (areaId == 0)
		{
			areaId = AzurWorld.areaManager.GetAreaId();
		}
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId);
		if (data == null || data.poi != 1)
		{
			CloseFlymsg();
			return;
		}
		bind.SetLangString("txtMsg", data.multiPlayerCityName);
		timer = TimerMgr.instance.Once(OnTimerAreaShow, 2.5f, "areaTimer");
		GameAudioManager.PlaySound("Play_SFX_System_HUD_Mission_NewMission");
	}

	public override void OnHide()
	{
		base.OnHide();
		TimerMgr.instance.Stop(timer);
	}

	private void OnTimerAreaShow(float t)
	{
		CloseFlymsg();
	}

	public override bool OnPause()
	{
		if (ShouldEnqueueOnPause())
		{
			AzurWorld.FlymsgManager.EnqueueNoPlay(name, (options as FlymsgOptions)?.data, isChangeSceneClear: true);
			return true;
		}
		return false;
	}
}
