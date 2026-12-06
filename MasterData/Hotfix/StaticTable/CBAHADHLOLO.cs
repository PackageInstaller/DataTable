using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CBAHADHLOLO : FNJFJGIKAEC, IMessage<CBAHADHLOLO>, IMessage, IEquatable<CBAHADHLOLO>, IDeepCloneable<CBAHADHLOLO>
{
	private static readonly MessageParser<CBAHADHLOLO> MMNJJHHIGGP = new MessageParser<CBAHADHLOLO>(() => new CBAHADHLOLO());

	public const int FGLBPGIOFDM = 1;

	private uint KAAHDHPBBDI;

	public const int KFFMBDJNKKP = 2;

	private uint EACCAJKCJAG;

	public const int CDMDIOLBCIF = 3;

	private uint BHGCLFCOJDO;

	public const int OIOIAIJKDPD = 4;

	private uint PBIAOLFIJOP;

	public const int MPLFLPEJJLK = 5;

	private string NLBJMKJDPPH = "";

	[DebuggerNonUserCode]
	public static MessageParser<CBAHADHLOLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDarkovLootReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DDJBFOIOGCC
	{
		get
		{
			return KAAHDHPBBDI;
		}
		set
		{
			KAAHDHPBBDI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMPHBCMIKDG
	{
		get
		{
			return BHGCLFCOJDO;
		}
		set
		{
			BHGCLFCOJDO = value;
		}
	}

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
	public string FEICOPKBHHI
	{
		get
		{
			return NLBJMKJDPPH;
		}
		set
		{
			NLBJMKJDPPH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint AMKENMKLBHL => DDJBFOIOGCC;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public uint GNAHBIMFJLM => DMPHBCMIKDG;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public string HHGDHMBOPGH => FEICOPKBHHI;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DDJBFOIOGCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDJBFOIOGCC);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (DMPHBCMIKDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMPHBCMIKDG);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (FEICOPKBHHI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FEICOPKBHHI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(CBAHADHLOLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DDJBFOIOGCC != FAGMGGJEEDO.DDJBFOIOGCC)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (DMPHBCMIKDG != FAGMGGJEEDO.DMPHBCMIKDG)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (FEICOPKBHHI != FAGMGGJEEDO.FEICOPKBHHI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DDJBFOIOGCC != 0)
		{
			num ^= DDJBFOIOGCC.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (DMPHBCMIKDG != 0)
		{
			num ^= DMPHBCMIKDG.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (FEICOPKBHHI.Length != 0)
		{
			num ^= FEICOPKBHHI.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return DDJBFOIOGCC;
	}

	[DebuggerNonUserCode]
	public CBAHADHLOLO()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBAHADHLOLO);
	}

	[DebuggerNonUserCode]
	public CBAHADHLOLO Clone()
	{
		return new CBAHADHLOLO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBAHADHLOLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DDJBFOIOGCC != 0)
			{
				DDJBFOIOGCC = FAGMGGJEEDO.DDJBFOIOGCC;
			}
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.DMPHBCMIKDG != 0)
			{
				DMPHBCMIKDG = FAGMGGJEEDO.DMPHBCMIKDG;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.FEICOPKBHHI.Length != 0)
			{
				FEICOPKBHHI = FAGMGGJEEDO.FEICOPKBHHI;
			}
		}
	}

	[DebuggerNonUserCode]
	public CBAHADHLOLO(CBAHADHLOLO FAGMGGJEEDO)
		: this()
	{
		KAAHDHPBBDI = FAGMGGJEEDO.KAAHDHPBBDI;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		NLBJMKJDPPH = FAGMGGJEEDO.NLBJMKJDPPH;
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
				DDJBFOIOGCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DMPHBCMIKDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				FEICOPKBHHI = NJLELAOLJLP.ReadString();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DDJBFOIOGCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DDJBFOIOGCC);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (DMPHBCMIKDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DMPHBCMIKDG);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (FEICOPKBHHI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(FEICOPKBHHI);
		}
	}
}
