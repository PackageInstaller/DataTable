using Azur.Gameplay.UI;

namespace Azur.Gameplay.CommonCounter;

public class PlayableScoreboardUIOptions : UIModuleOptions
{
	public int leftValue;

	public int rightValue;

	public bool visible;

	public bool initData;

	public bool updateLeftOnly;

	public bool updateRightOnly;

	public override void OnReset()
	{
		base.OnReset();
		leftValue = 0;
		rightValue = 0;
		visible = true;
		initData = false;
		updateLeftOnly = false;
		updateRightOnly = false;
	}
}
