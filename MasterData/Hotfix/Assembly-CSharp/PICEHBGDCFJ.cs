using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class PICEHBGDCFJ : global::AHAAAPDFHHJ<DECNIGIPLPA>
{
	protected override void HPEMFOAJBLD()
	{
		foreach (JIOPDPDJLNI.BMOOEHNENHL item in Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ.FKEGFKEEFIJ)
		{
			foreach (KeyValuePair<uint, JIOPDPDJLNI.BMOOEHNENHL.JGFEMAKFLDD> item2 in item.HNBNCNKNJGN)
			{
				if (item2.Value.KKKOOFAJKLH == IAMNDCLKDIB.ACJMJBMDKAJ)
				{
					item2.Value.FNOIKKDCHEK();
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(101223u, IAMNDCLKDIB.ACJMJBMDKAJ);
		KIKIGOOBEJP();
	}

	public PICEHBGDCFJ(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
	}
}
