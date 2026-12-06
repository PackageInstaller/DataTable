using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DHGKMAFMHBB : IMessage<DHGKMAFMHBB>, IMessage, IEquatable<DHGKMAFMHBB>, IDeepCloneable<DHGKMAFMHBB>, IBufferMessage
{
	private static readonly MessageParser<DHGKMAFMHBB> MMNJJHHIGGP = new MessageParser<DHGKMAFMHBB>(() => new DHGKMAFMHBB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BNKKNAFEJLO = 1;

	private uint ICFBKCJAPOK;

	public const int NGAPEEBLDLA = 2;

	private static readonly FieldCodec<uint> OAJMAFIJCNF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> ICOKNMANNLL = new RepeatedField<uint>();

	public const int BEDBPAEAGIO = 3;

	private uint CIOJFLPKBFE;

	public const int ICPGHAOLJMM = 4;

	private uint NLLJHFHOKHB;

	public const int PAOPEBLLPMM = 5;

	private double AENPELCAKEJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DHGKMAFMHBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(93);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public RepeatedField<uint> NKDFGOLEHCE => ICOKNMANNLL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JAMKGPHBOJJ
	{
		get
		{
			return CIOJFLPKBFE;
		}
		set
		{
			CIOJFLPKBFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MHBEHPBHFMF
	{
		get
		{
			return NLLJHFHOKHB;
		}
		set
		{
			NLLJHFHOKHB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public double BAJAODKNKLN
	{
		get
		{
			return AENPELCAKEJ;
		}
		set
		{
			AENPELCAKEJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DHGKMAFMHBB Clone()
	{
		return new DHGKMAFMHBB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		num ^= ICOKNMANNLL.GetHashCode();
		if (JAMKGPHBOJJ != 0)
		{
			num ^= JAMKGPHBOJJ.GetHashCode();
		}
		if (MHBEHPBHFMF != 0)
		{
			num ^= MHBEHPBHFMF.GetHashCode();
		}
		if (BAJAODKNKLN != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(BAJAODKNKLN);
		}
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
	public void MergeFrom(DHGKMAFMHBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			ICOKNMANNLL.Add(FAGMGGJEEDO.ICOKNMANNLL);
			if (FAGMGGJEEDO.JAMKGPHBOJJ != 0)
			{
				JAMKGPHBOJJ = FAGMGGJEEDO.JAMKGPHBOJJ;
			}
			if (FAGMGGJEEDO.MHBEHPBHFMF != 0)
			{
				MHBEHPBHFMF = FAGMGGJEEDO.MHBEHPBHFMF;
			}
			if (FAGMGGJEEDO.BAJAODKNKLN != 0.0)
			{
				BAJAODKNKLN = FAGMGGJEEDO.BAJAODKNKLN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				ICOKNMANNLL.AddEntriesFrom(ref NJLELAOLJLP, OAJMAFIJCNF);
				break;
			case 24u:
				JAMKGPHBOJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MHBEHPBHFMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 41u:
				BAJAODKNKLN = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		num += ICOKNMANNLL.CalculateSize(OAJMAFIJCNF);
		if (JAMKGPHBOJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAMKGPHBOJJ);
		}
		if (MHBEHPBHFMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHBEHPBHFMF);
		}
		if (BAJAODKNKLN != 0.0)
		{
			num += 9;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		ICOKNMANNLL.WriteTo(ref PIDKCNDGKEF, OAJMAFIJCNF);
		if (JAMKGPHBOJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JAMKGPHBOJJ);
		}
		if (MHBEHPBHFMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MHBEHPBHFMF);
		}
		if (BAJAODKNKLN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(BAJAODKNKLN);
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
		return Equals(FAGMGGJEEDO as DHGKMAFMHBB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DHGKMAFMHBB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DHGKMAFMHBB(DHGKMAFMHBB FAGMGGJEEDO)
		: this()
	{
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		ICOKNMANNLL = FAGMGGJEEDO.ICOKNMANNLL.Clone();
		CIOJFLPKBFE = FAGMGGJEEDO.CIOJFLPKBFE;
		NLLJHFHOKHB = FAGMGGJEEDO.NLLJHFHOKHB;
		AENPELCAKEJ = FAGMGGJEEDO.AENPELCAKEJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DHGKMAFMHBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (!ICOKNMANNLL.Equals(FAGMGGJEEDO.ICOKNMANNLL))
		{
			return false;
		}
		if (JAMKGPHBOJJ != FAGMGGJEEDO.JAMKGPHBOJJ)
		{
			return false;
		}
		if (MHBEHPBHFMF != FAGMGGJEEDO.MHBEHPBHFMF)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(BAJAODKNKLN, FAGMGGJEEDO.BAJAODKNKLN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
