using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;

public class PBABGDFGAPJ
{
	public class LFILCKEGNGK
	{
		public uint IHCHOJFOAAJ;

		public uint JJDBINEHHEK;

		public uint JPFLBHOMKFA;

		public bool PLHNNENAHCJ;

		public double CBEKBCPKGHA;

		public double IDPNPHKPLCG;

		public double IDAHIFJIBNO;

		public double KFPGPPJLOMA;

		public double FKJOBBPFAAL => Math.Max(0.0, IDAHIFJIBNO - IDPNPHKPLCG);

		public LFILCKEGNGK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public ulong HMGLJLNFOOC;

	[CompilerGenerated]
	private uint FGMHDIHDCFL__BackingField;

	public uint EINHMLNLKGM;

	[CompilerGenerated]
	private ulong CPJICLGMBGK__BackingField;

	public bool INKLLJLDMCA;

	[CompilerGenerated]
	private List<LFILCKEGNGK> BECEPCJENNK__BackingField = new List<LFILCKEGNGK>();

	[CompilerGenerated]
	private Dictionary<uint, LFILCKEGNGK> KDEPLBAFNLL__BackingField = new Dictionary<uint, LFILCKEGNGK>();

	private OIJFLKHENML OEDJAIAEONJ;

	private NDODIDCKCDK CANLFKANCDO;

	private static readonly DevelopProperty[] PFLOLFKDEEB = (DevelopProperty[])Enum.GetValues(typeof(DevelopProperty));

	public uint KOKKEMABOMA
	{
		[CompilerGenerated]
		get
		{
			return FGMHDIHDCFL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FGMHDIHDCFL__BackingField = value;
		}
	}

	public ulong EEKIPHJHNOP
	{
		[CompilerGenerated]
		get
		{
			return CPJICLGMBGK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPJICLGMBGK__BackingField = value;
		}
	}

	public List<LFILCKEGNGK> KFPPJIJGNHI
	{
		[CompilerGenerated]
		get
		{
			return BECEPCJENNK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BECEPCJENNK__BackingField = value;
		}
	}

	public Dictionary<uint, LFILCKEGNGK> ABJOPOGLIHG
	{
		[CompilerGenerated]
		get
		{
			return KDEPLBAFNLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDEPLBAFNLL__BackingField = value;
		}
	}

	public OIJFLKHENML PLFBHDDCCFG => OEDJAIAEONJ;

	public NDODIDCKCDK GBPEAPADEMG => CANLFKANCDO;

	private void HEHAPLLPOGF()
	{
		uint iHCHOJFOAAJ = CANLFKANCDO.FOFDDIEMHCJ;
		for (int i = 0; i < PFLOLFKDEEB.Length; i++)
		{
			DevelopProperty developProperty = PFLOLFKDEEB[i];
			if (developProperty != DevelopProperty.None)
			{
				int num = DHCBOKOAOOE.DBCGCFFKLEO(iHCHOJFOAAJ, developProperty);
				if (num > 0)
				{
					LFILCKEGNGK lFILCKEGNGK = new LFILCKEGNGK
					{
						IHCHOJFOAAJ = (uint)developProperty,
						JJDBINEHHEK = 0u,
						CBEKBCPKGHA = num,
						JPFLBHOMKFA = 0u,
						IDPNPHKPLCG = 0.0,
						IDAHIFJIBNO = 0.0,
						KFPGPPJLOMA = 0.0,
						PLHNNENAHCJ = true
					};
					KFPPJIJGNHI.Add(lFILCKEGNGK);
					ABJOPOGLIHG.set_Item(lFILCKEGNGK.IHCHOJFOAAJ, lFILCKEGNGK);
				}
			}
		}
	}

	public void JPIENCCLBOI(ulong EEKIPHJHNOP)
	{
		this.EEKIPHJHNOP = EEKIPHJHNOP;
		if (OEDJAIAEONJ != null && CANLFKANCDO != null)
		{
			KFPPJIJGNHI.Clear();
			ABJOPOGLIHG.Clear();
			HEHAPLLPOGF();
			NMPBCCNLKED(EEKIPHJHNOP, KFPPJIJGNHI, ABJOPOGLIHG);
			NILEGHLHEKA();
			BBKODHKBIEP();
		}
	}

	public PBABGDFGAPJ(BLKGNMKEDLH GLJCEGGBFHC)
	{
		PKBKGFGNFBL(GLJCEGGBFHC.OMPKIALFHKL, GLJCEGGBFHC.MCGAGLHLLPG, GLJCEGGBFHC.BJHIGAPDGBP, GLJCEGGBFHC.MGCIMBFOPEC, GLJCEGGBFHC.GMAAODLDPNI);
	}

	public static void NMPBCCNLKED(ulong EEKIPHJHNOP, List<LFILCKEGNGK> JPFCMHEDDEJ, Dictionary<uint, LFILCKEGNGK> LFDMOFIHHII)
	{
		for (int i = 0; i < 4; i++)
		{
			uint num = (uint)(0xFF00 & EEKIPHJHNOP);
			uint jJDBINEHHEK = (uint)(0xFF & EEKIPHJHNOP);
			num >>= 8;
			EEKIPHJHNOP >>= 16;
			if (num != 0)
			{
				if (LFDMOFIHHII.TryGetValue(num, out var value))
				{
					value.JJDBINEHHEK = jJDBINEHHEK;
					continue;
				}
				value = new LFILCKEGNGK
				{
					IHCHOJFOAAJ = num,
					JJDBINEHHEK = jJDBINEHHEK,
					CBEKBCPKGHA = 0.0,
					JPFLBHOMKFA = 0u,
					IDPNPHKPLCG = 0.0,
					IDAHIFJIBNO = 0.0,
					KFPGPPJLOMA = 0.0,
					PLHNNENAHCJ = false
				};
				JPFCMHEDDEJ.Add(value);
				LFDMOFIHHII.set_Item(value.IHCHOJFOAAJ, value);
			}
		}
	}

	public void MNINEAPCGNG(PBABGDFGAPJ PPMLNIIKPMB)
	{
		PKBKGFGNFBL(PPMLNIIKPMB.EINHMLNLKGM, PPMLNIIKPMB.KOKKEMABOMA, PPMLNIIKPMB.HMGLJLNFOOC, PPMLNIIKPMB.EEKIPHJHNOP, PPMLNIIKPMB.INKLLJLDMCA);
	}

	public void PKBKGFGNFBL(uint EINHMLNLKGM, uint KOKKEMABOMA, ulong HMGLJLNFOOC = 0uL, ulong EEKIPHJHNOP = 0uL, bool INKLLJLDMCA = false)
	{
		this.HMGLJLNFOOC = HMGLJLNFOOC;
		this.EINHMLNLKGM = EINHMLNLKGM;
		this.KOKKEMABOMA = KOKKEMABOMA;
		this.INKLLJLDMCA = INKLLJLDMCA;
		if (KOKKEMABOMA != 0)
		{
			OEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(KOKKEMABOMA);
			CANLFKANCDO = LKPKEOCIFAI.CLCFGMBMCLP.GetDataById(KOKKEMABOMA);
		}
		JPIENCCLBOI(EEKIPHJHNOP);
	}

	private void BBKODHKBIEP()
	{
		int num = OEDJAIAEONJ.LLHOLOLDGHL;
		bool flag = CANLFKANCDO.DKMJDJAMJNN == 1;
		uint num2 = LKPKEOCIFAI.BHODANCMMFG.GetDataById(num)?.NPHKKFCKDII ?? 0;
		foreach (LFILCKEGNGK item in KFPPJIJGNHI)
		{
			uint iHCHOJFOAAJ = item.IHCHOJFOAAJ;
			uint jJDBINEHHEK = item.JJDBINEHHEK;
			HLODHFBHJKL dataById = LKPKEOCIFAI.KGKNLGAGOEE.GetDataById(iHCHOJFOAAJ);
			if (dataById == null)
			{
				continue;
			}
			double num3 = 0.0;
			uint num4 = dataById.FIFDALEFCLO;
			uint num5 = 0u;
			if (item.PLHNNENAHCJ)
			{
				if (!flag)
				{
					num5 = dataById.BLFHMGDGECJ[num - 1];
				}
				else
				{
					num3 = item.CBEKBCPKGHA;
				}
			}
			else
			{
				num5 = dataById.EDDGDFHHNHI[num - 1];
			}
			if (num5 != 0)
			{
				num3 = ((double?)Singleton<IPOOJMGOLIE>.Instance.KDDMCAMJMBL(num4, num5)?.CBLMJNHICKE) ?? num3;
			}
			double val = Singleton<IPOOJMGOLIE>.Instance.KDDMCAMJMBL(num4, jJDBINEHHEK)?.CBLMJNHICKE ?? 0;
			val = Math.Max(val, num3);
			double num6 = 0.0;
			if (flag)
			{
				DOGNJHDGKKA dataById2 = LKPKEOCIFAI.JINPMAJNEJA.GetDataById(num4);
				if (dataById2 != null)
				{
					foreach (uint item2 in dataById2.BJHIGAPDGBP)
					{
						LKFJEDAGBEJ dataById3 = LKPKEOCIFAI.AHGBAOHHEPO.GetDataById(item2);
						if (dataById3.JJDBINEHHEK <= num2)
						{
							num6 = Math.Max(dataById3.CBLMJNHICKE, num6);
						}
					}
				}
			}
			item.IDPNPHKPLCG = num3;
			item.IDAHIFJIBNO = val;
			item.KFPGPPJLOMA = num6;
		}
	}

	public void MNINEAPCGNG(uint EINHMLNLKGM, uint KOKKEMABOMA, ulong HMGLJLNFOOC = 0uL, ulong EEKIPHJHNOP = 0uL, bool INKLLJLDMCA = false)
	{
		PKBKGFGNFBL(EINHMLNLKGM, KOKKEMABOMA, HMGLJLNFOOC, EEKIPHJHNOP, INKLLJLDMCA);
	}

	public PBABGDFGAPJ(PBABGDFGAPJ PPMLNIIKPMB)
	{
		MNINEAPCGNG(PPMLNIIKPMB);
	}

	private void NILEGHLHEKA()
	{
		int num = OEDJAIAEONJ.LLHOLOLDGHL;
		if (CANLFKANCDO.DKMJDJAMJNN != 1)
		{
			return;
		}
		foreach (LFILCKEGNGK item in KFPPJIJGNHI)
		{
			uint iHCHOJFOAAJ = item.IHCHOJFOAAJ;
			HLODHFBHJKL dataById = LKPKEOCIFAI.KGKNLGAGOEE.GetDataById(iHCHOJFOAAJ);
			if (dataById != null)
			{
				uint jPFLBHOMKFA = (item.PLHNNENAHCJ ? dataById.BLFHMGDGECJ[num - 1] : dataById.EDDGDFHHNHI[num - 1]);
				item.JPFLBHOMKFA = jPFLBHOMKFA;
				item.JJDBINEHHEK = Math.Max(item.JJDBINEHHEK, item.JPFLBHOMKFA);
			}
		}
	}

	public PBABGDFGAPJ(uint EINHMLNLKGM, uint KOKKEMABOMA, ulong HMGLJLNFOOC = 0uL, ulong EEKIPHJHNOP = 0uL, bool INKLLJLDMCA = false)
	{
		PKBKGFGNFBL(EINHMLNLKGM, KOKKEMABOMA, HMGLJLNFOOC, EEKIPHJHNOP, INKLLJLDMCA);
	}
}
