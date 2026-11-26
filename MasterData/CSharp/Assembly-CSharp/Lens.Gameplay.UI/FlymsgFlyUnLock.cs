using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgFlyUnLock : FlymsgModule
{
	private const string txt_tip = "txt_tip";

	private const string txt_name = "txt_name";

	private string title;

	private string subTitle;

	private RectTransform rectTrans;

	private int timerID;

	protected override void SetData(object data)
	{
		if (data is long num)
		{
			title = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData((int)num).city.value;
			subTitle = TDWordsTable.Get("residual_code_worldexplorestore_01");
		}
		else if (data is int key)
		{
			title = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(key).city.value;
			subTitle = TDWordsTable.Get("residual_code_worldexplorestore_01");
		}
	}

	public override void Created()
	{
		base.Created();
		rectTrans = gameObject.GetComponent<RectTransform>();
	}

	public override void OnShow()
	{
		base.OnShow();
		AudioManager.Play("Play_SFX_System_HUD_General_FlyUnlock");
		rectTrans.anchoredPosition = new Vector2(-28f, 224f);
		bind.SetString("txt_tip", title);
		bind.SetString("txt_name", subTitle);
		timerID = TimerMgr.instance.Once(OnTimerClose, 2.2f, "OnTimerClose");
	}

	public override void OnClose()
	{
		base.OnClose();
		TimerMgr.instance.Stop(timerID);
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}
}
