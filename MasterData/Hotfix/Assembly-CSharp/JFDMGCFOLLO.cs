using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using Google.Protobuf.Collections;
using UnityEngine;

public class JFDMGCFOLLO
{
	[CompilerGenerated]
	private readonly EOICOPLMKAL JELFANEHIHN__BackingField;

	[CompilerGenerated]
	private readonly string JFGNAMIJDGH__BackingField;

	[CompilerGenerated]
	private readonly Dictionary<uint, uint> DABOFBPNIFN__BackingField = new Dictionary<uint, uint>(128);

	public EFMBOCCGCMA DIKIAIPKKEG = new EFMBOCCGCMA();

	[CompilerGenerated]
	private bool LGOPBJKLIJC__BackingField;

	[CompilerGenerated]
	private readonly Vector2 GGELAEPLDNL__BackingField;

	public uint OMPKIALFHKL => (uint)GOIGHHDIENL.ABJMLBBDLJF;

	public PCODPEIDJAH DLIOGPHHGBC => GOIGHHDIENL.KHPNDKKKENF;

	public bool CHNMJJECDFL => GOIGHHDIENL.CKFLHHDEGKC();

	public EOICOPLMKAL GOIGHHDIENL
	{
		[CompilerGenerated]
		get
		{
			return JELFANEHIHN__BackingField;
		}
	}

	public string BFBADFOJAOI
	{
		[CompilerGenerated]
		get
		{
			return JFGNAMIJDGH__BackingField;
		}
	}

	public Dictionary<uint, uint> MIEOIOPMJOM
	{
		[CompilerGenerated]
		get
		{
			return DABOFBPNIFN__BackingField;
		}
	}

	public bool LFKNJJOCMHA
	{
		[CompilerGenerated]
		get
		{
			return LGOPBJKLIJC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LGOPBJKLIJC__BackingField = value;
		}
	}

	public Vector2 MODAICHDFLL
	{
		[CompilerGenerated]
		get
		{
			return GGELAEPLDNL__BackingField;
		}
	}

	public HGMCBKNLAEM HGMCBKNLAEM => GOIGHHDIENL.GOOJKACKHMK.HGMCBKNLAEM;

	public int NDLCNIDOGAJ => (int)PGCJFAGNCFF(DevelopProperty.Hp);

	public int BOLNHJPCGLC => (int)PGCJFAGNCFF(DevelopProperty.MaxHp);

	public uint KFEFKPKMNBF => PGCJFAGNCFF(DevelopProperty.Potential);

	public uint BDILEKECPDO => PGCJFAGNCFF(DevelopProperty.WillValue);

	public uint HEGGJMMGBPG => PGCJFAGNCFF(DevelopProperty.MaxWillValue);

	public uint ANALHNPJFKJ => PGCJFAGNCFF(DevelopProperty.MaxPotential);

	public uint OPMIPBAOOJK => PGCJFAGNCFF(DevelopProperty.ShieldHp);

	public uint MJOAELLMLIN => PGCJFAGNCFF(DevelopProperty.MaxShieldHp);

	public void LLKMDLBHLIO(POJIACKEABB OCHPJOOGPJG)
	{
		DIKIAIPKKEG.PAGEJLGANJH(OCHPJOOGPJG);
	}

	public void CCDHPLPGNNC(POJIACKEABB OCHPJOOGPJG)
	{
		DIKIAIPKKEG.PIFBJAJLBLM(OCHPJOOGPJG);
	}

	public void CFICCADAICH(uint PAPJDGEPNMB, uint IMBDBDFDNLH)
	{
		MIEOIOPMJOM.set_Item(PAPJDGEPNMB, IMBDBDFDNLH);
		if (PAPJDGEPNMB == 101)
		{
			DEPOCEDMDHA(IMBDBDFDNLH == 0);
		}
	}

	public void MGENFCLAJHM(POJIACKEABB OCHPJOOGPJG)
	{
		DIKIAIPKKEG.DGMAMOADDMF(OCHPJOOGPJG);
	}

	public uint KDAMECPMJHA(GNMFLDOPJBD PAPJDGEPNMB)
	{
		if (MIEOIOPMJOM.TryGetValue((uint)PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return 0u;
	}

	public JFDMGCFOLLO(CEAEFDODDFO AHIMLLJCLLP)
	{
		JELFANEHIHN__BackingField = new EOICOPLMKAL();
		GOIGHHDIENL.PKBKGFGNFBL(AHIMLLJCLLP);
		DIKIAIPKKEG = new EFMBOCCGCMA();
		DIKIAIPKKEG.BJHIGAPDGBP = OMPKIALFHKL;
		uint num = (uint)GOIGHHDIENL.ABJMLBBDLJF;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NFIFMGAHMGD.GetDataById(num).COOBHGPIKBJ;
		uint num2 = repeatedField[0] * repeatedField[0];
		uint num3 = repeatedField[1] * repeatedField[1];
		GGELAEPLDNL__BackingField = new Vector2(num2, num3);
		if (GOIGHHDIENL.BDFCKFKNCJN)
		{
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(GOIGHHDIENL.IHCHOJFOAAJ);
			if (dataById != null && dataById.NFNNCOGKONI != 0)
			{
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.NFNNCOGKONI);
				if (dataById2 != null)
				{
					JFGNAMIJDGH__BackingField = "Avatar_Head_" + dataById2.FKDGELDHGHP;
					return;
				}
			}
		}
		else
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
			if (eOICOPLMKAL != null)
			{
				JFGNAMIJDGH__BackingField = "Avatar_Head_" + eOICOPLMKAL.PEFJLLLDJBI;
				return;
			}
		}
		PCODPEIDJAH dataById3 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
		if (dataById3 == null)
		{
			JFGNAMIJDGH__BackingField = null;
		}
		else
		{
			JFGNAMIJDGH__BackingField = "Avatar_Head_" + dataById3.CLPIBAHMDDP;
		}
	}

	public int FJGAJKBDPIN()
	{
		uint num = PGCJFAGNCFF(DevelopProperty.Hp);
		if (num == 0)
		{
			return 3;
		}
		bool flag = PGCJFAGNCFF(DevelopProperty.WillValue) == PGCJFAGNCFF(DevelopProperty.MaxWillValue);
		if ((num == PGCJFAGNCFF(DevelopProperty.MaxHp)) & flag)
		{
			return 1;
		}
		return 2;
	}

	public void OMFIIKGABEC(GNMFLDOPJBD PAPJDGEPNMB, uint IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public float DHOGGEHKEDC()
	{
		uint num = PGCJFAGNCFF(DevelopProperty.Hp);
		uint num2 = PGCJFAGNCFF(DevelopProperty.MaxHp);
		if (num == 0 || num2 == 0)
		{
			return 0f;
		}
		return (float)num / (float)num2;
	}

	public uint PGCJFAGNCFF(DevelopProperty PAPJDGEPNMB)
	{
		if (MIEOIOPMJOM.TryGetValue((uint)PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return 0u;
	}

	public void DEPOCEDMDHA(bool KJNEAEGKCDA)
	{
		if (LFKNJJOCMHA != KJNEAEGKCDA)
		{
			LFKNJJOCMHA = KJNEAEGKCDA;
		}
	}

	public uint JMJGDAGECHD(uint PAPJDGEPNMB)
	{
		if (MIEOIOPMJOM.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return value;
		}
		return 0u;
	}

	public void DDKCGDHBGGP(DevelopProperty PAPJDGEPNMB, uint IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public void FEHPCGMNBKH(POJIACKEABB OCHPJOOGPJG)
	{
		DIKIAIPKKEG.DBLAOCIOKJC(OCHPJOOGPJG);
	}
}
