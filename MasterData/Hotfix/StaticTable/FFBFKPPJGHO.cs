using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FFBFKPPJGHO : FNJFJGIKAEC, IMessage<FFBFKPPJGHO>, IMessage, IEquatable<FFBFKPPJGHO>, IDeepCloneable<FFBFKPPJGHO>, OCKHJIPBLAO
{
	private static readonly MessageParser<FFBFKPPJGHO> MMNJJHHIGGP = new MessageParser<FFBFKPPJGHO>(() => new FFBFKPPJGHO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int LAJALFJENKH = 3;

	private int PIHDDFKBLJN;

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int PMCFAKPFBLO = 5;

	private string KAHJPDECKEL = "";

	public const int MKFFPKMIOEP = 6;

	private string LHNDAINMHID = "";

	public const int CNAJCDDLLAF = 7;

	private string CAOODJGINFF = "";

	public const int PBCPCFBPNEF = 8;

	private string IBDOKNJNJOB = "";

	public const int ELLHOKNKLPD = 9;

	private string BELDFELPDGA = "";

	[DebuggerNonUserCode]
	public static MessageParser<FFBFKPPJGHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AffectionGiftReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BDMPMGPJDOH
	{
		get
		{
			return KAHJPDECKEL;
		}
		set
		{
			KAHJPDECKEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KLACEJFIDKJ
	{
		get
		{
			return LHNDAINMHID;
		}
		set
		{
			LHNDAINMHID = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BMPFJIJFBGF
	{
		get
		{
			return CAOODJGINFF;
		}
		set
		{
			CAOODJGINFF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DHEKMBIPJBF
	{
		get
		{
			return IBDOKNJNJOB;
		}
		set
		{
			IBDOKNJNJOB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AIPFHMGANCH
	{
		get
		{
			return BELDFELPDGA;
		}
		set
		{
			BELDFELPDGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public int LLHOLOLDGHL => IILPPJKCLIO;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string HPIFBBHAPHL => BDMPMGPJDOH;

	public string GPGIOLMKBHN => KLACEJFIDKJ;

	public string ONCGMFIJCOM => BMPFJIJFBGF;

	public string ADOODIKGBHL => DHEKMBIPJBF;

	public string AJBHOACAMNG => AIPFHMGANCH;

	[DebuggerNonUserCode]
	public FFBFKPPJGHO(FFBFKPPJGHO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		KAHJPDECKEL = FAGMGGJEEDO.KAHJPDECKEL;
		LHNDAINMHID = FAGMGGJEEDO.LHNDAINMHID;
		CAOODJGINFF = FAGMGGJEEDO.CAOODJGINFF;
		IBDOKNJNJOB = FAGMGGJEEDO.IBDOKNJNJOB;
		BELDFELPDGA = FAGMGGJEEDO.BELDFELPDGA;
	}

	[DebuggerNonUserCode]
	public FFBFKPPJGHO()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFBFKPPJGHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.BDMPMGPJDOH.Length != 0)
			{
				BDMPMGPJDOH = FAGMGGJEEDO.BDMPMGPJDOH;
			}
			if (FAGMGGJEEDO.KLACEJFIDKJ.Length != 0)
			{
				KLACEJFIDKJ = FAGMGGJEEDO.KLACEJFIDKJ;
			}
			if (FAGMGGJEEDO.BMPFJIJFBGF.Length != 0)
			{
				BMPFJIJFBGF = FAGMGGJEEDO.BMPFJIJFBGF;
			}
			if (FAGMGGJEEDO.DHEKMBIPJBF.Length != 0)
			{
				DHEKMBIPJBF = FAGMGGJEEDO.DHEKMBIPJBF;
			}
			if (FAGMGGJEEDO.AIPFHMGANCH.Length != 0)
			{
				AIPFHMGANCH = FAGMGGJEEDO.AIPFHMGANCH;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(IILPPJKCLIO);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (BDMPMGPJDOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BDMPMGPJDOH);
		}
		if (KLACEJFIDKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KLACEJFIDKJ);
		}
		if (BMPFJIJFBGF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BMPFJIJFBGF);
		}
		if (DHEKMBIPJBF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(DHEKMBIPJBF);
		}
		if (AIPFHMGANCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(AIPFHMGANCH);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FFBFKPPJGHO FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (BDMPMGPJDOH != FAGMGGJEEDO.BDMPMGPJDOH)
		{
			return false;
		}
		if (KLACEJFIDKJ != FAGMGGJEEDO.KLACEJFIDKJ)
		{
			return false;
		}
		if (BMPFJIJFBGF != FAGMGGJEEDO.BMPFJIJFBGF)
		{
			return false;
		}
		if (DHEKMBIPJBF != FAGMGGJEEDO.DHEKMBIPJBF)
		{
			return false;
		}
		if (AIPFHMGANCH != FAGMGGJEEDO.AIPFHMGANCH)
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
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				IILPPJKCLIO = NJLELAOLJLP.ReadInt32();
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BDMPMGPJDOH = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				KLACEJFIDKJ = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				BMPFJIJFBGF = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				DHEKMBIPJBF = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				AIPFHMGANCH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FFBFKPPJGHO Clone()
	{
		return new FFBFKPPJGHO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (BDMPMGPJDOH.Length != 0)
		{
			num ^= BDMPMGPJDOH.GetHashCode();
		}
		if (KLACEJFIDKJ.Length != 0)
		{
			num ^= KLACEJFIDKJ.GetHashCode();
		}
		if (BMPFJIJFBGF.Length != 0)
		{
			num ^= BMPFJIJFBGF.GetHashCode();
		}
		if (DHEKMBIPJBF.Length != 0)
		{
			num ^= DHEKMBIPJBF.GetHashCode();
		}
		if (AIPFHMGANCH.Length != 0)
		{
			num ^= AIPFHMGANCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IILPPJKCLIO);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (BDMPMGPJDOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BDMPMGPJDOH);
		}
		if (KLACEJFIDKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KLACEJFIDKJ);
		}
		if (BMPFJIJFBGF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPFJIJFBGF);
		}
		if (DHEKMBIPJBF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DHEKMBIPJBF);
		}
		if (AIPFHMGANCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AIPFHMGANCH);
		}
		return num;
	}

	public void Init()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFBFKPPJGHO);
	}
}
