using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KCECAPEFGIJ : FNJFJGIKAEC, IMessage<KCECAPEFGIJ>, IMessage, IEquatable<KCECAPEFGIJ>, IDeepCloneable<KCECAPEFGIJ>
{
	private static readonly MessageParser<KCECAPEFGIJ> MMNJJHHIGGP = new MessageParser<KCECAPEFGIJ>(() => new KCECAPEFGIJ());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int MPLFLPEJJLK = 2;

	private string NLBJMKJDPPH = "";

	public const int KMOMEHKMLLM = 3;

	private uint LONLPBHGEGL;

	[DebuggerNonUserCode]
	public static MessageParser<KCECAPEFGIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDarkovBadgeReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public uint DBHNGFBALDP
	{
		get
		{
			return LONLPBHGEGL;
		}
		set
		{
			LONLPBHGEGL = value;
		}
	}

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public string HHGDHMBOPGH => FEICOPKBHHI;

	public uint CBEPJNFNONI => DBHNGFBALDP;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (FEICOPKBHHI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(FEICOPKBHHI);
		}
		if (DBHNGFBALDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DBHNGFBALDP);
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
		if (FEICOPKBHHI.Length != 0)
		{
			num ^= FEICOPKBHHI.GetHashCode();
		}
		if (DBHNGFBALDP != 0)
		{
			num ^= DBHNGFBALDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KCECAPEFGIJ(KCECAPEFGIJ FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		NLBJMKJDPPH = FAGMGGJEEDO.NLBJMKJDPPH;
		LONLPBHGEGL = FAGMGGJEEDO.LONLPBHGEGL;
	}

	[DebuggerNonUserCode]
	public KCECAPEFGIJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCECAPEFGIJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (FEICOPKBHHI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FEICOPKBHHI);
		}
		if (DBHNGFBALDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBHNGFBALDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public KCECAPEFGIJ Clone()
	{
		return new KCECAPEFGIJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KCECAPEFGIJ FAGMGGJEEDO)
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
		if (FEICOPKBHHI != FAGMGGJEEDO.FEICOPKBHHI)
		{
			return false;
		}
		if (DBHNGFBALDP != FAGMGGJEEDO.DBHNGFBALDP)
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				FEICOPKBHHI = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				DBHNGFBALDP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KCECAPEFGIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.FEICOPKBHHI.Length != 0)
			{
				FEICOPKBHHI = FAGMGGJEEDO.FEICOPKBHHI;
			}
			if (FAGMGGJEEDO.DBHNGFBALDP != 0)
			{
				DBHNGFBALDP = FAGMGGJEEDO.DBHNGFBALDP;
			}
		}
	}
}
