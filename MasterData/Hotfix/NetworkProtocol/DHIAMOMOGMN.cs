using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DHIAMOMOGMN : IMessage<DHIAMOMOGMN>, IMessage, IEquatable<DHIAMOMOGMN>, IDeepCloneable<DHIAMOMOGMN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DHIAMOMOGMN> MMNJJHHIGGP = new MessageParser<DHIAMOMOGMN>(() => new DHIAMOMOGMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JMCJEGIBDFJ = 11;

	private AAOGAKBJMDP ENNAGGKPKNC;

	public const int JEOLHCBJKEK = 12;

	private static readonly FieldCodec<ulong> ABIMNBNHMJD = FieldCodec.ForUInt64(98u);

	private readonly RepeatedField<ulong> IIDPMHDJDCO = new RepeatedField<ulong>();

	public const int HOACFIIJANL = 13;

	private LADHFFOBIHB IFDIDKAAOJG;

	public const int JLADHCGLJHE = 14;

	private static readonly FieldCodec<PGCEMCDNEJI> PABPCHMFNBF = FieldCodec.ForMessage(114u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> CHMFPCOPFHH = new RepeatedField<PGCEMCDNEJI>();

	public const int PNAEEEENILM = 15;

	private static readonly MapField<uint, bool>.Codec FMDJGMGFNMO = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 122u);

	private readonly MapField<uint, bool> JKFJDHGCFOE = new MapField<uint, bool>();

	public const int LHJBCCHLLHB = 16;

	private CMJAILHEAFH OABFILPBLDD;

	public const int JCPFIHABGJF = 17;

	private int EBCFFIJJPBG;

	public const int ILOHLMBDCEK = 18;

	private static readonly FieldCodec<PGCEMCDNEJI> HOOGPPLLCAM = FieldCodec.ForMessage(146u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> CHIBHMGKJMO = new RepeatedField<PGCEMCDNEJI>();

	public const int CCLLLKDPGNK = 19;

	private static readonly FieldCodec<uint> GKKAJGNOIJG = FieldCodec.ForUInt32(154u);

	private readonly RepeatedField<uint> LBEHKDEIEIE = new RepeatedField<uint>();

	public const int CGAMPPEECJF = 20;

	private static readonly MapField<int, int>.Codec IKPIPLHGOPJ = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 162u);

	private readonly MapField<int, int> BKEEDIJDAPC = new MapField<int, int>();

	public const int FDKHLMIMDFN = 21;

	private uint KNMOEHPGIFE;

	public const int OGLAIJFCCMC = 22;

	private uint DKPKAHOMFFC;

	public const int IACFADAFLIG = 23;

	private NODFEJPDEFA AKPNOFKMICD;

	public const int KMCKDKDDDIO = 24;

	private static readonly MapField<uint, int>.Codec FLLFBJLHPCG = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 194u);

	private readonly MapField<uint, int> AHBFDJBKDBP = new MapField<uint, int>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DHIAMOMOGMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(53);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOGAKBJMDP HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> GJOCDJLDMNJ => IIDPMHDJDCO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LADHFFOBIHB MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PGCEMCDNEJI> OJAKCAPLHAF => CHMFPCOPFHH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> LIEJIFELFGJ => JKFJDHGCFOE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CMJAILHEAFH BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PGCEMCDNEJI> LAPPJAEGAHA => CHIBHMGKJMO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> OEPENBAPFAH => LBEHKDEIEIE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, int> KDAHNEKPLHG => BKEEDIJDAPC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NODFEJPDEFA OJAABOLCFIE
	{
		get
		{
			return AKPNOFKMICD;
		}
		set
		{
			AKPNOFKMICD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> DFECHPCBDMP => AHBFDJBKDBP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		num += IIDPMHDJDCO.CalculateSize(ABIMNBNHMJD);
		if (MAAHNFPPCKM != LADHFFOBIHB.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		num += CHMFPCOPFHH.CalculateSize(PABPCHMFNBF);
		num += JKFJDHGCFOE.CalculateSize(FMDJGMGFNMO);
		if (BFNMHCFDELN != CMJAILHEAFH.DarkZoneFinishNone)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(FMGBEOFMIDM);
		}
		num += CHIBHMGKJMO.CalculateSize(HOOGPPLLCAM);
		num += LBEHKDEIEIE.CalculateSize(GKKAJGNOIJG);
		num += BKEEDIJDAPC.CalculateSize(IKPIPLHGOPJ);
		if (NIGNAOPNOIE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (BJJDGJBHGNC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)OJAABOLCFIE);
		}
		num += AHBFDJBKDBP.CalculateSize(FLLFBJLHPCG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DHIAMOMOGMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!IIDPMHDJDCO.Equals(FAGMGGJEEDO.IIDPMHDJDCO))
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (!CHMFPCOPFHH.Equals(FAGMGGJEEDO.CHMFPCOPFHH))
		{
			return false;
		}
		if (!LIEJIFELFGJ.Equals(FAGMGGJEEDO.LIEJIFELFGJ))
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!CHIBHMGKJMO.Equals(FAGMGGJEEDO.CHIBHMGKJMO))
		{
			return false;
		}
		if (!LBEHKDEIEIE.Equals(FAGMGGJEEDO.LBEHKDEIEIE))
		{
			return false;
		}
		if (!KDAHNEKPLHG.Equals(FAGMGGJEEDO.KDAHNEKPLHG))
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (OJAABOLCFIE != FAGMGGJEEDO.OJAABOLCFIE)
		{
			return false;
		}
		if (!DFECHPCBDMP.Equals(FAGMGGJEEDO.DFECHPCBDMP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHIAMOMOGMN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHIAMOMOGMN Clone()
	{
		return new DHIAMOMOGMN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHIAMOMOGMN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 90u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new AAOGAKBJMDP();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 96u:
			case 98u:
				IIDPMHDJDCO.AddEntriesFrom(ref NJLELAOLJLP, ABIMNBNHMJD);
				break;
			case 104u:
				MAAHNFPPCKM = (LADHFFOBIHB)NJLELAOLJLP.ReadEnum();
				break;
			case 114u:
				CHMFPCOPFHH.AddEntriesFrom(ref NJLELAOLJLP, PABPCHMFNBF);
				break;
			case 122u:
				JKFJDHGCFOE.AddEntriesFrom(ref NJLELAOLJLP, FMDJGMGFNMO);
				break;
			case 128u:
				BFNMHCFDELN = (CMJAILHEAFH)NJLELAOLJLP.ReadEnum();
				break;
			case 136u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadInt32();
				break;
			case 146u:
				CHIBHMGKJMO.AddEntriesFrom(ref NJLELAOLJLP, HOOGPPLLCAM);
				break;
			case 152u:
			case 154u:
				LBEHKDEIEIE.AddEntriesFrom(ref NJLELAOLJLP, GKKAJGNOIJG);
				break;
			case 162u:
				BKEEDIJDAPC.AddEntriesFrom(ref NJLELAOLJLP, IKPIPLHGOPJ);
				break;
			case 168u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 184u:
				OJAABOLCFIE = (NODFEJPDEFA)NJLELAOLJLP.ReadEnum();
				break;
			case 194u:
				AHBFDJBKDBP.AddEntriesFrom(ref NJLELAOLJLP, FLLFBJLHPCG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DHIAMOMOGMN(DHIAMOMOGMN FAGMGGJEEDO)
		: this()
	{
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		IIDPMHDJDCO = FAGMGGJEEDO.IIDPMHDJDCO.Clone();
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		CHMFPCOPFHH = FAGMGGJEEDO.CHMFPCOPFHH.Clone();
		JKFJDHGCFOE = FAGMGGJEEDO.JKFJDHGCFOE.Clone();
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		CHIBHMGKJMO = FAGMGGJEEDO.CHIBHMGKJMO.Clone();
		LBEHKDEIEIE = FAGMGGJEEDO.LBEHKDEIEIE.Clone();
		BKEEDIJDAPC = FAGMGGJEEDO.BKEEDIJDAPC.Clone();
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		AKPNOFKMICD = FAGMGGJEEDO.AKPNOFKMICD;
		AHBFDJBKDBP = FAGMGGJEEDO.AHBFDJBKDBP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		num ^= IIDPMHDJDCO.GetHashCode();
		if (MAAHNFPPCKM != LADHFFOBIHB.None)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		num ^= CHMFPCOPFHH.GetHashCode();
		num ^= LIEJIFELFGJ.GetHashCode();
		if (BFNMHCFDELN != CMJAILHEAFH.DarkZoneFinishNone)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		num ^= CHIBHMGKJMO.GetHashCode();
		num ^= LBEHKDEIEIE.GetHashCode();
		num ^= KDAHNEKPLHG.GetHashCode();
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			num ^= OJAABOLCFIE.GetHashCode();
		}
		num ^= DFECHPCBDMP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		IIDPMHDJDCO.WriteTo(ref PIDKCNDGKEF, ABIMNBNHMJD);
		if (MAAHNFPPCKM != LADHFFOBIHB.None)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		CHMFPCOPFHH.WriteTo(ref PIDKCNDGKEF, PABPCHMFNBF);
		JKFJDHGCFOE.WriteTo(ref PIDKCNDGKEF, FMDJGMGFNMO);
		if (BFNMHCFDELN != CMJAILHEAFH.DarkZoneFinishNone)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteInt32(FMGBEOFMIDM);
		}
		CHIBHMGKJMO.WriteTo(ref PIDKCNDGKEF, HOOGPPLLCAM);
		LBEHKDEIEIE.WriteTo(ref PIDKCNDGKEF, GKKAJGNOIJG);
		BKEEDIJDAPC.WriteTo(ref PIDKCNDGKEF, IKPIPLHGOPJ);
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			PIDKCNDGKEF.WriteRawTag(184, 1);
			PIDKCNDGKEF.WriteEnum((int)OJAABOLCFIE);
		}
		AHBFDJBKDBP.WriteTo(ref PIDKCNDGKEF, FLLFBJLHPCG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12194u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DHIAMOMOGMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new AAOGAKBJMDP();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		IIDPMHDJDCO.Add(FAGMGGJEEDO.IIDPMHDJDCO);
		if (FAGMGGJEEDO.MAAHNFPPCKM != LADHFFOBIHB.None)
		{
			MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
		}
		CHMFPCOPFHH.Add(FAGMGGJEEDO.CHMFPCOPFHH);
		JKFJDHGCFOE.Add(FAGMGGJEEDO.JKFJDHGCFOE);
		if (FAGMGGJEEDO.BFNMHCFDELN != CMJAILHEAFH.DarkZoneFinishNone)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
		CHIBHMGKJMO.Add(FAGMGGJEEDO.CHIBHMGKJMO);
		LBEHKDEIEIE.Add(FAGMGGJEEDO.LBEHKDEIEIE);
		BKEEDIJDAPC.Add(FAGMGGJEEDO.BKEEDIJDAPC);
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		if (FAGMGGJEEDO.OJAABOLCFIE != NODFEJPDEFA.DzDefault)
		{
			OJAABOLCFIE = FAGMGGJEEDO.OJAABOLCFIE;
		}
		AHBFDJBKDBP.Add(FAGMGGJEEDO.AHBFDJBKDBP);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
