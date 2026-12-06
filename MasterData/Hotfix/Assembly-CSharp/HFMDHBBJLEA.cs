using Google.Protobuf.Collections;

public static class HFMDHBBJLEA
{
	public static RepeatedField<uint> EPDHEMDJPHA(this PBFKEBDAPEC JFAPFGPBLIB)
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(JFAPFGPBLIB.MCGAGLHLLPG);
		for (int i = 0; i < dataById.CMNJFIHAGBM.Count; i++)
		{
			if (JFAPFGPBLIB.PPBLDKLONID.Count > i)
			{
				repeatedField.Add(JFAPFGPBLIB.PPBLDKLONID[i].BJHIGAPDGBP);
			}
			else
			{
				repeatedField.Add(0u);
			}
		}
		return repeatedField;
	}

	public static void OEEAOPBCIIO(this PBFKEBDAPEC JFAPFGPBLIB)
	{
		for (int i = JFAPFGPBLIB.PPBLDKLONID.Count; i < 4; i++)
		{
			JFAPFGPBLIB.PPBLDKLONID.Add(new PBFKEBDAPEC.MEEAHAPGCOC.AEONHCKOBJB());
		}
	}

	public static RepeatedField<uint> PLHMNEKFHDG(this PBFKEBDAPEC JFAPFGPBLIB)
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(JFAPFGPBLIB.MCGAGLHLLPG);
		for (int i = 0; i < dataById.CMNJFIHAGBM.Count; i++)
		{
			if (JFAPFGPBLIB.PPBLDKLONID.Count > i)
			{
				repeatedField.Add(JFAPFGPBLIB.PPBLDKLONID[i].PPELAJBDGDG);
			}
			else
			{
				repeatedField.Add(0u);
			}
		}
		return repeatedField;
	}
}
