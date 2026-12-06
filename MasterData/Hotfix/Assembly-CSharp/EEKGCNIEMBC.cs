using System.Runtime.CompilerServices;

public class EEKGCNIEMBC : global::ACIGHLFFJGI<EOICOPLMKAL>
{
	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	private int MDDLLMFBPIB;

	public string MOLMKCBPIAH
	{
		[CompilerGenerated]
		get
		{
			return OOKBHNHKFFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOKBHNHKFFN__BackingField = value;
		}
	}

	public EEKGCNIEMBC(int MDDLLMFBPIB, string LOFOELMBDBM)
	{
		this.MDDLLMFBPIB = MDDLLMFBPIB;
		MOLMKCBPIAH = LOFOELMBDBM;
	}

	public bool NHJEPJPHBEB(EOICOPLMKAL HFFBNOLPGEK)
	{
		if (HFFBNOLPGEK == null)
		{
			return false;
		}
		if (HFFBNOLPGEK.GOPBIHCCKAD.FEEFMPNHIOM + 1 == (uint)MDDLLMFBPIB)
		{
			return true;
		}
		MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(HFFBNOLPGEK.GOPBIHCCKAD.FEEFMPNHIOM);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.CGICCNONPAJ)
		{
			if (item + 1 == (uint)MDDLLMFBPIB)
			{
				return true;
			}
		}
		return false;
	}
}
