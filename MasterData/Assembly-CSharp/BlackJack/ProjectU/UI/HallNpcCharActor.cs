using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HallNpcCharActor : HallCharActorBase
{
	public SouShenMissionNPCInfo m_npcInfo;

	private void InitData(SouShenMissionNPCInfo p1)
	{
		m_npcInfo = p1;
	}

	public static HallNpcCharActor CreateActor(SouShenMissionNPCInfo p1, HallCharSlotSetting p2)
	{
		if (p1 == null)
		{
			return null;
		}
		HallNpcCharActor hallNpcCharActor = HomeActorBase.Create<HallNpcCharActor>(p1.MissionRefinerConf.NPCCharId, p2.gameObject);
		hallNpcCharActor.InitData(p1);
		hallNpcCharActor.Init(p2);
		return hallNpcCharActor;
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
