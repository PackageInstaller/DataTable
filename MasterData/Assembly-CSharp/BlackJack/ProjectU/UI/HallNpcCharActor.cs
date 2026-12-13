using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class HallNpcCharActor : HallCharActorBase
{
	public SouShenMissionNPCInfo m_npcInfo;

	private void InitData(SouShenMissionNPCInfo _1)
	{
		m_npcInfo = _1;
	}

	public static HallNpcCharActor CreateActor(SouShenMissionNPCInfo _1, HallCharSlotSetting _1)
	{
		if (_1 == null)
		{
			return null;
		}
		HallNpcCharActor hallNpcCharActor = HomeActorBase.Create<HallNpcCharActor>(_1.MissionRefinerConf.NPCCharId, _1.gameObject);
		hallNpcCharActor.InitData(_1);
		hallNpcCharActor.Init(_1);
		return hallNpcCharActor;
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
