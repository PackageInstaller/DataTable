namespace GameLogic.UI;

public class MallTouchSwitch : UserTouchSensor
{
	public UIPage_MallRecommend uIPage_MallRecommend;

	private void Start()
	{
		RegisterSwipeAction((float x) =>
		{
			if (x > 0f)
			{
				uIPage_MallRecommend.SweepLeft();
			}
			else
			{
				uIPage_MallRecommend.SweepRight();
			}
			swipping = false;
		}, null);
	}
}
