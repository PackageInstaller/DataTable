using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EPINOCJFEKN : FNJFJGIKAEC, IMessage<EPINOCJFEKN>, IMessage, IEquatable<EPINOCJFEKN>, IDeepCloneable<EPINOCJFEKN>
{
	private static readonly MessageParser<EPINOCJFEKN> MMNJJHHIGGP = new MessageParser<EPINOCJFEKN>(() => new EPINOCJFEKN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IPAMNNKGIHJ = 2;

	private JPKBLHJDOAI AMKJFACAGPA;

	public const int DMNFHJKCEGF = 3;

	private string HMAFNJHKACN = "";

	public const int IIKDCPLJFHG = 4;

	private JPKBLHJDOAI ILBHMMKKOAE;

	public const int OOJJHLHHNMO = 5;

	private string NMIIIDMADMB = "";

	public const int FPPCBMJLJJA = 6;

	private JPKBLHJDOAI AFOMHMPKLAI;

	[DebuggerNonUserCode]
	public static MessageParser<EPINOCJFEKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ReadmeTagReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GNJJIDLEOAK
	{
		get
		{
			return AMKJFACAGPA;
		}
		set
		{
			AMKJFACAGPA = value;
		}
	}

	[DebuggerNonUserCode]
	public string KHKMFCGNLPP
	{
		get
		{
			return HMAFNJHKACN;
		}
		set
		{
			HMAFNJHKACN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JOMCOELLJGI
	{
		get
		{
			return ILBHMMKKOAE;
		}
		set
		{
			ILBHMMKKOAE = value;
		}
	}

	[DebuggerNonUserCode]
	public string JDGLIAPOMFJ
	{
		get
		{
			return NMIIIDMADMB;
		}
		set
		{
			NMIIIDMADMB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HNCDHPOINGP
	{
		get
		{
			return AFOMHMPKLAI;
		}
		set
		{
			AFOMHMPKLAI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI BDIIAODMIIM => GNJJIDLEOAK;

	public string CLMEOFDNOGP => KHKMFCGNLPP;

	public JPKBLHJDOAI HJDPILCKJMM => JOMCOELLJGI;

	public string KLPAOLKJFGB => JDGLIAPOMFJ;

	public JPKBLHJDOAI KGHMBGGOELI => HNCDHPOINGP;

	[DebuggerNonUserCode]
	public EPINOCJFEKN Clone()
	{
		return new EPINOCJFEKN(this);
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
				if (AMKJFACAGPA == null)
				{
					AMKJFACAGPA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AMKJFACAGPA);
				break;
			case 26u:
				KHKMFCGNLPP = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (ILBHMMKKOAE == null)
				{
					ILBHMMKKOAE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ILBHMMKKOAE);
				break;
			case 42u:
				JDGLIAPOMFJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (AFOMHMPKLAI == null)
				{
					AFOMHMPKLAI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(AFOMHMPKLAI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPINOCJFEKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.AMKJFACAGPA != null)
		{
			if (AMKJFACAGPA == null)
			{
				AMKJFACAGPA = new JPKBLHJDOAI();
			}
			GNJJIDLEOAK.MergeFrom(FAGMGGJEEDO.GNJJIDLEOAK);
		}
		if (FAGMGGJEEDO.KHKMFCGNLPP.Length != 0)
		{
			KHKMFCGNLPP = FAGMGGJEEDO.KHKMFCGNLPP;
		}
		if (FAGMGGJEEDO.ILBHMMKKOAE != null)
		{
			if (ILBHMMKKOAE == null)
			{
				ILBHMMKKOAE = new JPKBLHJDOAI();
			}
			JOMCOELLJGI.MergeFrom(FAGMGGJEEDO.JOMCOELLJGI);
		}
		if (FAGMGGJEEDO.JDGLIAPOMFJ.Length != 0)
		{
			JDGLIAPOMFJ = FAGMGGJEEDO.JDGLIAPOMFJ;
		}
		if (FAGMGGJEEDO.AFOMHMPKLAI != null)
		{
			if (AFOMHMPKLAI == null)
			{
				AFOMHMPKLAI = new JPKBLHJDOAI();
			}
			HNCDHPOINGP.MergeFrom(FAGMGGJEEDO.HNCDHPOINGP);
		}
	}

	[DebuggerNonUserCode]
	public EPINOCJFEKN(EPINOCJFEKN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GNJJIDLEOAK = ((FAGMGGJEEDO.AMKJFACAGPA != null) ? FAGMGGJEEDO.GNJJIDLEOAK.Clone() : null);
		HMAFNJHKACN = FAGMGGJEEDO.HMAFNJHKACN;
		JOMCOELLJGI = ((FAGMGGJEEDO.ILBHMMKKOAE != null) ? FAGMGGJEEDO.JOMCOELLJGI.Clone() : null);
		NMIIIDMADMB = FAGMGGJEEDO.NMIIIDMADMB;
		HNCDHPOINGP = ((FAGMGGJEEDO.AFOMHMPKLAI != null) ? FAGMGGJEEDO.HNCDHPOINGP.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(EPINOCJFEKN FAGMGGJEEDO)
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
		if (!object.Equals(GNJJIDLEOAK, FAGMGGJEEDO.GNJJIDLEOAK))
		{
			return false;
		}
		if (KHKMFCGNLPP != FAGMGGJEEDO.KHKMFCGNLPP)
		{
			return false;
		}
		if (!object.Equals(JOMCOELLJGI, FAGMGGJEEDO.JOMCOELLJGI))
		{
			return false;
		}
		if (JDGLIAPOMFJ != FAGMGGJEEDO.JDGLIAPOMFJ)
		{
			return false;
		}
		if (!object.Equals(HNCDHPOINGP, FAGMGGJEEDO.HNCDHPOINGP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPINOCJFEKN);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (AMKJFACAGPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNJJIDLEOAK);
		}
		if (KHKMFCGNLPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KHKMFCGNLPP);
		}
		if (ILBHMMKKOAE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JOMCOELLJGI);
		}
		if (JDGLIAPOMFJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JDGLIAPOMFJ);
		}
		if (AFOMHMPKLAI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HNCDHPOINGP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EPINOCJFEKN()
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
		if (AMKJFACAGPA != null)
		{
			num ^= GNJJIDLEOAK.GetHashCode();
		}
		if (KHKMFCGNLPP.Length != 0)
		{
			num ^= KHKMFCGNLPP.GetHashCode();
		}
		if (ILBHMMKKOAE != null)
		{
			num ^= JOMCOELLJGI.GetHashCode();
		}
		if (JDGLIAPOMFJ.Length != 0)
		{
			num ^= JDGLIAPOMFJ.GetHashCode();
		}
		if (AFOMHMPKLAI != null)
		{
			num ^= HNCDHPOINGP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (AMKJFACAGPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GNJJIDLEOAK);
		}
		if (KHKMFCGNLPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KHKMFCGNLPP);
		}
		if (ILBHMMKKOAE != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JOMCOELLJGI);
		}
		if (JDGLIAPOMFJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JDGLIAPOMFJ);
		}
		if (AFOMHMPKLAI != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HNCDHPOINGP);
		}
	}
}
