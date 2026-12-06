using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MCLCPOMAFCH : IMessage<MCLCPOMAFCH>, IMessage, IEquatable<MCLCPOMAFCH>, IDeepCloneable<MCLCPOMAFCH>, IBufferMessage
{
	private static readonly MessageParser<MCLCPOMAFCH> MMNJJHHIGGP = new MessageParser<MCLCPOMAFCH>(() => new MCLCPOMAFCH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int KENONGHDBAP = 2;

	private uint FNMFCMADMCE;

	public const int PMKFGMNOHNA = 3;

	private uint BOPJJMDPJNJ;

	public const int EOEDNLPKEPN = 4;

	private DBNMNMLCEON GDIMJDDPNKK;

	public const int KOBEAFDDOPA = 5;

	private uint IPMGCLLFHNJ;

	public const int AANJECNLAHO = 6;

	private uint NCDFLMIEHIG;

	public const int JEKHOIJPCPI = 7;

	private uint PJHMMDAFNKL;

	public const int DLJPHHIFAEM = 8;

	private uint CGDKPIPLKMF;

	public const int ODOOIHMEOCP = 9;

	private uint MGHGDCDNFGE;

	public const int CIMMPHGJGBA = 10;

	private uint FPBODCHCDFF;

	public const int JBGKAEOHEIL = 11;

	private uint DLAKGDCGOFG;

	public const int ANIBGPOIPIC = 12;

	private uint GIIAAPGDIME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MCLCPOMAFCH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(201);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAHBPMFMOFJ
	{
		get
		{
			return FNMFCMADMCE;
		}
		set
		{
			FNMFCMADMCE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FPKMFENGMCB
	{
		get
		{
			return BOPJJMDPJNJ;
		}
		set
		{
			BOPJJMDPJNJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBNMNMLCEON OBCNKHDDCMM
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
	public uint DPLHHPDKJNG
	{
		get
		{
			return IPMGCLLFHNJ;
		}
		set
		{
			IPMGCLLFHNJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JGJGOCGDKLI
	{
		get
		{
			return NCDFLMIEHIG;
		}
		set
		{
			NCDFLMIEHIG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GEMNABNBKMI
	{
		get
		{
			return PJHMMDAFNKL;
		}
		set
		{
			PJHMMDAFNKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IHAAMANEKNM
	{
		get
		{
			return CGDKPIPLKMF;
		}
		set
		{
			CGDKPIPLKMF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CGDHNBMLDCI
	{
		get
		{
			return MGHGDCDNFGE;
		}
		set
		{
			MGHGDCDNFGE = value;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HDLEAJDNLBP
	{
		get
		{
			return DLAKGDCGOFG;
		}
		set
		{
			DLAKGDCGOFG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MCLCPOMAFCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (BAHBPMFMOFJ != FAGMGGJEEDO.BAHBPMFMOFJ)
		{
			return false;
		}
		if (FPKMFENGMCB != FAGMGGJEEDO.FPKMFENGMCB)
		{
			return false;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (DPLHHPDKJNG != FAGMGGJEEDO.DPLHHPDKJNG)
		{
			return false;
		}
		if (JGJGOCGDKLI != FAGMGGJEEDO.JGJGOCGDKLI)
		{
			return false;
		}
		if (GEMNABNBKMI != FAGMGGJEEDO.GEMNABNBKMI)
		{
			return false;
		}
		if (IHAAMANEKNM != FAGMGGJEEDO.IHAAMANEKNM)
		{
			return false;
		}
		if (CGDHNBMLDCI != FAGMGGJEEDO.CGDHNBMLDCI)
		{
			return false;
		}
		if (DHAFFJNMHLN != FAGMGGJEEDO.DHAFFJNMHLN)
		{
			return false;
		}
		if (HDLEAJDNLBP != FAGMGGJEEDO.HDLEAJDNLBP)
		{
			return false;
		}
		if (AJFKKEOIKJA != FAGMGGJEEDO.AJFKKEOIKJA)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCLCPOMAFCH Clone()
	{
		return new MCLCPOMAFCH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (BAHBPMFMOFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BAHBPMFMOFJ);
		}
		if (FPKMFENGMCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FPKMFENGMCB);
		}
		if (OBCNKHDDCMM != DBNMNMLCEON.None)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)OBCNKHDDCMM);
		}
		if (DPLHHPDKJNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DPLHHPDKJNG);
		}
		if (JGJGOCGDKLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JGJGOCGDKLI);
		}
		if (GEMNABNBKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GEMNABNBKMI);
		}
		if (IHAAMANEKNM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IHAAMANEKNM);
		}
		if (CGDHNBMLDCI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(CGDHNBMLDCI);
		}
		if (DHAFFJNMHLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DHAFFJNMHLN);
		}
		if (HDLEAJDNLBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HDLEAJDNLBP);
		}
		if (AJFKKEOIKJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(AJFKKEOIKJA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MCLCPOMAFCH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.BAHBPMFMOFJ != 0)
			{
				BAHBPMFMOFJ = FAGMGGJEEDO.BAHBPMFMOFJ;
			}
			if (FAGMGGJEEDO.FPKMFENGMCB != 0)
			{
				FPKMFENGMCB = FAGMGGJEEDO.FPKMFENGMCB;
			}
			if (FAGMGGJEEDO.OBCNKHDDCMM != DBNMNMLCEON.None)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.DPLHHPDKJNG != 0)
			{
				DPLHHPDKJNG = FAGMGGJEEDO.DPLHHPDKJNG;
			}
			if (FAGMGGJEEDO.JGJGOCGDKLI != 0)
			{
				JGJGOCGDKLI = FAGMGGJEEDO.JGJGOCGDKLI;
			}
			if (FAGMGGJEEDO.GEMNABNBKMI != 0)
			{
				GEMNABNBKMI = FAGMGGJEEDO.GEMNABNBKMI;
			}
			if (FAGMGGJEEDO.IHAAMANEKNM != 0)
			{
				IHAAMANEKNM = FAGMGGJEEDO.IHAAMANEKNM;
			}
			if (FAGMGGJEEDO.CGDHNBMLDCI != 0)
			{
				CGDHNBMLDCI = FAGMGGJEEDO.CGDHNBMLDCI;
			}
			if (FAGMGGJEEDO.DHAFFJNMHLN != 0)
			{
				DHAFFJNMHLN = FAGMGGJEEDO.DHAFFJNMHLN;
			}
			if (FAGMGGJEEDO.HDLEAJDNLBP != 0)
			{
				HDLEAJDNLBP = FAGMGGJEEDO.HDLEAJDNLBP;
			}
			if (FAGMGGJEEDO.AJFKKEOIKJA != 0)
			{
				AJFKKEOIKJA = FAGMGGJEEDO.AJFKKEOIKJA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (BAHBPMFMOFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAHBPMFMOFJ);
		}
		if (FPKMFENGMCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKMFENGMCB);
		}
		if (OBCNKHDDCMM != DBNMNMLCEON.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OBCNKHDDCMM);
		}
		if (DPLHHPDKJNG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPLHHPDKJNG);
		}
		if (JGJGOCGDKLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGJGOCGDKLI);
		}
		if (GEMNABNBKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEMNABNBKMI);
		}
		if (IHAAMANEKNM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHAAMANEKNM);
		}
		if (CGDHNBMLDCI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CGDHNBMLDCI);
		}
		if (DHAFFJNMHLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHAFFJNMHLN);
		}
		if (HDLEAJDNLBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDLEAJDNLBP);
		}
		if (AJFKKEOIKJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJFKKEOIKJA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCLCPOMAFCH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCLCPOMAFCH()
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
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (BAHBPMFMOFJ != 0)
		{
			num ^= BAHBPMFMOFJ.GetHashCode();
		}
		if (FPKMFENGMCB != 0)
		{
			num ^= FPKMFENGMCB.GetHashCode();
		}
		if (OBCNKHDDCMM != DBNMNMLCEON.None)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (DPLHHPDKJNG != 0)
		{
			num ^= DPLHHPDKJNG.GetHashCode();
		}
		if (JGJGOCGDKLI != 0)
		{
			num ^= JGJGOCGDKLI.GetHashCode();
		}
		if (GEMNABNBKMI != 0)
		{
			num ^= GEMNABNBKMI.GetHashCode();
		}
		if (IHAAMANEKNM != 0)
		{
			num ^= IHAAMANEKNM.GetHashCode();
		}
		if (CGDHNBMLDCI != 0)
		{
			num ^= CGDHNBMLDCI.GetHashCode();
		}
		if (DHAFFJNMHLN != 0)
		{
			num ^= DHAFFJNMHLN.GetHashCode();
		}
		if (HDLEAJDNLBP != 0)
		{
			num ^= HDLEAJDNLBP.GetHashCode();
		}
		if (AJFKKEOIKJA != 0)
		{
			num ^= AJFKKEOIKJA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BAHBPMFMOFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FPKMFENGMCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OBCNKHDDCMM = (DBNMNMLCEON)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				DPLHHPDKJNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JGJGOCGDKLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GEMNABNBKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				IHAAMANEKNM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				CGDHNBMLDCI = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DHAFFJNMHLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				HDLEAJDNLBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				AJFKKEOIKJA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCLCPOMAFCH(MCLCPOMAFCH FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		FNMFCMADMCE = FAGMGGJEEDO.FNMFCMADMCE;
		BOPJJMDPJNJ = FAGMGGJEEDO.BOPJJMDPJNJ;
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		IPMGCLLFHNJ = FAGMGGJEEDO.IPMGCLLFHNJ;
		NCDFLMIEHIG = FAGMGGJEEDO.NCDFLMIEHIG;
		PJHMMDAFNKL = FAGMGGJEEDO.PJHMMDAFNKL;
		CGDKPIPLKMF = FAGMGGJEEDO.CGDKPIPLKMF;
		MGHGDCDNFGE = FAGMGGJEEDO.MGHGDCDNFGE;
		FPBODCHCDFF = FAGMGGJEEDO.FPBODCHCDFF;
		DLAKGDCGOFG = FAGMGGJEEDO.DLAKGDCGOFG;
		GIIAAPGDIME = FAGMGGJEEDO.GIIAAPGDIME;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
