using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MKLHGIHPKHL : IMessage<MKLHGIHPKHL>, IMessage, IEquatable<MKLHGIHPKHL>, IDeepCloneable<MKLHGIHPKHL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MKLHGIHPKHL> MMNJJHHIGGP = new MessageParser<MKLHGIHPKHL>(() => new MKLHGIHPKHL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BPGHPFIOLFJ = 1;

	private uint BLGFJPIEIEI;

	public const int LNHOCAACAFP = 2;

	private bool CIPIGEEDOFA;

	public const int LJLEIFHOOJE = 3;

	private uint ICAEBIGDDCP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MKLHGIHPKHL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(86);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CBGPBGDJGCK
	{
		get
		{
			return CIPIGEEDOFA;
		}
		set
		{
			CIPIGEEDOFA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MBFMPGDLIKN
	{
		get
		{
			return ICAEBIGDDCP;
		}
		set
		{
			ICAEBIGDDCP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		if (CBGPBGDJGCK)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(CBGPBGDJGCK);
		}
		if (MBFMPGDLIKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MBFMPGDLIKN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29031u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MKLHGIHPKHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (CBGPBGDJGCK != FAGMGGJEEDO.CBGPBGDJGCK)
		{
			return false;
		}
		if (MBFMPGDLIKN != FAGMGGJEEDO.MBFMPGDLIKN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		if (CBGPBGDJGCK)
		{
			num ^= CBGPBGDJGCK.GetHashCode();
		}
		if (MBFMPGDLIKN != 0)
		{
			num ^= MBFMPGDLIKN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKLHGIHPKHL()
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
	public int CalculateSize()
	{
		int num = 0;
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		if (CBGPBGDJGCK)
		{
			num += 2;
		}
		if (MBFMPGDLIKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBFMPGDLIKN);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MKLHGIHPKHL(MKLHGIHPKHL FAGMGGJEEDO)
		: this()
	{
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		CIPIGEEDOFA = FAGMGGJEEDO.CIPIGEEDOFA;
		ICAEBIGDDCP = FAGMGGJEEDO.ICAEBIGDDCP;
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
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CBGPBGDJGCK = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				MBFMPGDLIKN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MKLHGIHPKHL Clone()
	{
		return new MKLHGIHPKHL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKLHGIHPKHL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MKLHGIHPKHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
			{
				IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
			}
			if (FAGMGGJEEDO.CBGPBGDJGCK)
			{
				CBGPBGDJGCK = FAGMGGJEEDO.CBGPBGDJGCK;
			}
			if (FAGMGGJEEDO.MBFMPGDLIKN != 0)
			{
				MBFMPGDLIKN = FAGMGGJEEDO.MBFMPGDLIKN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
