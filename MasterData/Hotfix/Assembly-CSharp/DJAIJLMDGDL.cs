using System.Collections.Generic;
using CommonFrameWork;

public class DJAIJLMDGDL : global::AHAAAPDFHHJ<AGJBMLAJMNK>
{
	public DJAIJLMDGDL(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}

	protected override void HPEMFOAJBLD()
	{
		PEIMNEINELE.NKGFNBPBCGI<HGNAHHMJPDP>().IFJDKEPBAPK(IMBDBDFDNLH: true);
		StageSide stageSide = (StageSide)IAMNDCLKDIB.HPMLIOLJFFH;
		PEIMNEINELE.DBKDFKOEEIF.SendMessage(34u, stageSide);
		if (Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == stageSide)
		{
			List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
			PEIMNEINELE.DKOAFMOOAJI.FIODGKHBNAF(stageSide, list);
			for (int i = 0; i < list.Count; i++)
			{
				HCMEGELGGDA hCMEGELGGDA = list.get_Item(i);
				if (!hCMEGELGGDA.CMDCHMKIDID && !hCMEGELGGDA.LADOMFNPHAO && hCMEGELGGDA.OHAAPMNAEPF)
				{
					int aBKBEEHCCCO = hCMEGELGGDA.KFEFKPKMNBF;
					hCMEGELGGDA.MADLIDFHKLJ(aBKBEEHCCCO);
				}
			}
			global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
		}
		KIKIGOOBEJP();
	}
}
