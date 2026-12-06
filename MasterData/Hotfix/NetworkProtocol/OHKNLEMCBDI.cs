using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OHKNLEMCBDI : IMessage<OHKNLEMCBDI>, IMessage, IEquatable<OHKNLEMCBDI>, IDeepCloneable<OHKNLEMCBDI>, IBufferMessage
{
	private static readonly MessageParser<OHKNLEMCBDI> MMNJJHHIGGP = new MessageParser<OHKNLEMCBDI>(() => new OHKNLEMCBDI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LMFMGAGOANN = 1;

	private static readonly MapField<uint, uint>.Codec INDFBICCKNO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> INEKJADJODG = new MapField<uint, uint>();

	public const int DAPEFGPHENL = 2;

	private int CNHGDMPNHAH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OHKNLEMCBDI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> BFKOPJHPBJG => INEKJADJODG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int GJFCJGGJDFM
	{
		get
		{
			return CNHGDMPNHAH;
		}
		set
		{
			CNHGDMPNHAH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= BFKOPJHPBJG.GetHashCode();
		if (GJFCJGGJDFM != 0)
		{
			num ^= GJFCJGGJDFM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHKNLEMCBDI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += INEKJADJODG.CalculateSize(INDFBICCKNO);
		if (GJFCJGGJDFM != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GJFCJGGJDFM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHKNLEMCBDI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHKNLEMCBDI(OHKNLEMCBDI FAGMGGJEEDO)
		: this()
	{
		INEKJADJODG = FAGMGGJEEDO.INEKJADJODG.Clone();
		CNHGDMPNHAH = FAGMGGJEEDO.CNHGDMPNHAH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OHKNLEMCBDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			INEKJADJODG.Add(FAGMGGJEEDO.INEKJADJODG);
			if (FAGMGGJEEDO.GJFCJGGJDFM != 0)
			{
				GJFCJGGJDFM = FAGMGGJEEDO.GJFCJGGJDFM;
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
			case 10u:
				INEKJADJODG.AddEntriesFrom(ref NJLELAOLJLP, INDFBICCKNO);
				break;
			case 16u:
				GJFCJGGJDFM = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		INEKJADJODG.WriteTo(ref PIDKCNDGKEF, INDFBICCKNO);
		if (GJFCJGGJDFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(GJFCJGGJDFM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OHKNLEMCBDI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!BFKOPJHPBJG.Equals(FAGMGGJEEDO.BFKOPJHPBJG))
		{
			return false;
		}
		if (GJFCJGGJDFM != FAGMGGJEEDO.GJFCJGGJDFM)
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
	public OHKNLEMCBDI Clone()
	{
		return new OHKNLEMCBDI(this);
	}
}
