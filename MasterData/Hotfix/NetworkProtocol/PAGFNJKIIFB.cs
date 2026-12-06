using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PAGFNJKIIFB : IMessage<PAGFNJKIIFB>, IMessage, IEquatable<PAGFNJKIIFB>, IDeepCloneable<PAGFNJKIIFB>, IBufferMessage
{
	private static readonly MessageParser<PAGFNJKIIFB> MMNJJHHIGGP = new MessageParser<PAGFNJKIIFB>(() => new PAGFNJKIIFB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ALMCNFGFBBC = 1;

	private long JOGHHBEGPOO;

	public const int OICCHLHIIBM = 2;

	private long HOEBNNGFFDM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PAGFNJKIIFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long CDBNNOBMGMK
	{
		get
		{
			return JOGHHBEGPOO;
		}
		set
		{
			JOGHHBEGPOO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long PPELOIEOFMO
	{
		get
		{
			return HOEBNNGFFDM;
		}
		set
		{
			HOEBNNGFFDM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PAGFNJKIIFB(PAGFNJKIIFB FAGMGGJEEDO)
		: this()
	{
		JOGHHBEGPOO = FAGMGGJEEDO.JOGHHBEGPOO;
		HOEBNNGFFDM = FAGMGGJEEDO.HOEBNNGFFDM;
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
	public PAGFNJKIIFB()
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
				CDBNNOBMGMK = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				PPELOIEOFMO = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PAGFNJKIIFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CDBNNOBMGMK != 0L)
			{
				CDBNNOBMGMK = FAGMGGJEEDO.CDBNNOBMGMK;
			}
			if (FAGMGGJEEDO.PPELOIEOFMO != 0L)
			{
				PPELOIEOFMO = FAGMGGJEEDO.PPELOIEOFMO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAGFNJKIIFB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PAGFNJKIIFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CDBNNOBMGMK != FAGMGGJEEDO.CDBNNOBMGMK)
		{
			return false;
		}
		if (PPELOIEOFMO != FAGMGGJEEDO.PPELOIEOFMO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CDBNNOBMGMK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(CDBNNOBMGMK);
		}
		if (PPELOIEOFMO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(PPELOIEOFMO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CDBNNOBMGMK != 0L)
		{
			num ^= CDBNNOBMGMK.GetHashCode();
		}
		if (PPELOIEOFMO != 0L)
		{
			num ^= PPELOIEOFMO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PAGFNJKIIFB Clone()
	{
		return new PAGFNJKIIFB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CDBNNOBMGMK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CDBNNOBMGMK);
		}
		if (PPELOIEOFMO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PPELOIEOFMO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
