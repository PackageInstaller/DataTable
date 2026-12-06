using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLJBBOPMNNL : FNJFJGIKAEC, IMessage<PLJBBOPMNNL>, IMessage, IEquatable<PLJBBOPMNNL>, IDeepCloneable<PLJBBOPMNNL>
{
	private static readonly MessageParser<PLJBBOPMNNL> MMNJJHHIGGP = new MessageParser<PLJBBOPMNNL>(() => new PLJBBOPMNNL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int KLBFKECKCCK = 3;

	private string BHHNKEDENCO = "";

	public const int LNDNKPEGLBP = 4;

	private string LDLJPPEGHJO = "";

	public const int KCLDJFJCJMC = 5;

	private string KPGIFJEFNGI = "";

	public const int PCMHIILABIG = 6;

	private string KOACPLKIILG = "";

	public const int JAOCFMEFLNO = 7;

	private string EFIKBFEKJCP = "";

	public const int HIBEENDBHIM = 8;

	private static readonly FieldCodec<uint> MJHOLIAMNFC = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> JGFOOEHODMN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PLJBBOPMNNL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageWeatherReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NBNFLKDCOCH
	{
		get
		{
			return BHHNKEDENCO;
		}
		set
		{
			BHHNKEDENCO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string POCDOGDOJGI
	{
		get
		{
			return LDLJPPEGHJO;
		}
		set
		{
			LDLJPPEGHJO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GDMLDHJFBEB
	{
		get
		{
			return KPGIFJEFNGI;
		}
		set
		{
			KPGIFJEFNGI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IGDDGNJNIFD
	{
		get
		{
			return KOACPLKIILG;
		}
		set
		{
			KOACPLKIILG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NDLECBCLBDP
	{
		get
		{
			return EFIKBFEKJCP;
		}
		set
		{
			EFIKBFEKJCP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JLPFGMJLCJN => JGFOOEHODMN;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string CIGODKCHHJP => NBNFLKDCOCH;

	public string LOKLNIFDLHI => POCDOGDOJGI;

	public string BJBFOAALKBD => GDMLDHJFBEB;

	public string ANAHLCEPAKE => IGDDGNJNIFD;

	public string FFBMLOKOEDL => NDLECBCLBDP;

	public RepeatedField<uint> LEDPFFCHBGP => JLPFGMJLCJN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLJBBOPMNNL);
	}

	[DebuggerNonUserCode]
	public PLJBBOPMNNL Clone()
	{
		return new PLJBBOPMNNL(this);
	}

	[DebuggerNonUserCode]
	public PLJBBOPMNNL()
	{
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
		if (NBNFLKDCOCH.Length != 0)
		{
			num ^= NBNFLKDCOCH.GetHashCode();
		}
		if (POCDOGDOJGI.Length != 0)
		{
			num ^= POCDOGDOJGI.GetHashCode();
		}
		if (GDMLDHJFBEB.Length != 0)
		{
			num ^= GDMLDHJFBEB.GetHashCode();
		}
		if (IGDDGNJNIFD.Length != 0)
		{
			num ^= IGDDGNJNIFD.GetHashCode();
		}
		if (NDLECBCLBDP.Length != 0)
		{
			num ^= NDLECBCLBDP.GetHashCode();
		}
		return num ^ JGFOOEHODMN.GetHashCode();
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
		if (NBNFLKDCOCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NBNFLKDCOCH);
		}
		if (POCDOGDOJGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(POCDOGDOJGI);
		}
		if (GDMLDHJFBEB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GDMLDHJFBEB);
		}
		if (IGDDGNJNIFD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IGDDGNJNIFD);
		}
		if (NDLECBCLBDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NDLECBCLBDP);
		}
		JGFOOEHODMN.WriteTo(PIDKCNDGKEF, MJHOLIAMNFC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLJBBOPMNNL FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.NBNFLKDCOCH.Length != 0)
			{
				NBNFLKDCOCH = FAGMGGJEEDO.NBNFLKDCOCH;
			}
			if (FAGMGGJEEDO.POCDOGDOJGI.Length != 0)
			{
				POCDOGDOJGI = FAGMGGJEEDO.POCDOGDOJGI;
			}
			if (FAGMGGJEEDO.GDMLDHJFBEB.Length != 0)
			{
				GDMLDHJFBEB = FAGMGGJEEDO.GDMLDHJFBEB;
			}
			if (FAGMGGJEEDO.IGDDGNJNIFD.Length != 0)
			{
				IGDDGNJNIFD = FAGMGGJEEDO.IGDDGNJNIFD;
			}
			if (FAGMGGJEEDO.NDLECBCLBDP.Length != 0)
			{
				NDLECBCLBDP = FAGMGGJEEDO.NDLECBCLBDP;
			}
			JGFOOEHODMN.Add(FAGMGGJEEDO.JGFOOEHODMN);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NBNFLKDCOCH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				POCDOGDOJGI = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GDMLDHJFBEB = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				IGDDGNJNIFD = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				NDLECBCLBDP = NJLELAOLJLP.ReadString();
				break;
			case 64u:
			case 66u:
				JGFOOEHODMN.AddEntriesFrom(NJLELAOLJLP, MJHOLIAMNFC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PLJBBOPMNNL FAGMGGJEEDO)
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
		if (NBNFLKDCOCH != FAGMGGJEEDO.NBNFLKDCOCH)
		{
			return false;
		}
		if (POCDOGDOJGI != FAGMGGJEEDO.POCDOGDOJGI)
		{
			return false;
		}
		if (GDMLDHJFBEB != FAGMGGJEEDO.GDMLDHJFBEB)
		{
			return false;
		}
		if (IGDDGNJNIFD != FAGMGGJEEDO.IGDDGNJNIFD)
		{
			return false;
		}
		if (NDLECBCLBDP != FAGMGGJEEDO.NDLECBCLBDP)
		{
			return false;
		}
		if (!JGFOOEHODMN.Equals(FAGMGGJEEDO.JGFOOEHODMN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PLJBBOPMNNL(PLJBBOPMNNL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		BHHNKEDENCO = FAGMGGJEEDO.BHHNKEDENCO;
		LDLJPPEGHJO = FAGMGGJEEDO.LDLJPPEGHJO;
		KPGIFJEFNGI = FAGMGGJEEDO.KPGIFJEFNGI;
		KOACPLKIILG = FAGMGGJEEDO.KOACPLKIILG;
		EFIKBFEKJCP = FAGMGGJEEDO.EFIKBFEKJCP;
		JGFOOEHODMN = FAGMGGJEEDO.JGFOOEHODMN.Clone();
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
		if (NBNFLKDCOCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBNFLKDCOCH);
		}
		if (POCDOGDOJGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(POCDOGDOJGI);
		}
		if (GDMLDHJFBEB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GDMLDHJFBEB);
		}
		if (IGDDGNJNIFD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IGDDGNJNIFD);
		}
		if (NDLECBCLBDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NDLECBCLBDP);
		}
		return num + JGFOOEHODMN.CalculateSize(MJHOLIAMNFC);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
