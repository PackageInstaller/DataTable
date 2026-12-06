using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HLAFHLOABAD : IMessage<HLAFHLOABAD>, IMessage, IEquatable<HLAFHLOABAD>, IDeepCloneable<HLAFHLOABAD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HLAFHLOABAD> MMNJJHHIGGP = new MessageParser<HLAFHLOABAD>(() => new HLAFHLOABAD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKPBJFDBGIJ = 1;

	private static readonly FieldCodec<CEAEFDODDFO> CDJAKNNAJPL = FieldCodec.ForMessage(10u, CEAEFDODDFO.IDHIIDONIOL);

	private readonly RepeatedField<CEAEFDODDFO> BBNALJPIKLN = new RepeatedField<CEAEFDODDFO>();

	public const int FFCEDKJEOGD = 2;

	private static readonly MapField<uint, uint>.Codec GGCHMLJFDGA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> LJNFPEKJJKP = new MapField<uint, uint>();

	public const int BDIAPHGHGLM = 3;

	private static readonly MapField<uint, CEAEFDODDFO>.Codec IFFMOICCNLB = new MapField<uint, CEAEFDODDFO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL), 26u);

	private readonly MapField<uint, CEAEFDODDFO> LDNMLFGCDPD = new MapField<uint, CEAEFDODDFO>();

	public const int HLKHAEIABEP = 4;

	private static readonly MapField<uint, uint>.Codec MDCIGGCGCKL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> AEBMDKMOENH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HLAFHLOABAD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CEAEFDODDFO> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> DDFIFHBONLF => LJNFPEKJJKP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CEAEFDODDFO> MNOFOJKJENC => LDNMLFGCDPD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> MEGMCGKJFIJ => AEBMDKMOENH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HLAFHLOABAD Clone()
	{
		return new HLAFHLOABAD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		num += LJNFPEKJJKP.CalculateSize(GGCHMLJFDGA);
		num += LDNMLFGCDPD.CalculateSize(IFFMOICCNLB);
		num += AEBMDKMOENH.CalculateSize(MDCIGGCGCKL);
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
	public void MergeFrom(HLAFHLOABAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			LJNFPEKJJKP.Add(FAGMGGJEEDO.LJNFPEKJJKP);
			LDNMLFGCDPD.Add(FAGMGGJEEDO.LDNMLFGCDPD);
			AEBMDKMOENH.Add(FAGMGGJEEDO.AEBMDKMOENH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLAFHLOABAD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HLAFHLOABAD()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		LJNFPEKJJKP.WriteTo(ref PIDKCNDGKEF, GGCHMLJFDGA);
		LDNMLFGCDPD.WriteTo(ref PIDKCNDGKEF, IFFMOICCNLB);
		AEBMDKMOENH.WriteTo(ref PIDKCNDGKEF, MDCIGGCGCKL);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BBNALJPIKLN.GetHashCode();
		num ^= DDFIFHBONLF.GetHashCode();
		num ^= MNOFOJKJENC.GetHashCode();
		num ^= MEGMCGKJFIJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 10u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 18u:
				LJNFPEKJJKP.AddEntriesFrom(ref NJLELAOLJLP, GGCHMLJFDGA);
				break;
			case 26u:
				LDNMLFGCDPD.AddEntriesFrom(ref NJLELAOLJLP, IFFMOICCNLB);
				break;
			case 34u:
				AEBMDKMOENH.AddEntriesFrom(ref NJLELAOLJLP, MDCIGGCGCKL);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 11101u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HLAFHLOABAD(HLAFHLOABAD FAGMGGJEEDO)
		: this()
	{
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		LJNFPEKJJKP = FAGMGGJEEDO.LJNFPEKJJKP.Clone();
		LDNMLFGCDPD = FAGMGGJEEDO.LDNMLFGCDPD.Clone();
		AEBMDKMOENH = FAGMGGJEEDO.AEBMDKMOENH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HLAFHLOABAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (!DDFIFHBONLF.Equals(FAGMGGJEEDO.DDFIFHBONLF))
		{
			return false;
		}
		if (!MNOFOJKJENC.Equals(FAGMGGJEEDO.MNOFOJKJENC))
		{
			return false;
		}
		if (!MEGMCGKJFIJ.Equals(FAGMGGJEEDO.MEGMCGKJFIJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
