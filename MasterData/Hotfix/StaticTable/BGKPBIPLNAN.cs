using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BGKPBIPLNAN : FNJFJGIKAEC, IMessage<BGKPBIPLNAN>, IMessage, IEquatable<BGKPBIPLNAN>, IDeepCloneable<BGKPBIPLNAN>
{
	private static readonly MessageParser<BGKPBIPLNAN> MMNJJHHIGGP = new MessageParser<BGKPBIPLNAN>(() => new BGKPBIPLNAN());

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int EBLDFPHBAEP = 2;

	private JPKBLHJDOAI ILENGJBPFIA;

	public const int OIOIAIJKDPD = 3;

	private uint PBIAOLFIJOP;

	public const int CFBIHMIDKAB = 4;

	private uint HNJIAMLBJIJ;

	public const int FKKEGPPBANH = 5;

	private string DGOMFNEDGDK = "";

	public const int DACMMJKGDJM = 6;

	private string CNPHKNBJEPF = "";

	public const int KHJLDEGMBPK = 7;

	private uint NONADLJIBJH;

	public const int KIBFBNDMGLA = 8;

	private string BLNJINGJPJD = "";

	[DebuggerNonUserCode]
	public static MessageParser<BGKPBIPLNAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDarkovSeasonReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public JPKBLHJDOAI EDBPMPJLBPE
	{
		get
		{
			return ILENGJBPFIA;
		}
		set
		{
			ILENGJBPFIA = value;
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
	public uint LMJFHAFHPHL
	{
		get
		{
			return HNJIAMLBJIJ;
		}
		set
		{
			HNJIAMLBJIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HCPJEAAKHGL
	{
		get
		{
			return DGOMFNEDGDK;
		}
		set
		{
			DGOMFNEDGDK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LKMBFLAJNBB
	{
		get
		{
			return CNPHKNBJEPF;
		}
		set
		{
			CNPHKNBJEPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public string LHOAEBAOEJL
	{
		get
		{
			return BLNJINGJPJD;
		}
		set
		{
			BLNJINGJPJD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public JPKBLHJDOAI HDDBIGLKIGL => EDBPMPJLBPE;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint MBJDEGDBGMF => LMJFHAFHPHL;

	public string CDMFAIEMLHK => HCPJEAAKHGL;

	public string BMFHEMAIFCO => LKMBFLAJNBB;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public string MACCFIJLGBD => LHOAEBAOEJL;

	[DebuggerNonUserCode]
	public BGKPBIPLNAN(BGKPBIPLNAN FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		EDBPMPJLBPE = ((FAGMGGJEEDO.ILENGJBPFIA != null) ? FAGMGGJEEDO.EDBPMPJLBPE.Clone() : null);
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		HNJIAMLBJIJ = FAGMGGJEEDO.HNJIAMLBJIJ;
		DGOMFNEDGDK = FAGMGGJEEDO.DGOMFNEDGDK;
		CNPHKNBJEPF = FAGMGGJEEDO.CNPHKNBJEPF;
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		BLNJINGJPJD = FAGMGGJEEDO.BLNJINGJPJD;
	}

	[DebuggerNonUserCode]
	public BGKPBIPLNAN Clone()
	{
		return new BGKPBIPLNAN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (ILENGJBPFIA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(EDBPMPJLBPE);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (LMJFHAFHPHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LMJFHAFHPHL);
		}
		if (HCPJEAAKHGL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(HCPJEAAKHGL);
		}
		if (LKMBFLAJNBB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(LKMBFLAJNBB);
		}
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (LHOAEBAOEJL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(LHOAEBAOEJL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BGKPBIPLNAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!object.Equals(EDBPMPJLBPE, FAGMGGJEEDO.EDBPMPJLBPE))
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (LMJFHAFHPHL != FAGMGGJEEDO.LMJFHAFHPHL)
		{
			return false;
		}
		if (HCPJEAAKHGL != FAGMGGJEEDO.HCPJEAAKHGL)
		{
			return false;
		}
		if (LKMBFLAJNBB != FAGMGGJEEDO.LKMBFLAJNBB)
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (LHOAEBAOEJL != FAGMGGJEEDO.LHOAEBAOEJL)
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
	public void MergeFrom(BGKPBIPLNAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		if (FAGMGGJEEDO.ILENGJBPFIA != null)
		{
			if (ILENGJBPFIA == null)
			{
				ILENGJBPFIA = new JPKBLHJDOAI();
			}
			EDBPMPJLBPE.MergeFrom(FAGMGGJEEDO.EDBPMPJLBPE);
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.LMJFHAFHPHL != 0)
		{
			LMJFHAFHPHL = FAGMGGJEEDO.LMJFHAFHPHL;
		}
		if (FAGMGGJEEDO.HCPJEAAKHGL.Length != 0)
		{
			HCPJEAAKHGL = FAGMGGJEEDO.HCPJEAAKHGL;
		}
		if (FAGMGGJEEDO.LKMBFLAJNBB.Length != 0)
		{
			LKMBFLAJNBB = FAGMGGJEEDO.LKMBFLAJNBB;
		}
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.LHOAEBAOEJL.Length != 0)
		{
			LHOAEBAOEJL = FAGMGGJEEDO.LHOAEBAOEJL;
		}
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (ILENGJBPFIA == null)
				{
					ILENGJBPFIA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ILENGJBPFIA);
				break;
			case 24u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LMJFHAFHPHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				HCPJEAAKHGL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				LKMBFLAJNBB = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				LHOAEBAOEJL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return NEHAAJCANMG;
	}

	[DebuggerNonUserCode]
	public BGKPBIPLNAN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (ILENGJBPFIA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EDBPMPJLBPE);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (LMJFHAFHPHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMJFHAFHPHL);
		}
		if (HCPJEAAKHGL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HCPJEAAKHGL);
		}
		if (LKMBFLAJNBB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LKMBFLAJNBB);
		}
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (LHOAEBAOEJL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LHOAEBAOEJL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (ILENGJBPFIA != null)
		{
			num ^= EDBPMPJLBPE.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (LMJFHAFHPHL != 0)
		{
			num ^= LMJFHAFHPHL.GetHashCode();
		}
		if (HCPJEAAKHGL.Length != 0)
		{
			num ^= HCPJEAAKHGL.GetHashCode();
		}
		if (LKMBFLAJNBB.Length != 0)
		{
			num ^= LKMBFLAJNBB.GetHashCode();
		}
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (LHOAEBAOEJL.Length != 0)
		{
			num ^= LHOAEBAOEJL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGKPBIPLNAN);
	}
}
