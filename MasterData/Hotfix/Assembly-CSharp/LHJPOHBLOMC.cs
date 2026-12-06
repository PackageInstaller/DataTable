public class LHJPOHBLOMC : GEJDDAMFEIB
{
	public override void EKAPGCHIKMP(bool OAOGNLALFOE)
	{
		base.EKAPGCHIKMP(OAOGNLALFOE);
		for (int i = 0; i < LAFFMDPCCGF.Count; i++)
		{
			if (!LAFFMDPCCGF.get_Item(i).LNNLPNAHFGH && LAFFMDPCCGF.get_Item(i).LADEFIDHCGF(this))
			{
				JMKLFMHKNJN jMKLFMHKNJN = LAFFMDPCCGF.get_Item(i);
				if (jMKLFMHKNJN is OCGAJBLMNAC)
				{
					(jMKLFMHKNJN as OCGAJBLMNAC).AJKNLFGKEND = true;
				}
			}
		}
	}

	public override bool PEGOFJHGEBN(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN GEEIOAEFEIG)
	{
		base.PEGOFJHGEBN(EBMBKEMFICN, GEEIOAEFEIG);
		if (!(EBMBKEMFICN is OCGAJBLMNAC))
		{
			return false;
		}
		(EBMBKEMFICN as OCGAJBLMNAC).AJKNLFGKEND = false;
		return true;
	}
}
