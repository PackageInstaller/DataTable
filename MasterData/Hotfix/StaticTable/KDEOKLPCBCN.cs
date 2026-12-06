using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KDEOKLPCBCN : FNJFJGIKAEC, IMessage<KDEOKLPCBCN>, IMessage, IEquatable<KDEOKLPCBCN>, IDeepCloneable<KDEOKLPCBCN>
{
	private static readonly MessageParser<KDEOKLPCBCN> MMNJJHHIGGP = new MessageParser<KDEOKLPCBCN>(() => new KDEOKLPCBCN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private string LMEHGECIPPP = "";

	public const int PHEJNNKMNMC = 3;

	private uint NEOALIKEPOD;

	public const int MAIEHLAELEB = 4;

	private uint IEBICAMNDGE;

	public const int IJEHFAPIEEH = 5;

	private uint HMNDLHLPPGA;

	public const int KLMBHFGGBGL = 6;

	private uint ILMJGEDPJPN;

	public const int FNMCGLBDFLE = 7;

	private uint LJECEHADFGE;

	public const int BHFJEENIMAH = 8;

	private uint BHDNJECHABP;

	public const int PFPBEEMBPMA = 9;

	private uint KJMAHCLANJM;

	public const int CKOMCLJOJFI = 10;

	private uint KGDMOLJLJHB;

	[DebuggerNonUserCode]
	public static MessageParser<KDEOKLPCBCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalConditionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OINLPEAJJFL
	{
		get
		{
			return NEOALIKEPOD;
		}
		set
		{
			NEOALIKEPOD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IPJPKBACNAJ
	{
		get
		{
			return IEBICAMNDGE;
		}
		set
		{
			IEBICAMNDGE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EDMLKLAIHBN
	{
		get
		{
			return HMNDLHLPPGA;
		}
		set
		{
			HMNDLHLPPGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JANBCAGKDBA
	{
		get
		{
			return ILMJGEDPJPN;
		}
		set
		{
			ILMJGEDPJPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OKDAGLLAMKB
	{
		get
		{
			return LJECEHADFGE;
		}
		set
		{
			LJECEHADFGE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEPHFEFIGGM
	{
		get
		{
			return BHDNJECHABP;
		}
		set
		{
			BHDNJECHABP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HEGBFAIENNA
	{
		get
		{
			return KJMAHCLANJM;
		}
		set
		{
			KJMAHCLANJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IJIGKJONFIF
	{
		get
		{
			return KGDMOLJLJHB;
		}
		set
		{
			KGDMOLJLJHB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public uint DIKLMIEHDLH => OINLPEAJJFL;

	public uint ILFDNDMLEAK => IPJPKBACNAJ;

	public uint EPMDHMPOLAN => EDMLKLAIHBN;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public uint KCPPDJDPNHJ => OKDAGLLAMKB;

	public uint NMILCOEHABC => AEPHFEFIGGM;

	public uint GGJKEBCKKLP => HEGBFAIENNA;

	public uint DOFMPDKOKCL => IJIGKJONFIF;

	[DebuggerNonUserCode]
	public KDEOKLPCBCN()
	{
	}

	[DebuggerNonUserCode]
	public KDEOKLPCBCN Clone()
	{
		return new KDEOKLPCBCN(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (OINLPEAJJFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OINLPEAJJFL);
		}
		if (IPJPKBACNAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPJPKBACNAJ);
		}
		if (EDMLKLAIHBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDMLKLAIHBN);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJIGKJONFIF);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				OINLPEAJJFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IPJPKBACNAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				EDMLKLAIHBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OKDAGLLAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				AEPHFEFIGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HEGBFAIENNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IJIGKJONFIF = NJLELAOLJLP.ReadUInt32();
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
	public void MergeFrom(KDEOKLPCBCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.OINLPEAJJFL != 0)
			{
				OINLPEAJJFL = FAGMGGJEEDO.OINLPEAJJFL;
			}
			if (FAGMGGJEEDO.IPJPKBACNAJ != 0)
			{
				IPJPKBACNAJ = FAGMGGJEEDO.IPJPKBACNAJ;
			}
			if (FAGMGGJEEDO.EDMLKLAIHBN != 0)
			{
				EDMLKLAIHBN = FAGMGGJEEDO.EDMLKLAIHBN;
			}
			if (FAGMGGJEEDO.JANBCAGKDBA != 0)
			{
				JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
			}
			if (FAGMGGJEEDO.OKDAGLLAMKB != 0)
			{
				OKDAGLLAMKB = FAGMGGJEEDO.OKDAGLLAMKB;
			}
			if (FAGMGGJEEDO.AEPHFEFIGGM != 0)
			{
				AEPHFEFIGGM = FAGMGGJEEDO.AEPHFEFIGGM;
			}
			if (FAGMGGJEEDO.HEGBFAIENNA != 0)
			{
				HEGBFAIENNA = FAGMGGJEEDO.HEGBFAIENNA;
			}
			if (FAGMGGJEEDO.IJIGKJONFIF != 0)
			{
				IJIGKJONFIF = FAGMGGJEEDO.IJIGKJONFIF;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KDEOKLPCBCN FAGMGGJEEDO)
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
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (OINLPEAJJFL != FAGMGGJEEDO.OINLPEAJJFL)
		{
			return false;
		}
		if (IPJPKBACNAJ != FAGMGGJEEDO.IPJPKBACNAJ)
		{
			return false;
		}
		if (EDMLKLAIHBN != FAGMGGJEEDO.EDMLKLAIHBN)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (OKDAGLLAMKB != FAGMGGJEEDO.OKDAGLLAMKB)
		{
			return false;
		}
		if (AEPHFEFIGGM != FAGMGGJEEDO.AEPHFEFIGGM)
		{
			return false;
		}
		if (HEGBFAIENNA != FAGMGGJEEDO.HEGBFAIENNA)
		{
			return false;
		}
		if (IJIGKJONFIF != FAGMGGJEEDO.IJIGKJONFIF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (OINLPEAJJFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OINLPEAJJFL);
		}
		if (IPJPKBACNAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IPJPKBACNAJ);
		}
		if (EDMLKLAIHBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EDMLKLAIHBN);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		if (OKDAGLLAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OKDAGLLAMKB);
		}
		if (AEPHFEFIGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AEPHFEFIGGM);
		}
		if (HEGBFAIENNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HEGBFAIENNA);
		}
		if (IJIGKJONFIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IJIGKJONFIF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDEOKLPCBCN);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (OINLPEAJJFL != 0)
		{
			num ^= OINLPEAJJFL.GetHashCode();
		}
		if (IPJPKBACNAJ != 0)
		{
			num ^= IPJPKBACNAJ.GetHashCode();
		}
		if (EDMLKLAIHBN != 0)
		{
			num ^= EDMLKLAIHBN.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		if (OKDAGLLAMKB != 0)
		{
			num ^= OKDAGLLAMKB.GetHashCode();
		}
		if (AEPHFEFIGGM != 0)
		{
			num ^= AEPHFEFIGGM.GetHashCode();
		}
		if (HEGBFAIENNA != 0)
		{
			num ^= HEGBFAIENNA.GetHashCode();
		}
		if (IJIGKJONFIF != 0)
		{
			num ^= IJIGKJONFIF.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KDEOKLPCBCN(KDEOKLPCBCN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		NEOALIKEPOD = FAGMGGJEEDO.NEOALIKEPOD;
		IEBICAMNDGE = FAGMGGJEEDO.IEBICAMNDGE;
		HMNDLHLPPGA = FAGMGGJEEDO.HMNDLHLPPGA;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		LJECEHADFGE = FAGMGGJEEDO.LJECEHADFGE;
		BHDNJECHABP = FAGMGGJEEDO.BHDNJECHABP;
		KJMAHCLANJM = FAGMGGJEEDO.KJMAHCLANJM;
		KGDMOLJLJHB = FAGMGGJEEDO.KGDMOLJLJHB;
	}
}
