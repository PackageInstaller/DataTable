using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HIDAINNGJCG : FNJFJGIKAEC, IMessage<HIDAINNGJCG>, IMessage, IEquatable<HIDAINNGJCG>, IDeepCloneable<HIDAINNGJCG>
{
	private static readonly MessageParser<HIDAINNGJCG> MMNJJHHIGGP = new MessageParser<HIDAINNGJCG>(() => new HIDAINNGJCG());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int EJBMBDFKAHP = 2;

	private uint EKBEIOBLBHH;

	public const int AFFACCAOKGF = 3;

	private uint KJDKPBGECEE;

	[DebuggerNonUserCode]
	public static MessageParser<HIDAINNGJCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveGiftReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OPDOMKPKFBK
	{
		get
		{
			return EKBEIOBLBHH;
		}
		set
		{
			EKBEIOBLBHH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEBPCGHDCNO
	{
		get
		{
			return KJDKPBGECEE;
		}
		set
		{
			KJDKPBGECEE = value;
		}
	}

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint OKJNNPNJOAP => OPDOMKPKFBK;

	public uint EGNKMFPPLDL => KEBPCGHDCNO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (OPDOMKPKFBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPDOMKPKFBK);
		}
		if (KEBPCGHDCNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEBPCGHDCNO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HIDAINNGJCG(HIDAINNGJCG FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		EKBEIOBLBHH = FAGMGGJEEDO.EKBEIOBLBHH;
		KJDKPBGECEE = FAGMGGJEEDO.KJDKPBGECEE;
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
			case 16u:
				OPDOMKPKFBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KEBPCGHDCNO = NJLELAOLJLP.ReadUInt32();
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
	public HIDAINNGJCG Clone()
	{
		return new HIDAINNGJCG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HIDAINNGJCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.OPDOMKPKFBK != 0)
			{
				OPDOMKPKFBK = FAGMGGJEEDO.OPDOMKPKFBK;
			}
			if (FAGMGGJEEDO.KEBPCGHDCNO != 0)
			{
				KEBPCGHDCNO = FAGMGGJEEDO.KEBPCGHDCNO;
			}
		}
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HIDAINNGJCG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (OPDOMKPKFBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OPDOMKPKFBK);
		}
		if (KEBPCGHDCNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KEBPCGHDCNO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HIDAINNGJCG FAGMGGJEEDO)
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
		if (OPDOMKPKFBK != FAGMGGJEEDO.OPDOMKPKFBK)
		{
			return false;
		}
		if (KEBPCGHDCNO != FAGMGGJEEDO.KEBPCGHDCNO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HIDAINNGJCG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (OPDOMKPKFBK != 0)
		{
			num ^= OPDOMKPKFBK.GetHashCode();
		}
		if (KEBPCGHDCNO != 0)
		{
			num ^= KEBPCGHDCNO.GetHashCode();
		}
		return num;
	}
}
