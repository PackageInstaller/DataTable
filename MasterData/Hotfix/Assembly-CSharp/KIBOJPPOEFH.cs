using UnityEngine.Playables;

public class KIBOJPPOEFH : PlayableBehaviour
{
	public int GIEACJDPFDG;

	private CriLipsDeformerForAtomSourceEx MFFDCPGNMAO;

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		MFFDCPGNMAO = IOMJJOIODFH as CriLipsDeformerForAtomSourceEx;
		if (MFFDCPGNMAO != null)
		{
			MFFDCPGNMAO.HLDLENINHEL(GIEACJDPFDG);
		}
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (MFFDCPGNMAO != null)
		{
			MFFDCPGNMAO.CMFPKACDKOE();
		}
	}
}
