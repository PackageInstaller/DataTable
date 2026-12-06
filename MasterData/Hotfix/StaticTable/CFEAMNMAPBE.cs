using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CFEAMNMAPBE : FNJFJGIKAEC, IMessage<CFEAMNMAPBE>, IMessage, IEquatable<CFEAMNMAPBE>, IDeepCloneable<CFEAMNMAPBE>
{
	private static readonly MessageParser<CFEAMNMAPBE> MMNJJHHIGGP = new MessageParser<CFEAMNMAPBE>(() => new CFEAMNMAPBE());

	public const int FBHJFMPKFJI = 1;

	private uint LECGHCBBJJC;

	public const int IICKFJMAJPL = 2;

	private string LBCLLGCEHPF = "";

	public const int MOKBLMDLIMA = 3;

	private string EFMNJEHIGBA = "";

	public const int NEGPJBDCHIN = 4;

	private string CEKMLFILJKH = "";

	public const int CJBONMADHKI = 5;

	private string PDBKEKAPFMJ = "";

	public const int GNAJOLLMGEI = 6;

	private string OMINGNBFJEF = "";

	public const int GDIPELOGOFE = 7;

	private string IFDBCEMPKOF = "";

	public const int GGOECJMOCLC = 8;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int LBKPAKLHGPE = 9;

	private JPKBLHJDOAI DPCNKBAFDHC;

	public const int ENKEAJJFBOI = 10;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int CNHCLFAFOMF = 11;

	private JPKBLHJDOAI HBNLMMNNGDM;

	public const int HGAGINPHCFG = 12;

	private string BKBGFNGEFJB = "";

	[DebuggerNonUserCode]
	public static MessageParser<CFEAMNMAPBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2NodeTypeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JJEIJPAPPME
	{
		get
		{
			return LECGHCBBJJC;
		}
		set
		{
			LECGHCBBJJC = value;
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
	public string PGDBLPKBJKN
	{
		get
		{
			return EFMNJEHIGBA;
		}
		set
		{
			EFMNJEHIGBA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string EINFKHNPIFB
	{
		get
		{
			return CEKMLFILJKH;
		}
		set
		{
			CEKMLFILJKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KILAFLLFOPO
	{
		get
		{
			return PDBKEKAPFMJ;
		}
		set
		{
			PDBKEKAPFMJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DFPJKGFLEFC
	{
		get
		{
			return OMINGNBFJEF;
		}
		set
		{
			OMINGNBFJEF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ANPGMJAIMJN
	{
		get
		{
			return IFDBCEMPKOF;
		}
		set
		{
			IFDBCEMPKOF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BIIJHILKHBA
	{
		get
		{
			return DPCNKBAFDHC;
		}
		set
		{
			DPCNKBAFDHC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FAPCGGKKIFA
	{
		get
		{
			return HBNLMMNNGDM;
		}
		set
		{
			HBNLMMNNGDM = value;
		}
	}

	[DebuggerNonUserCode]
	public string PKINGNJCLPE
	{
		get
		{
			return BKBGFNGEFJB;
		}
		set
		{
			BKBGFNGEFJB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint ONGNCEJOLOF => JJEIJPAPPME;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public string GOKLNBJEHHO => PGDBLPKBJKN;

	public string LCOCDNFBOOB => EINFKHNPIFB;

	public string JEDNGAKCCGM => KILAFLLFOPO;

	public string GKALGLFGNAE => DFPJKGFLEFC;

	public string HDNAHBCMGOL => ANPGMJAIMJN;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI DDHPKJBACAD => BIIJHILKHBA;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI CCJHDKDADFC => FAPCGGKKIFA;

	public string HNKMHNBCDNL => PKINGNJCLPE;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JJEIJPAPPME != 0)
		{
			num ^= JJEIJPAPPME.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (PGDBLPKBJKN.Length != 0)
		{
			num ^= PGDBLPKBJKN.GetHashCode();
		}
		if (EINFKHNPIFB.Length != 0)
		{
			num ^= EINFKHNPIFB.GetHashCode();
		}
		if (KILAFLLFOPO.Length != 0)
		{
			num ^= KILAFLLFOPO.GetHashCode();
		}
		if (DFPJKGFLEFC.Length != 0)
		{
			num ^= DFPJKGFLEFC.GetHashCode();
		}
		if (ANPGMJAIMJN.Length != 0)
		{
			num ^= ANPGMJAIMJN.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (DPCNKBAFDHC != null)
		{
			num ^= BIIJHILKHBA.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (HBNLMMNNGDM != null)
		{
			num ^= FAPCGGKKIFA.GetHashCode();
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num ^= PKINGNJCLPE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JJEIJPAPPME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JJEIJPAPPME);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (PGDBLPKBJKN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PGDBLPKBJKN);
		}
		if (EINFKHNPIFB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(EINFKHNPIFB);
		}
		if (KILAFLLFOPO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KILAFLLFOPO);
		}
		if (DFPJKGFLEFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DFPJKGFLEFC);
		}
		if (ANPGMJAIMJN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(ANPGMJAIMJN);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (DPCNKBAFDHC != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(BIIJHILKHBA);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (HBNLMMNNGDM != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(FAPCGGKKIFA);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(PKINGNJCLPE);
		}
	}

	[DebuggerNonUserCode]
	public CFEAMNMAPBE(CFEAMNMAPBE FAGMGGJEEDO)
		: this()
	{
		LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		EFMNJEHIGBA = FAGMGGJEEDO.EFMNJEHIGBA;
		CEKMLFILJKH = FAGMGGJEEDO.CEKMLFILJKH;
		PDBKEKAPFMJ = FAGMGGJEEDO.PDBKEKAPFMJ;
		OMINGNBFJEF = FAGMGGJEEDO.OMINGNBFJEF;
		IFDBCEMPKOF = FAGMGGJEEDO.IFDBCEMPKOF;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		BIIJHILKHBA = ((FAGMGGJEEDO.DPCNKBAFDHC != null) ? FAGMGGJEEDO.BIIJHILKHBA.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		FAPCGGKKIFA = ((FAGMGGJEEDO.HBNLMMNNGDM != null) ? FAGMGGJEEDO.FAPCGGKKIFA.Clone() : null);
		BKBGFNGEFJB = FAGMGGJEEDO.BKBGFNGEFJB;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return JJEIJPAPPME;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JJEIJPAPPME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJEIJPAPPME);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (PGDBLPKBJKN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PGDBLPKBJKN);
		}
		if (EINFKHNPIFB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EINFKHNPIFB);
		}
		if (KILAFLLFOPO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KILAFLLFOPO);
		}
		if (DFPJKGFLEFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFPJKGFLEFC);
		}
		if (ANPGMJAIMJN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ANPGMJAIMJN);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (DPCNKBAFDHC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BIIJHILKHBA);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (HBNLMMNNGDM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FAPCGGKKIFA);
		}
		if (PKINGNJCLPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PKINGNJCLPE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CFEAMNMAPBE()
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
				JJEIJPAPPME = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				PGDBLPKBJKN = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				EINFKHNPIFB = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				KILAFLLFOPO = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				DFPJKGFLEFC = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				ANPGMJAIMJN = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 74u:
				if (DPCNKBAFDHC == null)
				{
					DPCNKBAFDHC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DPCNKBAFDHC);
				break;
			case 82u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 90u:
				if (HBNLMMNNGDM == null)
				{
					HBNLMMNNGDM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HBNLMMNNGDM);
				break;
			case 98u:
				PKINGNJCLPE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CFEAMNMAPBE Clone()
	{
		return new CFEAMNMAPBE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CFEAMNMAPBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JJEIJPAPPME != 0)
		{
			JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
		}
		if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
		{
			IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
		}
		if (FAGMGGJEEDO.PGDBLPKBJKN.Length != 0)
		{
			PGDBLPKBJKN = FAGMGGJEEDO.PGDBLPKBJKN;
		}
		if (FAGMGGJEEDO.EINFKHNPIFB.Length != 0)
		{
			EINFKHNPIFB = FAGMGGJEEDO.EINFKHNPIFB;
		}
		if (FAGMGGJEEDO.KILAFLLFOPO.Length != 0)
		{
			KILAFLLFOPO = FAGMGGJEEDO.KILAFLLFOPO;
		}
		if (FAGMGGJEEDO.DFPJKGFLEFC.Length != 0)
		{
			DFPJKGFLEFC = FAGMGGJEEDO.DFPJKGFLEFC;
		}
		if (FAGMGGJEEDO.ANPGMJAIMJN.Length != 0)
		{
			ANPGMJAIMJN = FAGMGGJEEDO.ANPGMJAIMJN;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.DPCNKBAFDHC != null)
		{
			if (DPCNKBAFDHC == null)
			{
				DPCNKBAFDHC = new JPKBLHJDOAI();
			}
			BIIJHILKHBA.MergeFrom(FAGMGGJEEDO.BIIJHILKHBA);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.HBNLMMNNGDM != null)
		{
			if (HBNLMMNNGDM == null)
			{
				HBNLMMNNGDM = new JPKBLHJDOAI();
			}
			FAPCGGKKIFA.MergeFrom(FAGMGGJEEDO.FAPCGGKKIFA);
		}
		if (FAGMGGJEEDO.PKINGNJCLPE.Length != 0)
		{
			PKINGNJCLPE = FAGMGGJEEDO.PKINGNJCLPE;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFEAMNMAPBE);
	}

	[DebuggerNonUserCode]
	public bool Equals(CFEAMNMAPBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (PGDBLPKBJKN != FAGMGGJEEDO.PGDBLPKBJKN)
		{
			return false;
		}
		if (EINFKHNPIFB != FAGMGGJEEDO.EINFKHNPIFB)
		{
			return false;
		}
		if (KILAFLLFOPO != FAGMGGJEEDO.KILAFLLFOPO)
		{
			return false;
		}
		if (DFPJKGFLEFC != FAGMGGJEEDO.DFPJKGFLEFC)
		{
			return false;
		}
		if (ANPGMJAIMJN != FAGMGGJEEDO.ANPGMJAIMJN)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(BIIJHILKHBA, FAGMGGJEEDO.BIIJHILKHBA))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!object.Equals(FAPCGGKKIFA, FAGMGGJEEDO.FAPCGGKKIFA))
		{
			return false;
		}
		if (PKINGNJCLPE != FAGMGGJEEDO.PKINGNJCLPE)
		{
			return false;
		}
		return true;
	}
}
