using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CONCICJNLAD : IMessage<CONCICJNLAD>, IMessage, IEquatable<CONCICJNLAD>, IDeepCloneable<CONCICJNLAD>, IBufferMessage
{
	private static readonly MessageParser<CONCICJNLAD> MMNJJHHIGGP = new MessageParser<CONCICJNLAD>(() => new CONCICJNLAD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int LAJALFJENKH = 2;

	private KDLIPBGCCCA PIHDDFKBLJN;

	public const int DAMFFBBHIAL = 5;

	private static readonly MapField<uint, uint>.Codec OHDOMGPIOPN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> AOLGGADJNKG = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CONCICJNLAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDLIPBGCCCA IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> BAOHLGEBNAC => AOLGGADJNKG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (PIHDDFKBLJN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IILPPJKCLIO);
		}
		AOLGGADJNKG.WriteTo(ref PIDKCNDGKEF, OHDOMGPIOPN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CONCICJNLAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!object.Equals(IILPPJKCLIO, FAGMGGJEEDO.IILPPJKCLIO))
		{
			return false;
		}
		if (!BAOHLGEBNAC.Equals(FAGMGGJEEDO.BAOHLGEBNAC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CONCICJNLAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.PIHDDFKBLJN != null)
		{
			if (PIHDDFKBLJN == null)
			{
				IILPPJKCLIO = new KDLIPBGCCCA();
			}
			IILPPJKCLIO.MergeFrom(FAGMGGJEEDO.IILPPJKCLIO);
		}
		AOLGGADJNKG.Add(FAGMGGJEEDO.AOLGGADJNKG);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CONCICJNLAD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (PIHDDFKBLJN != null)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		num ^= BAOHLGEBNAC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (PIHDDFKBLJN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IILPPJKCLIO);
		}
		num += AOLGGADJNKG.CalculateSize(OHDOMGPIOPN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CONCICJNLAD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CONCICJNLAD Clone()
	{
		return new CONCICJNLAD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CONCICJNLAD(CONCICJNLAD FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		PIHDDFKBLJN = ((FAGMGGJEEDO.PIHDDFKBLJN != null) ? FAGMGGJEEDO.PIHDDFKBLJN.Clone() : null);
		AOLGGADJNKG = FAGMGGJEEDO.AOLGGADJNKG.Clone();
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (PIHDDFKBLJN == null)
				{
					IILPPJKCLIO = new KDLIPBGCCCA();
				}
				NJLELAOLJLP.ReadMessage(IILPPJKCLIO);
				break;
			case 42u:
				AOLGGADJNKG.AddEntriesFrom(ref NJLELAOLJLP, OHDOMGPIOPN);
				break;
			}
		}
	}
}
