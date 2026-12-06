using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class BCACCKEAKGB : global::IDMLPJNFGGC<BCACCKEAKGB>
{
	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void FCJANODCMOJ()
	{
	}

	public MapField<uint, uint> ACDBAAPEGLC(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return null;
		}
		string[] array = dataById.DCKHJEPAPOG.Split(',');
		MapField<uint, uint> mapField = new MapField<uint, uint>();
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			mapField[uint.Parse(array2[0])] = uint.Parse(array2[1]);
		}
		return mapField;
	}

	public override void NNMHNLKPCHP()
	{
	}

	public override void HIEEPMPIBJD()
	{
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		JDNDJIONECO dataById = LKPKEOCIFAI.KBFPGFKFICN.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.GICFPAGICGE)
		{
			if (item != 0 && Singleton<APJIDFBGOHG>.MJOMJIHFBFF.DLAJGCFLCAK(item).IGAHIEELFOG == 0L)
			{
				return false;
			}
		}
		return true;
	}

	public void KPAHIJLHPAA(uint IHCHOJFOAAJ)
	{
		PlayerPrefs.SetInt("RoleTransformViewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + IHCHOJFOAAJ, 1);
		LPMJBJNIIGE();
	}

	public uint MAIFJPCNBGP()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool MLKGKNDBDEO(uint IHCHOJFOAAJ)
	{
		return PlayerPrefs.HasKey("RoleTransformViewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + IHCHOJFOAAJ);
	}

	public override void AFKBACPDFDO()
	{
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/RoleTransform";
	}

	public override void PDMONGPIPCG()
	{
	}
}
