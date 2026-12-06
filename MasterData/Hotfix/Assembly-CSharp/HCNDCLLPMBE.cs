internal sealed class HCNDCLLPMBE : JKHKOJOFLOO
{
	private const int MHLJOCGFECB = 2;

	private const int ALELAMHOBNA = 2009046;

	private const int IKODLNCJIGP = 2009047;

	private const int AELHMLIODIH = 2009048;

	private const int PAFILEACGKH = 2009017;

	private const int HHFLDKPICFL = 2009016;

	private int JLADAFHIOHF;

	private uint FHAPDEJAPED;

	private uint AKODHBJIMHC;

	private bool EKEPOAKFELG;

	private bool CBLLPPKLLPG;

	private bool OPOAOOJAFMG;

	protected override void OLDGMHPBDEH()
	{
		if (!OPOAOOJAFMG)
		{
			OPOAOOJAFMG = true;
			FEGIMPGPIPB();
			IMGJCKONECM.LIEHHBGCMBJ.INJFOCDOKFJ(GHANPBPAOJN(2009046), GMAHOEJDMGK(), GHANPBPAOJN(2009048), OENNHHMNBJE: false);
			FEPJJICKLCJ();
		}
	}

	protected override void LOJAHJOGHKB()
	{
		OPOAOOJAFMG = false;
		JPEKONBGJAF();
	}

	protected override void BGGMHCLPHOE(bool MLPFMKBHHJA)
	{
		if (!OPOAOOJAFMG)
		{
			OPOAOOJAFMG = true;
			FEGIMPGPIPB(MLPFMKBHHJA);
			if (MLPFMKBHHJA)
			{
				IMGJCKONECM.LIEHHBGCMBJ.INJFOCDOKFJ(GHANPBPAOJN(2009046), GMAHOEJDMGK(), GHANPBPAOJN(2009047), OENNHHMNBJE: true);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		JLADAFHIOHF = ENKHEFHKNIK(DNNOHGOLPOH);
		KNKIJKJGOJP.JCHEFEFHNOA.BKLNOBHICGJ(FEIEBIKJBEJ);
	}

	private static int ENKHEFHKNIK(string EOCLGDINMDJ)
	{
		if (string.IsNullOrEmpty(EOCLGDINMDJ))
		{
			return 0;
		}
		string[] array = EOCLGDINMDJ.Split(';');
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrWhiteSpace(array[i]))
			{
				num++;
			}
		}
		return num;
	}

	public HCNDCLLPMBE(DHNNPHNHDEF LBAGFFMFJLC)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0004: Unknown opcode: 0xEB*/;
	}

	public override void FKBEHNIDJED()
	{
		KNKIJKJGOJP.JCHEFEFHNOA.MODICEEOPPK(FEIEBIKJBEJ);
		FEGIMPGPIPB();
		IMGJCKONECM.LIEHHBGCMBJ.PMKPMEIBGOK();
	}

	protected override void GEGLIPKKHMG()
	{
		FEGIMPGPIPB();
		IMGJCKONECM.LIEHHBGCMBJ.PMKPMEIBGOK();
	}

	private void FEGIMPGPIPB(bool PCHBOBEICGM = true)
	{
		CBLLPPKLLPG = false;
		EKEPOAKFELG = false;
		FHAPDEJAPED = 0u;
		AKODHBJIMHC = 0u;
		if (PCHBOBEICGM)
		{
			IMGJCKONECM.LIEHHBGCMBJ.GMIGPEHIOND(string.Empty);
			IMGJCKONECM.LIEHHBGCMBJ.LMGNCDFDEPM(string.Empty);
			IMGJCKONECM.LIEHHBGCMBJ.JGFDAHINDEM();
			IMGJCKONECM.LIEHHBGCMBJ.MGJDOFNPLDO();
			IMGJCKONECM.LIEHHBGCMBJ.FNKBAFGIICK(IDJOLHPECMD: false);
		}
	}

	public override void CKEBHMKNPPN(int HEKKADDFCHC, uint PJAFKALODCF)
	{
		switch (HEKKADDFCHC)
		{
		case 0:
		case 2:
		case 4:
			JPEKONBGJAF();
			break;
		case 1:
		case 3:
			break;
		}
	}

	private void FEIEBIKJBEJ()
	{
		if (BFNMHCFDELN == FFKHNIJCPCB.Active && CBLLPPKLLPG && !OPOAOOJAFMG)
		{
			IMGJCKONECM.LIEHHBGCMBJ.JGFDAHINDEM();
			IMGJCKONECM.LIEHHBGCMBJ.MGJDOFNPLDO();
			JJFMFCELPIB();
		}
	}

	private static string GHANPBPAOJN(int KFHKDLHKMLC, params object[] FJOHFBDLKDH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 13;
		/*Error near IL_0004: Unknown opcode: 0xA9*/;
	}

	public override void PIPHFNABDJN(uint KNGMDOABCFB, uint KACAOJJFIGD, uint PJAFKALODCF)
	{
		if (!OPOAOOJAFMG && BFNMHCFDELN == FFKHNIJCPCB.Active)
		{
			if (!CBLLPPKLLPG)
			{
				JPEKONBGJAF();
			}
			FHAPDEJAPED = KNGMDOABCFB;
			AKODHBJIMHC = KACAOJJFIGD;
			EKEPOAKFELG = true;
			JJFMFCELPIB();
		}
	}

	private void JJFMFCELPIB()
	{
		if (CBLLPPKLLPG && EKEPOAKFELG)
		{
			IMGJCKONECM.LIEHHBGCMBJ.GMIGPEHIOND(GHANPBPAOJN(2009016, FHAPDEJAPED, JLADAFHIOHF));
			IMGJCKONECM.LIEHHBGCMBJ.LMGNCDFDEPM(GHANPBPAOJN(2009017, AKODHBJIMHC));
		}
	}

	private void JPEKONBGJAF()
	{
		if (BFNMHCFDELN == FFKHNIJCPCB.Inactive)
		{
			CLMHKIKNFKA();
		}
		else if (!CBLLPPKLLPG && !OPOAOOJAFMG)
		{
			CBLLPPKLLPG = true;
			EKEPOAKFELG = false;
			FHAPDEJAPED = 0u;
			AKODHBJIMHC = 0u;
			IMGJCKONECM.LIEHHBGCMBJ.EKMJPLKPJJE(GHANPBPAOJN(2009046), GMAHOEJDMGK(), CFKCIDPIEGH: true);
			IMGJCKONECM.LIEHHBGCMBJ.JGFDAHINDEM();
			IMGJCKONECM.LIEHHBGCMBJ.MGJDOFNPLDO();
			IMGJCKONECM.LIEHHBGCMBJ.GMIGPEHIOND(string.Empty);
			IMGJCKONECM.LIEHHBGCMBJ.LMGNCDFDEPM(string.Empty);
		}
	}
}
