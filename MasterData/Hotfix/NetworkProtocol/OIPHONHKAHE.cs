using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OIPHONHKAHE : IMessage<OIPHONHKAHE>, IMessage, IEquatable<OIPHONHKAHE>, IDeepCloneable<OIPHONHKAHE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OIPHONHKAHE> MMNJJHHIGGP = new MessageParser<OIPHONHKAHE>(() => new OIPHONHKAHE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int BNKKNAFEJLO = 2;

	private uint ICFBKCJAPOK;

	public const int GHMMALCODIO = 3;

	private static readonly FieldCodec<uint> GMMEKCFDLGH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AMFGDMBNPDP = new RepeatedField<uint>();

	public const int FBOAPIEAGBB = 4;

	private static readonly MapField<uint, PHHCLFGIMAM>.Codec JJFKICABJGK = new MapField<uint, PHHCLFGIMAM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PHHCLFGIMAM.IDHIIDONIOL), 34u);

	private readonly MapField<uint, PHHCLFGIMAM> DDPFEBKLNBL = new MapField<uint, PHHCLFGIMAM>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OIPHONHKAHE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittycafeV2Reflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BODNNCHHAEJ => AMFGDMBNPDP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, PHHCLFGIMAM> GINMNHLIDDD => DDPFEBKLNBL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OIPHONHKAHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			AMFGDMBNPDP.Add(FAGMGGJEEDO.AMFGDMBNPDP);
			DDPFEBKLNBL.Add(FAGMGGJEEDO.DDPFEBKLNBL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIPHONHKAHE(OIPHONHKAHE FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		AMFGDMBNPDP = FAGMGGJEEDO.AMFGDMBNPDP.Clone();
		DDPFEBKLNBL = FAGMGGJEEDO.DDPFEBKLNBL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		num ^= AMFGDMBNPDP.GetHashCode();
		num ^= GINMNHLIDDD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		num += AMFGDMBNPDP.CalculateSize(GMMEKCFDLGH);
		num += DDPFEBKLNBL.CalculateSize(JJFKICABJGK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 23147u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		AMFGDMBNPDP.WriteTo(ref PIDKCNDGKEF, GMMEKCFDLGH);
		DDPFEBKLNBL.WriteTo(ref PIDKCNDGKEF, JJFKICABJGK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OIPHONHKAHE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIPHONHKAHE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OIPHONHKAHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (!AMFGDMBNPDP.Equals(FAGMGGJEEDO.AMFGDMBNPDP))
		{
			return false;
		}
		if (!GINMNHLIDDD.Equals(FAGMGGJEEDO.GINMNHLIDDD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIPHONHKAHE Clone()
	{
		return new OIPHONHKAHE(this);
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				AMFGDMBNPDP.AddEntriesFrom(ref NJLELAOLJLP, GMMEKCFDLGH);
				break;
			case 34u:
				DDPFEBKLNBL.AddEntriesFrom(ref NJLELAOLJLP, JJFKICABJGK);
				break;
			}
		}
	}
}
