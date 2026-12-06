using System.Runtime.CompilerServices;
using CommonFrameWork;

public class JOLGAMKJKLB : FMABEJIKOKB
{
	[CompilerGenerated]
	private uint NMFPCAEEIAF__BackingField;

	[CompilerGenerated]
	private uint OAKAJCNPPKF__BackingField;

	[CompilerGenerated]
	private NOGLOCMNNPG BAEEGILLPKC__BackingField;

	[CompilerGenerated]
	private GBLPPLNNJKP FCMKEIAJHNG__BackingField;

	[CompilerGenerated]
	private HFDGLKCLBDM MDCOCDMPJLO__BackingField;

	[CompilerGenerated]
	private JFHHNKBHPLC OIKKDDPIKPA__BackingField;

	[CompilerGenerated]
	private bool MHPECCIBEOP__BackingField;

	public uint DONIJOKCEHD
	{
		[CompilerGenerated]
		get
		{
			return NMFPCAEEIAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NMFPCAEEIAF__BackingField = value;
		}
	}

	public uint JIIPEPEMJPO
	{
		[CompilerGenerated]
		get
		{
			return OAKAJCNPPKF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OAKAJCNPPKF__BackingField = value;
		}
	}

	private NOGLOCMNNPG KKHBDEMEEOO
	{
		[CompilerGenerated]
		get
		{
			return BAEEGILLPKC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BAEEGILLPKC__BackingField = value;
		}
	}

	private GBLPPLNNJKP EFFAMLMNDBA
	{
		[CompilerGenerated]
		get
		{
			return FCMKEIAJHNG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FCMKEIAJHNG__BackingField = value;
		}
	}

	private HFDGLKCLBDM GFPNLBMHNAJ
	{
		[CompilerGenerated]
		get
		{
			return MDCOCDMPJLO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MDCOCDMPJLO__BackingField = value;
		}
	}

	private JFHHNKBHPLC ALELBMFDHID
	{
		[CompilerGenerated]
		get
		{
			return OIKKDDPIKPA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OIKKDDPIKPA__BackingField = value;
		}
	}

	public bool LNJHENFOGNF
	{
		[CompilerGenerated]
		get
		{
			return MHPECCIBEOP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHPECCIBEOP__BackingField = value;
		}
	}

	public bool FCMNHLDBLIG()
	{
		return EFFAMLMNDBA.GNBMKGIBEHP == 1;
	}

	public uint NEGECCCBBDE()
	{
		return ALELBMFDHID.GMLNMKJCLGK;
	}

	public JOLGAMKJKLB(BDMBBEEBBJP HEOIIIDGGGN)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((/*Error near IL_0005: Stack underflow*/ ^ 0x1A) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public uint EKIPCDFANKM()
	{
		return GFPNLBMHNAJ?.GMEGHKLNOLH ?? 0;
	}

	public uint HOIHHFNIMMC()
	{
		return ALELBMFDHID?.BFJJKEEPLJN ?? 0;
	}

	public override void Destroy()
	{
	}

	public int LCNGNBPLHGF()
	{
		return ALELBMFDHID.AMCKGILHHPM;
	}

	public int GGNPLEDGDPC()
	{
		return ALELBMFDHID?.FNGCJGFHOOP ?? 0;
	}

	public uint OKGEMMHELNF()
	{
		return EFFAMLMNDBA.FMPNLNGBJKF;
	}

	public uint[] KBIPFLACNFN()
	{
		uint num = HOIHHFNIMMC();
		if (num == 0)
		{
			return null;
		}
		int count = ALELBMFDHID.CBKIIGAMLHO.Count;
		uint[] array = new uint[count + 1];
		for (int i = 0; i < count; i++)
		{
			array[i] = (uint)((float)(num * ALELBMFDHID.CBKIIGAMLHO[i]) * 0.001f);
		}
		array[count] = num;
		return array;
	}

	public override void Init()
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH iIOGOAAHIJH && iIOGOAAHIJH.JAJMEIBNDNP.OJAABOLCFIE == NODFEJPDEFA.DzCar)
		{
			LNJHENFOGNF = true;
			DONIJOKCEHD = iIOGOAAHIJH.JAJMEIBNDNP.NIGNAOPNOIE;
			JIIPEPEMJPO = iIOGOAAHIJH.JAJMEIBNDNP.BJJDGJBHGNC;
		}
		KKHBDEMEEOO = LKPKEOCIFAI.HNGKHKHEJIF.GetDataById(DONIJOKCEHD, ignoreEmpty: true);
		if (KKHBDEMEEOO == null)
		{
			NKPCJIMOOLG.CKHGCCLDHFA("没有找到车子对应的ActivityDarkzoneData");
		}
		EFFAMLMNDBA = ((KKHBDEMEEOO != null) ? LKPKEOCIFAI.ADOMOOMLOKK.GetDataById(KKHBDEMEEOO?.MNBFCJFELOK ?? 0, ignoreEmpty: true) : null);
		if (EFFAMLMNDBA == null)
		{
			NKPCJIMOOLG.CKHGCCLDHFA("没有找到车子对应的DzActivityGameplayData");
		}
		uint num = GIHKAGKCKEL.BEFNDFPBKPC.EHOCJDMHENJ.GMKGJCEBHGC;
		ALELBMFDHID = LKPKEOCIFAI.HHJJLGJJELF.GetDataById(num);
		if (ALELBMFDHID == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("没有找到车子对应的DarkzoneEscortConfigData");
		}
	}

	public int HFNPPGKPKCJ()
	{
		return ALELBMFDHID?.CBKIIGAMLHO.Count ?? 0;
	}
}
