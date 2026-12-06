using GF2.Battle;
using UnityEngine;

public class DIOLAGEPIDA : global::OPNHILNJIEI<IECPKFEGGEL>
{
	private Vector3 KAOFIIGEMMC;

	protected override void CPBMNOHGBKN()
	{
	}

	protected override void HEDCNIKFCDC()
	{
		if (GFKBKBMMPCO.OMHLKPAOINB.JLJJLHALGAD != null && GFKBKBMMPCO.OMHLKPAOINB.HPOJNFBEIIN is FollowingGadget followingGadget)
		{
			followingGadget.Target = GFKBKBMMPCO.JHHEGMDHCHC.transform;
			if (followingGadget.Target == null)
			{
				Debug.LogError("跟随物件设置目标错误");
				MHIOJJOMPLN();
			}
			if (!GFKBKBMMPCO.CPNEHBIHDCA)
			{
				followingGadget.NNMFPHAGGGB();
			}
			followingGadget.enabled = GFKBKBMMPCO.CPNEHBIHDCA;
		}
		MHIOJJOMPLN();
	}
}
