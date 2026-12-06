using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GGDOJHAJOOC : IMessage<GGDOJHAJOOC>, IMessage, IEquatable<GGDOJHAJOOC>, IDeepCloneable<GGDOJHAJOOC>, IBufferMessage
{
	private static readonly MessageParser<GGDOJHAJOOC> MMNJJHHIGGP = new MessageParser<GGDOJHAJOOC>(() => new GGDOJHAJOOC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IIAFOLNPJLE = 1;

	private long DHCOECEBOOA;

	public const int LGOJLECCMPJ = 2;

	private uint INCOHHFLCLH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GGDOJHAJOOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
			case 8u:
				NNABKFKCLGO = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				JPEMOBGHGEJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGDOJHAJOOC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GGDOJHAJOOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NNABKFKCLGO != 0L)
			{
				NNABKFKCLGO = FAGMGGJEEDO.NNABKFKCLGO;
			}
			if (FAGMGGJEEDO.JPEMOBGHGEJ != 0)
			{
				JPEMOBGHGEJ = FAGMGGJEEDO.JPEMOBGHGEJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NNABKFKCLGO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NNABKFKCLGO);
		}
		if (JPEMOBGHGEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPEMOBGHGEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGDOJHAJOOC()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GGDOJHAJOOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NNABKFKCLGO != FAGMGGJEEDO.NNABKFKCLGO)
		{
			return false;
		}
		if (JPEMOBGHGEJ != FAGMGGJEEDO.JPEMOBGHGEJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NNABKFKCLGO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(NNABKFKCLGO);
		}
		if (JPEMOBGHGEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JPEMOBGHGEJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGDOJHAJOOC Clone()
	{
		return new GGDOJHAJOOC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGDOJHAJOOC(GGDOJHAJOOC FAGMGGJEEDO)
		: this()
	{
		DHCOECEBOOA = FAGMGGJEEDO.DHCOECEBOOA;
		INCOHHFLCLH = FAGMGGJEEDO.INCOHHFLCLH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NNABKFKCLGO != 0L)
		{
			num ^= NNABKFKCLGO.GetHashCode();
		}
		if (JPEMOBGHGEJ != 0)
		{
			num ^= JPEMOBGHGEJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
