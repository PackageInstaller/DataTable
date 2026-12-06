using UnityEngine;
using UnityEngine.Playables;

public class HJEICBMOGPD : PlayableBehaviour
{
	public LoungeModelMaterialAsset OKNBAOEBDKL;

	private Material GBHHJDCNCLH;

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		base.ProcessFrame(GJIMKFDJNAL, CBJNHMPKKCN, IOMJJOIODFH);
		GBHHJDCNCLH = IOMJJOIODFH as Material;
		if (GBHHJDCNCLH != null)
		{
			GBHHJDCNCLH.SetFloat("_FaceLightDirAdjustment", OKNBAOEBDKL.adjustmentValue);
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		base.OnBehaviourPause(GJIMKFDJNAL, CBJNHMPKKCN);
		if (GBHHJDCNCLH != null)
		{
			GBHHJDCNCLH.SetFloat("_FaceLightDirAdjustment", OKNBAOEBDKL.originValue);
		}
	}
}
