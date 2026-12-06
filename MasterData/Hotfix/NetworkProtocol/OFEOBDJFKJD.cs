using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OFEOBDJFKJD : IMessage<OFEOBDJFKJD>, IMessage, IEquatable<OFEOBDJFKJD>, IDeepCloneable<OFEOBDJFKJD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OFEOBDJFKJD> MMNJJHHIGGP = new MessageParser<OFEOBDJFKJD>(() => new OFEOBDJFKJD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int JCJOABIDPPM = 2;

	private static readonly FieldCodec<uint> IPMNCDJANPA = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> ILKIBLGFBHE = new RepeatedField<uint>();

	public const int ECIEKJGNKJC = 3;

	private uint PLBKMBPGKKC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OFEOBDJFKJD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(192);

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
	public RepeatedField<uint> DLEKOMJHMGP => ILKIBLGFBHE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FKCGMDOLMEF
	{
		get
		{
			return PLBKMBPGKKC;
		}
		set
		{
			PLBKMBPGKKC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		num ^= ILKIBLGFBHE.GetHashCode();
		if (FKCGMDOLMEF != 0)
		{
			num ^= FKCGMDOLMEF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		ILKIBLGFBHE.WriteTo(ref PIDKCNDGKEF, IPMNCDJANPA);
		if (FKCGMDOLMEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FKCGMDOLMEF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(OFEOBDJFKJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			ILKIBLGFBHE.Add(FAGMGGJEEDO.ILKIBLGFBHE);
			if (FAGMGGJEEDO.FKCGMDOLMEF != 0)
			{
				FKCGMDOLMEF = FAGMGGJEEDO.FKCGMDOLMEF;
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				ILKIBLGFBHE.AddEntriesFrom(ref NJLELAOLJLP, IPMNCDJANPA);
				break;
			case 24u:
				FKCGMDOLMEF = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	public OFEOBDJFKJD Clone()
	{
		return new OFEOBDJFKJD(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12640u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OFEOBDJFKJD FAGMGGJEEDO)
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
		if (!ILKIBLGFBHE.Equals(FAGMGGJEEDO.ILKIBLGFBHE))
		{
			return false;
		}
		if (FKCGMDOLMEF != FAGMGGJEEDO.FKCGMDOLMEF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFEOBDJFKJD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFEOBDJFKJD(OFEOBDJFKJD FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		ILKIBLGFBHE = FAGMGGJEEDO.ILKIBLGFBHE.Clone();
		PLBKMBPGKKC = FAGMGGJEEDO.PLBKMBPGKKC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		num += ILKIBLGFBHE.CalculateSize(IPMNCDJANPA);
		if (FKCGMDOLMEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKCGMDOLMEF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public OFEOBDJFKJD()
	{
	}
}
