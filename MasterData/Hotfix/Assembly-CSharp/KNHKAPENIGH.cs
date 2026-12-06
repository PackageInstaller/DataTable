using System.Collections.Generic;

public class KNHKAPENIGH : global::PHEDIINGBNG<NGKFNJPIPGL>
{
	private readonly HashSet<FIGHMNOJNOI> OIHMMCFMJEG = new HashSet<FIGHMNOJNOI>();

	public override bool AFFJPPPMDLD => true;

	public override bool OFBIOILPPGM => OIHMMCFMJEG.Count > 0;

	protected override void FAGHHFMMNLH()
	{
	}

	public override void MHEEICBDOEE()
	{
		BNMIMODLHDJ();
	}

	public override bool FJCKNDEFDKB(NGKFNJPIPGL DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL?.CDLGLPAMBLK == null || DMLAAAJAFLL.CDLGLPAMBLK.Count == 0)
		{
			return false;
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>(DMLAAAJAFLL.CDLGLPAMBLK.Count);
		foreach (KeyValuePair<uint, int> item in DMLAAAJAFLL.CDLGLPAMBLK)
		{
			if (item.Key != 0 && item.Value > 0)
			{
				dictionary.set_Item(item.Key, item.Value);
			}
		}
		if (dictionary.Count == 0)
		{
			return false;
		}
		FIGHMNOJNOI fIGHMNOJNOI = new FIGHMNOJNOI(new IMPPAIPJKPA
		{
			DENOMFMNECB = dictionary
		}, IGMJLLLLIGG);
		if (!fIGHMNOJNOI.AFFJPPPMDLD)
		{
			fIGHMNOJNOI.MHEEICBDOEE();
			return false;
		}
		OIHMMCFMJEG.Add(fIGHMNOJNOI);
		fIGHMNOJNOI.BCHALHMDDGC();
		return true;
	}

	public override void BNMIMODLHDJ()
	{
		foreach (FIGHMNOJNOI item in OIHMMCFMJEG)
		{
			item.MHEEICBDOEE();
		}
		OIHMMCFMJEG.Clear();
	}

	private void IGMJLLLLIGG(FIGHMNOJNOI JCEIECIHNLE)
	{
		if (OIHMMCFMJEG.Remove(JCEIECIHNLE))
		{
			JCEIECIHNLE.MHEEICBDOEE();
		}
	}

	public KNHKAPENIGH(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}
}
