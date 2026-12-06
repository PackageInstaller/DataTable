using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OEDINEKNEDO : FNJFJGIKAEC, IMessage<OEDINEKNEDO>, IMessage, IEquatable<OEDINEKNEDO>, IDeepCloneable<OEDINEKNEDO>
{
	private static readonly MessageParser<OEDINEKNEDO> MMNJJHHIGGP = new MessageParser<OEDINEKNEDO>(() => new OEDINEKNEDO());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int OJOKINFHHMF = 2;

	private string GIHANJCNMBO = "";

	public const int JNBALBEKCGE = 3;

	private string JGKLJKPJJEA = "";

	public const int NEKLOIHNPHF = 4;

	private string NBPMOPFLCAI = "";

	public const int IDLLMHLIGGB = 5;

	private bool IHNHKKPGNIC;

	public const int GFBLILENCLH = 6;

	private uint LCJCGIPLPEM;

	public const int DKBJJNBCGPP = 7;

	private uint PIALNHKGHGJ;

	public const int ANFIIMIBAEA = 8;

	private string IKFNGDAIMLN = "";

	public const int EGKBAFBGHKB = 9;

	private uint IAMKEJJFMKO;

	public const int EEMFDMBBJPC = 10;

	private string MEGAPEAEOMK = "";

	public const int NJKONHICFND = 11;

	private uint DLDBFNODPBI;

	public const int POCDBLOAHNN = 12;

	private uint MMCMBMEAOMF;

	[DebuggerNonUserCode]
	public static MessageParser<OEDINEKNEDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGunReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public string OOPDFDEBCFO
	{
		get
		{
			return GIHANJCNMBO;
		}
		set
		{
			GIHANJCNMBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NBDEHPJFELO
	{
		get
		{
			return JGKLJKPJJEA;
		}
		set
		{
			JGKLJKPJJEA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JKDDEPBGDLK
	{
		get
		{
			return NBPMOPFLCAI;
		}
		set
		{
			NBPMOPFLCAI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool FDHPEDPDPII
	{
		get
		{
			return IHNHKKPGNIC;
		}
		set
		{
			IHNHKKPGNIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JOBKBDLDKJM
	{
		get
		{
			return LCJCGIPLPEM;
		}
		set
		{
			LCJCGIPLPEM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDLOHJJHAGM
	{
		get
		{
			return PIALNHKGHGJ;
		}
		set
		{
			PIALNHKGHGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string PBMIMLEJEBP
	{
		get
		{
			return IKFNGDAIMLN;
		}
		set
		{
			IKFNGDAIMLN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JBKHNAPLFKE
	{
		get
		{
			return IAMKEJJFMKO;
		}
		set
		{
			IAMKEJJFMKO = value;
		}
	}

	[DebuggerNonUserCode]
	public string AIAGJKGNKCI
	{
		get
		{
			return MEGAPEAEOMK;
		}
		set
		{
			MEGAPEAEOMK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CMCMCAKGOKJ
	{
		get
		{
			return DLDBFNODPBI;
		}
		set
		{
			DLDBFNODPBI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FEDAGNGOLGG
	{
		get
		{
			return MMCMBMEAOMF;
		}
		set
		{
			MMCMBMEAOMF = value;
		}
	}

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public string KOHGLLMGNME => OOPDFDEBCFO;

	public string ICECAHIFMNP => NBDEHPJFELO;

	public string EGHLKDEFNBJ => JKDDEPBGDLK;

	public bool AMCINFDGPOO => FDHPEDPDPII;

	public uint ADFNDMGGGPK => JOBKBDLDKJM;

	public uint LOLIDEKCGIB => LDLOHJJHAGM;

	public string CDPICEKNDJC => PBMIMLEJEBP;

	public uint EJIDHNJOCNN => JBKHNAPLFKE;

	public string GDCKGCNFHPD => AIAGJKGNKCI;

	public uint HFGDGMIEKCA => CMCMCAKGOKJ;

	public uint BDMNAAGCMOO => FEDAGNGOLGG;

	[DebuggerNonUserCode]
	public OEDINEKNEDO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (OOPDFDEBCFO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OOPDFDEBCFO);
		}
		if (NBDEHPJFELO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBDEHPJFELO);
		}
		if (JKDDEPBGDLK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JKDDEPBGDLK);
		}
		if (FDHPEDPDPII)
		{
			num += 2;
		}
		if (JOBKBDLDKJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOBKBDLDKJM);
		}
		if (LDLOHJJHAGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDLOHJJHAGM);
		}
		if (PBMIMLEJEBP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PBMIMLEJEBP);
		}
		if (JBKHNAPLFKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBKHNAPLFKE);
		}
		if (AIAGJKGNKCI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AIAGJKGNKCI);
		}
		if (CMCMCAKGOKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMCMCAKGOKJ);
		}
		if (FEDAGNGOLGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEDAGNGOLGG);
		}
		return num;
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (OOPDFDEBCFO.Length != 0)
		{
			num ^= OOPDFDEBCFO.GetHashCode();
		}
		if (NBDEHPJFELO.Length != 0)
		{
			num ^= NBDEHPJFELO.GetHashCode();
		}
		if (JKDDEPBGDLK.Length != 0)
		{
			num ^= JKDDEPBGDLK.GetHashCode();
		}
		if (FDHPEDPDPII)
		{
			num ^= FDHPEDPDPII.GetHashCode();
		}
		if (JOBKBDLDKJM != 0)
		{
			num ^= JOBKBDLDKJM.GetHashCode();
		}
		if (LDLOHJJHAGM != 0)
		{
			num ^= LDLOHJJHAGM.GetHashCode();
		}
		if (PBMIMLEJEBP.Length != 0)
		{
			num ^= PBMIMLEJEBP.GetHashCode();
		}
		if (JBKHNAPLFKE != 0)
		{
			num ^= JBKHNAPLFKE.GetHashCode();
		}
		if (AIAGJKGNKCI.Length != 0)
		{
			num ^= AIAGJKGNKCI.GetHashCode();
		}
		if (CMCMCAKGOKJ != 0)
		{
			num ^= CMCMCAKGOKJ.GetHashCode();
		}
		if (FEDAGNGOLGG != 0)
		{
			num ^= FEDAGNGOLGG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OEDINEKNEDO Clone()
	{
		return new OEDINEKNEDO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (OOPDFDEBCFO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OOPDFDEBCFO);
		}
		if (NBDEHPJFELO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NBDEHPJFELO);
		}
		if (JKDDEPBGDLK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JKDDEPBGDLK);
		}
		if (FDHPEDPDPII)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(FDHPEDPDPII);
		}
		if (JOBKBDLDKJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JOBKBDLDKJM);
		}
		if (LDLOHJJHAGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LDLOHJJHAGM);
		}
		if (PBMIMLEJEBP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(PBMIMLEJEBP);
		}
		if (JBKHNAPLFKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JBKHNAPLFKE);
		}
		if (AIAGJKGNKCI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(AIAGJKGNKCI);
		}
		if (CMCMCAKGOKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(CMCMCAKGOKJ);
		}
		if (FEDAGNGOLGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(FEDAGNGOLGG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEDINEKNEDO);
	}

	[DebuggerNonUserCode]
	public OEDINEKNEDO(OEDINEKNEDO FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		GIHANJCNMBO = FAGMGGJEEDO.GIHANJCNMBO;
		JGKLJKPJJEA = FAGMGGJEEDO.JGKLJKPJJEA;
		NBPMOPFLCAI = FAGMGGJEEDO.NBPMOPFLCAI;
		IHNHKKPGNIC = FAGMGGJEEDO.IHNHKKPGNIC;
		LCJCGIPLPEM = FAGMGGJEEDO.LCJCGIPLPEM;
		PIALNHKGHGJ = FAGMGGJEEDO.PIALNHKGHGJ;
		IKFNGDAIMLN = FAGMGGJEEDO.IKFNGDAIMLN;
		IAMKEJJFMKO = FAGMGGJEEDO.IAMKEJJFMKO;
		MEGAPEAEOMK = FAGMGGJEEDO.MEGAPEAEOMK;
		DLDBFNODPBI = FAGMGGJEEDO.DLDBFNODPBI;
		MMCMBMEAOMF = FAGMGGJEEDO.MMCMBMEAOMF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OEDINEKNEDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.OOPDFDEBCFO.Length != 0)
			{
				OOPDFDEBCFO = FAGMGGJEEDO.OOPDFDEBCFO;
			}
			if (FAGMGGJEEDO.NBDEHPJFELO.Length != 0)
			{
				NBDEHPJFELO = FAGMGGJEEDO.NBDEHPJFELO;
			}
			if (FAGMGGJEEDO.JKDDEPBGDLK.Length != 0)
			{
				JKDDEPBGDLK = FAGMGGJEEDO.JKDDEPBGDLK;
			}
			if (FAGMGGJEEDO.FDHPEDPDPII)
			{
				FDHPEDPDPII = FAGMGGJEEDO.FDHPEDPDPII;
			}
			if (FAGMGGJEEDO.JOBKBDLDKJM != 0)
			{
				JOBKBDLDKJM = FAGMGGJEEDO.JOBKBDLDKJM;
			}
			if (FAGMGGJEEDO.LDLOHJJHAGM != 0)
			{
				LDLOHJJHAGM = FAGMGGJEEDO.LDLOHJJHAGM;
			}
			if (FAGMGGJEEDO.PBMIMLEJEBP.Length != 0)
			{
				PBMIMLEJEBP = FAGMGGJEEDO.PBMIMLEJEBP;
			}
			if (FAGMGGJEEDO.JBKHNAPLFKE != 0)
			{
				JBKHNAPLFKE = FAGMGGJEEDO.JBKHNAPLFKE;
			}
			if (FAGMGGJEEDO.AIAGJKGNKCI.Length != 0)
			{
				AIAGJKGNKCI = FAGMGGJEEDO.AIAGJKGNKCI;
			}
			if (FAGMGGJEEDO.CMCMCAKGOKJ != 0)
			{
				CMCMCAKGOKJ = FAGMGGJEEDO.CMCMCAKGOKJ;
			}
			if (FAGMGGJEEDO.FEDAGNGOLGG != 0)
			{
				FEDAGNGOLGG = FAGMGGJEEDO.FEDAGNGOLGG;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OEDINEKNEDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (OOPDFDEBCFO != FAGMGGJEEDO.OOPDFDEBCFO)
		{
			return false;
		}
		if (NBDEHPJFELO != FAGMGGJEEDO.NBDEHPJFELO)
		{
			return false;
		}
		if (JKDDEPBGDLK != FAGMGGJEEDO.JKDDEPBGDLK)
		{
			return false;
		}
		if (FDHPEDPDPII != FAGMGGJEEDO.FDHPEDPDPII)
		{
			return false;
		}
		if (JOBKBDLDKJM != FAGMGGJEEDO.JOBKBDLDKJM)
		{
			return false;
		}
		if (LDLOHJJHAGM != FAGMGGJEEDO.LDLOHJJHAGM)
		{
			return false;
		}
		if (PBMIMLEJEBP != FAGMGGJEEDO.PBMIMLEJEBP)
		{
			return false;
		}
		if (JBKHNAPLFKE != FAGMGGJEEDO.JBKHNAPLFKE)
		{
			return false;
		}
		if (AIAGJKGNKCI != FAGMGGJEEDO.AIAGJKGNKCI)
		{
			return false;
		}
		if (CMCMCAKGOKJ != FAGMGGJEEDO.CMCMCAKGOKJ)
		{
			return false;
		}
		if (FEDAGNGOLGG != FAGMGGJEEDO.FEDAGNGOLGG)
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OOPDFDEBCFO = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NBDEHPJFELO = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				JKDDEPBGDLK = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				FDHPEDPDPII = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				JOBKBDLDKJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LDLOHJJHAGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				PBMIMLEJEBP = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				JBKHNAPLFKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				AIAGJKGNKCI = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				CMCMCAKGOKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				FEDAGNGOLGG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
