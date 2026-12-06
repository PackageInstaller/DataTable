using UnityEngine.Playables;

public class EJCDMIPFFLM : PlayableBehaviour
{
	private BOKIHGAIAGG HMHHCMCGGAI;

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		if (HMHHCMCGGAI != null && HMHHCMCGGAI.HMCIPCHCCCH != null && HMHHCMCGGAI.ABEJGPBLGOF != null)
		{
			double time = GJIMKFDJNAL.GetTime();
			HMHHCMCGGAI.ABEJGPBLGOF.MFDCIMFFAME(time, CBJNHMPKKCN.deltaTime);
		}
		base.ProcessFrame(GJIMKFDJNAL, CBJNHMPKKCN, IOMJJOIODFH);
	}

	public void NPDMGKJOMDO(BOKIHGAIAGG BJNGHCLFJAL)
	{
		HMHHCMCGGAI = BJNGHCLFJAL;
	}
}
