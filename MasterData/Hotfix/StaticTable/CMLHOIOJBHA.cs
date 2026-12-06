using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CMLHOIOJBHA : FNJFJGIKAEC, IMessage<CMLHOIOJBHA>, IMessage, IEquatable<CMLHOIOJBHA>, IDeepCloneable<CMLHOIOJBHA>
{
	private static readonly MessageParser<CMLHOIOJBHA> MMNJJHHIGGP = new MessageParser<CMLHOIOJBHA>(() => new CMLHOIOJBHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DACPKBFJEJK = 2;

	private uint BFPKBMJMIMO;

	public const int LDDBEHGEOFD = 3;

	private uint IHHCBDMEHAA;

	public const int EACDDIIBBGJ = 4;

	private uint ACABCKDOCDN;

	public const int HKDOMPLDFIC = 5;

	private uint JPLOHDEPKAA;

	public const int CKNLHDBPPJG = 6;

	private uint OHKKPHMKIDN;

	public const int KDNDIOKOEIB = 7;

	private string CCBJIGCMCBH = "";

	public const int EANGJHIHIKE = 8;

	private uint ONNLLPKJKIP;

	public const int KBFGLACHOHE = 9;

	private string BFJMFJPMNMH = "";

	public const int NCCEKOGEGNM = 10;

	private string OGNDHFPOELD = "";

	public const int BJLAFDNCFGI = 11;

	private uint EHGHHLGFBLJ;

	[DebuggerNonUserCode]
	public static MessageParser<CMLHOIOJBHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessStageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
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

	[DebuggerNonUserCode]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DIGJBNEELPB
	{
		get
		{
			return IHHCBDMEHAA;
		}
		set
		{
			IHHCBDMEHAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JMMMHCCHMJP
	{
		get
		{
			return ACABCKDOCDN;
		}
		set
		{
			ACABCKDOCDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BIGINJNKIPA
	{
		get
		{
			return JPLOHDEPKAA;
		}
		set
		{
			JPLOHDEPKAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MDNMMDABAKN
	{
		get
		{
			return OHKKPHMKIDN;
		}
		set
		{
			OHKKPHMKIDN = value;
		}
	}

	[DebuggerNonUserCode]
	public string NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BFPBJMLDAPJ
	{
		get
		{
			return ONNLLPKJKIP;
		}
		set
		{
			ONNLLPKJKIP = value;
		}
	}

	[DebuggerNonUserCode]
	public string BEBFBAEDNLG
	{
		get
		{
			return BFJMFJPMNMH;
		}
		set
		{
			BFJMFJPMNMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PIBJFMHNBHP
	{
		get
		{
			return OGNDHFPOELD;
		}
		set
		{
			OGNDHFPOELD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NCGOIDLJLCP
	{
		get
		{
			return EHGHHLGFBLJ;
		}
		set
		{
			EHGHHLGFBLJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BHOIKAIOJIH => JOFKANPGNHN;

	public uint NGMEDAMHPFP => DIGJBNEELPB;

	public uint HPFIIAAENEO => JMMMHCCHMJP;

	public uint MIBCGNGAJNJ => BIGINJNKIPA;

	public uint PEFPLIHPGOD => MDNMMDABAKN;

	public string AGIAEBKPEIM => NLDIEBOKMDP;

	public uint HDPNBOAEGMI => BFPBJMLDAPJ;

	public string JGIGLDDGCLF => BEBFBAEDNLG;

	public string AAJHMPGJCEK => PIBJFMHNBHP;

	public uint HNBPEIIKILJ => NCGOIDLJLCP;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (DIGJBNEELPB != 0)
		{
			num ^= DIGJBNEELPB.GetHashCode();
		}
		if (JMMMHCCHMJP != 0)
		{
			num ^= JMMMHCCHMJP.GetHashCode();
		}
		if (BIGINJNKIPA != 0)
		{
			num ^= BIGINJNKIPA.GetHashCode();
		}
		if (MDNMMDABAKN != 0)
		{
			num ^= MDNMMDABAKN.GetHashCode();
		}
		if (NLDIEBOKMDP.Length != 0)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		if (BFPBJMLDAPJ != 0)
		{
			num ^= BFPBJMLDAPJ.GetHashCode();
		}
		if (BEBFBAEDNLG.Length != 0)
		{
			num ^= BEBFBAEDNLG.GetHashCode();
		}
		if (PIBJFMHNBHP.Length != 0)
		{
			num ^= PIBJFMHNBHP.GetHashCode();
		}
		if (NCGOIDLJLCP != 0)
		{
			num ^= NCGOIDLJLCP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CMLHOIOJBHA Clone()
	{
		return new CMLHOIOJBHA(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (DIGJBNEELPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DIGJBNEELPB);
		}
		if (JMMMHCCHMJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JMMMHCCHMJP);
		}
		if (BIGINJNKIPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BIGINJNKIPA);
		}
		if (MDNMMDABAKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MDNMMDABAKN);
		}
		if (NLDIEBOKMDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NLDIEBOKMDP);
		}
		if (BFPBJMLDAPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BFPBJMLDAPJ);
		}
		if (BEBFBAEDNLG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(BEBFBAEDNLG);
		}
		if (PIBJFMHNBHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(PIBJFMHNBHP);
		}
		if (NCGOIDLJLCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NCGOIDLJLCP);
		}
	}

	[DebuggerNonUserCode]
	public CMLHOIOJBHA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CMLHOIOJBHA FAGMGGJEEDO)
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
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (DIGJBNEELPB != FAGMGGJEEDO.DIGJBNEELPB)
		{
			return false;
		}
		if (JMMMHCCHMJP != FAGMGGJEEDO.JMMMHCCHMJP)
		{
			return false;
		}
		if (BIGINJNKIPA != FAGMGGJEEDO.BIGINJNKIPA)
		{
			return false;
		}
		if (MDNMMDABAKN != FAGMGGJEEDO.MDNMMDABAKN)
		{
			return false;
		}
		if (NLDIEBOKMDP != FAGMGGJEEDO.NLDIEBOKMDP)
		{
			return false;
		}
		if (BFPBJMLDAPJ != FAGMGGJEEDO.BFPBJMLDAPJ)
		{
			return false;
		}
		if (BEBFBAEDNLG != FAGMGGJEEDO.BEBFBAEDNLG)
		{
			return false;
		}
		if (PIBJFMHNBHP != FAGMGGJEEDO.PIBJFMHNBHP)
		{
			return false;
		}
		if (NCGOIDLJLCP != FAGMGGJEEDO.NCGOIDLJLCP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DIGJBNEELPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JMMMHCCHMJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BIGINJNKIPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MDNMMDABAKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				NLDIEBOKMDP = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				BFPBJMLDAPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				BEBFBAEDNLG = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				PIBJFMHNBHP = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				NCGOIDLJLCP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CMLHOIOJBHA(CMLHOIOJBHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		IHHCBDMEHAA = FAGMGGJEEDO.IHHCBDMEHAA;
		ACABCKDOCDN = FAGMGGJEEDO.ACABCKDOCDN;
		JPLOHDEPKAA = FAGMGGJEEDO.JPLOHDEPKAA;
		OHKKPHMKIDN = FAGMGGJEEDO.OHKKPHMKIDN;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH;
		ONNLLPKJKIP = FAGMGGJEEDO.ONNLLPKJKIP;
		BFJMFJPMNMH = FAGMGGJEEDO.BFJMFJPMNMH;
		OGNDHFPOELD = FAGMGGJEEDO.OGNDHFPOELD;
		EHGHHLGFBLJ = FAGMGGJEEDO.EHGHHLGFBLJ;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (DIGJBNEELPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIGJBNEELPB);
		}
		if (JMMMHCCHMJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMMMHCCHMJP);
		}
		if (BIGINJNKIPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIGINJNKIPA);
		}
		if (MDNMMDABAKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDNMMDABAKN);
		}
		if (NLDIEBOKMDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLDIEBOKMDP);
		}
		if (BFPBJMLDAPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFPBJMLDAPJ);
		}
		if (BEBFBAEDNLG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BEBFBAEDNLG);
		}
		if (PIBJFMHNBHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PIBJFMHNBHP);
		}
		if (NCGOIDLJLCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCGOIDLJLCP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CMLHOIOJBHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.DIGJBNEELPB != 0)
			{
				DIGJBNEELPB = FAGMGGJEEDO.DIGJBNEELPB;
			}
			if (FAGMGGJEEDO.JMMMHCCHMJP != 0)
			{
				JMMMHCCHMJP = FAGMGGJEEDO.JMMMHCCHMJP;
			}
			if (FAGMGGJEEDO.BIGINJNKIPA != 0)
			{
				BIGINJNKIPA = FAGMGGJEEDO.BIGINJNKIPA;
			}
			if (FAGMGGJEEDO.MDNMMDABAKN != 0)
			{
				MDNMMDABAKN = FAGMGGJEEDO.MDNMMDABAKN;
			}
			if (FAGMGGJEEDO.NLDIEBOKMDP.Length != 0)
			{
				NLDIEBOKMDP = FAGMGGJEEDO.NLDIEBOKMDP;
			}
			if (FAGMGGJEEDO.BFPBJMLDAPJ != 0)
			{
				BFPBJMLDAPJ = FAGMGGJEEDO.BFPBJMLDAPJ;
			}
			if (FAGMGGJEEDO.BEBFBAEDNLG.Length != 0)
			{
				BEBFBAEDNLG = FAGMGGJEEDO.BEBFBAEDNLG;
			}
			if (FAGMGGJEEDO.PIBJFMHNBHP.Length != 0)
			{
				PIBJFMHNBHP = FAGMGGJEEDO.PIBJFMHNBHP;
			}
			if (FAGMGGJEEDO.NCGOIDLJLCP != 0)
			{
				NCGOIDLJLCP = FAGMGGJEEDO.NCGOIDLJLCP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMLHOIOJBHA);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
