using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class NOIAMIPJEEH : BFHJEDBHODL, GBGKODMIKAO, KFINOEEEPJJ, CIIEOGNMMGP, ODNDGNACLCE
{
	private readonly Dictionary<StageSide, OHLJACBFFMJ> MPHCIFOGCEE = new Dictionary<StageSide, OHLJACBFFMJ>();

	public Dictionary<StageSide, OHLJACBFFMJ> GIOKHMJOOPM => MPHCIFOGCEE;

	public void FDCHEKJPFDJ(IBNIPDLJNJP MJCKAFAFJCH)
	{
		if (MJCKAFAFJCH.FGCKOIFMBFB.MMINIJCHMDB == null)
		{
			return;
		}
		MapField<int, JBJAOLALBLO> mapField = MJCKAFAFJCH.FGCKOIFMBFB.MMINIJCHMDB.OODKBGFDMIL;
		if (mapField.Count != 0)
		{
			foreach (KeyValuePair<int, JBJAOLALBLO> item in mapField)
			{
				_ = item.Key;
				foreach (BECHNHICKHM item2 in item.Value.JDEBILKPPIB)
				{
					HLCIJAMNDNI(item2.HPMLIOLJFFH, item2.BKEPFEAFBCI, item2.NCCPELGGJOL, item2.MMINIJCHMDB, item2.DNGKFEIIPPF, KCICHNHNIBB: true);
				}
			}
			return;
		}
		uint id = 722u;
		Singleton<MessageSystemEx>.Instance.SendMessage(id, null);
	}

	public void Release()
	{
		KGMHJINBNED();
	}

	private void KGMHJINBNED()
	{
		MPHCIFOGCEE.Clear();
	}

	public void HLCIJAMNDNI(int ECPLMNIMDGH, bool DKCEDKKJCEL, uint GHOANJEJADK, int MNKKAIGENCD, uint CLJAGNNBCDP, bool KCICHNHNIBB)
	{
		OHLJACBFFMJ oHLJACBFFMJ = new OHLJACBFFMJ
		{
			HPMLIOLJFFH = (StageSide)ECPLMNIMDGH,
			BKEPFEAFBCI = DKCEDKKJCEL,
			ILPBKBJOJJO = GHOANJEJADK,
			MMINIJCHMDB = MNKKAIGENCD,
			DNGKFEIIPPF = CLJAGNNBCDP,
			ECPMNOLFOHM = KCICHNHNIBB
		};
		MPHCIFOGCEE.set_Item((StageSide)ECPLMNIMDGH, oHLJACBFFMJ);
		uint id = (KCICHNHNIBB ? 722u : 721u);
		Singleton<MessageSystemEx>.Instance.SendMessage(id, oHLJACBFFMJ);
	}

	public void AGOCBNJKFCJ()
	{
		KGMHJINBNED();
		Singleton<MessageSystemEx>.Instance.SendMessage(726u, null);
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
	}

	public void Update()
	{
	}
}
