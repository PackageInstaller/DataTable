using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class BMOCEHBGGKJ : global::IDMLPJNFGGC<BMOCEHBGGKJ>
{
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
			string[] array2 = dataById.DCKHJEPAPOG.Split(':');
			mapField[uint.Parse(array2[0])] = uint.Parse(array2[1]);
		}
		return mapField;
	}

	public override void PDMONGPIPCG()
	{
		FCJANODCMOJ();
	}

	public override void NNMHNLKPCHP()
	{
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/ChrTry";
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool KAFJOHHBFEO(uint IHCHOJFOAAJ)
	{
		return PlayerPrefs.HasKey("ChrTryViewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + IHCHOJFOAAJ);
	}

	public override void HIEEPMPIBJD()
	{
	}

	public override void PLHFJANIKPL()
	{
	}

	public override void FCJANODCMOJ()
	{
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.TryStage);
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void AFKBACPDFDO()
	{
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		BBGIGIOKOGF dataById = LKPKEOCIFAI.DIBAAMMFDBF.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return false;
		}
		PPFOGGEBJNC dataById2 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(long.Parse(dataById.MMDPLJAANBI));
		if (dataById2 == null)
		{
			return false;
		}
		uint iHCHOJFOAAJ = uint.Parse(dataById2.JJJCIPHCKHN);
		return Singleton<APJIDFBGOHG>.MJOMJIHFBFF.DLAJGCFLCAK(iHCHOJFOAAJ).IGAHIEELFOG != 0;
	}

	public void ONLOOCDFCOG(uint IHCHOJFOAAJ)
	{
		PlayerPrefs.SetInt("ChrTryViewed_" + Singleton<AccountNetCmdHandler>.Instance.GetUID() + "_" + IHCHOJFOAAJ, 1);
		LPMJBJNIIGE();
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public uint MAIFJPCNBGP()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}
}
