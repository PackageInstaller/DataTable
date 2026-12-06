using System.Collections.Generic;
using UnityEngine;

public class FLJKDBMGKBD : global::AHAAAPDFHHJ<FMBLEKLMPNA>
{
	private float HANPKNHMLMP = 2.5f;

	protected override void LKOLLIOIEBI()
	{
		HANPKNHMLMP -= Time.deltaTime;
		if (HANPKNHMLMP <= 0f)
		{
			KIKIGOOBEJP();
		}
	}

	public FLJKDBMGKBD(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	protected override void HPEMFOAJBLD()
	{
		foreach (uint item in IAMNDCLKDIB.CLBEPHNHPGJ)
		{
			long nCBFACLCOGC = PEIMNEINELE.PHOLBPNDNGM.LFKIFOKMGKK(item);
			if (!(PEIMNEINELE.GIBOGLIBHNJ.BNDHOGCGPEB(nCBFACLCOGC) is BOFOBHMNACH { GCHCBHBKPML: not false } bOFOBHMNACH))
			{
				continue;
			}
			Animator animator = bOFOBHMNACH.AEMIODFJKKJ.EDKDAPFBELC<Animator>();
			if (animator != null)
			{
				if (IAMNDCLKDIB.BDMMJIDLNFC)
				{
					animator.SetTrigger("counterclockwise");
				}
				else
				{
					animator.SetTrigger("clockwise");
				}
			}
		}
		EENNNHMJHJI eENNNHMJHJI = PEIMNEINELE.GIBOGLIBHNJ.DEJKAKDEDIO(IAMNDCLKDIB.CKOIJDCICBH);
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		foreach (uint item2 in IAMNDCLKDIB.CLBEPHNHPGJ)
		{
			list.Add(item2);
		}
		eENNNHMJHJI?.GOJIHOMJIIL(list, IAMNDCLKDIB.BDMMJIDLNFC);
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
	}
}
