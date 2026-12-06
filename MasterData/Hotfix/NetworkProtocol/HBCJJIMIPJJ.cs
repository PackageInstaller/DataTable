using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HBCJJIMIPJJ : IMessage<HBCJJIMIPJJ>, IMessage, IEquatable<HBCJJIMIPJJ>, IDeepCloneable<HBCJJIMIPJJ>, IBufferMessage
{
	private static readonly MessageParser<HBCJJIMIPJJ> MMNJJHHIGGP = new MessageParser<HBCJJIMIPJJ>(() => new HBCJJIMIPJJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EOEDNLPKEPN = 1;

	private uint GDIMJDDPNKK;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int HDIJAAGICAI = 3;

	private uint OPOBLCIPIBF;

	public const int DJIKKEJLEOJ = 4;

	private uint PMJNACHCLPD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HBCJJIMIPJJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(118);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJLEABKMCNM
	{
		get
		{
			return OPOBLCIPIBF;
		}
		set
		{
			OPOBLCIPIBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EMPDGEHGJHE
	{
		get
		{
			return PMJNACHCLPD;
		}
		set
		{
			PMJNACHCLPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (HJLEABKMCNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJLEABKMCNM);
		}
		if (EMPDGEHGJHE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMPDGEHGJHE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public HBCJJIMIPJJ()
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
		if (HJLEABKMCNM != 0)
		{
			num ^= HJLEABKMCNM.GetHashCode();
		}
		if (EMPDGEHGJHE != 0)
		{
			num ^= EMPDGEHGJHE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBCJJIMIPJJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(HBCJJIMIPJJ FAGMGGJEEDO)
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
		if (HJLEABKMCNM != FAGMGGJEEDO.HJLEABKMCNM)
		{
			return false;
		}
		if (EMPDGEHGJHE != FAGMGGJEEDO.EMPDGEHGJHE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HJLEABKMCNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EMPDGEHGJHE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (HJLEABKMCNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HJLEABKMCNM);
		}
		if (EMPDGEHGJHE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EMPDGEHGJHE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBCJJIMIPJJ(HBCJJIMIPJJ FAGMGGJEEDO)
		: this()
	{
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		OPOBLCIPIBF = FAGMGGJEEDO.OPOBLCIPIBF;
		PMJNACHCLPD = FAGMGGJEEDO.PMJNACHCLPD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBCJJIMIPJJ Clone()
	{
		return new HBCJJIMIPJJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HBCJJIMIPJJ FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.HJLEABKMCNM != 0)
			{
				HJLEABKMCNM = FAGMGGJEEDO.HJLEABKMCNM;
			}
			if (FAGMGGJEEDO.EMPDGEHGJHE != 0)
			{
				EMPDGEHGJHE = FAGMGGJEEDO.EMPDGEHGJHE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
