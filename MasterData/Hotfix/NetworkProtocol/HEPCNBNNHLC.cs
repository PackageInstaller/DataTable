using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HEPCNBNNHLC : IMessage<HEPCNBNNHLC>, IMessage, IEquatable<HEPCNBNNHLC>, IDeepCloneable<HEPCNBNNHLC>, IBufferMessage
{
	private static readonly MessageParser<HEPCNBNNHLC> MMNJJHHIGGP = new MessageParser<HEPCNBNNHLC>(() => new HEPCNBNNHLC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GKOHMLLEDEA = 1;

	private long KHPEPBEOOCD;

	public const int LGOJLECCMPJ = 2;

	private uint INCOHHFLCLH;

	public const int IIAFOLNPJLE = 3;

	private long DHCOECEBOOA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HEPCNBNNHLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GFOOCHEGJGC
	{
		get
		{
			return KHPEPBEOOCD;
		}
		set
		{
			KHPEPBEOOCD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JPEMOBGHGEJ
	{
		get
		{
			return INCOHHFLCLH;
		}
		set
		{
			INCOHHFLCLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NNABKFKCLGO
	{
		get
		{
			return DHCOECEBOOA;
		}
		set
		{
			DHCOECEBOOA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GFOOCHEGJGC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GFOOCHEGJGC);
		}
		if (JPEMOBGHGEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JPEMOBGHGEJ);
		}
		if (NNABKFKCLGO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(NNABKFKCLGO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HEPCNBNNHLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GFOOCHEGJGC != 0L)
			{
				GFOOCHEGJGC = FAGMGGJEEDO.GFOOCHEGJGC;
			}
			if (FAGMGGJEEDO.JPEMOBGHGEJ != 0)
			{
				JPEMOBGHGEJ = FAGMGGJEEDO.JPEMOBGHGEJ;
			}
			if (FAGMGGJEEDO.NNABKFKCLGO != 0L)
			{
				NNABKFKCLGO = FAGMGGJEEDO.NNABKFKCLGO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HEPCNBNNHLC(HEPCNBNNHLC FAGMGGJEEDO)
		: this()
	{
		KHPEPBEOOCD = FAGMGGJEEDO.KHPEPBEOOCD;
		INCOHHFLCLH = FAGMGGJEEDO.INCOHHFLCLH;
		DHCOECEBOOA = FAGMGGJEEDO.DHCOECEBOOA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				GFOOCHEGJGC = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				JPEMOBGHGEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NNABKFKCLGO = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GFOOCHEGJGC != 0L)
		{
			num ^= GFOOCHEGJGC.GetHashCode();
		}
		if (JPEMOBGHGEJ != 0)
		{
			num ^= JPEMOBGHGEJ.GetHashCode();
		}
		if (NNABKFKCLGO != 0L)
		{
			num ^= NNABKFKCLGO.GetHashCode();
		}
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
		if (GFOOCHEGJGC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GFOOCHEGJGC);
		}
		if (JPEMOBGHGEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPEMOBGHGEJ);
		}
		if (NNABKFKCLGO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NNABKFKCLGO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HEPCNBNNHLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GFOOCHEGJGC != FAGMGGJEEDO.GFOOCHEGJGC)
		{
			return false;
		}
		if (JPEMOBGHGEJ != FAGMGGJEEDO.JPEMOBGHGEJ)
		{
			return false;
		}
		if (NNABKFKCLGO != FAGMGGJEEDO.NNABKFKCLGO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public HEPCNBNNHLC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEPCNBNNHLC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HEPCNBNNHLC Clone()
	{
		return new HEPCNBNNHLC(this);
	}
}
