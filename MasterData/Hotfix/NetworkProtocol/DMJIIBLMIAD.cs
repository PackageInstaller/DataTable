using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DMJIIBLMIAD : IMessage<DMJIIBLMIAD>, IMessage, IEquatable<DMJIIBLMIAD>, IDeepCloneable<DMJIIBLMIAD>, IBufferMessage
{
	private static readonly MessageParser<DMJIIBLMIAD> MMNJJHHIGGP = new MessageParser<DMJIIBLMIAD>(() => new DMJIIBLMIAD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DOOBCMMNEGD = 1;

	private long GECJFGCMPJG;

	public const int OCGHPKAEPFL = 3;

	private int AADOIBGMNHK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DMJIIBLMIAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IAOOMKHPKAL
	{
		get
		{
			return GECJFGCMPJG;
		}
		set
		{
			GECJFGCMPJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IAOOMKHPKAL != 0L)
		{
			num ^= IAOOMKHPKAL.GetHashCode();
		}
		if (DNKINNAGKKE != 0)
		{
			num ^= DNKINNAGKKE.GetHashCode();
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
		if (IAOOMKHPKAL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(IAOOMKHPKAL);
		}
		if (DNKINNAGKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(DNKINNAGKKE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				IAOOMKHPKAL = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DMJIIBLMIAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IAOOMKHPKAL != 0L)
			{
				IAOOMKHPKAL = FAGMGGJEEDO.IAOOMKHPKAL;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != 0)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public int CalculateSize()
	{
		int num = 0;
		if (IAOOMKHPKAL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IAOOMKHPKAL);
		}
		if (DNKINNAGKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DNKINNAGKKE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMJIIBLMIAD(DMJIIBLMIAD FAGMGGJEEDO)
		: this()
	{
		GECJFGCMPJG = FAGMGGJEEDO.GECJFGCMPJG;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMJIIBLMIAD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DMJIIBLMIAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IAOOMKHPKAL != FAGMGGJEEDO.IAOOMKHPKAL)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DMJIIBLMIAD()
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
	public DMJIIBLMIAD Clone()
	{
		return new DMJIIBLMIAD(this);
	}
}
