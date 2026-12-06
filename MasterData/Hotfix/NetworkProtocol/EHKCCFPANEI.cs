using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EHKCCFPANEI : IMessage<EHKCCFPANEI>, IMessage, IEquatable<EHKCCFPANEI>, IDeepCloneable<EHKCCFPANEI>, IBufferMessage
{
	private static readonly MessageParser<EHKCCFPANEI> MMNJJHHIGGP = new MessageParser<EHKCCFPANEI>(() => new EHKCCFPANEI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EOEDNLPKEPN = 1;

	private uint GDIMJDDPNKK;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int GCOOIBPBOHE = 3;

	private uint IAPANLHHKIB;

	public const int OEBADIEDKMO = 4;

	private uint PNIPEAIIIHG;

	public const int HMLKMAKFDDM = 5;

	private uint NLIMFFLMHDP;

	public const int HOACFIIJANL = 6;

	private uint IFDIDKAAOJG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EHKCCFPANEI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(117);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EBDDGDJBLIA
	{
		get
		{
			return IAPANLHHKIB;
		}
		set
		{
			IAPANLHHKIB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GBJHMLBFBKL
	{
		get
		{
			return PNIPEAIIIHG;
		}
		set
		{
			PNIPEAIIIHG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CEDAIOPJPCJ
	{
		get
		{
			return NLIMFFLMHDP;
		}
		set
		{
			NLIMFFLMHDP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EHKCCFPANEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (EBDDGDJBLIA != FAGMGGJEEDO.EBDDGDJBLIA)
		{
			return false;
		}
		if (GBJHMLBFBKL != FAGMGGJEEDO.GBJHMLBFBKL)
		{
			return false;
		}
		if (CEDAIOPJPCJ != FAGMGGJEEDO.CEDAIOPJPCJ)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (EBDDGDJBLIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBDDGDJBLIA);
		}
		if (GBJHMLBFBKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBJHMLBFBKL);
		}
		if (CEDAIOPJPCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEDAIOPJPCJ);
		}
		if (MAAHNFPPCKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAAHNFPPCKM);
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
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (EBDDGDJBLIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EBDDGDJBLIA);
		}
		if (GBJHMLBFBKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GBJHMLBFBKL);
		}
		if (CEDAIOPJPCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CEDAIOPJPCJ);
		}
		if (MAAHNFPPCKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MAAHNFPPCKM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHKCCFPANEI()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHKCCFPANEI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHKCCFPANEI(EHKCCFPANEI FAGMGGJEEDO)
		: this()
	{
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		IAPANLHHKIB = FAGMGGJEEDO.IAPANLHHKIB;
		PNIPEAIIIHG = FAGMGGJEEDO.PNIPEAIIIHG;
		NLIMFFLMHDP = FAGMGGJEEDO.NLIMFFLMHDP;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (EBDDGDJBLIA != 0)
		{
			num ^= EBDDGDJBLIA.GetHashCode();
		}
		if (GBJHMLBFBKL != 0)
		{
			num ^= GBJHMLBFBKL.GetHashCode();
		}
		if (CEDAIOPJPCJ != 0)
		{
			num ^= CEDAIOPJPCJ.GetHashCode();
		}
		if (MAAHNFPPCKM != 0)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public EHKCCFPANEI Clone()
	{
		return new EHKCCFPANEI(this);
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
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EBDDGDJBLIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GBJHMLBFBKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				CEDAIOPJPCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MAAHNFPPCKM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EHKCCFPANEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.EBDDGDJBLIA != 0)
			{
				EBDDGDJBLIA = FAGMGGJEEDO.EBDDGDJBLIA;
			}
			if (FAGMGGJEEDO.GBJHMLBFBKL != 0)
			{
				GBJHMLBFBKL = FAGMGGJEEDO.GBJHMLBFBKL;
			}
			if (FAGMGGJEEDO.CEDAIOPJPCJ != 0)
			{
				CEDAIOPJPCJ = FAGMGGJEEDO.CEDAIOPJPCJ;
			}
			if (FAGMGGJEEDO.MAAHNFPPCKM != 0)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
