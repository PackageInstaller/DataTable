using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class IHDLDMMLMHN : IMessage<IHDLDMMLMHN>, IMessage, IEquatable<IHDLDMMLMHN>, IDeepCloneable<IHDLDMMLMHN>, IBufferMessage
{
	private static readonly MessageParser<IHDLDMMLMHN> MMNJJHHIGGP = new MessageParser<IHDLDMMLMHN>(() => new IHDLDMMLMHN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private PIGAFMAFJAM ENGLNJNNAOJ;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int BEHPBBFNDMO = 3;

	private uint LKELOPHJIEH;

	public const int NDMLAELEELI = 4;

	private uint PMCFPFNGLPK;

	public const int HMHJAGFONPI = 5;

	private uint BMDAPGGDCHO;

	public const int PGENGFCKGIL = 6;

	private uint GICILIEFHAC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IHDLDMMLMHN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PIGAFMAFJAM OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LBNCNMEACKJ
	{
		get
		{
			return PMCFPFNGLPK;
		}
		set
		{
			PMCFPFNGLPK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CCMJOKIOFHB
	{
		get
		{
			return BMDAPGGDCHO;
		}
		set
		{
			BMDAPGGDCHO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FIIHACBDNLD
	{
		get
		{
			return GICILIEFHAC;
		}
		set
		{
			GICILIEFHAC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHDLDMMLMHN Clone()
	{
		return new IHDLDMMLMHN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHDLDMMLMHN(IHDLDMMLMHN FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		PMCFPFNGLPK = FAGMGGJEEDO.PMCFPFNGLPK;
		BMDAPGGDCHO = FAGMGGJEEDO.BMDAPGGDCHO;
		GICILIEFHAC = FAGMGGJEEDO.GICILIEFHAC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IHDLDMMLMHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFCHBADIANN != PIGAFMAFJAM.OssNormal)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.GEHDGIPELJC != 0)
			{
				GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			}
			if (FAGMGGJEEDO.LBNCNMEACKJ != 0)
			{
				LBNCNMEACKJ = FAGMGGJEEDO.LBNCNMEACKJ;
			}
			if (FAGMGGJEEDO.CCMJOKIOFHB != 0)
			{
				CCMJOKIOFHB = FAGMGGJEEDO.CCMJOKIOFHB;
			}
			if (FAGMGGJEEDO.FIIHACBDNLD != 0)
			{
				FIIHACBDNLD = FAGMGGJEEDO.FIIHACBDNLD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHDLDMMLMHN);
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
				OFCHBADIANN = (PIGAFMAFJAM)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LBNCNMEACKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CCMJOKIOFHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FIIHACBDNLD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IHDLDMMLMHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (LBNCNMEACKJ != FAGMGGJEEDO.LBNCNMEACKJ)
		{
			return false;
		}
		if (CCMJOKIOFHB != FAGMGGJEEDO.CCMJOKIOFHB)
		{
			return false;
		}
		if (FIIHACBDNLD != FAGMGGJEEDO.FIIHACBDNLD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != PIGAFMAFJAM.OssNormal)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		if (LBNCNMEACKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LBNCNMEACKJ);
		}
		if (CCMJOKIOFHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CCMJOKIOFHB);
		}
		if (FIIHACBDNLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FIIHACBDNLD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHDLDMMLMHN()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OFCHBADIANN != PIGAFMAFJAM.OssNormal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		if (LBNCNMEACKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBNCNMEACKJ);
		}
		if (CCMJOKIOFHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCMJOKIOFHB);
		}
		if (FIIHACBDNLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FIIHACBDNLD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != PIGAFMAFJAM.OssNormal)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		if (LBNCNMEACKJ != 0)
		{
			num ^= LBNCNMEACKJ.GetHashCode();
		}
		if (CCMJOKIOFHB != 0)
		{
			num ^= CCMJOKIOFHB.GetHashCode();
		}
		if (FIIHACBDNLD != 0)
		{
			num ^= FIIHACBDNLD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
