using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NADKGKNANCF : IMessage<NADKGKNANCF>, IMessage, IEquatable<NADKGKNANCF>, IDeepCloneable<NADKGKNANCF>, IBufferMessage
{
	private static readonly MessageParser<NADKGKNANCF> MMNJJHHIGGP = new MessageParser<NADKGKNANCF>(() => new NADKGKNANCF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LEBGMIDHPCK = 1;

	private bool KJDAGIOCGEO;

	public const int LEPEBGPPIHA = 2;

	private uint PHGIBNINHOG;

	public const int JHNFLJGMLJN = 3;

	private uint OCCELBOOKHD;

	public const int NHBMOGAJCNI = 4;

	private uint DANKGOEODED;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NADKGKNANCF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DEKFDKHELHK
	{
		get
		{
			return KJDAGIOCGEO;
		}
		set
		{
			KJDAGIOCGEO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JPHBINHCMEL
	{
		get
		{
			return PHGIBNINHOG;
		}
		set
		{
			PHGIBNINHOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHJGDEJOFCP
	{
		get
		{
			return DANKGOEODED;
		}
		set
		{
			DANKGOEODED = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DEKFDKHELHK)
		{
			num ^= DEKFDKHELHK.GetHashCode();
		}
		if (JPHBINHCMEL != 0)
		{
			num ^= JPHBINHCMEL.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (DHJGDEJOFCP != 0)
		{
			num ^= DHJGDEJOFCP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DEKFDKHELHK)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(DEKFDKHELHK);
		}
		if (JPHBINHCMEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JPHBINHCMEL);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (DHJGDEJOFCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DHJGDEJOFCP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NADKGKNANCF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NADKGKNANCF Clone()
	{
		return new NADKGKNANCF(this);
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
	public NADKGKNANCF()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NADKGKNANCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DEKFDKHELHK != FAGMGGJEEDO.DEKFDKHELHK)
		{
			return false;
		}
		if (JPHBINHCMEL != FAGMGGJEEDO.JPHBINHCMEL)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (DHJGDEJOFCP != FAGMGGJEEDO.DHJGDEJOFCP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DEKFDKHELHK)
		{
			num += 2;
		}
		if (JPHBINHCMEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPHBINHCMEL);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (DHJGDEJOFCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHJGDEJOFCP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NADKGKNANCF(NADKGKNANCF FAGMGGJEEDO)
		: this()
	{
		KJDAGIOCGEO = FAGMGGJEEDO.KJDAGIOCGEO;
		PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		DANKGOEODED = FAGMGGJEEDO.DANKGOEODED;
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
				DEKFDKHELHK = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				JPHBINHCMEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DHJGDEJOFCP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NADKGKNANCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DEKFDKHELHK)
			{
				DEKFDKHELHK = FAGMGGJEEDO.DEKFDKHELHK;
			}
			if (FAGMGGJEEDO.JPHBINHCMEL != 0)
			{
				JPHBINHCMEL = FAGMGGJEEDO.JPHBINHCMEL;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.DHJGDEJOFCP != 0)
			{
				DHJGDEJOFCP = FAGMGGJEEDO.DHJGDEJOFCP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
