using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HJMOHGOFPAN : FNJFJGIKAEC, IMessage<HJMOHGOFPAN>, IMessage, IEquatable<HJMOHGOFPAN>, IDeepCloneable<HJMOHGOFPAN>
{
	private static readonly MessageParser<HJMOHGOFPAN> MMNJJHHIGGP = new MessageParser<HJMOHGOFPAN>(() => new HJMOHGOFPAN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JGAAGBPAMHF = 2;

	private static readonly FieldCodec<uint> GELBBAJEODG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GPNAKIKKBHL = new RepeatedField<uint>();

	public const int NPHONDAGHKB = 3;

	private string EANKGHIEACL = "";

	public const int DDDIBKOKHKK = 4;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int EBMPJOOGILL = 5;

	private string AOKAEEBDLAA = "";

	public const int AMGIHAODEHF = 6;

	private bool DHAHKNFCNPM;

	[DebuggerNonUserCode]
	public static MessageParser<HJMOHGOFPAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DDuoStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> AEFNAMAFHHI => GPNAKIKKBHL;

	[DebuggerNonUserCode]
	public string MPKPAJAINJG
	{
		get
		{
			return EANKGHIEACL;
		}
		set
		{
			EANKGHIEACL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public string IOLKFCPJKBE
	{
		get
		{
			return AOKAEEBDLAA;
		}
		set
		{
			AOKAEEBDLAA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool AOJILNDFOAJ
	{
		get
		{
			return DHAHKNFCNPM;
		}
		set
		{
			DHAHKNFCNPM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> DJKANHEFDDG => AEFNAMAFHHI;

	public string AHCFNPDFKIC => MPKPAJAINJG;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public string AOADCNPBNJH => IOLKFCPJKBE;

	public bool OIELIJDHPAP => AOJILNDFOAJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJMOHGOFPAN);
	}

	[DebuggerNonUserCode]
	public HJMOHGOFPAN(HJMOHGOFPAN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GPNAKIKKBHL = FAGMGGJEEDO.GPNAKIKKBHL.Clone();
		EANKGHIEACL = FAGMGGJEEDO.EANKGHIEACL;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		AOKAEEBDLAA = FAGMGGJEEDO.AOKAEEBDLAA;
		DHAHKNFCNPM = FAGMGGJEEDO.DHAHKNFCNPM;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HJMOHGOFPAN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HJMOHGOFPAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		GPNAKIKKBHL.Add(FAGMGGJEEDO.GPNAKIKKBHL);
		if (FAGMGGJEEDO.MPKPAJAINJG.Length != 0)
		{
			MPKPAJAINJG = FAGMGGJEEDO.MPKPAJAINJG;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.IOLKFCPJKBE.Length != 0)
		{
			IOLKFCPJKBE = FAGMGGJEEDO.IOLKFCPJKBE;
		}
		if (FAGMGGJEEDO.AOJILNDFOAJ)
		{
			AOJILNDFOAJ = FAGMGGJEEDO.AOJILNDFOAJ;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= GPNAKIKKBHL.GetHashCode();
		if (MPKPAJAINJG.Length != 0)
		{
			num ^= MPKPAJAINJG.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (IOLKFCPJKBE.Length != 0)
		{
			num ^= IOLKFCPJKBE.GetHashCode();
		}
		if (AOJILNDFOAJ)
		{
			num ^= AOJILNDFOAJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HJMOHGOFPAN Clone()
	{
		return new HJMOHGOFPAN(this);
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
			case 18u:
				GPNAKIKKBHL.AddEntriesFrom(NJLELAOLJLP, GELBBAJEODG);
				break;
			case 26u:
				MPKPAJAINJG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 42u:
				IOLKFCPJKBE = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				AOJILNDFOAJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += GPNAKIKKBHL.CalculateSize(GELBBAJEODG);
		if (MPKPAJAINJG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MPKPAJAINJG);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (IOLKFCPJKBE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IOLKFCPJKBE);
		}
		if (AOJILNDFOAJ)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(HJMOHGOFPAN FAGMGGJEEDO)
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
		if (!GPNAKIKKBHL.Equals(FAGMGGJEEDO.GPNAKIKKBHL))
		{
			return false;
		}
		if (MPKPAJAINJG != FAGMGGJEEDO.MPKPAJAINJG)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (IOLKFCPJKBE != FAGMGGJEEDO.IOLKFCPJKBE)
		{
			return false;
		}
		if (AOJILNDFOAJ != FAGMGGJEEDO.AOJILNDFOAJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		GPNAKIKKBHL.WriteTo(PIDKCNDGKEF, GELBBAJEODG);
		if (MPKPAJAINJG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MPKPAJAINJG);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (IOLKFCPJKBE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IOLKFCPJKBE);
		}
		if (AOJILNDFOAJ)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(AOJILNDFOAJ);
		}
	}
}
