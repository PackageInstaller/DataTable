namespace BlackJack.ProjectU.UI;

public class HallNorCharActor : HallCharActorBase
{
	public int m_showId;

	public static HallNorCharActor CreateActor(int p1, int p2, HallCharSlotSetting p3)
	{
		if (p1 == 0)
		{
			return null;
		}
		HallNorCharActor hallNorCharActor = HomeActorBase.Create<HallNorCharActor>(p1, p3.gameObject, p2);
		hallNorCharActor.Init(p3);
		return hallNorCharActor;
	}

	private void DefaultAni(bool p1 = true)
	{
		if (!string.IsNullOrEmpty(HallCharSlotSetting.DefaultAni))
		{
			PlayAnimation(HallCharSlotSetting.DefaultAni, p1);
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
