using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JGGLNHBCIOP : IMessage<JGGLNHBCIOP>, IMessage, IEquatable<JGGLNHBCIOP>, IDeepCloneable<JGGLNHBCIOP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JGGLNHBCIOP> MMNJJHHIGGP = new MessageParser<JGGLNHBCIOP>(() => new JGGLNHBCIOP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OCJIHBDJGFN = 1;

	private uint IGJAKOKEEKN;

	public const int CDMDIOLBCIF = 2;

	private uint BHGCLFCOJDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JGGLNHBCIOP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(25);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLMGEAEGHLC
	{
		get
		{
			return IGJAKOKEEKN;
		}
		set
		{
			IGJAKOKEEKN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DMPHBCMIKDG
	{
		get
		{
			return BHGCLFCOJDO;
		}
		set
		{
			BHGCLFCOJDO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JGGLNHBCIOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BLMGEAEGHLC != 0)
			{
				BLMGEAEGHLC = FAGMGGJEEDO.BLMGEAEGHLC;
			}
			if (FAGMGGJEEDO.DMPHBCMIKDG != 0)
			{
				DMPHBCMIKDG = FAGMGGJEEDO.DMPHBCMIKDG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JGGLNHBCIOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BLMGEAEGHLC != FAGMGGJEEDO.BLMGEAEGHLC)
		{
			return false;
		}
		if (DMPHBCMIKDG != FAGMGGJEEDO.DMPHBCMIKDG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BLMGEAEGHLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BLMGEAEGHLC);
		}
		if (DMPHBCMIKDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DMPHBCMIKDG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGGLNHBCIOP Clone()
	{
		return new JGGLNHBCIOP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BLMGEAEGHLC != 0)
		{
			num ^= BLMGEAEGHLC.GetHashCode();
		}
		if (DMPHBCMIKDG != 0)
		{
			num ^= DMPHBCMIKDG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		if (BLMGEAEGHLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLMGEAEGHLC);
		}
		if (DMPHBCMIKDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMPHBCMIKDG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGGLNHBCIOP(JGGLNHBCIOP FAGMGGJEEDO)
		: this()
	{
		IGJAKOKEEKN = FAGMGGJEEDO.IGJAKOKEEKN;
		BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				BLMGEAEGHLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DMPHBCMIKDG = NJLELAOLJLP.ReadUInt32();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGGLNHBCIOP);
	}

	public uint KGGCAEPMFHB()
	{
		return 26070u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGGLNHBCIOP()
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
}
