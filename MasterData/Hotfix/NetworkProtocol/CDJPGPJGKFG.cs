using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class CDJPGPJGKFG : IMessage<CDJPGPJGKFG>, IMessage, IEquatable<CDJPGPJGKFG>, IDeepCloneable<CDJPGPJGKFG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CDJPGPJGKFG> MMNJJHHIGGP = new MessageParser<CDJPGPJGKFG>(() => new CDJPGPJGKFG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FDNCAKPGOBF = 1;

	private static readonly FieldCodec<uint> FAGPBKKOLND = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> IECFONLBFEB = new RepeatedField<uint>();

	public const int KKNECDAMFAN = 2;

	private uint OEHDEBOFLIA;

	public const int DIKBGPCLGPD = 3;

	private static readonly MapField<uint, bool>.Codec LMPGNFOKEBF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> NLPLBOEFLNB = new MapField<uint, bool>();

	public const int GHIFMDKICNB = 4;

	private uint NEBEOEIEGAI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CDJPGPJGKFG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MOPJBLBHCNI => IECFONLBFEB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CKMCPIOEDOB
	{
		get
		{
			return OEHDEBOFLIA;
		}
		set
		{
			OEHDEBOFLIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> HHHEDFJBIKC => NLPLBOEFLNB;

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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDJPGPJGKFG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IECFONLBFEB.GetHashCode();
		if (CKMCPIOEDOB != 0)
		{
			num ^= CKMCPIOEDOB.GetHashCode();
		}
		num ^= HHHEDFJBIKC.GetHashCode();
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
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
		IECFONLBFEB.WriteTo(ref PIDKCNDGKEF, FAGPBKKOLND);
		if (CKMCPIOEDOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CKMCPIOEDOB);
		}
		NLPLBOEFLNB.WriteTo(ref PIDKCNDGKEF, LMPGNFOKEBF);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDJPGPJGKFG(CDJPGPJGKFG FAGMGGJEEDO)
		: this()
	{
		IECFONLBFEB = FAGMGGJEEDO.IECFONLBFEB.Clone();
		OEHDEBOFLIA = FAGMGGJEEDO.OEHDEBOFLIA;
		NLPLBOEFLNB = FAGMGGJEEDO.NLPLBOEFLNB.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CDJPGPJGKFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IECFONLBFEB.Equals(FAGMGGJEEDO.IECFONLBFEB))
		{
			return false;
		}
		if (CKMCPIOEDOB != FAGMGGJEEDO.CKMCPIOEDOB)
		{
			return false;
		}
		if (!HHHEDFJBIKC.Equals(FAGMGGJEEDO.HHHEDFJBIKC))
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDJPGPJGKFG Clone()
	{
		return new CDJPGPJGKFG(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12399u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDJPGPJGKFG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CDJPGPJGKFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IECFONLBFEB.Add(FAGMGGJEEDO.IECFONLBFEB);
			if (FAGMGGJEEDO.CKMCPIOEDOB != 0)
			{
				CKMCPIOEDOB = FAGMGGJEEDO.CKMCPIOEDOB;
			}
			NLPLBOEFLNB.Add(FAGMGGJEEDO.NLPLBOEFLNB);
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += IECFONLBFEB.CalculateSize(FAGPBKKOLND);
		if (CKMCPIOEDOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKMCPIOEDOB);
		}
		num += NLPLBOEFLNB.CalculateSize(LMPGNFOKEBF);
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
			case 10u:
				IECFONLBFEB.AddEntriesFrom(ref NJLELAOLJLP, FAGPBKKOLND);
				break;
			case 16u:
				CKMCPIOEDOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NLPLBOEFLNB.AddEntriesFrom(ref NJLELAOLJLP, LMPGNFOKEBF);
				break;
			case 32u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
