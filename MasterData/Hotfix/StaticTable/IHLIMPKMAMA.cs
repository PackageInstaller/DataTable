using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IHLIMPKMAMA : FNJFJGIKAEC, IMessage<IHLIMPKMAMA>, IMessage, IEquatable<IHLIMPKMAMA>, IDeepCloneable<IHLIMPKMAMA>
{
	private static readonly MessageParser<IHLIMPKMAMA> MMNJJHHIGGP = new MessageParser<IHLIMPKMAMA>(() => new IHLIMPKMAMA());

	public const int MLIJALMOODK = 1;

	private uint OOPFIGDPJFP;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int BFKAAACINMC = 3;

	private uint FGAIGLMMEOK;

	public const int NBOOAHDCEKD = 4;

	private uint EHCKIMFKAOK;

	public const int OIOIAIJKDPD = 5;

	private uint PBIAOLFIJOP;

	public const int BHAOFAAONJK = 6;

	private uint KJAOPBHILKM;

	public const int NOGDLKIPKBL = 7;

	private static readonly FieldCodec<uint> GPFDGIFCDBB = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> AGAMFBIFDKN = new RepeatedField<uint>();

	public const int EJEPNACGJKK = 8;

	private bool MHJOIOLCJBK;

	public const int PPBGEOEGIPA = 9;

	private bool EHFEOGKKFKJ;

	public const int LLNHIDHNLPF = 10;

	private static readonly FieldCodec<uint> LDNALKBPPND = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> LPNHHGNKPDG = new RepeatedField<uint>();

	public const int PMGPNAAFEMF = 11;

	private bool JAAIJCCKABN;

	public const int CCMKLNCCKDC = 12;

	private bool KMPBCNMMNAD;

	[DebuggerNonUserCode]
	public static MessageParser<IHLIMPKMAMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMagnetReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BHKLIAFGFBL
	{
		get
		{
			return OOPFIGDPJFP;
		}
		set
		{
			OOPFIGDPJFP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJOHEIBGJPG
	{
		get
		{
			return FGAIGLMMEOK;
		}
		set
		{
			FGAIGLMMEOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FKBOPLLPDNF
	{
		get
		{
			return KJAOPBHILKM;
		}
		set
		{
			KJAOPBHILKM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CHNCDBPAAFH => AGAMFBIFDKN;

	[DebuggerNonUserCode]
	public bool DCLAJKEOCMC
	{
		get
		{
			return MHJOIOLCJBK;
		}
		set
		{
			MHJOIOLCJBK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool OPHADCOAPBC
	{
		get
		{
			return EHFEOGKKFKJ;
		}
		set
		{
			EHFEOGKKFKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CLAOICBCGHN => LPNHHGNKPDG;

	[DebuggerNonUserCode]
	public bool AJFOLBAFOBA
	{
		get
		{
			return JAAIJCCKABN;
		}
		set
		{
			JAAIJCCKABN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BNBGJCPKIBG
	{
		get
		{
			return KMPBCNMMNAD;
		}
		set
		{
			KMPBCNMMNAD = value;
		}
	}

	public uint HGPIFEECAEE => BHKLIAFGFBL;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint BACOJOHKJMD => BJOHEIBGJPG;

	public uint IGODHGLMPKI => HBLLANIANHO;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint LGANBHGNEGN => FKBOPLLPDNF;

	public RepeatedField<uint> IBMHMOOPJKL => CHNCDBPAAFH;

	public bool CGCDEOAOIAO => DCLAJKEOCMC;

	public bool ONNHDJNINMJ => OPHADCOAPBC;

	public RepeatedField<uint> JDEPGPMNDLF => CLAOICBCGHN;

	public bool GBPGEPLGCIK => AJFOLBAFOBA;

	public bool JNOEILMNLAI => BNBGJCPKIBG;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BHKLIAFGFBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BHKLIAFGFBL);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BJOHEIBGJPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJOHEIBGJPG);
		}
		if (HBLLANIANHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HBLLANIANHO);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (FKBOPLLPDNF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FKBOPLLPDNF);
		}
		AGAMFBIFDKN.WriteTo(PIDKCNDGKEF, GPFDGIFCDBB);
		if (DCLAJKEOCMC)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(DCLAJKEOCMC);
		}
		if (OPHADCOAPBC)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(OPHADCOAPBC);
		}
		LPNHHGNKPDG.WriteTo(PIDKCNDGKEF, LDNALKBPPND);
		if (AJFOLBAFOBA)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(AJFOLBAFOBA);
		}
		if (BNBGJCPKIBG)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(BNBGJCPKIBG);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IHLIMPKMAMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BHKLIAFGFBL != FAGMGGJEEDO.BHKLIAFGFBL)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BJOHEIBGJPG != FAGMGGJEEDO.BJOHEIBGJPG)
		{
			return false;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (FKBOPLLPDNF != FAGMGGJEEDO.FKBOPLLPDNF)
		{
			return false;
		}
		if (!AGAMFBIFDKN.Equals(FAGMGGJEEDO.AGAMFBIFDKN))
		{
			return false;
		}
		if (DCLAJKEOCMC != FAGMGGJEEDO.DCLAJKEOCMC)
		{
			return false;
		}
		if (OPHADCOAPBC != FAGMGGJEEDO.OPHADCOAPBC)
		{
			return false;
		}
		if (!LPNHHGNKPDG.Equals(FAGMGGJEEDO.LPNHHGNKPDG))
		{
			return false;
		}
		if (AJFOLBAFOBA != FAGMGGJEEDO.AJFOLBAFOBA)
		{
			return false;
		}
		if (BNBGJCPKIBG != FAGMGGJEEDO.BNBGJCPKIBG)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BHKLIAFGFBL;
	}

	[DebuggerNonUserCode]
	public IHLIMPKMAMA(IHLIMPKMAMA FAGMGGJEEDO)
		: this()
	{
		OOPFIGDPJFP = FAGMGGJEEDO.OOPFIGDPJFP;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FGAIGLMMEOK = FAGMGGJEEDO.FGAIGLMMEOK;
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		KJAOPBHILKM = FAGMGGJEEDO.KJAOPBHILKM;
		AGAMFBIFDKN = FAGMGGJEEDO.AGAMFBIFDKN.Clone();
		MHJOIOLCJBK = FAGMGGJEEDO.MHJOIOLCJBK;
		EHFEOGKKFKJ = FAGMGGJEEDO.EHFEOGKKFKJ;
		LPNHHGNKPDG = FAGMGGJEEDO.LPNHHGNKPDG.Clone();
		JAAIJCCKABN = FAGMGGJEEDO.JAAIJCCKABN;
		KMPBCNMMNAD = FAGMGGJEEDO.KMPBCNMMNAD;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BHKLIAFGFBL != 0)
		{
			num ^= BHKLIAFGFBL.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BJOHEIBGJPG != 0)
		{
			num ^= BJOHEIBGJPG.GetHashCode();
		}
		if (HBLLANIANHO != 0)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (FKBOPLLPDNF != 0)
		{
			num ^= FKBOPLLPDNF.GetHashCode();
		}
		num ^= AGAMFBIFDKN.GetHashCode();
		if (DCLAJKEOCMC)
		{
			num ^= DCLAJKEOCMC.GetHashCode();
		}
		if (OPHADCOAPBC)
		{
			num ^= OPHADCOAPBC.GetHashCode();
		}
		num ^= LPNHHGNKPDG.GetHashCode();
		if (AJFOLBAFOBA)
		{
			num ^= AJFOLBAFOBA.GetHashCode();
		}
		if (BNBGJCPKIBG)
		{
			num ^= BNBGJCPKIBG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHLIMPKMAMA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHLIMPKMAMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BHKLIAFGFBL != 0)
			{
				BHKLIAFGFBL = FAGMGGJEEDO.BHKLIAFGFBL;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.BJOHEIBGJPG != 0)
			{
				BJOHEIBGJPG = FAGMGGJEEDO.BJOHEIBGJPG;
			}
			if (FAGMGGJEEDO.HBLLANIANHO != 0)
			{
				HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.FKBOPLLPDNF != 0)
			{
				FKBOPLLPDNF = FAGMGGJEEDO.FKBOPLLPDNF;
			}
			AGAMFBIFDKN.Add(FAGMGGJEEDO.AGAMFBIFDKN);
			if (FAGMGGJEEDO.DCLAJKEOCMC)
			{
				DCLAJKEOCMC = FAGMGGJEEDO.DCLAJKEOCMC;
			}
			if (FAGMGGJEEDO.OPHADCOAPBC)
			{
				OPHADCOAPBC = FAGMGGJEEDO.OPHADCOAPBC;
			}
			LPNHHGNKPDG.Add(FAGMGGJEEDO.LPNHHGNKPDG);
			if (FAGMGGJEEDO.AJFOLBAFOBA)
			{
				AJFOLBAFOBA = FAGMGGJEEDO.AJFOLBAFOBA;
			}
			if (FAGMGGJEEDO.BNBGJCPKIBG)
			{
				BNBGJCPKIBG = FAGMGGJEEDO.BNBGJCPKIBG;
			}
		}
	}

	[DebuggerNonUserCode]
	public IHLIMPKMAMA Clone()
	{
		return new IHLIMPKMAMA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BHKLIAFGFBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHKLIAFGFBL);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BJOHEIBGJPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJOHEIBGJPG);
		}
		if (HBLLANIANHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBLLANIANHO);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (FKBOPLLPDNF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKBOPLLPDNF);
		}
		num += AGAMFBIFDKN.CalculateSize(GPFDGIFCDBB);
		if (DCLAJKEOCMC)
		{
			num += 2;
		}
		if (OPHADCOAPBC)
		{
			num += 2;
		}
		num += LPNHHGNKPDG.CalculateSize(LDNALKBPPND);
		if (AJFOLBAFOBA)
		{
			num += 2;
		}
		if (BNBGJCPKIBG)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BHKLIAFGFBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BJOHEIBGJPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HBLLANIANHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FKBOPLLPDNF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				AGAMFBIFDKN.AddEntriesFrom(NJLELAOLJLP, GPFDGIFCDBB);
				break;
			case 64u:
				DCLAJKEOCMC = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				OPHADCOAPBC = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
			case 82u:
				LPNHHGNKPDG.AddEntriesFrom(NJLELAOLJLP, LDNALKBPPND);
				break;
			case 88u:
				AJFOLBAFOBA = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				BNBGJCPKIBG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IHLIMPKMAMA()
	{
	}
}
