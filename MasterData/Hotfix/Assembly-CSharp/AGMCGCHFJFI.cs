using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class AGMCGCHFJFI : global::AHAAAPDFHHJ<NAIACMOFBNN>
{
	private JPIBEPHOMCD HKOOHPHPEJH;

	public AGMCGCHFJFI(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
		HKOOHPHPEJH = LBAGFFMFJLC.NKGFNBPBCGI<JPIBEPHOMCD>();
	}

	protected override void HPEMFOAJBLD()
	{
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		HKOOHPHPEJH.FIODGKHBNAF((StageSide)IAMNDCLKDIB.HPMLIOLJFFH, list);
		for (int i = 0; i < list.Count; i++)
		{
			HCMEGELGGDA hCMEGELGGDA = list.get_Item(i);
			if (!hCMEGELGGDA.LADOMFNPHAO && hCMEGELGGDA.OHAAPMNAEPF)
			{
				hCMEGELGGDA.GNLGHIDBGGI();
			}
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
		Singleton<MessageSystemEx>.Instance.SendMessage(711u, null);
		KIKIGOOBEJP();
	}
}
