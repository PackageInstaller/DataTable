using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CEOHFCPIPCK : FNJFJGIKAEC, IMessage<CEOHFCPIPCK>, IMessage, IEquatable<CEOHFCPIPCK>, IDeepCloneable<CEOHFCPIPCK>
{
	private static readonly MessageParser<CEOHFCPIPCK> MMNJJHHIGGP = new MessageParser<CEOHFCPIPCK>(() => new CEOHFCPIPCK());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int ACGNEHJCJPF = 2;

	private string JMLGOAAJGFP = "";

	public const int EEGMOAAGOMA = 3;

	private string EKLHBHHEEEM = "";

	public const int IJPJPAMDJNE = 4;

	private string BCKPJAIENMK = "";

	public const int CMMFHHFLDFE = 5;

	private static readonly FieldCodec<uint> ALGLIEJILPJ = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IOCGOBLDNOB = new RepeatedField<uint>();

	public const int NBMJODPBDDD = 6;

	private string LCMLHKNHMNM = "";

	[DebuggerNonUserCode]
	public static MessageParser<CEOHFCPIPCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponModTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LNCOPPOEFLL
	{
		get
		{
			return JMLGOAAJGFP;
		}
		set
		{
			JMLGOAAJGFP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DCPIPPLDOFG
	{
		get
		{
			return EKLHBHHEEEM;
		}
		set
		{
			EKLHBHHEEEM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AGOJPOMBPDK
	{
		get
		{
			return BCKPJAIENMK;
		}
		set
		{
			BCKPJAIENMK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MFCPLPCDJOK => IOCGOBLDNOB;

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

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public string NALBOGJHKLA => LNCOPPOEFLL;

	public string HMAMJFBDMBD => DCPIPPLDOFG;

	public string CFMHCDOJPNJ => AGOJPOMBPDK;

	public RepeatedField<uint> JPMFEGCIKGD => MFCPLPCDJOK;

	public string CEPCCAJHOAK => EBGLDDCCFBC;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (LNCOPPOEFLL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LNCOPPOEFLL);
		}
		if (DCPIPPLDOFG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCPIPPLDOFG);
		}
		if (AGOJPOMBPDK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AGOJPOMBPDK);
		}
		num += IOCGOBLDNOB.CalculateSize(ALGLIEJILPJ);
		if (EBGLDDCCFBC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EBGLDDCCFBC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (LNCOPPOEFLL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LNCOPPOEFLL);
		}
		if (DCPIPPLDOFG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DCPIPPLDOFG);
		}
		if (AGOJPOMBPDK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AGOJPOMBPDK);
		}
		IOCGOBLDNOB.WriteTo(PIDKCNDGKEF, ALGLIEJILPJ);
		if (EBGLDDCCFBC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(EBGLDDCCFBC);
		}
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public CEOHFCPIPCK()
	{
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
				LNCOPPOEFLL = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				DCPIPPLDOFG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				AGOJPOMBPDK = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				IOCGOBLDNOB.AddEntriesFrom(NJLELAOLJLP, ALGLIEJILPJ);
				break;
			case 50u:
				EBGLDDCCFBC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CEOHFCPIPCK FAGMGGJEEDO)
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
		if (LNCOPPOEFLL != FAGMGGJEEDO.LNCOPPOEFLL)
		{
			return false;
		}
		if (DCPIPPLDOFG != FAGMGGJEEDO.DCPIPPLDOFG)
		{
			return false;
		}
		if (AGOJPOMBPDK != FAGMGGJEEDO.AGOJPOMBPDK)
		{
			return false;
		}
		if (!IOCGOBLDNOB.Equals(FAGMGGJEEDO.IOCGOBLDNOB))
		{
			return false;
		}
		if (EBGLDDCCFBC != FAGMGGJEEDO.EBGLDDCCFBC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CEOHFCPIPCK(CEOHFCPIPCK FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		JMLGOAAJGFP = FAGMGGJEEDO.JMLGOAAJGFP;
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM;
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK;
		IOCGOBLDNOB = FAGMGGJEEDO.IOCGOBLDNOB.Clone();
		LCMLHKNHMNM = FAGMGGJEEDO.LCMLHKNHMNM;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CEOHFCPIPCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.LNCOPPOEFLL.Length != 0)
			{
				LNCOPPOEFLL = FAGMGGJEEDO.LNCOPPOEFLL;
			}
			if (FAGMGGJEEDO.DCPIPPLDOFG.Length != 0)
			{
				DCPIPPLDOFG = FAGMGGJEEDO.DCPIPPLDOFG;
			}
			if (FAGMGGJEEDO.AGOJPOMBPDK.Length != 0)
			{
				AGOJPOMBPDK = FAGMGGJEEDO.AGOJPOMBPDK;
			}
			IOCGOBLDNOB.Add(FAGMGGJEEDO.IOCGOBLDNOB);
			if (FAGMGGJEEDO.EBGLDDCCFBC.Length != 0)
			{
				EBGLDDCCFBC = FAGMGGJEEDO.EBGLDDCCFBC;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CEOHFCPIPCK Clone()
	{
		return new CEOHFCPIPCK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (LNCOPPOEFLL.Length != 0)
		{
			num ^= LNCOPPOEFLL.GetHashCode();
		}
		if (DCPIPPLDOFG.Length != 0)
		{
			num ^= DCPIPPLDOFG.GetHashCode();
		}
		if (AGOJPOMBPDK.Length != 0)
		{
			num ^= AGOJPOMBPDK.GetHashCode();
		}
		num ^= IOCGOBLDNOB.GetHashCode();
		if (EBGLDDCCFBC.Length != 0)
		{
			num ^= EBGLDDCCFBC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEOHFCPIPCK);
	}
}
