using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CDMBGJLAJPK : FNJFJGIKAEC, IMessage<CDMBGJLAJPK>, IMessage, IEquatable<CDMBGJLAJPK>, IDeepCloneable<CDMBGJLAJPK>
{
	private static readonly MessageParser<CDMBGJLAJPK> MMNJJHHIGGP = new MessageParser<CDMBGJLAJPK>(() => new CDMBGJLAJPK());

	public const int PBHANGOPDPO = 1;

	private uint FBCANIIOPFD;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MKCBGJIIGOI = 3;

	private uint CLPCHHENAMK;

	public const int PGBEPHMLAHB = 4;

	private uint GCOPAPDHFMH;

	public const int NNIACEFCOFE = 5;

	private string IPCJOKIAEFJ = "";

	public const int BBICGJAEEOJ = 6;

	private uint OOPCICFBGLO;

	public const int CGNNEPFCHOO = 7;

	private uint KCLFNBNBGPJ;

	public const int AJEELKEBKOM = 8;

	private uint HGJDICMMJOP;

	public const int KJIGEIEDHPK = 9;

	private uint AIDLLFENHFK;

	[DebuggerNonUserCode]
	public static MessageParser<CDMBGJLAJPK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DCDKMMAOHKO
	{
		get
		{
			return FBCANIIOPFD;
		}
		set
		{
			FBCANIIOPFD = value;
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
	public uint JHNKHJBCFJM
	{
		get
		{
			return CLPCHHENAMK;
		}
		set
		{
			CLPCHHENAMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DOFBDHPABJD
	{
		get
		{
			return GCOPAPDHFMH;
		}
		set
		{
			GCOPAPDHFMH = value;
		}
	}

	[DebuggerNonUserCode]
	public string JFALKJFCCDE
	{
		get
		{
			return IPCJOKIAEFJ;
		}
		set
		{
			IPCJOKIAEFJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OCJHLDHJBDC
	{
		get
		{
			return OOPCICFBGLO;
		}
		set
		{
			OOPCICFBGLO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NKFCJKEFDIC
	{
		get
		{
			return KCLFNBNBGPJ;
		}
		set
		{
			KCLFNBNBGPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBKJMJBEAHI
	{
		get
		{
			return HGJDICMMJOP;
		}
		set
		{
			HGJDICMMJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIKNOIOPIFK
	{
		get
		{
			return AIDLLFENHFK;
		}
		set
		{
			AIDLLFENHFK = value;
		}
	}

	public uint DOGBJHGDLCP => DCDKMMAOHKO;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint KIAHDDCCKFI => JHNKHJBCFJM;

	public uint LGKIOPEAFFL => DOFBDHPABJD;

	public string EKONGNFEAPF => JFALKJFCCDE;

	public uint OLLHGAKAMBF => OCJHLDHJBDC;

	public uint EMLDFNOFMEA => NKFCJKEFDIC;

	public uint OCFFOEAMHPL => MBKJMJBEAHI;

	public uint KGEOKDBMMCM => NIKNOIOPIFK;

	[DebuggerNonUserCode]
	public void MergeFrom(CDMBGJLAJPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.DCDKMMAOHKO != 0)
		{
			DCDKMMAOHKO = FAGMGGJEEDO.DCDKMMAOHKO;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.JHNKHJBCFJM != 0)
		{
			JHNKHJBCFJM = FAGMGGJEEDO.JHNKHJBCFJM;
		}
		if (FAGMGGJEEDO.DOFBDHPABJD != 0)
		{
			DOFBDHPABJD = FAGMGGJEEDO.DOFBDHPABJD;
		}
		if (FAGMGGJEEDO.JFALKJFCCDE.Length != 0)
		{
			JFALKJFCCDE = FAGMGGJEEDO.JFALKJFCCDE;
		}
		if (FAGMGGJEEDO.OCJHLDHJBDC != 0)
		{
			OCJHLDHJBDC = FAGMGGJEEDO.OCJHLDHJBDC;
		}
		if (FAGMGGJEEDO.NKFCJKEFDIC != 0)
		{
			NKFCJKEFDIC = FAGMGGJEEDO.NKFCJKEFDIC;
		}
		if (FAGMGGJEEDO.MBKJMJBEAHI != 0)
		{
			MBKJMJBEAHI = FAGMGGJEEDO.MBKJMJBEAHI;
		}
		if (FAGMGGJEEDO.NIKNOIOPIFK != 0)
		{
			NIKNOIOPIFK = FAGMGGJEEDO.NIKNOIOPIFK;
		}
	}

	[DebuggerNonUserCode]
	public CDMBGJLAJPK()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CDMBGJLAJPK Clone()
	{
		return new CDMBGJLAJPK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DCDKMMAOHKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCDKMMAOHKO);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (JHNKHJBCFJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHNKHJBCFJM);
		}
		if (DOFBDHPABJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOFBDHPABJD);
		}
		if (JFALKJFCCDE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JFALKJFCCDE);
		}
		if (OCJHLDHJBDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCJHLDHJBDC);
		}
		if (NKFCJKEFDIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKFCJKEFDIC);
		}
		if (MBKJMJBEAHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBKJMJBEAHI);
		}
		if (NIKNOIOPIFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIKNOIOPIFK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DCDKMMAOHKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DCDKMMAOHKO);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (JHNKHJBCFJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JHNKHJBCFJM);
		}
		if (DOFBDHPABJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DOFBDHPABJD);
		}
		if (JFALKJFCCDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JFALKJFCCDE);
		}
		if (OCJHLDHJBDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OCJHLDHJBDC);
		}
		if (NKFCJKEFDIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NKFCJKEFDIC);
		}
		if (MBKJMJBEAHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MBKJMJBEAHI);
		}
		if (NIKNOIOPIFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NIKNOIOPIFK);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DCDKMMAOHKO != 0)
		{
			num ^= DCDKMMAOHKO.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (JHNKHJBCFJM != 0)
		{
			num ^= JHNKHJBCFJM.GetHashCode();
		}
		if (DOFBDHPABJD != 0)
		{
			num ^= DOFBDHPABJD.GetHashCode();
		}
		if (JFALKJFCCDE.Length != 0)
		{
			num ^= JFALKJFCCDE.GetHashCode();
		}
		if (OCJHLDHJBDC != 0)
		{
			num ^= OCJHLDHJBDC.GetHashCode();
		}
		if (NKFCJKEFDIC != 0)
		{
			num ^= NKFCJKEFDIC.GetHashCode();
		}
		if (MBKJMJBEAHI != 0)
		{
			num ^= MBKJMJBEAHI.GetHashCode();
		}
		if (NIKNOIOPIFK != 0)
		{
			num ^= NIKNOIOPIFK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(CDMBGJLAJPK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DCDKMMAOHKO != FAGMGGJEEDO.DCDKMMAOHKO)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (JHNKHJBCFJM != FAGMGGJEEDO.JHNKHJBCFJM)
		{
			return false;
		}
		if (DOFBDHPABJD != FAGMGGJEEDO.DOFBDHPABJD)
		{
			return false;
		}
		if (JFALKJFCCDE != FAGMGGJEEDO.JFALKJFCCDE)
		{
			return false;
		}
		if (OCJHLDHJBDC != FAGMGGJEEDO.OCJHLDHJBDC)
		{
			return false;
		}
		if (NKFCJKEFDIC != FAGMGGJEEDO.NKFCJKEFDIC)
		{
			return false;
		}
		if (MBKJMJBEAHI != FAGMGGJEEDO.MBKJMJBEAHI)
		{
			return false;
		}
		if (NIKNOIOPIFK != FAGMGGJEEDO.NIKNOIOPIFK)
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
				DCDKMMAOHKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				JHNKHJBCFJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DOFBDHPABJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				JFALKJFCCDE = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				OCJHLDHJBDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NKFCJKEFDIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MBKJMJBEAHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NIKNOIOPIFK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDMBGJLAJPK);
	}

	public override long GetID()
	{
		return DCDKMMAOHKO;
	}

	[DebuggerNonUserCode]
	public CDMBGJLAJPK(CDMBGJLAJPK FAGMGGJEEDO)
		: this()
	{
		FBCANIIOPFD = FAGMGGJEEDO.FBCANIIOPFD;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CLPCHHENAMK = FAGMGGJEEDO.CLPCHHENAMK;
		GCOPAPDHFMH = FAGMGGJEEDO.GCOPAPDHFMH;
		IPCJOKIAEFJ = FAGMGGJEEDO.IPCJOKIAEFJ;
		OOPCICFBGLO = FAGMGGJEEDO.OOPCICFBGLO;
		KCLFNBNBGPJ = FAGMGGJEEDO.KCLFNBNBGPJ;
		HGJDICMMJOP = FAGMGGJEEDO.HGJDICMMJOP;
		AIDLLFENHFK = FAGMGGJEEDO.AIDLLFENHFK;
	}
}
