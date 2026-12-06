using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IECBCGLGBGM : IMessage<IECBCGLGBGM>, IMessage, IEquatable<IECBCGLGBGM>, IDeepCloneable<IECBCGLGBGM>, IBufferMessage
{
	private static readonly MessageParser<IECBCGLGBGM> MMNJJHHIGGP = new MessageParser<IECBCGLGBGM>(() => new IECBCGLGBGM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BDLDCODCBGC = 1;

	private uint EEIENNLBBDK;

	public const int OEEGAOILAAM = 2;

	private bool GEADGINIMKC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IECBCGLGBGM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RecordsReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LCHBPNMACIJ
	{
		get
		{
			return EEIENNLBBDK;
		}
		set
		{
			EEIENNLBBDK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FDDLILPKBME
	{
		get
		{
			return GEADGINIMKC;
		}
		set
		{
			GEADGINIMKC = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (LCHBPNMACIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCHBPNMACIJ);
		}
		if (FDDLILPKBME)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IECBCGLGBGM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IECBCGLGBGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LCHBPNMACIJ != FAGMGGJEEDO.LCHBPNMACIJ)
		{
			return false;
		}
		if (FDDLILPKBME != FAGMGGJEEDO.FDDLILPKBME)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IECBCGLGBGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LCHBPNMACIJ != 0)
			{
				LCHBPNMACIJ = FAGMGGJEEDO.LCHBPNMACIJ;
			}
			if (FAGMGGJEEDO.FDDLILPKBME)
			{
				FDDLILPKBME = FAGMGGJEEDO.FDDLILPKBME;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				LCHBPNMACIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FDDLILPKBME = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IECBCGLGBGM()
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
		if (LCHBPNMACIJ != 0)
		{
			num ^= LCHBPNMACIJ.GetHashCode();
		}
		if (FDDLILPKBME)
		{
			num ^= FDDLILPKBME.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IECBCGLGBGM(IECBCGLGBGM FAGMGGJEEDO)
		: this()
	{
		EEIENNLBBDK = FAGMGGJEEDO.EEIENNLBBDK;
		GEADGINIMKC = FAGMGGJEEDO.GEADGINIMKC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LCHBPNMACIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LCHBPNMACIJ);
		}
		if (FDDLILPKBME)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(FDDLILPKBME);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IECBCGLGBGM Clone()
	{
		return new IECBCGLGBGM(this);
	}
}
