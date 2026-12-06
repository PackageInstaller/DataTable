using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EBAGKHOJINP : IMessage<EBAGKHOJINP>, IMessage, IEquatable<EBAGKHOJINP>, IDeepCloneable<EBAGKHOJINP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EBAGKHOJINP> MMNJJHHIGGP = new MessageParser<EBAGKHOJINP>(() => new EBAGKHOJINP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DAGCIPDCHIE = 1;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec CFKMEDCBNDL = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, MNMMEGENCKD> CNPBIJCGFLL = new MapField<ulong, MNMMEGENCKD>();

	public const int GMNHCLIFEHO = 3;

	private static readonly MapField<uint, bool>.Codec EOLKJBNBKBA = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> OIPPGCLGOPO = new MapField<uint, bool>();

	public const int AEFNCOIOEDB = 2;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec PMEJJKEFLEB = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 18u);

	private readonly MapField<ulong, MNMMEGENCKD> DNBALNKMIIL = new MapField<ulong, MNMMEGENCKD>();

	public const int KNGMGDMNMIN = 4;

	private static readonly MapField<uint, bool>.Codec KEDCPKJHMGI = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 34u);

	private readonly MapField<uint, bool> GMKCLKCGPBB = new MapField<uint, bool>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EBAGKHOJINP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, MNMMEGENCKD> GDJKBLAAGPA => CNPBIJCGFLL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> IOIDFEKDGEC => OIPPGCLGOPO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, MNMMEGENCKD> OHFNJNPENJL => DNBALNKMIIL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, bool> KCJILCHHPGO => GMKCLKCGPBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EBAGKHOJINP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GDJKBLAAGPA.Equals(FAGMGGJEEDO.GDJKBLAAGPA))
		{
			return false;
		}
		if (!IOIDFEKDGEC.Equals(FAGMGGJEEDO.IOIDFEKDGEC))
		{
			return false;
		}
		if (!OHFNJNPENJL.Equals(FAGMGGJEEDO.OHFNJNPENJL))
		{
			return false;
		}
		if (!KCJILCHHPGO.Equals(FAGMGGJEEDO.KCJILCHHPGO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CNPBIJCGFLL.CalculateSize(CFKMEDCBNDL);
		num += OIPPGCLGOPO.CalculateSize(EOLKJBNBKBA);
		num += DNBALNKMIIL.CalculateSize(PMEJJKEFLEB);
		num += GMKCLKCGPBB.CalculateSize(KEDCPKJHMGI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBAGKHOJINP Clone()
	{
		return new EBAGKHOJINP(this);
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
			case 10u:
				CNPBIJCGFLL.AddEntriesFrom(ref NJLELAOLJLP, CFKMEDCBNDL);
				break;
			case 18u:
				DNBALNKMIIL.AddEntriesFrom(ref NJLELAOLJLP, PMEJJKEFLEB);
				break;
			case 26u:
				OIPPGCLGOPO.AddEntriesFrom(ref NJLELAOLJLP, EOLKJBNBKBA);
				break;
			case 34u:
				GMKCLKCGPBB.AddEntriesFrom(ref NJLELAOLJLP, KEDCPKJHMGI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBAGKHOJINP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CNPBIJCGFLL.WriteTo(ref PIDKCNDGKEF, CFKMEDCBNDL);
		DNBALNKMIIL.WriteTo(ref PIDKCNDGKEF, PMEJJKEFLEB);
		OIPPGCLGOPO.WriteTo(ref PIDKCNDGKEF, EOLKJBNBKBA);
		GMKCLKCGPBB.WriteTo(ref PIDKCNDGKEF, KEDCPKJHMGI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10802u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EBAGKHOJINP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CNPBIJCGFLL.Add(FAGMGGJEEDO.CNPBIJCGFLL);
			OIPPGCLGOPO.Add(FAGMGGJEEDO.OIPPGCLGOPO);
			DNBALNKMIIL.Add(FAGMGGJEEDO.DNBALNKMIIL);
			GMKCLKCGPBB.Add(FAGMGGJEEDO.GMKCLKCGPBB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GDJKBLAAGPA.GetHashCode();
		num ^= IOIDFEKDGEC.GetHashCode();
		num ^= OHFNJNPENJL.GetHashCode();
		num ^= KCJILCHHPGO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBAGKHOJINP(EBAGKHOJINP FAGMGGJEEDO)
		: this()
	{
		CNPBIJCGFLL = FAGMGGJEEDO.CNPBIJCGFLL.Clone();
		OIPPGCLGOPO = FAGMGGJEEDO.OIPPGCLGOPO.Clone();
		DNBALNKMIIL = FAGMGGJEEDO.DNBALNKMIIL.Clone();
		GMKCLKCGPBB = FAGMGGJEEDO.GMKCLKCGPBB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBAGKHOJINP()
	{
	}
}
