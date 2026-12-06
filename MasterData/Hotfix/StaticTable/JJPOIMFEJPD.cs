using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJPOIMFEJPD : FNJFJGIKAEC, IMessage<JJPOIMFEJPD>, IMessage, IEquatable<JJPOIMFEJPD>, IDeepCloneable<JJPOIMFEJPD>
{
	private static readonly MessageParser<JJPOIMFEJPD> MMNJJHHIGGP = new MessageParser<JJPOIMFEJPD>(() => new JJPOIMFEJPD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int HFNEDOLDPOE = 4;

	private uint JCJCNHJNLHA;

	public const int DDFDBNDJAMA = 5;

	private uint AJKNLAIIMND;

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int MHMKHLLBLAG = 7;

	private uint BBFMEGMPIEK;

	public const int KDNDIOKOEIB = 8;

	private static readonly MapField<uint, int>.Codec LEGBHHEPBIF = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 66u);

	private readonly MapField<uint, int> CCBJIGCMCBH = new MapField<uint, int>();

	public const int AOJNKPIHEFE = 9;

	private uint FDGGAOHIELE;

	public const int LGJGEALGIBK = 10;

	private static readonly MapField<uint, int>.Codec OEABGNCPDDD = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 82u);

	private readonly MapField<uint, int> JCGGNJMJEHE = new MapField<uint, int>();

	public const int HDCLGHCKMDK = 11;

	private static readonly MapField<uint, int>.Codec DKDDLAIABMG = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 90u);

	private readonly MapField<uint, int> MBOMMMEOAJM = new MapField<uint, int>();

	public const int JHHLCJGFGFF = 12;

	private uint IJLIEBBKJNC;

	public const int EEJIAIANDCM = 13;

	private uint OFIIOLANOMP;

	public const int IDLLMHLIGGB = 14;

	private string IHNHKKPGNIC = "";

	[DebuggerNonUserCode]
	public static MessageParser<JJPOIMFEJPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarSinglequestReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHGJFHDBOKM
	{
		get
		{
			return AJKNLAIIMND;
		}
		set
		{
			AJKNLAIIMND = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public uint KNNDBFKFILB
	{
		get
		{
			return FDGGAOHIELE;
		}
		set
		{
			FDGGAOHIELE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> OOPCDMFNNIE => JCGGNJMJEHE;

	[DebuggerNonUserCode]
	public MapField<uint, int> HNMIPJBHOGF => MBOMMMEOAJM;

	[DebuggerNonUserCode]
	public uint IGEMMEMEMEC
	{
		get
		{
			return IJLIEBBKJNC;
		}
		set
		{
			IJLIEBBKJNC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGMMJGIAPCA
	{
		get
		{
			return OFIIOLANOMP;
		}
		set
		{
			OFIIOLANOMP = value;
		}
	}

	[DebuggerNonUserCode]
	public string FDHPEDPDPII
	{
		get
		{
			return IHNHKKPGNIC;
		}
		set
		{
			IHNHKKPGNIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint KOHNNDEHHJJ => NHGJFHDBOKM;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint IEELGIJIDAL => KKGEHCPMFDC;

	public MapField<uint, int> AGIAEBKPEIM => NLDIEBOKMDP;

	public uint IFPHLBGDADC => KNNDBFKFILB;

	public MapField<uint, int> CFPDINLKEEA => OOPCDMFNNIE;

	public MapField<uint, int> DOPGLHPEPPD => HNMIPJBHOGF;

	public uint KOIOGLNOFPH => IGEMMEMEMEC;

	public uint MFMILBNKCPM => IGMMJGIAPCA;

	public string AMCINFDGPOO => FDHPEDPDPII;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JJPOIMFEJPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.NHGJFHDBOKM != 0)
		{
			NHGJFHDBOKM = FAGMGGJEEDO.NHGJFHDBOKM;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
		{
			KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.KNNDBFKFILB != 0)
		{
			KNNDBFKFILB = FAGMGGJEEDO.KNNDBFKFILB;
		}
		JCGGNJMJEHE.Add(FAGMGGJEEDO.JCGGNJMJEHE);
		MBOMMMEOAJM.Add(FAGMGGJEEDO.MBOMMMEOAJM);
		if (FAGMGGJEEDO.IGEMMEMEMEC != 0)
		{
			IGEMMEMEMEC = FAGMGGJEEDO.IGEMMEMEMEC;
		}
		if (FAGMGGJEEDO.IGMMJGIAPCA != 0)
		{
			IGMMJGIAPCA = FAGMGGJEEDO.IGMMJGIAPCA;
		}
		if (FAGMGGJEEDO.FDHPEDPDPII.Length != 0)
		{
			FDHPEDPDPII = FAGMGGJEEDO.FDHPEDPDPII;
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (NHGJFHDBOKM != 0)
		{
			num ^= NHGJFHDBOKM.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (KNNDBFKFILB != 0)
		{
			num ^= KNNDBFKFILB.GetHashCode();
		}
		num ^= OOPCDMFNNIE.GetHashCode();
		num ^= HNMIPJBHOGF.GetHashCode();
		if (IGEMMEMEMEC != 0)
		{
			num ^= IGEMMEMEMEC.GetHashCode();
		}
		if (IGMMJGIAPCA != 0)
		{
			num ^= IGMMJGIAPCA.GetHashCode();
		}
		if (FDHPEDPDPII.Length != 0)
		{
			num ^= FDHPEDPDPII.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JJPOIMFEJPD(JJPOIMFEJPD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		AJKNLAIIMND = FAGMGGJEEDO.AJKNLAIIMND;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		FDGGAOHIELE = FAGMGGJEEDO.FDGGAOHIELE;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE.Clone();
		MBOMMMEOAJM = FAGMGGJEEDO.MBOMMMEOAJM.Clone();
		IJLIEBBKJNC = FAGMGGJEEDO.IJLIEBBKJNC;
		OFIIOLANOMP = FAGMGGJEEDO.OFIIOLANOMP;
		IHNHKKPGNIC = FAGMGGJEEDO.IHNHKKPGNIC;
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 32u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NHGJFHDBOKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 72u:
				KNNDBFKFILB = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				JCGGNJMJEHE.AddEntriesFrom(NJLELAOLJLP, OEABGNCPDDD);
				break;
			case 90u:
				MBOMMMEOAJM.AddEntriesFrom(NJLELAOLJLP, DKDDLAIABMG);
				break;
			case 96u:
				IGEMMEMEMEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				IGMMJGIAPCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				FDHPEDPDPII = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NHGJFHDBOKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHGJFHDBOKM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (KNNDBFKFILB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNNDBFKFILB);
		}
		num += JCGGNJMJEHE.CalculateSize(OEABGNCPDDD);
		num += MBOMMMEOAJM.CalculateSize(DKDDLAIABMG);
		if (IGEMMEMEMEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGEMMEMEMEC);
		}
		if (IGMMJGIAPCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGMMJGIAPCA);
		}
		if (FDHPEDPDPII.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FDHPEDPDPII);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JJPOIMFEJPD Clone()
	{
		return new JJPOIMFEJPD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JJPOIMFEJPD FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (NHGJFHDBOKM != FAGMGGJEEDO.NHGJFHDBOKM)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (KNNDBFKFILB != FAGMGGJEEDO.KNNDBFKFILB)
		{
			return false;
		}
		if (!OOPCDMFNNIE.Equals(FAGMGGJEEDO.OOPCDMFNNIE))
		{
			return false;
		}
		if (!HNMIPJBHOGF.Equals(FAGMGGJEEDO.HNMIPJBHOGF))
		{
			return false;
		}
		if (IGEMMEMEMEC != FAGMGGJEEDO.IGEMMEMEMEC)
		{
			return false;
		}
		if (IGMMJGIAPCA != FAGMGGJEEDO.IGMMJGIAPCA)
		{
			return false;
		}
		if (FDHPEDPDPII != FAGMGGJEEDO.FDHPEDPDPII)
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (NHGJFHDBOKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NHGJFHDBOKM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (KNNDBFKFILB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KNNDBFKFILB);
		}
		JCGGNJMJEHE.WriteTo(PIDKCNDGKEF, OEABGNCPDDD);
		MBOMMMEOAJM.WriteTo(PIDKCNDGKEF, DKDDLAIABMG);
		if (IGEMMEMEMEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(IGEMMEMEMEC);
		}
		if (IGMMJGIAPCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(IGMMJGIAPCA);
		}
		if (FDHPEDPDPII.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(FDHPEDPDPII);
		}
	}

	[DebuggerNonUserCode]
	public JJPOIMFEJPD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJPOIMFEJPD);
	}
}
