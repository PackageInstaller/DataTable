using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class FlymsgManagedBattle : FlymsgModule
{
	private TimerComponent timer;

	public override void Created()
	{
		base.Created();
		timer = AddComponent<TimerComponent>();
		timer.AddTimerOnce(OnTimer, 2f);
	}

	protected override void SetData(object data)
	{
	}

	private void OnTimer(float t)
	{
		CloseFlymsg();
	}
}
