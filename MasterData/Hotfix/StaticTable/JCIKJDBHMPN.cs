using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JCIKJDBHMPN : FNJFJGIKAEC, IMessage<JCIKJDBHMPN>, IMessage, IEquatable<JCIKJDBHMPN>, IDeepCloneable<JCIKJDBHMPN>
{
	private static readonly MessageParser<JCIKJDBHMPN> MMNJJHHIGGP = new MessageParser<JCIKJDBHMPN>(() => new JCIKJDBHMPN());

	public const int CAGBDCFIJBJ = 1;

	private uint HEJFCIHMCHG;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int ENKEAJJFBOI = 3;

	private string LMEHGECIPPP = "";

	public const int MFEIMPBPFDG = 4;

	private string DANNGMOMDMH = "";

	public const int GGKFBHKANLA = 5;

	private uint ANIGEPFCIAD;

	public const int KKJHBHBHHGC = 6;

	private string EJANLFAKBLK = "";

	public const int ACJOIOJCNFI = 7;

	private uint OHHNPFCDMGA;

	public const int NENMOJLIALG = 8;

	private string GJHPPANBDEJ = "";

	public const int BBHOFINAFJF = 9;

	private uint HLEBCELGKJP;

	public const int IDLADDLELPP = 10;

	private uint DAJBNLCPEDP;

	public const int KBFMKLNAMII = 11;

	private uint LJENLHMGNCG;

	[DebuggerNonUserCode]
	public static MessageParser<JCIKJDBHMPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCardTacticalReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FJBHLDKGPEO
	{
		get
		{
			return HEJFCIHMCHG;
		}
		set
		{
			HEJFCIHMCHG = value;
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
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public string OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = value;
		}
	}

	[DebuggerNonUserCode]
	public string FJCOGIMPJHB
	{
		get
		{
			return GJHPPANBDEJ;
		}
		set
		{
			GJHPPANBDEJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IGJPNJEBJIJ
	{
		get
		{
			return HLEBCELGKJP;
		}
		set
		{
			HLEBCELGKJP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JGMILDKGFHB
	{
		get
		{
			return DAJBNLCPEDP;
		}
		set
		{
			DAJBNLCPEDP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMFHPCBLGAA
	{
		get
		{
			return LJENLHMGNCG;
		}
		set
		{
			LJENLHMGNCG = value;
		}
	}

	public uint KOBNLBNFJHA => FJBHLDKGPEO;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public string HOLIGFLIEDK => CGGDBKDMMPF;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public string LCHEENAAGGA => OBMPCABEPHF;

	public uint HJIEKEMOAPE => JINKPHMFNAN;

	public string CABCILINAIB => FJCOGIMPJHB;

	public uint ECHDGKFPBGE => IGJPNJEBJIJ;

	public uint HNOFMCBBHFE => JGMILDKGFHB;

	public uint ECOAIAMODHN => OMFHPCBLGAA;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FJBHLDKGPEO != 0)
		{
			num ^= FJBHLDKGPEO.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (OBMPCABEPHF.Length != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		if (JINKPHMFNAN != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		if (FJCOGIMPJHB.Length != 0)
		{
			num ^= FJCOGIMPJHB.GetHashCode();
		}
		if (IGJPNJEBJIJ != 0)
		{
			num ^= IGJPNJEBJIJ.GetHashCode();
		}
		if (JGMILDKGFHB != 0)
		{
			num ^= JGMILDKGFHB.GetHashCode();
		}
		if (OMFHPCBLGAA != 0)
		{
			num ^= OMFHPCBLGAA.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return FJBHLDKGPEO;
	}

	[DebuggerNonUserCode]
	public JCIKJDBHMPN()
	{
	}

	[DebuggerNonUserCode]
	public JCIKJDBHMPN Clone()
	{
		return new JCIKJDBHMPN(this);
	}

	[DebuggerNonUserCode]
	public JCIKJDBHMPN(JCIKJDBHMPN FAGMGGJEEDO)
		: this()
	{
		HEJFCIHMCHG = FAGMGGJEEDO.HEJFCIHMCHG;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		GJHPPANBDEJ = FAGMGGJEEDO.GJHPPANBDEJ;
		HLEBCELGKJP = FAGMGGJEEDO.HLEBCELGKJP;
		DAJBNLCPEDP = FAGMGGJEEDO.DAJBNLCPEDP;
		LJENLHMGNCG = FAGMGGJEEDO.LJENLHMGNCG;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FJBHLDKGPEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FJBHLDKGPEO);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(CGGDBKDMMPF);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (OBMPCABEPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OBMPCABEPHF);
		}
		if (JINKPHMFNAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JINKPHMFNAN);
		}
		if (FJCOGIMPJHB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(FJCOGIMPJHB);
		}
		if (IGJPNJEBJIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(IGJPNJEBJIJ);
		}
		if (JGMILDKGFHB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JGMILDKGFHB);
		}
		if (OMFHPCBLGAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OMFHPCBLGAA);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCIKJDBHMPN);
	}

	[DebuggerNonUserCode]
	public bool Equals(JCIKJDBHMPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FJBHLDKGPEO != FAGMGGJEEDO.FJBHLDKGPEO)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		if (FJCOGIMPJHB != FAGMGGJEEDO.FJCOGIMPJHB)
		{
			return false;
		}
		if (IGJPNJEBJIJ != FAGMGGJEEDO.IGJPNJEBJIJ)
		{
			return false;
		}
		if (JGMILDKGFHB != FAGMGGJEEDO.JGMILDKGFHB)
		{
			return false;
		}
		if (OMFHPCBLGAA != FAGMGGJEEDO.OMFHPCBLGAA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCIKJDBHMPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FJBHLDKGPEO != 0)
			{
				FJBHLDKGPEO = FAGMGGJEEDO.FJBHLDKGPEO;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.CGGDBKDMMPF.Length != 0)
			{
				CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.OBMPCABEPHF.Length != 0)
			{
				OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
			}
			if (FAGMGGJEEDO.JINKPHMFNAN != 0)
			{
				JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
			}
			if (FAGMGGJEEDO.FJCOGIMPJHB.Length != 0)
			{
				FJCOGIMPJHB = FAGMGGJEEDO.FJCOGIMPJHB;
			}
			if (FAGMGGJEEDO.IGJPNJEBJIJ != 0)
			{
				IGJPNJEBJIJ = FAGMGGJEEDO.IGJPNJEBJIJ;
			}
			if (FAGMGGJEEDO.JGMILDKGFHB != 0)
			{
				JGMILDKGFHB = FAGMGGJEEDO.JGMILDKGFHB;
			}
			if (FAGMGGJEEDO.OMFHPCBLGAA != 0)
			{
				OMFHPCBLGAA = FAGMGGJEEDO.OMFHPCBLGAA;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FJBHLDKGPEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJBHLDKGPEO);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGGDBKDMMPF);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (OBMPCABEPHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBMPCABEPHF);
		}
		if (JINKPHMFNAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JINKPHMFNAN);
		}
		if (FJCOGIMPJHB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJCOGIMPJHB);
		}
		if (IGJPNJEBJIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGJPNJEBJIJ);
		}
		if (JGMILDKGFHB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGMILDKGFHB);
		}
		if (OMFHPCBLGAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMFHPCBLGAA);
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
				FJBHLDKGPEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OBMPCABEPHF = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				JINKPHMFNAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				FJCOGIMPJHB = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				IGJPNJEBJIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JGMILDKGFHB = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				OMFHPCBLGAA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
