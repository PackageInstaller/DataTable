using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KCPJHJLMNHF : FNJFJGIKAEC, IMessage<KCPJHJLMNHF>, IMessage, IEquatable<KCPJHJLMNHF>, IDeepCloneable<KCPJHJLMNHF>
{
	private static readonly MessageParser<KCPJHJLMNHF> MMNJJHHIGGP = new MessageParser<KCPJHJLMNHF>(() => new KCPJHJLMNHF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OIOIAIJKDPD = 2;

	private uint PBIAOLFIJOP;

	public const int PFKCANIBGNM = 3;

	private uint FOFOMGHPCLP;

	public const int GKGDNFDEENO = 4;

	private uint IAMGMGCNADN;

	public const int PHCIOLABADE = 5;

	private uint DAJOAPFEJPB;

	public const int EFIHLDMLFPB = 6;

	private uint AGMLANMDAEJ;

	public const int GCDPNIAGFDI = 7;

	private string OFPHJABODPE = "";

	public const int FELGGCEEADO = 8;

	private uint ACJBJBGHEEC;

	[DebuggerNonUserCode]
	public static MessageParser<KCPJHJLMNHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventFreeSkinMainReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OPDLOFANENP
	{
		get
		{
			return FOFOMGHPCLP;
		}
		set
		{
			FOFOMGHPCLP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCEIGDEEDEI
	{
		get
		{
			return IAMGMGCNADN;
		}
		set
		{
			IAMGMGCNADN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHDLANLCIAA
	{
		get
		{
			return DAJOAPFEJPB;
		}
		set
		{
			DAJOAPFEJPB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GFOGAHMHBMP
	{
		get
		{
			return AGMLANMDAEJ;
		}
		set
		{
			AGMLANMDAEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LGNJBPECPDK
	{
		get
		{
			return ACJBJBGHEEC;
		}
		set
		{
			ACJBJBGHEEC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint HMDIKCIHKDD => OPDLOFANENP;

	public uint IJHFJNJANJL => OCEIGDEEDEI;

	public uint CJFGFGCJCJK => BHDLANLCIAA;

	public uint DAJEJNAGDLM => GFOGAHMHBMP;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public uint KBACEINNKIC => LGNJBPECPDK;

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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OPDLOFANENP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OCEIGDEEDEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BHDLANLCIAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GFOGAHMHBMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				LGNJBPECPDK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KCPJHJLMNHF FAGMGGJEEDO)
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
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (OPDLOFANENP != FAGMGGJEEDO.OPDLOFANENP)
		{
			return false;
		}
		if (OCEIGDEEDEI != FAGMGGJEEDO.OCEIGDEEDEI)
		{
			return false;
		}
		if (BHDLANLCIAA != FAGMGGJEEDO.BHDLANLCIAA)
		{
			return false;
		}
		if (GFOGAHMHBMP != FAGMGGJEEDO.GFOGAHMHBMP)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (LGNJBPECPDK != FAGMGGJEEDO.LGNJBPECPDK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KCPJHJLMNHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.OPDLOFANENP != 0)
			{
				OPDLOFANENP = FAGMGGJEEDO.OPDLOFANENP;
			}
			if (FAGMGGJEEDO.OCEIGDEEDEI != 0)
			{
				OCEIGDEEDEI = FAGMGGJEEDO.OCEIGDEEDEI;
			}
			if (FAGMGGJEEDO.BHDLANLCIAA != 0)
			{
				BHDLANLCIAA = FAGMGGJEEDO.BHDLANLCIAA;
			}
			if (FAGMGGJEEDO.GFOGAHMHBMP != 0)
			{
				GFOGAHMHBMP = FAGMGGJEEDO.GFOGAHMHBMP;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.LGNJBPECPDK != 0)
			{
				LGNJBPECPDK = FAGMGGJEEDO.LGNJBPECPDK;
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
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (OPDLOFANENP != 0)
		{
			num ^= OPDLOFANENP.GetHashCode();
		}
		if (OCEIGDEEDEI != 0)
		{
			num ^= OCEIGDEEDEI.GetHashCode();
		}
		if (BHDLANLCIAA != 0)
		{
			num ^= BHDLANLCIAA.GetHashCode();
		}
		if (GFOGAHMHBMP != 0)
		{
			num ^= GFOGAHMHBMP.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (LGNJBPECPDK != 0)
		{
			num ^= LGNJBPECPDK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCPJHJLMNHF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (OPDLOFANENP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OPDLOFANENP);
		}
		if (OCEIGDEEDEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OCEIGDEEDEI);
		}
		if (BHDLANLCIAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BHDLANLCIAA);
		}
		if (GFOGAHMHBMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GFOGAHMHBMP);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (LGNJBPECPDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LGNJBPECPDK);
		}
	}

	[DebuggerNonUserCode]
	public KCPJHJLMNHF()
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
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (OPDLOFANENP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPDLOFANENP);
		}
		if (OCEIGDEEDEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCEIGDEEDEI);
		}
		if (BHDLANLCIAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHDLANLCIAA);
		}
		if (GFOGAHMHBMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFOGAHMHBMP);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (LGNJBPECPDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGNJBPECPDK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KCPJHJLMNHF(KCPJHJLMNHF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		FOFOMGHPCLP = FAGMGGJEEDO.FOFOMGHPCLP;
		IAMGMGCNADN = FAGMGGJEEDO.IAMGMGCNADN;
		DAJOAPFEJPB = FAGMGGJEEDO.DAJOAPFEJPB;
		AGMLANMDAEJ = FAGMGGJEEDO.AGMLANMDAEJ;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		ACJBJBGHEEC = FAGMGGJEEDO.ACJBJBGHEEC;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KCPJHJLMNHF Clone()
	{
		return new KCPJHJLMNHF(this);
	}
}
