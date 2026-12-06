using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EBPOLEFKPPJ : IMessage<EBPOLEFKPPJ>, IMessage, IEquatable<EBPOLEFKPPJ>, IDeepCloneable<EBPOLEFKPPJ>, IBufferMessage
{
	private static readonly MessageParser<EBPOLEFKPPJ> MMNJJHHIGGP = new MessageParser<EBPOLEFKPPJ>(() => new EBPOLEFKPPJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int HJBJNINBLDH = 2;

	private uint CKJADDOFCEI;

	public const int EOEDNLPKEPN = 3;

	private uint GDIMJDDPNKK;

	public const int LDCJFFHCONE = 4;

	private uint HHEADHCGJDI;

	public const int CIMMPHGJGBA = 5;

	private uint FPBODCHCDFF;

	public const int ANIBGPOIPIC = 6;

	private uint GIIAAPGDIME;

	public const int JIKLCHCLMCD = 7;

	private ulong GPPIGNMINGP;

	public const int NNHJBOMNIIO = 8;

	private bool HAGLJOBLPMC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EBPOLEFKPPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(140);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FFEKGHBPMJC
	{
		get
		{
			return CKJADDOFCEI;
		}
		set
		{
			CKJADDOFCEI = value;
		}
	}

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
	public uint LPALHNGBKAF
	{
		get
		{
			return HHEADHCGJDI;
		}
		set
		{
			HHEADHCGJDI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DHAFFJNMHLN
	{
		get
		{
			return FPBODCHCDFF;
		}
		set
		{
			FPBODCHCDFF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AJFKKEOIKJA
	{
		get
		{
			return GIIAAPGDIME;
		}
		set
		{
			GIIAAPGDIME = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IFHJCGMKEPH
	{
		get
		{
			return GPPIGNMINGP;
		}
		set
		{
			GPPIGNMINGP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EEBALJBFGDE
	{
		get
		{
			return HAGLJOBLPMC;
		}
		set
		{
			HAGLJOBLPMC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (FFEKGHBPMJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFEKGHBPMJC);
		}
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		if (LPALHNGBKAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPALHNGBKAF);
		}
		if (DHAFFJNMHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHAFFJNMHLN);
		}
		if (AJFKKEOIKJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJFKKEOIKJA);
		}
		if (IFHJCGMKEPH != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IFHJCGMKEPH);
		}
		if (EEBALJBFGDE)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FFEKGHBPMJC != 0)
		{
			num ^= FFEKGHBPMJC.GetHashCode();
		}
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (LPALHNGBKAF != 0)
		{
			num ^= LPALHNGBKAF.GetHashCode();
		}
		if (DHAFFJNMHLN != 0)
		{
			num ^= DHAFFJNMHLN.GetHashCode();
		}
		if (AJFKKEOIKJA != 0)
		{
			num ^= AJFKKEOIKJA.GetHashCode();
		}
		if (IFHJCGMKEPH != 0L)
		{
			num ^= IFHJCGMKEPH.GetHashCode();
		}
		if (EEBALJBFGDE)
		{
			num ^= EEBALJBFGDE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBPOLEFKPPJ(EBPOLEFKPPJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CKJADDOFCEI = FAGMGGJEEDO.CKJADDOFCEI;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		HHEADHCGJDI = FAGMGGJEEDO.HHEADHCGJDI;
		FPBODCHCDFF = FAGMGGJEEDO.FPBODCHCDFF;
		GIIAAPGDIME = FAGMGGJEEDO.GIIAAPGDIME;
		GPPIGNMINGP = FAGMGGJEEDO.GPPIGNMINGP;
		HAGLJOBLPMC = FAGMGGJEEDO.HAGLJOBLPMC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBPOLEFKPPJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EBPOLEFKPPJ Clone()
	{
		return new EBPOLEFKPPJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBPOLEFKPPJ()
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
	public bool Equals(EBPOLEFKPPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (FFEKGHBPMJC != FAGMGGJEEDO.FFEKGHBPMJC)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (LPALHNGBKAF != FAGMGGJEEDO.LPALHNGBKAF)
		{
			return false;
		}
		if (DHAFFJNMHLN != FAGMGGJEEDO.DHAFFJNMHLN)
		{
			return false;
		}
		if (AJFKKEOIKJA != FAGMGGJEEDO.AJFKKEOIKJA)
		{
			return false;
		}
		if (IFHJCGMKEPH != FAGMGGJEEDO.IFHJCGMKEPH)
		{
			return false;
		}
		if (EEBALJBFGDE != FAGMGGJEEDO.EEBALJBFGDE)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				FFEKGHBPMJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LPALHNGBKAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DHAFFJNMHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AJFKKEOIKJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IFHJCGMKEPH = NJLELAOLJLP.ReadUInt64();
				break;
			case 64u:
				EEBALJBFGDE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EBPOLEFKPPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FFEKGHBPMJC != 0)
			{
				FFEKGHBPMJC = FAGMGGJEEDO.FFEKGHBPMJC;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.LPALHNGBKAF != 0)
			{
				LPALHNGBKAF = FAGMGGJEEDO.LPALHNGBKAF;
			}
			if (FAGMGGJEEDO.DHAFFJNMHLN != 0)
			{
				DHAFFJNMHLN = FAGMGGJEEDO.DHAFFJNMHLN;
			}
			if (FAGMGGJEEDO.AJFKKEOIKJA != 0)
			{
				AJFKKEOIKJA = FAGMGGJEEDO.AJFKKEOIKJA;
			}
			if (FAGMGGJEEDO.IFHJCGMKEPH != 0L)
			{
				IFHJCGMKEPH = FAGMGGJEEDO.IFHJCGMKEPH;
			}
			if (FAGMGGJEEDO.EEBALJBFGDE)
			{
				EEBALJBFGDE = FAGMGGJEEDO.EEBALJBFGDE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (FFEKGHBPMJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FFEKGHBPMJC);
		}
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		if (LPALHNGBKAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LPALHNGBKAF);
		}
		if (DHAFFJNMHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DHAFFJNMHLN);
		}
		if (AJFKKEOIKJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AJFKKEOIKJA);
		}
		if (IFHJCGMKEPH != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt64(IFHJCGMKEPH);
		}
		if (EEBALJBFGDE)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(EEBALJBFGDE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
