using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOJCCPCNFMO : FNJFJGIKAEC, IMessage<OOJCCPCNFMO>, IMessage, IEquatable<OOJCCPCNFMO>, IDeepCloneable<OOJCCPCNFMO>
{
	private static readonly MessageParser<OOJCCPCNFMO> MMNJJHHIGGP = new MessageParser<OOJCCPCNFMO>(() => new OOJCCPCNFMO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KENHHMAPJEJ = 2;

	private uint ICEGMELBLGE;

	public const int MFEIMPBPFDG = 3;

	private string DANNGMOMDMH = "";

	public const int HOIGNHFIEMO = 4;

	private uint HCJLHBGCGPF;

	public const int ICIMABDEBND = 5;

	private long ILMDHAKECKN;

	public const int DBLGLPADCGB = 6;

	private static readonly MapField<uint, uint>.Codec JEIOBFKOPJH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> HKBFDAPBKDE = new MapField<uint, uint>();

	public const int JFDBGDFGCNK = 7;

	private uint EGNELFOGKGJ;

	public const int PEILOPOBPGB = 8;

	private uint KJGHINOENFA;

	public const int BDHEEBHNBHI = 9;

	private uint BMKPNBOFCLO;

	[DebuggerNonUserCode]
	public static MessageParser<OOJCCPCNFMO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSigninAnniversaryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BIHHJJINJJE
	{
		get
		{
			return ICEGMELBLGE;
		}
		set
		{
			ICEGMELBLGE = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGGDBKDMMPF
	{
		get
		{
			return DANNGMOMDMH;
		}
		set
		{
			DANNGMOMDMH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GIAAOBBMIHI
	{
		get
		{
			return HCJLHBGCGPF;
		}
		set
		{
			HCJLHBGCGPF = value;
		}
	}

	[DebuggerNonUserCode]
	public long DKOKMOAGMAG
	{
		get
		{
			return ILMDHAKECKN;
		}
		set
		{
			ILMDHAKECKN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LLOCLKCINCO => HKBFDAPBKDE;

	[DebuggerNonUserCode]
	public uint JALFGACJMAA
	{
		get
		{
			return EGNELFOGKGJ;
		}
		set
		{
			EGNELFOGKGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHPLMIGJBFI
	{
		get
		{
			return KJGHINOENFA;
		}
		set
		{
			KJGHINOENFA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBDEOICEIGG
	{
		get
		{
			return BMKPNBOFCLO;
		}
		set
		{
			BMKPNBOFCLO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JJNNAHJCANP => BIHHJJINJJE;

	public string HOLIGFLIEDK => CGGDBKDMMPF;

	public uint OBNJBMCLNPN => GIAAOBBMIHI;

	public long PHICPHHGHOA => DKOKMOAGMAG;

	public MapField<uint, uint> PMHDFMGCLKH => LLOCLKCINCO;

	public uint GNEOCNEIEND => JALFGACJMAA;

	public uint HDIPIHICNFL => KHPLMIGJBFI;

	public uint LDFGOJEKKAL => BBDEOICEIGG;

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
				BIHHJJINJJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CGGDBKDMMPF = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				GIAAOBBMIHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DKOKMOAGMAG = NJLELAOLJLP.ReadInt64();
				break;
			case 50u:
				HKBFDAPBKDE.AddEntriesFrom(NJLELAOLJLP, JEIOBFKOPJH);
				break;
			case 56u:
				JALFGACJMAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KHPLMIGJBFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BBDEOICEIGG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIHHJJINJJE != 0)
		{
			num ^= BIHHJJINJJE.GetHashCode();
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num ^= CGGDBKDMMPF.GetHashCode();
		}
		if (GIAAOBBMIHI != 0)
		{
			num ^= GIAAOBBMIHI.GetHashCode();
		}
		if (DKOKMOAGMAG != 0L)
		{
			num ^= DKOKMOAGMAG.GetHashCode();
		}
		num ^= LLOCLKCINCO.GetHashCode();
		if (JALFGACJMAA != 0)
		{
			num ^= JALFGACJMAA.GetHashCode();
		}
		if (KHPLMIGJBFI != 0)
		{
			num ^= KHPLMIGJBFI.GetHashCode();
		}
		if (BBDEOICEIGG != 0)
		{
			num ^= BBDEOICEIGG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OOJCCPCNFMO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OOJCCPCNFMO FAGMGGJEEDO)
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
		if (BIHHJJINJJE != FAGMGGJEEDO.BIHHJJINJJE)
		{
			return false;
		}
		if (CGGDBKDMMPF != FAGMGGJEEDO.CGGDBKDMMPF)
		{
			return false;
		}
		if (GIAAOBBMIHI != FAGMGGJEEDO.GIAAOBBMIHI)
		{
			return false;
		}
		if (DKOKMOAGMAG != FAGMGGJEEDO.DKOKMOAGMAG)
		{
			return false;
		}
		if (!LLOCLKCINCO.Equals(FAGMGGJEEDO.LLOCLKCINCO))
		{
			return false;
		}
		if (JALFGACJMAA != FAGMGGJEEDO.JALFGACJMAA)
		{
			return false;
		}
		if (KHPLMIGJBFI != FAGMGGJEEDO.KHPLMIGJBFI)
		{
			return false;
		}
		if (BBDEOICEIGG != FAGMGGJEEDO.BBDEOICEIGG)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIHHJJINJJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BIHHJJINJJE);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CGGDBKDMMPF);
		}
		if (GIAAOBBMIHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GIAAOBBMIHI);
		}
		if (DKOKMOAGMAG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(DKOKMOAGMAG);
		}
		HKBFDAPBKDE.WriteTo(PIDKCNDGKEF, JEIOBFKOPJH);
		if (JALFGACJMAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JALFGACJMAA);
		}
		if (KHPLMIGJBFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KHPLMIGJBFI);
		}
		if (BBDEOICEIGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BBDEOICEIGG);
		}
	}

	[DebuggerNonUserCode]
	public OOJCCPCNFMO Clone()
	{
		return new OOJCCPCNFMO(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIHHJJINJJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIHHJJINJJE);
		}
		if (CGGDBKDMMPF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGGDBKDMMPF);
		}
		if (GIAAOBBMIHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIAAOBBMIHI);
		}
		if (DKOKMOAGMAG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DKOKMOAGMAG);
		}
		num += HKBFDAPBKDE.CalculateSize(JEIOBFKOPJH);
		if (JALFGACJMAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JALFGACJMAA);
		}
		if (KHPLMIGJBFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHPLMIGJBFI);
		}
		if (BBDEOICEIGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBDEOICEIGG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OOJCCPCNFMO(OOJCCPCNFMO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICEGMELBLGE = FAGMGGJEEDO.ICEGMELBLGE;
		DANNGMOMDMH = FAGMGGJEEDO.DANNGMOMDMH;
		HCJLHBGCGPF = FAGMGGJEEDO.HCJLHBGCGPF;
		ILMDHAKECKN = FAGMGGJEEDO.ILMDHAKECKN;
		HKBFDAPBKDE = FAGMGGJEEDO.HKBFDAPBKDE.Clone();
		EGNELFOGKGJ = FAGMGGJEEDO.EGNELFOGKGJ;
		KJGHINOENFA = FAGMGGJEEDO.KJGHINOENFA;
		BMKPNBOFCLO = FAGMGGJEEDO.BMKPNBOFCLO;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOJCCPCNFMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BIHHJJINJJE != 0)
			{
				BIHHJJINJJE = FAGMGGJEEDO.BIHHJJINJJE;
			}
			if (FAGMGGJEEDO.CGGDBKDMMPF.Length != 0)
			{
				CGGDBKDMMPF = FAGMGGJEEDO.CGGDBKDMMPF;
			}
			if (FAGMGGJEEDO.GIAAOBBMIHI != 0)
			{
				GIAAOBBMIHI = FAGMGGJEEDO.GIAAOBBMIHI;
			}
			if (FAGMGGJEEDO.DKOKMOAGMAG != 0L)
			{
				DKOKMOAGMAG = FAGMGGJEEDO.DKOKMOAGMAG;
			}
			HKBFDAPBKDE.Add(FAGMGGJEEDO.HKBFDAPBKDE);
			if (FAGMGGJEEDO.JALFGACJMAA != 0)
			{
				JALFGACJMAA = FAGMGGJEEDO.JALFGACJMAA;
			}
			if (FAGMGGJEEDO.KHPLMIGJBFI != 0)
			{
				KHPLMIGJBFI = FAGMGGJEEDO.KHPLMIGJBFI;
			}
			if (FAGMGGJEEDO.BBDEOICEIGG != 0)
			{
				BBDEOICEIGG = FAGMGGJEEDO.BBDEOICEIGG;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOJCCPCNFMO);
	}
}
