using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI;

public class FlymsgMythicalPet : FlymsgModule
{
	private const string txt_mythicalPet = "txt_mythicalPet";

	private const string onClick_text = "onClick_text";

	private int m_timerId;

	public override void Created()
	{
		base.Created();
		bind.SetAction("onClick_text", OnClickText);
	}

	protected override void SetData(object data)
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		bind.SetString("txt_mythicalPet", TDWordsTable.Get("notice_world_rare_kibo_discovered"));
		float interval = TDGameTable.GetDataByDefaultInt("WORLD_KIBO_DISCOVERED_TIP_TIME", 5);
		m_timerId = TimerMgr.instance.Once(OnTimerClose, interval);
	}

	public override void OnHide()
	{
		base.OnHide();
		TimerMgr.instance.Stop(m_timerId);
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}

	private void OnClickText()
	{
		PageBigMapOptions pageBigMapOptions = ClassManager.Get<PageBigMapOptions>();
		pageBigMapOptions.showMythical = true;
		UIManager.Open("pageBigMap", pageBigMapOptions);
		CloseFlymsg();
	}
}
