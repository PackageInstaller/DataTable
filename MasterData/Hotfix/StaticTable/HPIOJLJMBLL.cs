using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HPIOJLJMBLL : FNJFJGIKAEC, IMessage<HPIOJLJMBLL>, IMessage, IEquatable<HPIOJLJMBLL>, IDeepCloneable<HPIOJLJMBLL>
{
	private static readonly MessageParser<HPIOJLJMBLL> MMNJJHHIGGP = new MessageParser<HPIOJLJMBLL>(() => new HPIOJLJMBLL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PFEOLANIEIO = 2;

	private uint OLIPKAMPHLN;

	public const int KONLBBJILLL = 3;

	private uint NOFGHPGMGED;

	public const int LJMGOFOHJAO = 4;

	private JPKBLHJDOAI MDGLPPKFAFB;

	public const int FGHBIEJGPAL = 5;

	private JPKBLHJDOAI PNAEENDMOFE;

	public const int IIEGANDHCJD = 6;

	private JPKBLHJDOAI DIMFGAGPPMD;

	public const int KLCEJLFCPKN = 7;

	private string EJHCIGCKKHG = "";

	public const int OCCKDENGBFJ = 8;

	private string KNINCNNGGLL = "";

	public const int GHNLIAKHGBK = 9;

	private uint JHMOHIAAFDO;

	[DebuggerNonUserCode]
	public static MessageParser<HPIOJLJMBLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2ContentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ACKKEJFBADC
	{
		get
		{
			return OLIPKAMPHLN;
		}
		set
		{
			OLIPKAMPHLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMAPAFHFMIK
	{
		get
		{
			return NOFGHPGMGED;
		}
		set
		{
			NOFGHPGMGED = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LDDFOPIDMDE
	{
		get
		{
			return MDGLPPKFAFB;
		}
		set
		{
			MDGLPPKFAFB = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IEDPPDDCBBP
	{
		get
		{
			return DIMFGAGPPMD;
		}
		set
		{
			DIMFGAGPPMD = value;
		}
	}

	[DebuggerNonUserCode]
	public string LEMDDNIPBDM
	{
		get
		{
			return EJHCIGCKKHG;
		}
		set
		{
			EJHCIGCKKHG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BDMJIKFEPGI
	{
		get
		{
			return KNINCNNGGLL;
		}
		set
		{
			KNINCNNGGLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint ICANGPPIFMF
	{
		get
		{
			return JHMOHIAAFDO;
		}
		set
		{
			JHMOHIAAFDO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JFNDJMMLDHM => ACKKEJFBADC;

	public uint OBLCBPDOBOI => OMAPAFHFMIK;

	public JPKBLHJDOAI EAJCEDBIOPF => LDDFOPIDMDE;

	public JPKBLHJDOAI FCMKJABEDAA => NGKDJOAJPGD;

	public JPKBLHJDOAI GACIOBIDCLC => IEDPPDDCBBP;

	public string PLMHMFLBDJA => LEMDDNIPBDM;

	public string IDBCAKBKFMN => BDMJIKFEPGI;

	public uint FJMIGGHJDHN => ICANGPPIFMF;

	[DebuggerNonUserCode]
	public HPIOJLJMBLL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ACKKEJFBADC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACKKEJFBADC);
		}
		if (OMAPAFHFMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMAPAFHFMIK);
		}
		if (MDGLPPKFAFB != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LDDFOPIDMDE);
		}
		if (PNAEENDMOFE != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(NGKDJOAJPGD);
		}
		if (DIMFGAGPPMD != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(IEDPPDDCBBP);
		}
		if (LEMDDNIPBDM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(LEMDDNIPBDM);
		}
		if (BDMJIKFEPGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(BDMJIKFEPGI);
		}
		if (ICANGPPIFMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(ICANGPPIFMF);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPIOJLJMBLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ACKKEJFBADC != 0)
		{
			ACKKEJFBADC = FAGMGGJEEDO.ACKKEJFBADC;
		}
		if (FAGMGGJEEDO.OMAPAFHFMIK != 0)
		{
			OMAPAFHFMIK = FAGMGGJEEDO.OMAPAFHFMIK;
		}
		if (FAGMGGJEEDO.MDGLPPKFAFB != null)
		{
			if (MDGLPPKFAFB == null)
			{
				MDGLPPKFAFB = new JPKBLHJDOAI();
			}
			LDDFOPIDMDE.MergeFrom(FAGMGGJEEDO.LDDFOPIDMDE);
		}
		if (FAGMGGJEEDO.PNAEENDMOFE != null)
		{
			if (PNAEENDMOFE == null)
			{
				PNAEENDMOFE = new JPKBLHJDOAI();
			}
			NGKDJOAJPGD.MergeFrom(FAGMGGJEEDO.NGKDJOAJPGD);
		}
		if (FAGMGGJEEDO.DIMFGAGPPMD != null)
		{
			if (DIMFGAGPPMD == null)
			{
				DIMFGAGPPMD = new JPKBLHJDOAI();
			}
			IEDPPDDCBBP.MergeFrom(FAGMGGJEEDO.IEDPPDDCBBP);
		}
		if (FAGMGGJEEDO.LEMDDNIPBDM.Length != 0)
		{
			LEMDDNIPBDM = FAGMGGJEEDO.LEMDDNIPBDM;
		}
		if (FAGMGGJEEDO.BDMJIKFEPGI.Length != 0)
		{
			BDMJIKFEPGI = FAGMGGJEEDO.BDMJIKFEPGI;
		}
		if (FAGMGGJEEDO.ICANGPPIFMF != 0)
		{
			ICANGPPIFMF = FAGMGGJEEDO.ICANGPPIFMF;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPIOJLJMBLL);
	}

	[DebuggerNonUserCode]
	public HPIOJLJMBLL Clone()
	{
		return new HPIOJLJMBLL(this);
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
		if (ACKKEJFBADC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACKKEJFBADC);
		}
		if (OMAPAFHFMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMAPAFHFMIK);
		}
		if (MDGLPPKFAFB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LDDFOPIDMDE);
		}
		if (PNAEENDMOFE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGKDJOAJPGD);
		}
		if (DIMFGAGPPMD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IEDPPDDCBBP);
		}
		if (LEMDDNIPBDM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LEMDDNIPBDM);
		}
		if (BDMJIKFEPGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BDMJIKFEPGI);
		}
		if (ICANGPPIFMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICANGPPIFMF);
		}
		return num;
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
				ACKKEJFBADC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMAPAFHFMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (MDGLPPKFAFB == null)
				{
					MDGLPPKFAFB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MDGLPPKFAFB);
				break;
			case 42u:
				if (PNAEENDMOFE == null)
				{
					PNAEENDMOFE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PNAEENDMOFE);
				break;
			case 50u:
				if (DIMFGAGPPMD == null)
				{
					DIMFGAGPPMD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DIMFGAGPPMD);
				break;
			case 58u:
				LEMDDNIPBDM = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				BDMJIKFEPGI = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				ICANGPPIFMF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HPIOJLJMBLL FAGMGGJEEDO)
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
		if (ACKKEJFBADC != FAGMGGJEEDO.ACKKEJFBADC)
		{
			return false;
		}
		if (OMAPAFHFMIK != FAGMGGJEEDO.OMAPAFHFMIK)
		{
			return false;
		}
		if (!object.Equals(LDDFOPIDMDE, FAGMGGJEEDO.LDDFOPIDMDE))
		{
			return false;
		}
		if (!object.Equals(NGKDJOAJPGD, FAGMGGJEEDO.NGKDJOAJPGD))
		{
			return false;
		}
		if (!object.Equals(IEDPPDDCBBP, FAGMGGJEEDO.IEDPPDDCBBP))
		{
			return false;
		}
		if (LEMDDNIPBDM != FAGMGGJEEDO.LEMDDNIPBDM)
		{
			return false;
		}
		if (BDMJIKFEPGI != FAGMGGJEEDO.BDMJIKFEPGI)
		{
			return false;
		}
		if (ICANGPPIFMF != FAGMGGJEEDO.ICANGPPIFMF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HPIOJLJMBLL(HPIOJLJMBLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OLIPKAMPHLN = FAGMGGJEEDO.OLIPKAMPHLN;
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED;
		LDDFOPIDMDE = ((FAGMGGJEEDO.MDGLPPKFAFB != null) ? FAGMGGJEEDO.LDDFOPIDMDE.Clone() : null);
		NGKDJOAJPGD = ((FAGMGGJEEDO.PNAEENDMOFE != null) ? FAGMGGJEEDO.NGKDJOAJPGD.Clone() : null);
		IEDPPDDCBBP = ((FAGMGGJEEDO.DIMFGAGPPMD != null) ? FAGMGGJEEDO.IEDPPDDCBBP.Clone() : null);
		EJHCIGCKKHG = FAGMGGJEEDO.EJHCIGCKKHG;
		KNINCNNGGLL = FAGMGGJEEDO.KNINCNNGGLL;
		JHMOHIAAFDO = FAGMGGJEEDO.JHMOHIAAFDO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ACKKEJFBADC != 0)
		{
			num ^= ACKKEJFBADC.GetHashCode();
		}
		if (OMAPAFHFMIK != 0)
		{
			num ^= OMAPAFHFMIK.GetHashCode();
		}
		if (MDGLPPKFAFB != null)
		{
			num ^= LDDFOPIDMDE.GetHashCode();
		}
		if (PNAEENDMOFE != null)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		if (DIMFGAGPPMD != null)
		{
			num ^= IEDPPDDCBBP.GetHashCode();
		}
		if (LEMDDNIPBDM.Length != 0)
		{
			num ^= LEMDDNIPBDM.GetHashCode();
		}
		if (BDMJIKFEPGI.Length != 0)
		{
			num ^= BDMJIKFEPGI.GetHashCode();
		}
		if (ICANGPPIFMF != 0)
		{
			num ^= ICANGPPIFMF.GetHashCode();
		}
		return num;
	}
}
