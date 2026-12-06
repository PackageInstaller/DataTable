using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HNIMGGOKOGD : FNJFJGIKAEC, IMessage<HNIMGGOKOGD>, IMessage, IEquatable<HNIMGGOKOGD>, IDeepCloneable<HNIMGGOKOGD>
{
	private static readonly MessageParser<HNIMGGOKOGD> MMNJJHHIGGP = new MessageParser<HNIMGGOKOGD>(() => new HNIMGGOKOGD());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int ACGNEHJCJPF = 2;

	private JPKBLHJDOAI JMLGOAAJGFP;

	public const int IICKFJMAJPL = 3;

	private string LBCLLGCEHPF = "";

	public const int NBMJODPBDDD = 4;

	private string LCMLHKNHMNM = "";

	public const int LMFKEOCFIJF = 5;

	private bool NALCCNHAJAG;

	public const int CPGJOKMFFJC = 6;

	private uint NNNGDLKGKBK;

	public const int JGMELKCOFFH = 7;

	private string EKJDOIFHADM = "";

	[DebuggerNonUserCode]
	public static MessageParser<HNIMGGOKOGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEquipTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LNCOPPOEFLL
	{
		get
		{
			return JMLGOAAJGFP;
		}
		set
		{
			JMLGOAAJGFP = value;
		}
	}

	[DebuggerNonUserCode]
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EBGLDDCCFBC
	{
		get
		{
			return LCMLHKNHMNM;
		}
		set
		{
			LCMLHKNHMNM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool BHMNLFMPAIH
	{
		get
		{
			return NALCCNHAJAG;
		}
		set
		{
			NALCCNHAJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CHOGLLNJEDP
	{
		get
		{
			return NNNGDLKGKBK;
		}
		set
		{
			NNNGDLKGKBK = value;
		}
	}

	[DebuggerNonUserCode]
	public string CJDEDJOKGLP
	{
		get
		{
			return EKJDOIFHADM;
		}
		set
		{
			EKJDOIFHADM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public JPKBLHJDOAI NALBOGJHKLA => LNCOPPOEFLL;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public string CEPCCAJHOAK => EBGLDDCCFBC;

	public bool EAOPINMDPGE => BHMNLFMPAIH;

	public uint JBPHPCBKAMH => CHOGLLNJEDP;

	public string LCCLODFGMPH => CJDEDJOKGLP;

	[DebuggerNonUserCode]
	public HNIMGGOKOGD(HNIMGGOKOGD FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		LNCOPPOEFLL = ((FAGMGGJEEDO.JMLGOAAJGFP != null) ? FAGMGGJEEDO.LNCOPPOEFLL.Clone() : null);
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		LCMLHKNHMNM = FAGMGGJEEDO.LCMLHKNHMNM;
		NALCCNHAJAG = FAGMGGJEEDO.NALCCNHAJAG;
		NNNGDLKGKBK = FAGMGGJEEDO.NNNGDLKGKBK;
		EKJDOIFHADM = FAGMGGJEEDO.EKJDOIFHADM;
	}

	[DebuggerNonUserCode]
	public HNIMGGOKOGD()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (JMLGOAAJGFP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(LNCOPPOEFLL);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (EBGLDDCCFBC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EBGLDDCCFBC);
		}
		if (BHMNLFMPAIH)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(BHMNLFMPAIH);
		}
		if (CHOGLLNJEDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CHOGLLNJEDP);
		}
		if (CJDEDJOKGLP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(CJDEDJOKGLP);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNIMGGOKOGD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (JMLGOAAJGFP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LNCOPPOEFLL);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (EBGLDDCCFBC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EBGLDDCCFBC);
		}
		if (BHMNLFMPAIH)
		{
			num += 2;
		}
		if (CHOGLLNJEDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CHOGLLNJEDP);
		}
		if (CJDEDJOKGLP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CJDEDJOKGLP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HNIMGGOKOGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
		{
			JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
		}
		if (FAGMGGJEEDO.JMLGOAAJGFP != null)
		{
			if (JMLGOAAJGFP == null)
			{
				JMLGOAAJGFP = new JPKBLHJDOAI();
			}
			LNCOPPOEFLL.MergeFrom(FAGMGGJEEDO.LNCOPPOEFLL);
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.EBGLDDCCFBC.Length != 0)
		{
			EBGLDDCCFBC = FAGMGGJEEDO.EBGLDDCCFBC;
		}
		if (FAGMGGJEEDO.BHMNLFMPAIH)
		{
			BHMNLFMPAIH = FAGMGGJEEDO.BHMNLFMPAIH;
		}
		if (FAGMGGJEEDO.CHOGLLNJEDP != 0)
		{
			CHOGLLNJEDP = FAGMGGJEEDO.CHOGLLNJEDP;
		}
		if (FAGMGGJEEDO.CJDEDJOKGLP.Length != 0)
		{
			CJDEDJOKGLP = FAGMGGJEEDO.CJDEDJOKGLP;
		}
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (JMLGOAAJGFP == null)
				{
					JMLGOAAJGFP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JMLGOAAJGFP);
				break;
			case 26u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				EBGLDDCCFBC = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				BHMNLFMPAIH = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				CHOGLLNJEDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				CJDEDJOKGLP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (JMLGOAAJGFP != null)
		{
			num ^= LNCOPPOEFLL.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (EBGLDDCCFBC.Length != 0)
		{
			num ^= EBGLDDCCFBC.GetHashCode();
		}
		if (BHMNLFMPAIH)
		{
			num ^= BHMNLFMPAIH.GetHashCode();
		}
		if (CHOGLLNJEDP != 0)
		{
			num ^= CHOGLLNJEDP.GetHashCode();
		}
		if (CJDEDJOKGLP.Length != 0)
		{
			num ^= CJDEDJOKGLP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HNIMGGOKOGD Clone()
	{
		return new HNIMGGOKOGD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HNIMGGOKOGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (!object.Equals(LNCOPPOEFLL, FAGMGGJEEDO.LNCOPPOEFLL))
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (EBGLDDCCFBC != FAGMGGJEEDO.EBGLDDCCFBC)
		{
			return false;
		}
		if (BHMNLFMPAIH != FAGMGGJEEDO.BHMNLFMPAIH)
		{
			return false;
		}
		if (CHOGLLNJEDP != FAGMGGJEEDO.CHOGLLNJEDP)
		{
			return false;
		}
		if (CJDEDJOKGLP != FAGMGGJEEDO.CJDEDJOKGLP)
		{
			return false;
		}
		return true;
	}
}
