using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class ILPCPGIGEDM : IMessage<ILPCPGIGEDM>, IMessage, IEquatable<ILPCPGIGEDM>, IDeepCloneable<ILPCPGIGEDM>, IBufferMessage
{
	private static readonly MessageParser<ILPCPGIGEDM> MMNJJHHIGGP = new MessageParser<ILPCPGIGEDM>(() => new ILPCPGIGEDM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BHBILGCPDOI = 2;

	private uint NFDGNFMNNOJ;

	public const int MFEKCBFDFAG = 1;

	private static readonly MapField<uint, HPPHKKKPFKF>.Codec GNIBPEBCPDD = new MapField<uint, HPPHKKKPFKF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HPPHKKKPFKF.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HPPHKKKPFKF> PNONLOPNBDO = new MapField<uint, HPPHKKKPFKF>();

	public const int MNOLNIHACHK = 3;

	private uint MOECIJJNCMN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ILPCPGIGEDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPMEMDJCHND
	{
		get
		{
			return NFDGNFMNNOJ;
		}
		set
		{
			NFDGNFMNNOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, HPPHKKKPFKF> AKJOHLIDILL => PNONLOPNBDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DFLBLIPLFEA
	{
		get
		{
			return MOECIJJNCMN;
		}
		set
		{
			MOECIJJNCMN = value;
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
				PNONLOPNBDO.AddEntriesFrom(ref NJLELAOLJLP, GNIBPEBCPDD);
				break;
			case 16u:
				LPMEMDJCHND = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DFLBLIPLFEA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ILPCPGIGEDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LPMEMDJCHND != FAGMGGJEEDO.LPMEMDJCHND)
		{
			return false;
		}
		if (!AKJOHLIDILL.Equals(FAGMGGJEEDO.AKJOHLIDILL))
		{
			return false;
		}
		if (DFLBLIPLFEA != FAGMGGJEEDO.DFLBLIPLFEA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILPCPGIGEDM Clone()
	{
		return new ILPCPGIGEDM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ILPCPGIGEDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LPMEMDJCHND != 0)
			{
				LPMEMDJCHND = FAGMGGJEEDO.LPMEMDJCHND;
			}
			PNONLOPNBDO.Add(FAGMGGJEEDO.PNONLOPNBDO);
			if (FAGMGGJEEDO.DFLBLIPLFEA != 0)
			{
				DFLBLIPLFEA = FAGMGGJEEDO.DFLBLIPLFEA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LPMEMDJCHND != 0)
		{
			num ^= LPMEMDJCHND.GetHashCode();
		}
		num ^= AKJOHLIDILL.GetHashCode();
		if (DFLBLIPLFEA != 0)
		{
			num ^= DFLBLIPLFEA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILPCPGIGEDM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILPCPGIGEDM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ILPCPGIGEDM(ILPCPGIGEDM FAGMGGJEEDO)
		: this()
	{
		NFDGNFMNNOJ = FAGMGGJEEDO.NFDGNFMNNOJ;
		PNONLOPNBDO = FAGMGGJEEDO.PNONLOPNBDO.Clone();
		MOECIJJNCMN = FAGMGGJEEDO.MOECIJJNCMN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PNONLOPNBDO.WriteTo(ref PIDKCNDGKEF, GNIBPEBCPDD);
		if (LPMEMDJCHND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LPMEMDJCHND);
		}
		if (DFLBLIPLFEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DFLBLIPLFEA);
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
	public int CalculateSize()
	{
		int num = 0;
		if (LPMEMDJCHND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPMEMDJCHND);
		}
		num += PNONLOPNBDO.CalculateSize(GNIBPEBCPDD);
		if (DFLBLIPLFEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFLBLIPLFEA);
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
}
