using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HNHFGHCHKNF : IMessage<HNHFGHCHKNF>, IMessage, IEquatable<HNHFGHCHKNF>, IDeepCloneable<HNHFGHCHKNF>, IBufferMessage
{
	private static readonly MessageParser<HNHFGHCHKNF> MMNJJHHIGGP = new MessageParser<HNHFGHCHKNF>(() => new HNHFGHCHKNF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int OKMLHDAHKMB = 2;

	private static readonly FieldCodec<uint> LPNPPHKNEAC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NGCHFKAFNBN = new RepeatedField<uint>();

	public const int EAADHMKJDCH = 3;

	private bool BEFCKAMMMAJ;

	public const int FGIIGFFNMON = 5;

	private long KBNNGDIKGKC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HNHFGHCHKNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool IGEOKNILOCF
	{
		get
		{
			return BEFCKAMMMAJ;
		}
		set
		{
			BEFCKAMMMAJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MJHEBDNOKJC
	{
		get
		{
			return KBNNGDIKGKC;
		}
		set
		{
			KBNNGDIKGKC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		num ^= NGCHFKAFNBN.GetHashCode();
		if (IGEOKNILOCF)
		{
			num ^= IGEOKNILOCF.GetHashCode();
		}
		if (MJHEBDNOKJC != 0L)
		{
			num ^= MJHEBDNOKJC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HNHFGHCHKNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			if (FAGMGGJEEDO.IGEOKNILOCF)
			{
				IGEOKNILOCF = FAGMGGJEEDO.IGEOKNILOCF;
			}
			if (FAGMGGJEEDO.MJHEBDNOKJC != 0L)
			{
				MJHEBDNOKJC = FAGMGGJEEDO.MJHEBDNOKJC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		num += NGCHFKAFNBN.CalculateSize(LPNPPHKNEAC);
		if (IGEOKNILOCF)
		{
			num += 2;
		}
		if (MJHEBDNOKJC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MJHEBDNOKJC);
		}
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNHFGHCHKNF Clone()
	{
		return new HNHFGHCHKNF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HNHFGHCHKNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (!NGCHFKAFNBN.Equals(FAGMGGJEEDO.NGCHFKAFNBN))
		{
			return false;
		}
		if (IGEOKNILOCF != FAGMGGJEEDO.IGEOKNILOCF)
		{
			return false;
		}
		if (MJHEBDNOKJC != FAGMGGJEEDO.MJHEBDNOKJC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, LPNPPHKNEAC);
		if (IGEOKNILOCF)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(IGEOKNILOCF);
		}
		if (MJHEBDNOKJC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(MJHEBDNOKJC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNHFGHCHKNF(HNHFGHCHKNF FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		BEFCKAMMMAJ = FAGMGGJEEDO.BEFCKAMMMAJ;
		KBNNGDIKGKC = FAGMGGJEEDO.KBNNGDIKGKC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HNHFGHCHKNF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNHFGHCHKNF);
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, LPNPPHKNEAC);
				break;
			case 24u:
				IGEOKNILOCF = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				MJHEBDNOKJC = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}
}
