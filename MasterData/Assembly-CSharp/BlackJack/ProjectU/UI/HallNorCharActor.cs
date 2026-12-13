namespace BlackJack.ProjectU.UI;

public class HallNorCharActor : HallCharActorBase
{
	public int m_showId;

	public static HallNorCharActor CreateActor(int _1, int _1, HallCharSlotSetting _1)
	{
		if (_1 == 0)
		{
			return null;
		}
		HallNorCharActor hallNorCharActor = HomeActorBase.Create<HallNorCharActor>(_1, _1.gameObject, _1);
		hallNorCharActor.Init(_1);
		return hallNorCharActor;
	}

	private void DefaultAni(bool _1 = true)
	{
		if (!string.IsNullOrEmpty(HallCharSlotSetting.DefaultAni))
		{
			PlayAnimation(HallCharSlotSetting.DefaultAni, _1);
		}
		else
		{
			PlayAnimation(HallCharActorBase.m_defaultAnimName);
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		DefaultAni();
	}
}
