using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HKOCCKAIFLO : IMessage<HKOCCKAIFLO>, IMessage, IEquatable<HKOCCKAIFLO>, IDeepCloneable<HKOCCKAIFLO>, IBufferMessage
{
	private static readonly MessageParser<HKOCCKAIFLO> MMNJJHHIGGP = new MessageParser<HKOCCKAIFLO>(() => new HKOCCKAIFLO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OCMBNOMNBOC = 1;

	private bool HOCMAIMJHFJ;

	public const int KGCBAEDIHHD = 2;

	private int NGNBKGAGFAM;

	public const int FGPGPLALEKF = 3;

	private int AIGEEKDADNH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HKOCCKAIFLO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GEANCEJHPHN
	{
		get
		{
			return HOCMAIMJHFJ;
		}
		set
		{
			HOCMAIMJHFJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int HOANICKGEKB
	{
		get
		{
			return NGNBKGAGFAM;
		}
		set
		{
			NGNBKGAGFAM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HKONHBMOKKK
	{
		get
		{
			return AIGEEKDADNH;
		}
		set
		{
			AIGEEKDADNH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKOCCKAIFLO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GEANCEJHPHN)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(GEANCEJHPHN);
		}
		if (HOANICKGEKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(HOANICKGEKB);
		}
		if (HKONHBMOKKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(HKONHBMOKKK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			case 8u:
				GEANCEJHPHN = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				HOANICKGEKB = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				HKONHBMOKKK = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HKOCCKAIFLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GEANCEJHPHN)
			{
				GEANCEJHPHN = FAGMGGJEEDO.GEANCEJHPHN;
			}
			if (FAGMGGJEEDO.HOANICKGEKB != 0)
			{
				HOANICKGEKB = FAGMGGJEEDO.HOANICKGEKB;
			}
			if (FAGMGGJEEDO.HKONHBMOKKK != 0)
			{
				HKONHBMOKKK = FAGMGGJEEDO.HKONHBMOKKK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GEANCEJHPHN)
		{
			num += 2;
		}
		if (HOANICKGEKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HOANICKGEKB);
		}
		if (HKONHBMOKKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HKONHBMOKKK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKOCCKAIFLO Clone()
	{
		return new HKOCCKAIFLO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HKOCCKAIFLO(HKOCCKAIFLO FAGMGGJEEDO)
		: this()
	{
		HOCMAIMJHFJ = FAGMGGJEEDO.HOCMAIMJHFJ;
		NGNBKGAGFAM = FAGMGGJEEDO.NGNBKGAGFAM;
		AIGEEKDADNH = FAGMGGJEEDO.AIGEEKDADNH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKOCCKAIFLO()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HKOCCKAIFLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GEANCEJHPHN != FAGMGGJEEDO.GEANCEJHPHN)
		{
			return false;
		}
		if (HOANICKGEKB != FAGMGGJEEDO.HOANICKGEKB)
		{
			return false;
		}
		if (HKONHBMOKKK != FAGMGGJEEDO.HKONHBMOKKK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GEANCEJHPHN)
		{
			num ^= GEANCEJHPHN.GetHashCode();
		}
		if (HOANICKGEKB != 0)
		{
			num ^= HOANICKGEKB.GetHashCode();
		}
		if (HKONHBMOKKK != 0)
		{
			num ^= HKONHBMOKKK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
}
