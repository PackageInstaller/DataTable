using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgJourneyUnlock : FlymsgModule
{
	private const string txt_desc = "txt_desc";

	private const string group_name = "group_name";

	private const string img_journeyGroup = "img_journeyGroup";

	private int id;

	private int timerAnim;

	private int timerClose;

	private Animation anim;

	public override void Created()
	{
		base.Created();
		anim = gameObject.GetComponent<Animation>();
	}

	protected override void SetData(object data)
	{
		if (data is long num)
		{
			id = (int)num;
		}
		else if (data is int num2)
		{
			id = num2;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		TDJourneyTab data = TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetData(id);
		if (!TDBaseTable<TDJourneyTabTable, TDJourneyTab, int>.GetInstance().HasKey(id))
		{
			CloseFlymsg();
			return;
		}
		InitAsyncImageLoad();
		bind.SetLangString("group_name", data.name);
		bind.SetLangString("txt_desc", TDWordsTable.GetData("ui_journey_unlock_title").words);
		LoadImageAsync(bind.Get<LImage>("img_journeyGroup"), data.unlockIcon[0]);
		FinishImageLoadSetup(OnAsyncLoadComplete, "moduleJourneyUnlockShow");
	}

	public override void OnClose()
	{
		base.OnClose();
		TimerMgr.instance.Stop(timerAnim);
		TimerMgr.instance.Stop(timerClose);
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		AudioManager.Play("Play_SFX_System_UI_Journey_Unlock");
		float num = TDGameTable.QueryFloat(ConstType.UI_TRAVEL_UNLOCK_PLAYTIME, 4f);
		anim.Play("anim_journey_unlcokshowMG_open");
		timerAnim = TimerMgr.instance.Once(OnTimerAnim, num - 1f, "closeAnim");
		timerClose = TimerMgr.instance.Once(OnTimerClose, num - 1f, "closeTimer");
	}

	private void OnTimerAnim(float t)
	{
		anim.Play("anim_journey_unlcokshow_close");
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}
}
