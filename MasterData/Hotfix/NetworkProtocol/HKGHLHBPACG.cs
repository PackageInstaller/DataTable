using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HKGHLHBPACG : IMessage<HKGHLHBPACG>, IMessage, IEquatable<HKGHLHBPACG>, IDeepCloneable<HKGHLHBPACG>, IBufferMessage
{
	private static readonly MessageParser<HKGHLHBPACG> MMNJJHHIGGP = new MessageParser<HKGHLHBPACG>(() => new HKGHLHBPACG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JAIPMFKJLHG = 1;

	private uint ABJCENBIBJF;

	public const int LGJGEALGIBK = 2;

	private uint JCGGNJMJEHE;

	public const int BKFIFILODJO = 3;

	private static readonly FieldCodec<uint> KBGLCGLOLFL = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LAOEPJEHGHH = new RepeatedField<uint>();

	public const int BDGFGCOADLK = 4;

	private uint HAHLHPLKJFK;

	public const int JLKBGOKADNJ = 5;

	private static readonly MapField<uint, uint>.Codec OHEHAMHNPCP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> NJGMACDLDBD = new MapField<uint, uint>();

	public const int CINCGOEAJOP = 6;

	private static readonly MapField<uint, JBGOAMOLHIJ>.Codec GNBMMNOBBBA = new MapField<uint, JBGOAMOLHIJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JBGOAMOLHIJ.IDHIIDONIOL), 50u);

	private readonly MapField<uint, JBGOAMOLHIJ> GGEGNLIAGAH = new MapField<uint, JBGOAMOLHIJ>();

	public const int PKJIHCIDFDJ = 7;

	private static readonly MapField<uint, NMHEDPFIJCD>.Codec DGCPHCFDPOL = new MapField<uint, NMHEDPFIJCD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NMHEDPFIJCD.IDHIIDONIOL), 58u);

	private readonly MapField<uint, NMHEDPFIJCD> DIPDAMEKNAA = new MapField<uint, NMHEDPFIJCD>();

	public const int LNPAOCIMOKN = 8;

	private bool CGDLIOAFIMO;

	public const int CKMFLJALPJJ = 9;

	private static readonly MapField<uint, long>.Codec FGEDCMAJFDK = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 74u);

	private readonly MapField<uint, long> PLEDNKKGEKP = new MapField<uint, long>();

	public const int PODJLBMIHDA = 10;

	private uint GOJABLPDBJM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HKGHLHBPACG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittycafeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KONOAELJELG
	{
		get
		{
			return ABJCENBIBJF;
		}
		set
		{
			ABJCENBIBJF = value;
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AKIBNHMDLIK => LAOEPJEHGHH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NKGGKGGIAEG
	{
		get
		{
			return HAHLHPLKJFK;
		}
		set
		{
			HAHLHPLKJFK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> IPJCCOOAOHC => NJGMACDLDBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JBGOAMOLHIJ> MHCNHPCFMEJ => GGEGNLIAGAH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NMHEDPFIJCD> IBMGOGOLHJH => DIPDAMEKNAA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JFFBPMCFMLB
	{
		get
		{
			return CGDLIOAFIMO;
		}
		set
		{
			CGDLIOAFIMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, long> AMGKHENHDDN => PLEDNKKGEKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FAENLGJJPPD
	{
		get
		{
			return GOJABLPDBJM;
		}
		set
		{
			GOJABLPDBJM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKGHLHBPACG(HKGHLHBPACG FAGMGGJEEDO)
		: this()
	{
		ABJCENBIBJF = FAGMGGJEEDO.ABJCENBIBJF;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		LAOEPJEHGHH = FAGMGGJEEDO.LAOEPJEHGHH.Clone();
		HAHLHPLKJFK = FAGMGGJEEDO.HAHLHPLKJFK;
		NJGMACDLDBD = FAGMGGJEEDO.NJGMACDLDBD.Clone();
		GGEGNLIAGAH = FAGMGGJEEDO.GGEGNLIAGAH.Clone();
		DIPDAMEKNAA = FAGMGGJEEDO.DIPDAMEKNAA.Clone();
		CGDLIOAFIMO = FAGMGGJEEDO.CGDLIOAFIMO;
		PLEDNKKGEKP = FAGMGGJEEDO.PLEDNKKGEKP.Clone();
		GOJABLPDBJM = FAGMGGJEEDO.GOJABLPDBJM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HKGHLHBPACG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KONOAELJELG != FAGMGGJEEDO.KONOAELJELG)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!LAOEPJEHGHH.Equals(FAGMGGJEEDO.LAOEPJEHGHH))
		{
			return false;
		}
		if (NKGGKGGIAEG != FAGMGGJEEDO.NKGGKGGIAEG)
		{
			return false;
		}
		if (!IPJCCOOAOHC.Equals(FAGMGGJEEDO.IPJCCOOAOHC))
		{
			return false;
		}
		if (!MHCNHPCFMEJ.Equals(FAGMGGJEEDO.MHCNHPCFMEJ))
		{
			return false;
		}
		if (!IBMGOGOLHJH.Equals(FAGMGGJEEDO.IBMGOGOLHJH))
		{
			return false;
		}
		if (JFFBPMCFMLB != FAGMGGJEEDO.JFFBPMCFMLB)
		{
			return false;
		}
		if (!AMGKHENHDDN.Equals(FAGMGGJEEDO.AMGKHENHDDN))
		{
			return false;
		}
		if (FAENLGJJPPD != FAGMGGJEEDO.FAENLGJJPPD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 8u:
				KONOAELJELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				LAOEPJEHGHH.AddEntriesFrom(ref NJLELAOLJLP, KBGLCGLOLFL);
				break;
			case 32u:
				NKGGKGGIAEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				NJGMACDLDBD.AddEntriesFrom(ref NJLELAOLJLP, OHEHAMHNPCP);
				break;
			case 50u:
				GGEGNLIAGAH.AddEntriesFrom(ref NJLELAOLJLP, GNBMMNOBBBA);
				break;
			case 58u:
				DIPDAMEKNAA.AddEntriesFrom(ref NJLELAOLJLP, DGCPHCFDPOL);
				break;
			case 64u:
				JFFBPMCFMLB = NJLELAOLJLP.ReadBool();
				break;
			case 74u:
				PLEDNKKGEKP.AddEntriesFrom(ref NJLELAOLJLP, FGEDCMAJFDK);
				break;
			case 80u:
				FAENLGJJPPD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKGHLHBPACG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HKGHLHBPACG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KONOAELJELG != 0)
			{
				KONOAELJELG = FAGMGGJEEDO.KONOAELJELG;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			LAOEPJEHGHH.Add(FAGMGGJEEDO.LAOEPJEHGHH);
			if (FAGMGGJEEDO.NKGGKGGIAEG != 0)
			{
				NKGGKGGIAEG = FAGMGGJEEDO.NKGGKGGIAEG;
			}
			NJGMACDLDBD.Add(FAGMGGJEEDO.NJGMACDLDBD);
			GGEGNLIAGAH.Add(FAGMGGJEEDO.GGEGNLIAGAH);
			DIPDAMEKNAA.Add(FAGMGGJEEDO.DIPDAMEKNAA);
			if (FAGMGGJEEDO.JFFBPMCFMLB)
			{
				JFFBPMCFMLB = FAGMGGJEEDO.JFFBPMCFMLB;
			}
			PLEDNKKGEKP.Add(FAGMGGJEEDO.PLEDNKKGEKP);
			if (FAGMGGJEEDO.FAENLGJJPPD != 0)
			{
				FAENLGJJPPD = FAGMGGJEEDO.FAENLGJJPPD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HKGHLHBPACG Clone()
	{
		return new HKGHLHBPACG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KONOAELJELG != 0)
		{
			num ^= KONOAELJELG.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= LAOEPJEHGHH.GetHashCode();
		if (NKGGKGGIAEG != 0)
		{
			num ^= NKGGKGGIAEG.GetHashCode();
		}
		num ^= IPJCCOOAOHC.GetHashCode();
		num ^= MHCNHPCFMEJ.GetHashCode();
		num ^= IBMGOGOLHJH.GetHashCode();
		if (JFFBPMCFMLB)
		{
			num ^= JFFBPMCFMLB.GetHashCode();
		}
		num ^= AMGKHENHDDN.GetHashCode();
		if (FAENLGJJPPD != 0)
		{
			num ^= FAENLGJJPPD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KONOAELJELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KONOAELJELG);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += LAOEPJEHGHH.CalculateSize(KBGLCGLOLFL);
		if (NKGGKGGIAEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKGGKGGIAEG);
		}
		num += NJGMACDLDBD.CalculateSize(OHEHAMHNPCP);
		num += GGEGNLIAGAH.CalculateSize(GNBMMNOBBBA);
		num += DIPDAMEKNAA.CalculateSize(DGCPHCFDPOL);
		if (JFFBPMCFMLB)
		{
			num += 2;
		}
		num += PLEDNKKGEKP.CalculateSize(FGEDCMAJFDK);
		if (FAENLGJJPPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAENLGJJPPD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KONOAELJELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KONOAELJELG);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		LAOEPJEHGHH.WriteTo(ref PIDKCNDGKEF, KBGLCGLOLFL);
		if (NKGGKGGIAEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NKGGKGGIAEG);
		}
		NJGMACDLDBD.WriteTo(ref PIDKCNDGKEF, OHEHAMHNPCP);
		GGEGNLIAGAH.WriteTo(ref PIDKCNDGKEF, GNBMMNOBBBA);
		DIPDAMEKNAA.WriteTo(ref PIDKCNDGKEF, DGCPHCFDPOL);
		if (JFFBPMCFMLB)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(JFFBPMCFMLB);
		}
		PLEDNKKGEKP.WriteTo(ref PIDKCNDGKEF, FGEDCMAJFDK);
		if (FAENLGJJPPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FAENLGJJPPD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKGHLHBPACG);
	}
}
