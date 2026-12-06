using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class CGHAHEMCCOA : IMessage<CGHAHEMCCOA>, IMessage, IEquatable<CGHAHEMCCOA>, IDeepCloneable<CGHAHEMCCOA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CGHAHEMCCOA> MMNJJHHIGGP = new MessageParser<CGHAHEMCCOA>(() => new CGHAHEMCCOA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNIGCPIIAPP = 1;

	private uint LBFFAHGBKLB;

	public const int CHAHPAIDOAG = 2;

	private LAIGLNOJPMP LPPDNEFBFHA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CGHAHEMCCOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(51);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NJJJDBMOLJG
	{
		get
		{
			return LBFFAHGBKLB;
		}
		set
		{
			LBFFAHGBKLB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LAIGLNOJPMP BFPDEPBEOAK
	{
		get
		{
			return LPPDNEFBFHA;
		}
		set
		{
			LPPDNEFBFHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGHAHEMCCOA(CGHAHEMCCOA FAGMGGJEEDO)
		: this()
	{
		LBFFAHGBKLB = FAGMGGJEEDO.LBFFAHGBKLB;
		LPPDNEFBFHA = FAGMGGJEEDO.LPPDNEFBFHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGHAHEMCCOA()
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
		return Equals(FAGMGGJEEDO as CGHAHEMCCOA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CGHAHEMCCOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NJJJDBMOLJG != FAGMGGJEEDO.NJJJDBMOLJG)
		{
			return false;
		}
		if (BFPDEPBEOAK != FAGMGGJEEDO.BFPDEPBEOAK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				NJJJDBMOLJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BFPDEPBEOAK = (LAIGLNOJPMP)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGHAHEMCCOA Clone()
	{
		return new CGHAHEMCCOA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NJJJDBMOLJG != 0)
		{
			num ^= NJJJDBMOLJG.GetHashCode();
		}
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num ^= BFPDEPBEOAK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11859u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NJJJDBMOLJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NJJJDBMOLJG);
		}
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)BFPDEPBEOAK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NJJJDBMOLJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJJJDBMOLJG);
		}
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFPDEPBEOAK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CGHAHEMCCOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NJJJDBMOLJG != 0)
			{
				NJJJDBMOLJG = FAGMGGJEEDO.NJJJDBMOLJG;
			}
			if (FAGMGGJEEDO.BFPDEPBEOAK != LAIGLNOJPMP.Simple)
			{
				BFPDEPBEOAK = FAGMGGJEEDO.BFPDEPBEOAK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
