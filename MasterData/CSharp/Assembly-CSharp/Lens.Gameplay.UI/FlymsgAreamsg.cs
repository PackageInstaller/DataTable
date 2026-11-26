using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgAreamsg : FlymsgModule
{
	private const string txtMsg = "txtMsg";

	private int timer;

	private int subAreaLevel = 1;

	public override void OnClose()
	{
		_StopTimer();
		base.OnClose();
	}

	protected override void SetData(object data)
	{
		subAreaLevel = (int)data;
	}

	public override void OnShow()
	{
		base.OnShow();
		(gameObject.transform as RectTransform).anchoredPosition3D = new Vector3(0f, -110.5f, 0f);
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData((subAreaLevel == 1) ? AzurWorld.areaManager.GetSubAreaId() : AzurWorld.areaManager.GetSubSubAreaId());
		if (data == null || data.poi != 1)
		{
			CloseFlymsg();
			return;
		}
		if (!string.IsNullOrEmpty(data.name.value))
		{
			bind.SetLangString("txtMsg", data.name);
		}
		else
		{
			bind.SetLangString("txtMsg", data.multiPlayerCityName);
		}
		_StopTimer();
		timer = TimerMgr.instance.Once(OnTimerAreaShow, 2.5f, "areaTimer");
	}

	public override void OnHide()
	{
		base.OnHide();
		_StopTimer();
	}

	private void _StopTimer()
	{
		if (timer > 0)
		{
			TimerMgr.instance.Stop(timer);
		}
	}

	private void OnTimerAreaShow(float t)
	{
		CloseFlymsg();
	}
}
