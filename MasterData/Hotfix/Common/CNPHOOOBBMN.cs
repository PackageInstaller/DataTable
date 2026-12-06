using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

internal class CNPHOOOBBMN : MDFLGOAOJLP, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[CompilerGenerated]
	private short NEGAEHLHNBC__BackingField;

	[CompilerGenerated]
	private byte KBJLJHDPCEE__BackingField;

	private Dictionary<byte, List<CGDNCFOLPIG>> CMKFEALMCMC = new Dictionary<byte, List<CGDNCFOLPIG>>();

	private short[] LMOGGBBCGNH = Array.Empty<short>();

	public short AFJEICGJCPI
	{
		[CompilerGenerated]
		get
		{
			return NEGAEHLHNBC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NEGAEHLHNBC__BackingField = value;
		}
	}

	public byte DOPNCIPADBF
	{
		[CompilerGenerated]
		get
		{
			return KBJLJHDPCEE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBJLJHDPCEE__BackingField = value;
		}
	}

	public override void AEBAJCKGAEE()
	{
		base.AEBAJCKGAEE();
		if (AFJEICGJCPI != DOPNCIPADBF)
		{
			AFJEICGJCPI = DOPNCIPADBF;
		}
	}

	public (int target, IReadOnlyList<CGDNCFOLPIG> abilities) BLLEFNDNMEF()
	{
		if (CMKFEALMCMC.TryGetValue(DOPNCIPADBF, out var value))
		{
			return (target: LKPKEOCIFAI.FMHCNCJCEMH.GetDataById(MANMOGNCGEF).EMALMDIOCAB[DOPNCIPADBF].KKGEHCPMFDC, abilities: value);
		}
		return (target: 0, abilities: Array.Empty<CGDNCFOLPIG>());
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<GBPAEJDNNOC>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, GIKLBONGDPB(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	private byte MFOHFNMHKOH(int MNKKAIGENCD)
	{
		byte result = 0;
		for (byte b = 0; b < LMOGGBBCGNH.Length; b++)
		{
			if (MNKKAIGENCD > LMOGGBBCGNH[b])
			{
				result = (byte)(b + 1);
			}
		}
		return result;
	}

	public override void CPHAJOBJLKL(CIMLEMMOIHL EPPEJNDCLJL, JHIPCCLDIPC JGKAHBPHPFO, Unique DOGCJFDKLOB)
	{
		base.CPHAJOBJLKL(EPPEJNDCLJL, JGKAHBPHPFO, DOGCJFDKLOB);
		LMOGGBBCGNH = new short[EPPEJNDCLJL.KPOLEAOAAAA.Length];
		for (int i = 0; i < LMOGGBBCGNH.Length; i++)
		{
			LMOGGBBCGNH[i] = (short)EPPEJNDCLJL.KPOLEAOAAAA[i];
		}
		CMKFEALMCMC = new Dictionary<byte, List<CGDNCFOLPIG>>();
		for (int j = 0; j < EPPEJNDCLJL.EMALMDIOCAB.Length; j++)
		{
			List<CGDNCFOLPIG> list = new List<CGDNCFOLPIG>();
			int[] fACHJEKJKJB = EPPEJNDCLJL.EMALMDIOCAB[j].FACHJEKJKJB;
			foreach (int cPGODOAFLFF in fACHJEKJKJB)
			{
				list.Add(JGKAHBPHPFO.AGPDMHOLDNP.PHELGEMLMNI(JGKAHBPHPFO.EMLACPILNKI(), DOGCJFDKLOB, (uint)cPGODOAFLFF));
			}
			CMKFEALMCMC.Add((byte)j, list);
		}
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		AFJEICGJCPI = 0;
		DOPNCIPADBF = 0;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<byte, List<CGDNCFOLPIG>>, byte, List<CGDNCFOLPIG>>(CMKFEALMCMC);
		CMKFEALMCMC = null;
		HNHBCCDGDDP.HLLDFDHEBDH(LMOGGBBCGNH);
		LMOGGBBCGNH = null;
	}

	public GBPAEJDNNOC GIKLBONGDPB(EEOOCJKKFLF MLJAAIOBKGA)
	{
		GBPAEJDNNOC result = new GBPAEJDNNOC
		{
			NDLNINNCHLP = HPDKJFHFKBD(MLJAAIOBKGA),
			AFJEICGJCPI = AFJEICGJCPI,
			DOPNCIPADBF = DOPNCIPADBF,
			CMKFEALMCMC = MLJAAIOBKGA.LCFLIKEAFNJ(CMKFEALMCMC)
		};
		if (CMKFEALMCMC != null)
		{
			foreach (KeyValuePair<byte, List<CGDNCFOLPIG>> item in CMKFEALMCMC)
			{
				MLJAAIOBKGA.JFMHLCOKBOA(item.Value);
			}
		}
		result.LMOGGBBCGNH = MLJAAIOBKGA.NBJAIIHOMJG(LMOGGBBCGNH);
		return result;
	}

	public override void GDPCOOOIHJC(int CCMBLAPLKNO)
	{
		DOPNCIPADBF = MFOHFNMHKOH(CCMBLAPLKNO);
		base.GDPCOOOIHJC(CCMBLAPLKNO);
	}

	protected void KDDHKNKGMEJ(in GBPAEJDNNOC DLKNLCGBNMB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in DLKNLCGBNMB.NDLNINNCHLP, MLJAAIOBKGA);
		AFJEICGJCPI = DLKNLCGBNMB.AFJEICGJCPI;
		DOPNCIPADBF = DLKNLCGBNMB.DOPNCIPADBF;
		Dictionary<byte, OGLGGHCHOLG> dictionary = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<byte, OGLGGHCHOLG>, byte, OGLGGHCHOLG>(DLKNLCGBNMB.CMKFEALMCMC, DNHLBKCLKLM: true);
		Dictionary<byte, List<CGDNCFOLPIG>> dictionary2 = null;
		if (dictionary != null)
		{
			dictionary2 = new Dictionary<byte, List<CGDNCFOLPIG>>();
			foreach (KeyValuePair<byte, OGLGGHCHOLG> item in dictionary)
			{
				List<CGDNCFOLPIG> value = MLJAAIOBKGA.HMAHCAJJIFG<List<CGDNCFOLPIG>, CGDNCFOLPIG>(item.Value);
				dictionary2.Add(item.Key, value);
			}
		}
		CMKFEALMCMC = dictionary2;
		LMOGGBBCGNH = MLJAAIOBKGA.DILACAFPPLJ<short>(DLKNLCGBNMB.LMOGGBBCGNH);
	}
}
