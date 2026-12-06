using CommonFrameWork;
using UnityEngine;
using UnityEngine.Playables;

public class ALNGANPIDNG : PlayableBehaviour
{
	public GameObject KJKNJOMJOOA;

	public GameObject HGHGNECHHIC;

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		KJKNJOMJOOA.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Male);
		HGHGNECHHIC.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.INKHHLBJPNH() == CKAPHICAFCE.Female);
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (CBJNHMPKKCN.effectivePlayState == PlayState.Paused)
		{
			KJKNJOMJOOA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HGHGNECHHIC.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
