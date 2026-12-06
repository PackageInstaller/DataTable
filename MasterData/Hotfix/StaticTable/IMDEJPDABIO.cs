using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IMDEJPDABIO : FNJFJGIKAEC, IMessage<IMDEJPDABIO>, IMessage, IEquatable<IMDEJPDABIO>, IDeepCloneable<IMDEJPDABIO>
{
	private static readonly MessageParser<IMDEJPDABIO> MMNJJHHIGGP = new MessageParser<IMDEJPDABIO>(() => new IMDEJPDABIO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MEGBFBPLCHD = 2;

	private uint CGMGBFJJCMG;

	public const int JFJENICGMGL = 3;

	private uint ECBLKKBCKEF;

	public const int MLNLOCPGGPI = 4;

	private uint PLIOJHPOJCP;

	public const int DCCDBPOMFEA = 5;

	private uint DOJBDDIKDIG;

	public const int MNEACCJHIJE = 6;

	private double FFBGJGHGFOF;

	public const int ICPOJKFIDDM = 7;

	private uint ENFANGKGHHA;

	public const int LDJKJJHHJKN = 8;

	private uint KIKEHKCDEJL;

	public const int GGIDFMFEJEF = 9;

	private uint GIKPBKFJMAL;

	public const int JDNPKLEJINJ = 10;

	private uint JEICNAEPEEB;

	public const int FLDFIPGALEN = 11;

	private double ANKPFPPIHGD;

	[DebuggerNonUserCode]
	public static MessageParser<IMDEJPDABIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootRecoilReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IDPNMEGHBAN
	{
		get
		{
			return CGMGBFJJCMG;
		}
		set
		{
			CGMGBFJJCMG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CMENGCKGDCD
	{
		get
		{
			return ECBLKKBCKEF;
		}
		set
		{
			ECBLKKBCKEF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BCAJPIGNLPL
	{
		get
		{
			return PLIOJHPOJCP;
		}
		set
		{
			PLIOJHPOJCP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHHPOCKOEKG
	{
		get
		{
			return DOJBDDIKDIG;
		}
		set
		{
			DOJBDDIKDIG = value;
		}
	}

	[DebuggerNonUserCode]
	public double FPPMBFIHCFF
	{
		get
		{
			return FFBGJGHGFOF;
		}
		set
		{
			FFBGJGHGFOF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FOCACGPFOPN
	{
		get
		{
			return ENFANGKGHHA;
		}
		set
		{
			ENFANGKGHHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OBPMELOFHBK
	{
		get
		{
			return KIKEHKCDEJL;
		}
		set
		{
			KIKEHKCDEJL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PCMMNGEKDPB
	{
		get
		{
			return GIKPBKFJMAL;
		}
		set
		{
			GIKPBKFJMAL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMAAAKIAPDH
	{
		get
		{
			return JEICNAEPEEB;
		}
		set
		{
			JEICNAEPEEB = value;
		}
	}

	[DebuggerNonUserCode]
	public double IEOKEBCIONP
	{
		get
		{
			return ANKPFPPIHGD;
		}
		set
		{
			ANKPFPPIHGD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MDBCPFGIFHO => IDPNMEGHBAN;

	public uint LGBOAOBJJMK => CMENGCKGDCD;

	public uint EJKAGOEMBNK => BCAJPIGNLPL;

	public uint BMPILHPLMGD => BHHPOCKOEKG;

	public double JCHJLAGJAAF => FPPMBFIHCFF;

	public uint EINGHIFDAOK => FOCACGPFOPN;

	public uint LOKHDGKHGKE => OBPMELOFHBK;

	public uint FBECMLLEIAF => PCMMNGEKDPB;

	public uint GOJBOEFAFME => MMAAAKIAPDH;

	public double PDJDGFJFNEA => IEOKEBCIONP;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IDPNMEGHBAN != 0)
		{
			num ^= IDPNMEGHBAN.GetHashCode();
		}
		if (CMENGCKGDCD != 0)
		{
			num ^= CMENGCKGDCD.GetHashCode();
		}
		if (BCAJPIGNLPL != 0)
		{
			num ^= BCAJPIGNLPL.GetHashCode();
		}
		if (BHHPOCKOEKG != 0)
		{
			num ^= BHHPOCKOEKG.GetHashCode();
		}
		if (FPPMBFIHCFF != 0.0)
		{
			num ^= FPPMBFIHCFF.GetHashCode();
		}
		if (FOCACGPFOPN != 0)
		{
			num ^= FOCACGPFOPN.GetHashCode();
		}
		if (OBPMELOFHBK != 0)
		{
			num ^= OBPMELOFHBK.GetHashCode();
		}
		if (PCMMNGEKDPB != 0)
		{
			num ^= PCMMNGEKDPB.GetHashCode();
		}
		if (MMAAAKIAPDH != 0)
		{
			num ^= MMAAAKIAPDH.GetHashCode();
		}
		if (IEOKEBCIONP != 0.0)
		{
			num ^= IEOKEBCIONP.GetHashCode();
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
		if (IDPNMEGHBAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IDPNMEGHBAN);
		}
		if (CMENGCKGDCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CMENGCKGDCD);
		}
		if (BCAJPIGNLPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BCAJPIGNLPL);
		}
		if (BHHPOCKOEKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BHHPOCKOEKG);
		}
		if (FPPMBFIHCFF != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(FPPMBFIHCFF);
		}
		if (FOCACGPFOPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FOCACGPFOPN);
		}
		if (OBPMELOFHBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OBPMELOFHBK);
		}
		if (PCMMNGEKDPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(PCMMNGEKDPB);
		}
		if (MMAAAKIAPDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MMAAAKIAPDH);
		}
		if (IEOKEBCIONP != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(89);
			PIDKCNDGKEF.WriteDouble(IEOKEBCIONP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IMDEJPDABIO FAGMGGJEEDO)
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
		if (IDPNMEGHBAN != FAGMGGJEEDO.IDPNMEGHBAN)
		{
			return false;
		}
		if (CMENGCKGDCD != FAGMGGJEEDO.CMENGCKGDCD)
		{
			return false;
		}
		if (BCAJPIGNLPL != FAGMGGJEEDO.BCAJPIGNLPL)
		{
			return false;
		}
		if (BHHPOCKOEKG != FAGMGGJEEDO.BHHPOCKOEKG)
		{
			return false;
		}
		if (FPPMBFIHCFF != FAGMGGJEEDO.FPPMBFIHCFF)
		{
			return false;
		}
		if (FOCACGPFOPN != FAGMGGJEEDO.FOCACGPFOPN)
		{
			return false;
		}
		if (OBPMELOFHBK != FAGMGGJEEDO.OBPMELOFHBK)
		{
			return false;
		}
		if (PCMMNGEKDPB != FAGMGGJEEDO.PCMMNGEKDPB)
		{
			return false;
		}
		if (MMAAAKIAPDH != FAGMGGJEEDO.MMAAAKIAPDH)
		{
			return false;
		}
		if (IEOKEBCIONP != FAGMGGJEEDO.IEOKEBCIONP)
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IDPNMEGHBAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CMENGCKGDCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BCAJPIGNLPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BHHPOCKOEKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 49u:
				FPPMBFIHCFF = NJLELAOLJLP.ReadDouble();
				break;
			case 56u:
				FOCACGPFOPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OBPMELOFHBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				PCMMNGEKDPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MMAAAKIAPDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 89u:
				IEOKEBCIONP = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IMDEJPDABIO(IMDEJPDABIO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CGMGBFJJCMG = FAGMGGJEEDO.CGMGBFJJCMG;
		ECBLKKBCKEF = FAGMGGJEEDO.ECBLKKBCKEF;
		PLIOJHPOJCP = FAGMGGJEEDO.PLIOJHPOJCP;
		DOJBDDIKDIG = FAGMGGJEEDO.DOJBDDIKDIG;
		FFBGJGHGFOF = FAGMGGJEEDO.FFBGJGHGFOF;
		ENFANGKGHHA = FAGMGGJEEDO.ENFANGKGHHA;
		KIKEHKCDEJL = FAGMGGJEEDO.KIKEHKCDEJL;
		GIKPBKFJMAL = FAGMGGJEEDO.GIKPBKFJMAL;
		JEICNAEPEEB = FAGMGGJEEDO.JEICNAEPEEB;
		ANKPFPPIHGD = FAGMGGJEEDO.ANKPFPPIHGD;
	}

	[DebuggerNonUserCode]
	public IMDEJPDABIO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IDPNMEGHBAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDPNMEGHBAN);
		}
		if (CMENGCKGDCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMENGCKGDCD);
		}
		if (BCAJPIGNLPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCAJPIGNLPL);
		}
		if (BHHPOCKOEKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHHPOCKOEKG);
		}
		if (FPPMBFIHCFF != 0.0)
		{
			num += 9;
		}
		if (FOCACGPFOPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOCACGPFOPN);
		}
		if (OBPMELOFHBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBPMELOFHBK);
		}
		if (PCMMNGEKDPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCMMNGEKDPB);
		}
		if (MMAAAKIAPDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMAAAKIAPDH);
		}
		if (IEOKEBCIONP != 0.0)
		{
			num += 9;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IMDEJPDABIO Clone()
	{
		return new IMDEJPDABIO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMDEJPDABIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IDPNMEGHBAN != 0)
			{
				IDPNMEGHBAN = FAGMGGJEEDO.IDPNMEGHBAN;
			}
			if (FAGMGGJEEDO.CMENGCKGDCD != 0)
			{
				CMENGCKGDCD = FAGMGGJEEDO.CMENGCKGDCD;
			}
			if (FAGMGGJEEDO.BCAJPIGNLPL != 0)
			{
				BCAJPIGNLPL = FAGMGGJEEDO.BCAJPIGNLPL;
			}
			if (FAGMGGJEEDO.BHHPOCKOEKG != 0)
			{
				BHHPOCKOEKG = FAGMGGJEEDO.BHHPOCKOEKG;
			}
			if (FAGMGGJEEDO.FPPMBFIHCFF != 0.0)
			{
				FPPMBFIHCFF = FAGMGGJEEDO.FPPMBFIHCFF;
			}
			if (FAGMGGJEEDO.FOCACGPFOPN != 0)
			{
				FOCACGPFOPN = FAGMGGJEEDO.FOCACGPFOPN;
			}
			if (FAGMGGJEEDO.OBPMELOFHBK != 0)
			{
				OBPMELOFHBK = FAGMGGJEEDO.OBPMELOFHBK;
			}
			if (FAGMGGJEEDO.PCMMNGEKDPB != 0)
			{
				PCMMNGEKDPB = FAGMGGJEEDO.PCMMNGEKDPB;
			}
			if (FAGMGGJEEDO.MMAAAKIAPDH != 0)
			{
				MMAAAKIAPDH = FAGMGGJEEDO.MMAAAKIAPDH;
			}
			if (FAGMGGJEEDO.IEOKEBCIONP != 0.0)
			{
				IEOKEBCIONP = FAGMGGJEEDO.IEOKEBCIONP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMDEJPDABIO);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
