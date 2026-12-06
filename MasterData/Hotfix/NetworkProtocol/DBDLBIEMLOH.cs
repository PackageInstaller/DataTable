using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DBDLBIEMLOH : IMessage<DBDLBIEMLOH>, IMessage, IEquatable<DBDLBIEMLOH>, IDeepCloneable<DBDLBIEMLOH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DBDLBIEMLOH> MMNJJHHIGGP = new MessageParser<DBDLBIEMLOH>(() => new DBDLBIEMLOH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EKKDKBDEMCM = 1;

	private uint GFILHINHPKD;

	public const int JHMGPPILMMF = 2;

	private static readonly MapField<uint, GMPCEBHIIIA>.Codec BLIBMPFAJLL = new MapField<uint, GMPCEBHIIIA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, GMPCEBHIIIA.IDHIIDONIOL), 18u);

	private readonly MapField<uint, GMPCEBHIIIA> HFHMEONJFMH = new MapField<uint, GMPCEBHIIIA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DBDLBIEMLOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(101);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KAAJGHLDADN
	{
		get
		{
			return GFILHINHPKD;
		}
		set
		{
			GFILHINHPKD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, GMPCEBHIIIA> GABPGNPJIBD => HFHMEONJFMH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBDLBIEMLOH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KAAJGHLDADN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAAJGHLDADN);
		}
		num += HFHMEONJFMH.CalculateSize(BLIBMPFAJLL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBDLBIEMLOH(DBDLBIEMLOH FAGMGGJEEDO)
		: this()
	{
		GFILHINHPKD = FAGMGGJEEDO.GFILHINHPKD;
		HFHMEONJFMH = FAGMGGJEEDO.HFHMEONJFMH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				KAAJGHLDADN = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				HFHMEONJFMH.AddEntriesFrom(ref NJLELAOLJLP, BLIBMPFAJLL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DBDLBIEMLOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KAAJGHLDADN != 0)
			{
				KAAJGHLDADN = FAGMGGJEEDO.KAAJGHLDADN;
			}
			HFHMEONJFMH.Add(FAGMGGJEEDO.HFHMEONJFMH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBDLBIEMLOH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DBDLBIEMLOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KAAJGHLDADN != FAGMGGJEEDO.KAAJGHLDADN)
		{
			return false;
		}
		if (!GABPGNPJIBD.Equals(FAGMGGJEEDO.GABPGNPJIBD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KAAJGHLDADN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KAAJGHLDADN);
		}
		HFHMEONJFMH.WriteTo(ref PIDKCNDGKEF, BLIBMPFAJLL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBDLBIEMLOH Clone()
	{
		return new DBDLBIEMLOH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		if (KAAJGHLDADN != 0)
		{
			num ^= KAAJGHLDADN.GetHashCode();
		}
		num ^= GABPGNPJIBD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10387u;
	}
}
