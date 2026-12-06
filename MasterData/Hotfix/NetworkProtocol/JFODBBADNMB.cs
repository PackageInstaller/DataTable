using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JFODBBADNMB : IMessage<JFODBBADNMB>, IMessage, IEquatable<JFODBBADNMB>, IDeepCloneable<JFODBBADNMB>, IBufferMessage
{
	private static readonly MessageParser<JFODBBADNMB> MMNJJHHIGGP = new MessageParser<JFODBBADNMB>(() => new JFODBBADNMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BHBILGCPDOI = 2;

	private uint NFDGNFMNNOJ;

	public const int MFEKCBFDFAG = 1;

	private static readonly MapField<uint, HPPHKKKPFKF>.Codec GNIBPEBCPDD = new MapField<uint, HPPHKKKPFKF>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HPPHKKKPFKF.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HPPHKKKPFKF> PNONLOPNBDO = new MapField<uint, HPPHKKKPFKF>();

	public const int MNOLNIHACHK = 3;

	private uint MOECIJJNCMN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JFODBBADNMB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFODBBADNMB Clone()
	{
		return new JFODBBADNMB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFODBBADNMB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public JFODBBADNMB(JFODBBADNMB FAGMGGJEEDO)
		: this()
	{
		NFDGNFMNNOJ = FAGMGGJEEDO.NFDGNFMNNOJ;
		PNONLOPNBDO = FAGMGGJEEDO.PNONLOPNBDO.Clone();
		MOECIJJNCMN = FAGMGGJEEDO.MOECIJJNCMN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public JFODBBADNMB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JFODBBADNMB FAGMGGJEEDO)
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
	public bool Equals(JFODBBADNMB FAGMGGJEEDO)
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
}
