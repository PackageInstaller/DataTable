using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GPADDNFBDPJ : FNJFJGIKAEC, IMessage<GPADDNFBDPJ>, IMessage, IEquatable<GPADDNFBDPJ>, IDeepCloneable<GPADDNFBDPJ>
{
	private static readonly MessageParser<GPADDNFBDPJ> MMNJJHHIGGP = new MessageParser<GPADDNFBDPJ>(() => new GPADDNFBDPJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PMLFBHCIGCP = 2;

	private uint JHIJJAHMBNM;

	public const int FHDOOGLCACK = 3;

	private uint NEKLCJKFNME;

	public const int OIOIAIJKDPD = 4;

	private uint PBIAOLFIJOP;

	public const int DMBLANODMLL = 5;

	private uint AKOBLLEIPPI;

	public const int BMOGOOCPIKI = 6;

	private uint EODINEGLFIG;

	public const int GIALCNACFLH = 7;

	private JPKBLHJDOAI ICOEKDCJFNP;

	public const int POBAEFDBPGP = 8;

	private uint NHDNAOOILGN;

	[DebuggerNonUserCode]
	public static MessageParser<GPADDNFBDPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GoodsBaseReflection.Descriptor.MessageTypes.get_Item(0);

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

	[DebuggerNonUserCode]
	public uint OLABKHCIHOL
	{
		get
		{
			return NEKLCJKFNME;
		}
		set
		{
			NEKLCJKFNME = value;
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
	public uint MBDABOECGJH
	{
		get
		{
			return AKOBLLEIPPI;
		}
		set
		{
			AKOBLLEIPPI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LBMEHMGHDIA
	{
		get
		{
			return EODINEGLFIG;
		}
		set
		{
			EODINEGLFIG = value;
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
	public uint ALPBLAIHEGP
	{
		get
		{
			return NHDNAOOILGN;
		}
		set
		{
			NHDNAOOILGN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint FIPMIFJAMLE => MANKKAENDCP;

	public uint BOOFDMCOLIB => OLABKHCIHOL;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint KPLBBCMGMKJ => MBDABOECGJH;

	public uint KLKBGNEDFOE => LBMEHMGHDIA;

	public JPKBLHJDOAI KADMJBFIAAG => GEHCLAAIFKG;

	public uint PDDICIFCCGN => ALPBLAIHEGP;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GPADDNFBDPJ);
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
				MANKKAENDCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OLABKHCIHOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LBMEHMGHDIA = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (ICOEKDCJFNP == null)
				{
					ICOEKDCJFNP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ICOEKDCJFNP);
				break;
			case 64u:
				ALPBLAIHEGP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MANKKAENDCP != 0)
		{
			num ^= MANKKAENDCP.GetHashCode();
		}
		if (OLABKHCIHOL != 0)
		{
			num ^= OLABKHCIHOL.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (MBDABOECGJH != 0)
		{
			num ^= MBDABOECGJH.GetHashCode();
		}
		if (LBMEHMGHDIA != 0)
		{
			num ^= LBMEHMGHDIA.GetHashCode();
		}
		if (ICOEKDCJFNP != null)
		{
			num ^= GEHCLAAIFKG.GetHashCode();
		}
		if (ALPBLAIHEGP != 0)
		{
			num ^= ALPBLAIHEGP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GPADDNFBDPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MANKKAENDCP != 0)
		{
			MANKKAENDCP = FAGMGGJEEDO.MANKKAENDCP;
		}
		if (FAGMGGJEEDO.OLABKHCIHOL != 0)
		{
			OLABKHCIHOL = FAGMGGJEEDO.OLABKHCIHOL;
		}
		if (FAGMGGJEEDO.HFECNFHCGGM != 0)
		{
			HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
		}
		if (FAGMGGJEEDO.MBDABOECGJH != 0)
		{
			MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
		}
		if (FAGMGGJEEDO.LBMEHMGHDIA != 0)
		{
			LBMEHMGHDIA = FAGMGGJEEDO.LBMEHMGHDIA;
		}
		if (FAGMGGJEEDO.ICOEKDCJFNP != null)
		{
			if (ICOEKDCJFNP == null)
			{
				ICOEKDCJFNP = new JPKBLHJDOAI();
			}
			GEHCLAAIFKG.MergeFrom(FAGMGGJEEDO.GEHCLAAIFKG);
		}
		if (FAGMGGJEEDO.ALPBLAIHEGP != 0)
		{
			ALPBLAIHEGP = FAGMGGJEEDO.ALPBLAIHEGP;
		}
	}

	[DebuggerNonUserCode]
	public GPADDNFBDPJ Clone()
	{
		return new GPADDNFBDPJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MANKKAENDCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MANKKAENDCP);
		}
		if (OLABKHCIHOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLABKHCIHOL);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (MBDABOECGJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
		}
		if (LBMEHMGHDIA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMEHMGHDIA);
		}
		if (ICOEKDCJFNP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GEHCLAAIFKG);
		}
		if (ALPBLAIHEGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ALPBLAIHEGP);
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
		if (MANKKAENDCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MANKKAENDCP);
		}
		if (OLABKHCIHOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OLABKHCIHOL);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (MBDABOECGJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
		}
		if (LBMEHMGHDIA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LBMEHMGHDIA);
		}
		if (ICOEKDCJFNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(GEHCLAAIFKG);
		}
		if (ALPBLAIHEGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ALPBLAIHEGP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GPADDNFBDPJ FAGMGGJEEDO)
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
		if (MANKKAENDCP != FAGMGGJEEDO.MANKKAENDCP)
		{
			return false;
		}
		if (OLABKHCIHOL != FAGMGGJEEDO.OLABKHCIHOL)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
		{
			return false;
		}
		if (LBMEHMGHDIA != FAGMGGJEEDO.LBMEHMGHDIA)
		{
			return false;
		}
		if (!object.Equals(GEHCLAAIFKG, FAGMGGJEEDO.GEHCLAAIFKG))
		{
			return false;
		}
		if (ALPBLAIHEGP != FAGMGGJEEDO.ALPBLAIHEGP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GPADDNFBDPJ()
	{
	}

	[DebuggerNonUserCode]
	public GPADDNFBDPJ(GPADDNFBDPJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JHIJJAHMBNM = FAGMGGJEEDO.JHIJJAHMBNM;
		NEKLCJKFNME = FAGMGGJEEDO.NEKLCJKFNME;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
		EODINEGLFIG = FAGMGGJEEDO.EODINEGLFIG;
		GEHCLAAIFKG = ((FAGMGGJEEDO.ICOEKDCJFNP != null) ? FAGMGGJEEDO.GEHCLAAIFKG.Clone() : null);
		NHDNAOOILGN = FAGMGGJEEDO.NHDNAOOILGN;
	}
}
