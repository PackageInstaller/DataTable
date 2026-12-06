using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

public class KKDIJOBHDDC : IHPMPMEEHDI
{
	[CompilerGenerated]
	private readonly uint NECLFKBABGM__BackingField;

	[CompilerGenerated]
	private readonly uint EHCLCAOADON__BackingField;

	[CompilerGenerated]
	private Dictionary<MEIPFEEBMBE, uint> CEBENPGLNDB__BackingField = new Dictionary<MEIPFEEBMBE, uint>(4);

	public uint CBLHHMLLKCE;

	public readonly AFNLIALJFKH JJJGGHICLLA;

	public readonly NOKDALEEMFG JDLDCJFDAOL;

	public readonly BGPPBPIBLCI LEFFCNGGDON;

	public readonly GBGPNHGAJNN KENGEEAMMAN;

	public readonly LEDMKNJPNOE IHILCLOEHPK;

	[CompilerGenerated]
	private readonly APIAHJFDKDN OOBFNBGJHBL__BackingField;

	public uint IDFOJNANKID
	{
		[CompilerGenerated]
		get
		{
			return NECLFKBABGM__BackingField;
		}
	}

	public uint BLLDHHKMDKH
	{
		[CompilerGenerated]
		get
		{
			return EHCLCAOADON__BackingField;
		}
	}

	public MHMDGBGONNH NLCEOGLCJCH
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public Dictionary<MEIPFEEBMBE, uint> PCKGGIMNNOC
	{
		[CompilerGenerated]
		get
		{
			return CEBENPGLNDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEBENPGLNDB__BackingField = value;
		}
	}

	public APIAHJFDKDN EOAHDAGOFCK
	{
		[CompilerGenerated]
		get
		{
			return OOBFNBGJHBL__BackingField;
		}
	}

	public uint ECOEIALADGN
	{
		get
		{
			if (JJJGGHICLLA == null)
			{
				return 0u;
			}
			return JJJGGHICLLA.AJGGBAGJJCI;
		}
	}

	public uint NJDOHPDMNOG => EOAHDAGOFCK?.JPMADBNFNEF ?? 0;

	public uint EJDPDLJHBNN => EOAHDAGOFCK?.GEAAHJFFIMG ?? 0;

	public static bool JEIHDCDKDGE(int DAMPEAMEBPB, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)((double[])/*Error near IL_0005: Stack underflow*/)[-15] != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void OLDDPPFABDO(GKHHCDKDIPB MMFFNBMOIDG)
	{
		MMFFNBMOIDG.NMIDFDIBJOA(JJJGGHICLLA);
	}

	public KKDIJOBHDDC(uint DKBJMKECJMN, AFNLIALJFKH CFEJIGPPPGA, APIAHJFDKDN JGGBFMLCDFH, RepeatedField<NJEDNGHNLKB> LGKFKGOODHI = null)
	{
		NECLFKBABGM__BackingField = DKBJMKECJMN;
		EHCLCAOADON__BackingField = CFEJIGPPPGA.BJHIGAPDGBP;
		JJJGGHICLLA = CFEJIGPPPGA;
		OOBFNBGJHBL__BackingField = JGGBFMLCDFH;
		if (JJJGGHICLLA.KENMIMNJJFF != 0)
		{
			LEFFCNGGDON = LKPKEOCIFAI.IMEDMNHJGKL.GetDataById(JJJGGHICLLA.KENMIMNJJFF);
		}
		if (JJJGGHICLLA.PDOFPBJLGCG != 0)
		{
			JDLDCJFDAOL = LKPKEOCIFAI.DMPLGEKOIPL.GetDataById(JJJGGHICLLA.PDOFPBJLGCG);
		}
		if (JJJGGHICLLA.AJJPGOEOHBB != 0)
		{
			KENGEEAMMAN = LKPKEOCIFAI.KCJALEFLCPE.GetDataById(JJJGGHICLLA.AJJPGOEOHBB);
		}
		if (LGKFKGOODHI != null)
		{
			for (int i = 0; i < LGKFKGOODHI.Count; i++)
			{
				if (LGKFKGOODHI[i] != null && LGKFKGOODHI[i].LPPNHNIELOA != 0 && JEIHDCDKDGE(i, out var KMGKMBGJOCK))
				{
					PCKGGIMNNOC.set_Item(KMGKMBGJOCK, LGKFKGOODHI[i].LPPNHNIELOA);
				}
			}
		}
		IHILCLOEHPK = LKPKEOCIFAI.IDPJKFDBFCB.GetDataById(JJJGGHICLLA.BJHIGAPDGBP, ignoreEmpty: true);
	}

	public void HILECNFGDIM(MEIPFEEBMBE LIIAEDJDEMG, uint PNNMKIICJPD)
	{
		if (PNNMKIICJPD == 0)
		{
			PCKGGIMNNOC.Remove(LIIAEDJDEMG);
		}
		else
		{
			PCKGGIMNNOC.set_Item(LIIAEDJDEMG, PNNMKIICJPD);
		}
	}

	public bool GPLALFMHHMK()
	{
		return true;
	}

	public void PBOHNLBBPFN(RepeatedField<uint> DJLOAEKCBGO)
	{
		if (DJLOAEKCBGO == null)
		{
			return;
		}
		for (int i = 0; i < DJLOAEKCBGO.Count; i++)
		{
			uint num = DJLOAEKCBGO[i];
			if (num != 0 && JEIHDCDKDGE(i, out var KMGKMBGJOCK))
			{
				PCKGGIMNNOC.set_Item(KMGKMBGJOCK, num);
			}
		}
	}
}
