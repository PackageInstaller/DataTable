using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NIBDDEKOMCL : FNJFJGIKAEC, IMessage<NIBDDEKOMCL>, IMessage, IEquatable<NIBDDEKOMCL>, IDeepCloneable<NIBDDEKOMCL>
{
	private static readonly MessageParser<NIBDDEKOMCL> MMNJJHHIGGP = new MessageParser<NIBDDEKOMCL>(() => new NIBDDEKOMCL());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int EHJLGLJHIFM = 2;

	private string ENCHIEIIEPG = "";

	public const int GGNLJNOAJHM = 3;

	private uint FLEBHHMENGD;

	public const int BHLNMFKBBMC = 4;

	private uint FMMCEOLHMMG;

	public const int GIALCNACFLH = 5;

	private JPKBLHJDOAI ICOEKDCJFNP;

	public const int EGGNNGLLNKO = 6;

	private JPKBLHJDOAI GKLAGCOLDBI;

	public const int EGONGNIBEAP = 7;

	private uint KNNMEDDAOIA;

	public const int HCNIPLICBHG = 8;

	private string HJKCIMLAGOH = "";

	public const int PMLFBHCIGCP = 9;

	private uint JHIJJAHMBNM;

	[DebuggerNonUserCode]
	public static MessageParser<NIBDDEKOMCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityEscortExchangeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public string CJHHMFPOHGD
	{
		get
		{
			return ENCHIEIIEPG;
		}
		set
		{
			ENCHIEIIEPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NHMIEMBEEGD
	{
		get
		{
			return FLEBHHMENGD;
		}
		set
		{
			FLEBHHMENGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICGIOOANFAI
	{
		get
		{
			return FMMCEOLHMMG;
		}
		set
		{
			FMMCEOLHMMG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GEHCLAAIFKG
	{
		get
		{
			return ICOEKDCJFNP;
		}
		set
		{
			ICOEKDCJFNP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PGEPOOFDICJ
	{
		get
		{
			return GKLAGCOLDBI;
		}
		set
		{
			GKLAGCOLDBI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CJJGGIFMFAL
	{
		get
		{
			return KNNMEDDAOIA;
		}
		set
		{
			KNNMEDDAOIA = value;
		}
	}

	[DebuggerNonUserCode]
	public string EPGJCFBAEOD
	{
		get
		{
			return HJKCIMLAGOH;
		}
		set
		{
			HJKCIMLAGOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MANKKAENDCP
	{
		get
		{
			return JHIJJAHMBNM;
		}
		set
		{
			JHIJJAHMBNM = value;
		}
	}

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public string EAJAOJPAMGL => CJHHMFPOHGD;

	public uint PJCHDPNHGFL => NHMIEMBEEGD;

	public uint JGDEGJMFHEP => ICGIOOANFAI;

	public JPKBLHJDOAI KADMJBFIAAG => GEHCLAAIFKG;

	public JPKBLHJDOAI CGNFHMLHNPA => PGEPOOFDICJ;

	public uint OIGGDPAADEG => CJJGGIFMFAL;

	public string MIAKJHGBGJA => EPGJCFBAEOD;

	public uint FIPMIFJAMLE => MANKKAENDCP;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (CJHHMFPOHGD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CJHHMFPOHGD);
		}
		if (NHMIEMBEEGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHMIEMBEEGD);
		}
		if (ICGIOOANFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICGIOOANFAI);
		}
		if (ICOEKDCJFNP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GEHCLAAIFKG);
		}
		if (GKLAGCOLDBI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGEPOOFDICJ);
		}
		if (CJJGGIFMFAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CJJGGIFMFAL);
		}
		if (EPGJCFBAEOD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EPGJCFBAEOD);
		}
		if (MANKKAENDCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MANKKAENDCP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(NIBDDEKOMCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (CJHHMFPOHGD != FAGMGGJEEDO.CJHHMFPOHGD)
		{
			return false;
		}
		if (NHMIEMBEEGD != FAGMGGJEEDO.NHMIEMBEEGD)
		{
			return false;
		}
		if (ICGIOOANFAI != FAGMGGJEEDO.ICGIOOANFAI)
		{
			return false;
		}
		if (!object.Equals(GEHCLAAIFKG, FAGMGGJEEDO.GEHCLAAIFKG))
		{
			return false;
		}
		if (!object.Equals(PGEPOOFDICJ, FAGMGGJEEDO.PGEPOOFDICJ))
		{
			return false;
		}
		if (CJJGGIFMFAL != FAGMGGJEEDO.CJJGGIFMFAL)
		{
			return false;
		}
		if (EPGJCFBAEOD != FAGMGGJEEDO.EPGJCFBAEOD)
		{
			return false;
		}
		if (MANKKAENDCP != FAGMGGJEEDO.MANKKAENDCP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NIBDDEKOMCL()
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				CJHHMFPOHGD = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				NHMIEMBEEGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ICGIOOANFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (ICOEKDCJFNP == null)
				{
					ICOEKDCJFNP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ICOEKDCJFNP);
				break;
			case 50u:
				if (GKLAGCOLDBI == null)
				{
					GKLAGCOLDBI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GKLAGCOLDBI);
				break;
			case 56u:
				CJJGGIFMFAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				EPGJCFBAEOD = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				MANKKAENDCP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIBDDEKOMCL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NIBDDEKOMCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.CJHHMFPOHGD.Length != 0)
		{
			CJHHMFPOHGD = FAGMGGJEEDO.CJHHMFPOHGD;
		}
		if (FAGMGGJEEDO.NHMIEMBEEGD != 0)
		{
			NHMIEMBEEGD = FAGMGGJEEDO.NHMIEMBEEGD;
		}
		if (FAGMGGJEEDO.ICGIOOANFAI != 0)
		{
			ICGIOOANFAI = FAGMGGJEEDO.ICGIOOANFAI;
		}
		if (FAGMGGJEEDO.ICOEKDCJFNP != null)
		{
			if (ICOEKDCJFNP == null)
			{
				ICOEKDCJFNP = new JPKBLHJDOAI();
			}
			GEHCLAAIFKG.MergeFrom(FAGMGGJEEDO.GEHCLAAIFKG);
		}
		if (FAGMGGJEEDO.GKLAGCOLDBI != null)
		{
			if (GKLAGCOLDBI == null)
			{
				GKLAGCOLDBI = new JPKBLHJDOAI();
			}
			PGEPOOFDICJ.MergeFrom(FAGMGGJEEDO.PGEPOOFDICJ);
		}
		if (FAGMGGJEEDO.CJJGGIFMFAL != 0)
		{
			CJJGGIFMFAL = FAGMGGJEEDO.CJJGGIFMFAL;
		}
		if (FAGMGGJEEDO.EPGJCFBAEOD.Length != 0)
		{
			EPGJCFBAEOD = FAGMGGJEEDO.EPGJCFBAEOD;
		}
		if (FAGMGGJEEDO.MANKKAENDCP != 0)
		{
			MANKKAENDCP = FAGMGGJEEDO.MANKKAENDCP;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (CJHHMFPOHGD.Length != 0)
		{
			num ^= CJHHMFPOHGD.GetHashCode();
		}
		if (NHMIEMBEEGD != 0)
		{
			num ^= NHMIEMBEEGD.GetHashCode();
		}
		if (ICGIOOANFAI != 0)
		{
			num ^= ICGIOOANFAI.GetHashCode();
		}
		if (ICOEKDCJFNP != null)
		{
			num ^= GEHCLAAIFKG.GetHashCode();
		}
		if (GKLAGCOLDBI != null)
		{
			num ^= PGEPOOFDICJ.GetHashCode();
		}
		if (CJJGGIFMFAL != 0)
		{
			num ^= CJJGGIFMFAL.GetHashCode();
		}
		if (EPGJCFBAEOD.Length != 0)
		{
			num ^= EPGJCFBAEOD.GetHashCode();
		}
		if (MANKKAENDCP != 0)
		{
			num ^= MANKKAENDCP.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public NIBDDEKOMCL Clone()
	{
		return new NIBDDEKOMCL(this);
	}

	[DebuggerNonUserCode]
	public NIBDDEKOMCL(NIBDDEKOMCL FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		ENCHIEIIEPG = FAGMGGJEEDO.ENCHIEIIEPG;
		FLEBHHMENGD = FAGMGGJEEDO.FLEBHHMENGD;
		FMMCEOLHMMG = FAGMGGJEEDO.FMMCEOLHMMG;
		GEHCLAAIFKG = ((FAGMGGJEEDO.ICOEKDCJFNP != null) ? FAGMGGJEEDO.GEHCLAAIFKG.Clone() : null);
		PGEPOOFDICJ = ((FAGMGGJEEDO.GKLAGCOLDBI != null) ? FAGMGGJEEDO.PGEPOOFDICJ.Clone() : null);
		KNNMEDDAOIA = FAGMGGJEEDO.KNNMEDDAOIA;
		HJKCIMLAGOH = FAGMGGJEEDO.HJKCIMLAGOH;
		JHIJJAHMBNM = FAGMGGJEEDO.JHIJJAHMBNM;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (CJHHMFPOHGD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CJHHMFPOHGD);
		}
		if (NHMIEMBEEGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NHMIEMBEEGD);
		}
		if (ICGIOOANFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ICGIOOANFAI);
		}
		if (ICOEKDCJFNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GEHCLAAIFKG);
		}
		if (GKLAGCOLDBI != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(PGEPOOFDICJ);
		}
		if (CJJGGIFMFAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CJJGGIFMFAL);
		}
		if (EPGJCFBAEOD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(EPGJCFBAEOD);
		}
		if (MANKKAENDCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(MANKKAENDCP);
		}
	}
}
