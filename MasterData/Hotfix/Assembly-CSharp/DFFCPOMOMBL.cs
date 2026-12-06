using UnityEngine.Playables;

public class DFFCPOMOMBL : PlayableBehaviour
{
	private DNJBEJGCEKM CLDPCFJFIEC;

	private DNJBEJGCEKM DOBKPDGPIHG;

	public int DBJNMNBCCNB;

	public int KGFHPBMADND;

	public override void OnGraphStart(Playable GJIMKFDJNAL)
	{
		base.OnGraphStart(GJIMKFDJNAL);
		CLDPCFJFIEC = new DNJBEJGCEKM(1005u, this);
		DOBKPDGPIHG = new DNJBEJGCEKM(1006u, this);
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		if (KGFHPBMADND != 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(KGFHPBMADND);
			LKPKEOCIFAI.KFHLCPMNANK.GetDataById(KGFHPBMADND, ignoreEmpty: true);
		}
		else
		{
			KBAHJBOMBKH kBAHJBOMBKH = null;
			if (DBJNMNBCCNB != 0)
			{
				kBAHJBOMBKH = LKPKEOCIFAI.DAPOHGIJBHO.GetDataById(DBJNMNBCCNB);
				CLDPCFJFIEC.NGKDJOAJPGD = kBAHJBOMBKH.BFMLOLHOLPC;
				if (kBAHJBOMBKH.EJEAFLAIJLG != 0)
				{
					CGBMGEDJEOK.GIHGGCIHBLK((int)kBAHJBOMBKH.EJEAFLAIJLG);
				}
			}
		}
		CLDPCFJFIEC.LOICCCNFFCA();
	}

	public override void OnGraphStop(Playable GJIMKFDJNAL)
	{
		base.OnGraphStop(GJIMKFDJNAL);
		DOBKPDGPIHG?.LOICCCNFFCA();
	}
}
