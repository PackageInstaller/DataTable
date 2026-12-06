using SuperScrollView;

public class FJPMBHCHGGK
{
	private int HDBAAMDBLAK;

	private int GAEAECLKKCF = -1;

	private LoopGridViewItem MMBJDEGPFED;

	private LoopGridViewItem BJPKAKADIDC;

	public int PLOJGEPEHHL => HDBAAMDBLAK;

	public LoopGridViewItem AMIMBJODCHH => MMBJDEGPFED;

	public LoopGridViewItem PLMDONKADHH => BJPKAKADIDC;

	public int BIGKPIDLALL
	{
		get
		{
			return GAEAECLKKCF;
		}
		set
		{
			GAEAECLKKCF = value;
		}
	}

	public void NIJCKENBIHJ()
	{
		LoopGridViewItem loopGridViewItem = MMBJDEGPFED;
		while (loopGridViewItem != null)
		{
			loopGridViewItem.DFIBDEPGFIF = null;
			loopGridViewItem.OGIMJEELNCK = null;
			loopGridViewItem = loopGridViewItem.OGIMJEELNCK;
		}
		MMBJDEGPFED = null;
		BJPKAKADIDC = null;
		HDBAAMDBLAK = 0;
	}

	public LoopGridViewItem HFOJMPIGFPA(int EDKFLBJHOEB)
	{
		LoopGridViewItem loopGridViewItem = MMBJDEGPFED;
		while (loopGridViewItem != null)
		{
			if (loopGridViewItem.HEJPILMKMAL == EDKFLBJHOEB)
			{
				return loopGridViewItem;
			}
			loopGridViewItem = loopGridViewItem.OGIMJEELNCK;
		}
		return null;
	}

	public LoopGridViewItem AAKHLKGHFNL()
	{
		LoopGridViewItem bJPKAKADIDC = BJPKAKADIDC;
		if (MMBJDEGPFED == null)
		{
			return bJPKAKADIDC;
		}
		if (MMBJDEGPFED == BJPKAKADIDC)
		{
			MMBJDEGPFED = null;
			BJPKAKADIDC = null;
			HDBAAMDBLAK--;
			return bJPKAKADIDC;
		}
		BJPKAKADIDC = BJPKAKADIDC.DFIBDEPGFIF;
		BJPKAKADIDC.OGIMJEELNCK = null;
		HDBAAMDBLAK--;
		return bJPKAKADIDC;
	}

	public void HCKPJJHBOCF(LoopGridViewItem NDAPCHJMBGA)
	{
		NDAPCHJMBGA.DFIBDEPGFIF = null;
		NDAPCHJMBGA.OGIMJEELNCK = null;
		if (MMBJDEGPFED == null)
		{
			MMBJDEGPFED = NDAPCHJMBGA;
			BJPKAKADIDC = NDAPCHJMBGA;
			MMBJDEGPFED.DFIBDEPGFIF = null;
			MMBJDEGPFED.OGIMJEELNCK = null;
			HDBAAMDBLAK++;
		}
		else
		{
			MMBJDEGPFED.DFIBDEPGFIF = NDAPCHJMBGA;
			NDAPCHJMBGA.DFIBDEPGFIF = null;
			NDAPCHJMBGA.OGIMJEELNCK = MMBJDEGPFED;
			MMBJDEGPFED = NDAPCHJMBGA;
			HDBAAMDBLAK++;
		}
	}

	public LoopGridViewItem EGPBIHMKMNJ()
	{
		LoopGridViewItem mMBJDEGPFED = MMBJDEGPFED;
		if (MMBJDEGPFED == null)
		{
			return mMBJDEGPFED;
		}
		if (MMBJDEGPFED == BJPKAKADIDC)
		{
			MMBJDEGPFED = null;
			BJPKAKADIDC = null;
			HDBAAMDBLAK--;
			return mMBJDEGPFED;
		}
		MMBJDEGPFED = MMBJDEGPFED.OGIMJEELNCK;
		MMBJDEGPFED.DFIBDEPGFIF = null;
		HDBAAMDBLAK--;
		return mMBJDEGPFED;
	}

	public void FKPMEJDGPIH(LoopGridViewItem NDAPCHJMBGA)
	{
		NDAPCHJMBGA.DFIBDEPGFIF = null;
		NDAPCHJMBGA.OGIMJEELNCK = null;
		if (MMBJDEGPFED == null)
		{
			MMBJDEGPFED = NDAPCHJMBGA;
			BJPKAKADIDC = NDAPCHJMBGA;
			MMBJDEGPFED.DFIBDEPGFIF = null;
			MMBJDEGPFED.OGIMJEELNCK = null;
			HDBAAMDBLAK++;
		}
		else
		{
			BJPKAKADIDC.OGIMJEELNCK = NDAPCHJMBGA;
			NDAPCHJMBGA.DFIBDEPGFIF = BJPKAKADIDC;
			NDAPCHJMBGA.OGIMJEELNCK = null;
			BJPKAKADIDC = NDAPCHJMBGA;
			HDBAAMDBLAK++;
		}
	}

	public void NBBHBMCNDLC(LoopGridViewItem EKFEKPBBOFK, LoopGridViewItem NDAPCHJMBGA)
	{
		NDAPCHJMBGA.DFIBDEPGFIF = EKFEKPBBOFK.DFIBDEPGFIF;
		NDAPCHJMBGA.OGIMJEELNCK = EKFEKPBBOFK.OGIMJEELNCK;
		if (NDAPCHJMBGA.DFIBDEPGFIF != null)
		{
			NDAPCHJMBGA.DFIBDEPGFIF.OGIMJEELNCK = NDAPCHJMBGA;
		}
		if (NDAPCHJMBGA.OGIMJEELNCK != null)
		{
			NDAPCHJMBGA.OGIMJEELNCK.DFIBDEPGFIF = NDAPCHJMBGA;
		}
		if (MMBJDEGPFED == EKFEKPBBOFK)
		{
			MMBJDEGPFED = NDAPCHJMBGA;
		}
		if (BJPKAKADIDC == EKFEKPBBOFK)
		{
			BJPKAKADIDC = NDAPCHJMBGA;
		}
	}

	public LoopGridViewItem DHNHNCJMIOI(int MBGNAOPMGKG)
	{
		LoopGridViewItem loopGridViewItem = MMBJDEGPFED;
		while (loopGridViewItem != null)
		{
			if (loopGridViewItem.KNMOONJHJPI == MBGNAOPMGKG)
			{
				return loopGridViewItem;
			}
			loopGridViewItem = loopGridViewItem.OGIMJEELNCK;
		}
		return null;
	}
}
