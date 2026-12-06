using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KDPAGOKLCAH : IMessage<KDPAGOKLCAH>, IMessage, IEquatable<KDPAGOKLCAH>, IDeepCloneable<KDPAGOKLCAH>, IBufferMessage
{
	private static readonly MessageParser<KDPAGOKLCAH> MMNJJHHIGGP = new MessageParser<KDPAGOKLCAH>(() => new KDPAGOKLCAH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ALMCNFGFBBC = 1;

	private long JOGHHBEGPOO;

	public const int OICCHLHIIBM = 2;

	private long HOEBNNGFFDM;

	public const int FJKKFPGCPPJ = 3;

	private bool PJBBLNKNODF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KDPAGOKLCAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KKLHKOJGCOB
	{
		get
		{
			return PJBBLNKNODF;
		}
		set
		{
			PJBBLNKNODF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (KKLHKOJGCOB)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDPAGOKLCAH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KDPAGOKLCAH FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.KKLHKOJGCOB)
			{
				KKLHKOJGCOB = FAGMGGJEEDO.KKLHKOJGCOB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDPAGOKLCAH(KDPAGOKLCAH FAGMGGJEEDO)
		: this()
	{
		JOGHHBEGPOO = FAGMGGJEEDO.JOGHHBEGPOO;
		HOEBNNGFFDM = FAGMGGJEEDO.HOEBNNGFFDM;
		PJBBLNKNODF = FAGMGGJEEDO.PJBBLNKNODF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (KKLHKOJGCOB)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(KKLHKOJGCOB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KDPAGOKLCAH FAGMGGJEEDO)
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
		if (KKLHKOJGCOB != FAGMGGJEEDO.KKLHKOJGCOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDPAGOKLCAH()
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
	public KDPAGOKLCAH Clone()
	{
		return new KDPAGOKLCAH(this);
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
		if (KKLHKOJGCOB)
		{
			num ^= KKLHKOJGCOB.GetHashCode();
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
				CDBNNOBMGMK = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				PPELOIEOFMO = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				KKLHKOJGCOB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
