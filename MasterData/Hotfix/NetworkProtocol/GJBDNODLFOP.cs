using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GJBDNODLFOP : IMessage<GJBDNODLFOP>, IMessage, IEquatable<GJBDNODLFOP>, IDeepCloneable<GJBDNODLFOP>, IBufferMessage
{
	private static readonly MessageParser<GJBDNODLFOP> MMNJJHHIGGP = new MessageParser<GJBDNODLFOP>(() => new GJBDNODLFOP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FMHMCJBHDFE = 1;

	private uint LOCEMOIDIOG;

	public const int AGCHPPOOCIC = 2;

	private uint OJALJBNLHDE;

	public const int FJKKFPGCPPJ = 3;

	private bool PJBBLNKNODF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GJBDNODLFOP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMJOOFNCDFA
	{
		get
		{
			return LOCEMOIDIOG;
		}
		set
		{
			LOCEMOIDIOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HBFIMDKGGMO
	{
		get
		{
			return OJALJBNLHDE;
		}
		set
		{
			OJALJBNLHDE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMJOOFNCDFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PMJOOFNCDFA);
		}
		if (HBFIMDKGGMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HBFIMDKGGMO);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GJBDNODLFOP()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (PMJOOFNCDFA != 0)
		{
			num ^= PMJOOFNCDFA.GetHashCode();
		}
		if (HBFIMDKGGMO != 0)
		{
			num ^= HBFIMDKGGMO.GetHashCode();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GJBDNODLFOP(GJBDNODLFOP FAGMGGJEEDO)
		: this()
	{
		LOCEMOIDIOG = FAGMGGJEEDO.LOCEMOIDIOG;
		OJALJBNLHDE = FAGMGGJEEDO.OJALJBNLHDE;
		PJBBLNKNODF = FAGMGGJEEDO.PJBBLNKNODF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PMJOOFNCDFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJOOFNCDFA);
		}
		if (HBFIMDKGGMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBFIMDKGGMO);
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GJBDNODLFOP Clone()
	{
		return new GJBDNODLFOP(this);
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
				PMJOOFNCDFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HBFIMDKGGMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KKLHKOJGCOB = NJLELAOLJLP.ReadBool();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJBDNODLFOP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GJBDNODLFOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMJOOFNCDFA != FAGMGGJEEDO.PMJOOFNCDFA)
		{
			return false;
		}
		if (HBFIMDKGGMO != FAGMGGJEEDO.HBFIMDKGGMO)
		{
			return false;
		}
		if (KKLHKOJGCOB != FAGMGGJEEDO.KKLHKOJGCOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GJBDNODLFOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PMJOOFNCDFA != 0)
			{
				PMJOOFNCDFA = FAGMGGJEEDO.PMJOOFNCDFA;
			}
			if (FAGMGGJEEDO.HBFIMDKGGMO != 0)
			{
				HBFIMDKGGMO = FAGMGGJEEDO.HBFIMDKGGMO;
			}
			if (FAGMGGJEEDO.KKLHKOJGCOB)
			{
				KKLHKOJGCOB = FAGMGGJEEDO.KKLHKOJGCOB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
