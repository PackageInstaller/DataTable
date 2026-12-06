using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IEHCENCPIGJ : IMessage<IEHCENCPIGJ>, IMessage, IEquatable<IEHCENCPIGJ>, IDeepCloneable<IEHCENCPIGJ>, IBufferMessage
{
	private static readonly MessageParser<IEHCENCPIGJ> MMNJJHHIGGP = new MessageParser<IEHCENCPIGJ>(() => new IEHCENCPIGJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HEOEKPIEEOP = 1;

	private FHJLJAMHADD IDECPBMGOKF;

	public const int OCGHPKAEPFL = 2;

	private POPHEEMILPA AADOIBGMNHK;

	public const int PHDLHNKMDON = 3;

	private uint KKGAPCBFPIB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IEHCENCPIGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(114);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHJLJAMHADD HDLLEFGCNPJ
	{
		get
		{
			return IDECPBMGOKF;
		}
		set
		{
			IDECPBMGOKF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public POPHEEMILPA DNKINNAGKKE
	{
		get
		{
			return AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MLEHJFGGLFD
	{
		get
		{
			return KKGAPCBFPIB;
		}
		set
		{
			KKGAPCBFPIB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IEHCENCPIGJ()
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
	public IEHCENCPIGJ(IEHCENCPIGJ FAGMGGJEEDO)
		: this()
	{
		IDECPBMGOKF = FAGMGGJEEDO.IDECPBMGOKF;
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
		KKGAPCBFPIB = FAGMGGJEEDO.KKGAPCBFPIB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IEHCENCPIGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HDLLEFGCNPJ != FHJLJAMHADD.None)
			{
				HDLLEFGCNPJ = FAGMGGJEEDO.HDLLEFGCNPJ;
			}
			if (FAGMGGJEEDO.DNKINNAGKKE != POPHEEMILPA.Off)
			{
				DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
			}
			if (FAGMGGJEEDO.MLEHJFGGLFD != 0)
			{
				MLEHJFGGLFD = FAGMGGJEEDO.MLEHJFGGLFD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				HDLLEFGCNPJ = (FHJLJAMHADD)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				DNKINNAGKKE = (POPHEEMILPA)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				MLEHJFGGLFD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HDLLEFGCNPJ != FHJLJAMHADD.None)
		{
			num ^= HDLLEFGCNPJ.GetHashCode();
		}
		if (DNKINNAGKKE != POPHEEMILPA.Off)
		{
			num ^= DNKINNAGKKE.GetHashCode();
		}
		if (MLEHJFGGLFD != 0)
		{
			num ^= MLEHJFGGLFD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEHCENCPIGJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IEHCENCPIGJ Clone()
	{
		return new IEHCENCPIGJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HDLLEFGCNPJ != FHJLJAMHADD.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)HDLLEFGCNPJ);
		}
		if (DNKINNAGKKE != POPHEEMILPA.Off)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DNKINNAGKKE);
		}
		if (MLEHJFGGLFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLEHJFGGLFD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HDLLEFGCNPJ != FHJLJAMHADD.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)HDLLEFGCNPJ);
		}
		if (DNKINNAGKKE != POPHEEMILPA.Off)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)DNKINNAGKKE);
		}
		if (MLEHJFGGLFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MLEHJFGGLFD);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IEHCENCPIGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HDLLEFGCNPJ != FAGMGGJEEDO.HDLLEFGCNPJ)
		{
			return false;
		}
		if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
		{
			return false;
		}
		if (MLEHJFGGLFD != FAGMGGJEEDO.MLEHJFGGLFD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
