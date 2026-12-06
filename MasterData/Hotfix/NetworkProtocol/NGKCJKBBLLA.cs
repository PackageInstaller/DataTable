using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class NGKCJKBBLLA : IMessage<NGKCJKBBLLA>, IMessage, IEquatable<NGKCJKBBLLA>, IDeepCloneable<NGKCJKBBLLA>, IBufferMessage
{
	private static readonly MessageParser<NGKCJKBBLLA> MMNJJHHIGGP = new MessageParser<NGKCJKBBLLA>(() => new NGKCJKBBLLA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int GKACGBEHIEH = 2;

	private uint NOGDKOBGEKP;

	public const int EFLBKAHDBEI = 3;

	private uint HGOMIHLIAIN;

	public const int CLCKAKJNIFF = 4;

	private uint FCBELOKEDBE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NGKCJKBBLLA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ILHHEBJIMJJ
	{
		get
		{
			return NOGDKOBGEKP;
		}
		set
		{
			NOGDKOBGEKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MLFAJAPNCIG
	{
		get
		{
			return HGOMIHLIAIN;
		}
		set
		{
			HGOMIHLIAIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PDNCHMNJOBJ
	{
		get
		{
			return FCBELOKEDBE;
		}
		set
		{
			FCBELOKEDBE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (ILHHEBJIMJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ILHHEBJIMJJ);
		}
		if (MLFAJAPNCIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MLFAJAPNCIG);
		}
		if (PDNCHMNJOBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PDNCHMNJOBJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (ILHHEBJIMJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILHHEBJIMJJ);
		}
		if (MLFAJAPNCIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLFAJAPNCIG);
		}
		if (PDNCHMNJOBJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDNCHMNJOBJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public NGKCJKBBLLA()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (ILHHEBJIMJJ != 0)
		{
			num ^= ILHHEBJIMJJ.GetHashCode();
		}
		if (MLFAJAPNCIG != 0)
		{
			num ^= MLFAJAPNCIG.GetHashCode();
		}
		if (PDNCHMNJOBJ != 0)
		{
			num ^= PDNCHMNJOBJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ILHHEBJIMJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MLFAJAPNCIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PDNCHMNJOBJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NGKCJKBBLLA(NGKCJKBBLLA FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		NOGDKOBGEKP = FAGMGGJEEDO.NOGDKOBGEKP;
		HGOMIHLIAIN = FAGMGGJEEDO.HGOMIHLIAIN;
		FCBELOKEDBE = FAGMGGJEEDO.FCBELOKEDBE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NGKCJKBBLLA Clone()
	{
		return new NGKCJKBBLLA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGKCJKBBLLA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NGKCJKBBLLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.ILHHEBJIMJJ != 0)
			{
				ILHHEBJIMJJ = FAGMGGJEEDO.ILHHEBJIMJJ;
			}
			if (FAGMGGJEEDO.MLFAJAPNCIG != 0)
			{
				MLFAJAPNCIG = FAGMGGJEEDO.MLFAJAPNCIG;
			}
			if (FAGMGGJEEDO.PDNCHMNJOBJ != 0)
			{
				PDNCHMNJOBJ = FAGMGGJEEDO.PDNCHMNJOBJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NGKCJKBBLLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (ILHHEBJIMJJ != FAGMGGJEEDO.ILHHEBJIMJJ)
		{
			return false;
		}
		if (MLFAJAPNCIG != FAGMGGJEEDO.MLFAJAPNCIG)
		{
			return false;
		}
		if (PDNCHMNJOBJ != FAGMGGJEEDO.PDNCHMNJOBJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
