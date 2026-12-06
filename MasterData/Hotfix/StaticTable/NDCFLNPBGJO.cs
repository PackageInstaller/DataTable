using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NDCFLNPBGJO : FNJFJGIKAEC, IMessage<NDCFLNPBGJO>, IMessage, IEquatable<NDCFLNPBGJO>, IDeepCloneable<NDCFLNPBGJO>
{
	private static readonly MessageParser<NDCFLNPBGJO> MMNJJHHIGGP = new MessageParser<NDCFLNPBGJO>(() => new NDCFLNPBGJO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int KFMBMDDLIFG = 3;

	private uint LIIDHDOPCFF;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int AFDLJKJACPF = 5;

	private uint ENKHHFMNEDH;

	public const int GKHPKKINGFL = 6;

	private static readonly FieldCodec<uint> NCPGDDGCMEE = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> CNNEFPMPEFI = new RepeatedField<uint>();

	public const int DKIJOPKPHPD = 7;

	private static readonly FieldCodec<uint> GHJGBFHHHFB = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> JFDNJEKLCLG = new RepeatedField<uint>();

	public const int LHGPHGCBADB = 8;

	private uint JOOJFPNGENP;

	public const int NCINFPFKICI = 9;

	private string JIOBJNKOKNA = "";

	public const int GJEJFAEOCFC = 10;

	private uint ANNHOJBMHIE;

	public const int DHFIIPJNKPC = 11;

	private string OJELPGFIEOO = "";

	[DebuggerNonUserCode]
	public static MessageParser<NDCFLNPBGJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimWeeklyAReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGDMLAGADBO
	{
		get
		{
			return LIIDHDOPCFF;
		}
		set
		{
			LIIDHDOPCFF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JECALPKCGAH
	{
		get
		{
			return ENKHHFMNEDH;
		}
		set
		{
			ENKHHFMNEDH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PPBNFDLCNGJ => CNNEFPMPEFI;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DAPFJEIIMKK => JFDNJEKLCLG;

	[DebuggerNonUserCode]
	public uint LHDBHFGNLEJ
	{
		get
		{
			return JOOJFPNGENP;
		}
		set
		{
			JOOJFPNGENP = value;
		}
	}

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OGCNGGFPIIO
	{
		get
		{
			return ANNHOJBMHIE;
		}
		set
		{
			ANNHOJBMHIE = value;
		}
	}

	[DebuggerNonUserCode]
	public string PCOPKKHMOJD
	{
		get
		{
			return OJELPGFIEOO;
		}
		set
		{
			OJELPGFIEOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint LALDIAJMAIA => MGDMLAGADBO;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint OCHPJOOGPJG => JECALPKCGAH;

	public RepeatedField<uint> MMJMIFMNFJG => PPBNFDLCNGJ;

	public RepeatedField<uint> ACOJEOPHODB => DAPFJEIIMKK;

	public uint PEHPKKFOKGN => LHDBHFGNLEJ;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public uint IEMMBILBLIH => OGCNGGFPIIO;

	public string OMNBNJMNGBI => PCOPKKHMOJD;

	[DebuggerNonUserCode]
	public NDCFLNPBGJO(NDCFLNPBGJO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		LIIDHDOPCFF = FAGMGGJEEDO.LIIDHDOPCFF;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ENKHHFMNEDH = FAGMGGJEEDO.ENKHHFMNEDH;
		CNNEFPMPEFI = FAGMGGJEEDO.CNNEFPMPEFI.Clone();
		JFDNJEKLCLG = FAGMGGJEEDO.JFDNJEKLCLG.Clone();
		JOOJFPNGENP = FAGMGGJEEDO.JOOJFPNGENP;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		ANNHOJBMHIE = FAGMGGJEEDO.ANNHOJBMHIE;
		OJELPGFIEOO = FAGMGGJEEDO.OJELPGFIEOO;
	}

	[DebuggerNonUserCode]
	public bool Equals(NDCFLNPBGJO FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (MGDMLAGADBO != FAGMGGJEEDO.MGDMLAGADBO)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (JECALPKCGAH != FAGMGGJEEDO.JECALPKCGAH)
		{
			return false;
		}
		if (!CNNEFPMPEFI.Equals(FAGMGGJEEDO.CNNEFPMPEFI))
		{
			return false;
		}
		if (!JFDNJEKLCLG.Equals(FAGMGGJEEDO.JFDNJEKLCLG))
		{
			return false;
		}
		if (LHDBHFGNLEJ != FAGMGGJEEDO.LHDBHFGNLEJ)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (OGCNGGFPIIO != FAGMGGJEEDO.OGCNGGFPIIO)
		{
			return false;
		}
		if (PCOPKKHMOJD != FAGMGGJEEDO.PCOPKKHMOJD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public NDCFLNPBGJO Clone()
	{
		return new NDCFLNPBGJO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NDCFLNPBGJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.MGDMLAGADBO != 0)
			{
				MGDMLAGADBO = FAGMGGJEEDO.MGDMLAGADBO;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.JECALPKCGAH != 0)
			{
				JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH;
			}
			CNNEFPMPEFI.Add(FAGMGGJEEDO.CNNEFPMPEFI);
			JFDNJEKLCLG.Add(FAGMGGJEEDO.JFDNJEKLCLG);
			if (FAGMGGJEEDO.LHDBHFGNLEJ != 0)
			{
				LHDBHFGNLEJ = FAGMGGJEEDO.LHDBHFGNLEJ;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.OGCNGGFPIIO != 0)
			{
				OGCNGGFPIIO = FAGMGGJEEDO.OGCNGGFPIIO;
			}
			if (FAGMGGJEEDO.PCOPKKHMOJD.Length != 0)
			{
				PCOPKKHMOJD = FAGMGGJEEDO.PCOPKKHMOJD;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (MGDMLAGADBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MGDMLAGADBO);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (JECALPKCGAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JECALPKCGAH);
		}
		CNNEFPMPEFI.WriteTo(PIDKCNDGKEF, NCPGDDGCMEE);
		JFDNJEKLCLG.WriteTo(PIDKCNDGKEF, GHJGBFHHHFB);
		if (LHDBHFGNLEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LHDBHFGNLEJ);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (OGCNGGFPIIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OGCNGGFPIIO);
		}
		if (PCOPKKHMOJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(PCOPKKHMOJD);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDCFLNPBGJO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (MGDMLAGADBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGDMLAGADBO);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (JECALPKCGAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JECALPKCGAH);
		}
		num += CNNEFPMPEFI.CalculateSize(NCPGDDGCMEE);
		num += JFDNJEKLCLG.CalculateSize(GHJGBFHHHFB);
		if (LHDBHFGNLEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHDBHFGNLEJ);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (OGCNGGFPIIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGCNGGFPIIO);
		}
		if (PCOPKKHMOJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PCOPKKHMOJD);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public NDCFLNPBGJO()
	{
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MGDMLAGADBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JECALPKCGAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				CNNEFPMPEFI.AddEntriesFrom(NJLELAOLJLP, NCPGDDGCMEE);
				break;
			case 56u:
			case 58u:
				JFDNJEKLCLG.AddEntriesFrom(NJLELAOLJLP, GHJGBFHHHFB);
				break;
			case 64u:
				LHDBHFGNLEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				OGCNGGFPIIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				PCOPKKHMOJD = NJLELAOLJLP.ReadString();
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
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (MGDMLAGADBO != 0)
		{
			num ^= MGDMLAGADBO.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (JECALPKCGAH != 0)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		num ^= CNNEFPMPEFI.GetHashCode();
		num ^= JFDNJEKLCLG.GetHashCode();
		if (LHDBHFGNLEJ != 0)
		{
			num ^= LHDBHFGNLEJ.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (OGCNGGFPIIO != 0)
		{
			num ^= OGCNGGFPIIO.GetHashCode();
		}
		if (PCOPKKHMOJD.Length != 0)
		{
			num ^= PCOPKKHMOJD.GetHashCode();
		}
		return num;
	}
}
