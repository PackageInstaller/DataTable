using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IODJGOCLLGP : IMessage<IODJGOCLLGP>, IMessage, IEquatable<IODJGOCLLGP>, IDeepCloneable<IODJGOCLLGP>, IBufferMessage
{
	private static readonly MessageParser<IODJGOCLLGP> MMNJJHHIGGP = new MessageParser<IODJGOCLLGP>(() => new IODJGOCLLGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKDFAMDHAAG = 1;

	private uint BPPHILPLNIF;

	public const int OECAILGDAMM = 2;

	private uint CNCONOPMGFL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IODJGOCLLGP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AfkReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LGMKIGJKIKE
	{
		get
		{
			return BPPHILPLNIF;
		}
		set
		{
			BPPHILPLNIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DOHLBIOGOFE
	{
		get
		{
			return CNCONOPMGFL;
		}
		set
		{
			CNCONOPMGFL = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (LGMKIGJKIKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGMKIGJKIKE);
		}
		if (DOHLBIOGOFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOHLBIOGOFE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IODJGOCLLGP(IODJGOCLLGP FAGMGGJEEDO)
		: this()
	{
		BPPHILPLNIF = FAGMGGJEEDO.BPPHILPLNIF;
		CNCONOPMGFL = FAGMGGJEEDO.CNCONOPMGFL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IODJGOCLLGP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IODJGOCLLGP()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LGMKIGJKIKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LGMKIGJKIKE);
		}
		if (DOHLBIOGOFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DOHLBIOGOFE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IODJGOCLLGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LGMKIGJKIKE != 0)
			{
				LGMKIGJKIKE = FAGMGGJEEDO.LGMKIGJKIKE;
			}
			if (FAGMGGJEEDO.DOHLBIOGOFE != 0)
			{
				DOHLBIOGOFE = FAGMGGJEEDO.DOHLBIOGOFE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IODJGOCLLGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LGMKIGJKIKE != FAGMGGJEEDO.LGMKIGJKIKE)
		{
			return false;
		}
		if (DOHLBIOGOFE != FAGMGGJEEDO.DOHLBIOGOFE)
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
		if (LGMKIGJKIKE != 0)
		{
			num ^= LGMKIGJKIKE.GetHashCode();
		}
		if (DOHLBIOGOFE != 0)
		{
			num ^= DOHLBIOGOFE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IODJGOCLLGP Clone()
	{
		return new IODJGOCLLGP(this);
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
				LGMKIGJKIKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DOHLBIOGOFE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
