using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CMJOKLBDPIE : FNJFJGIKAEC, IMessage<CMJOKLBDPIE>, IMessage, IEquatable<CMJOKLBDPIE>, IDeepCloneable<CMJOKLBDPIE>
{
	private static readonly MessageParser<CMJOKLBDPIE> MMNJJHHIGGP = new MessageParser<CMJOKLBDPIE>(() => new CMJOKLBDPIE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int OAPJNMMNDOK = 3;

	private string LOFNMDBCKHL = "";

	public const int FJNELDFKDDD = 4;

	private uint AJODKCOPJFF;

	public const int LKJBOHBJDDL = 5;

	private static readonly FieldCodec<uint> KPIPBIJNLNA = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KPCIJCJDFAF = new RepeatedField<uint>();

	public const int MLCGFAJFNIB = 6;

	private static readonly FieldCodec<uint> LGLMMDHMOCA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> BLKPFODIJDC = new RepeatedField<uint>();

	public const int KCPKKFPMFJL = 7;

	private uint LJCCHEBFLLM;

	public const int NONFAGHJLDF = 8;

	private uint HCANEECPFOH;

	public const int LGHKONJDBJI = 9;

	private uint CHAMIIKJOOM;

	public const int JADBGMFBMLA = 10;

	private uint MFAOACIDJKP;

	public const int PFEOLANIEIO = 11;

	private static readonly FieldCodec<uint> DFCLDLOKEMK = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> OLIPKAMPHLN = new RepeatedField<uint>();

	public const int NFPIJHJIGPE = 12;

	private uint CMINIJJGPBC;

	[DebuggerNonUserCode]
	public static MessageParser<CMJOKLBDPIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormBranchstateReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CINPMBKOLKC
	{
		get
		{
			return LOFNMDBCKHL;
		}
		set
		{
			LOFNMDBCKHL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JNPEDGFHPJI
	{
		get
		{
			return AJODKCOPJFF;
		}
		set
		{
			AJODKCOPJFF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MGABEAPAFGK => KPCIJCJDFAF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FIFMOIOMPAH => BLKPFODIJDC;

	[DebuggerNonUserCode]
	public uint HAHLOENHEBP
	{
		get
		{
			return LJCCHEBFLLM;
		}
		set
		{
			LJCCHEBFLLM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKFLAKIHCOI
	{
		get
		{
			return HCANEECPFOH;
		}
		set
		{
			HCANEECPFOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NKFHFODFBEO
	{
		get
		{
			return CHAMIIKJOOM;
		}
		set
		{
			CHAMIIKJOOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJNLKPLNNJM
	{
		get
		{
			return MFAOACIDJKP;
		}
		set
		{
			MFAOACIDJKP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ACKKEJFBADC => OLIPKAMPHLN;

	[DebuggerNonUserCode]
	public uint PLMGFKOPKEE
	{
		get
		{
			return CMINIJJGPBC;
		}
		set
		{
			CMINIJJGPBC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string FILBFCLNIPC => CINPMBKOLKC;

	public uint BOPDNFMCHIN => JNPEDGFHPJI;

	public RepeatedField<uint> JMMBENJGPIG => MGABEAPAFGK;

	public RepeatedField<uint> NIKOKHEJKPD => FIFMOIOMPAH;

	public uint PLOGCIKLLKL => HAHLOENHEBP;

	public uint OIJFNHBDBHH => KKFLAKIHCOI;

	public uint LPPEHCCKDJN => NKFHFODFBEO;

	public uint FKFOLIDFHOK => KJNLKPLNNJM;

	public RepeatedField<uint> JFNDJMMLDHM => ACKKEJFBADC;

	public uint MOKLMJKIJDC => PLMGFKOPKEE;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CMJOKLBDPIE Clone()
	{
		return new CMJOKLBDPIE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CMJOKLBDPIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.CINPMBKOLKC.Length != 0)
			{
				CINPMBKOLKC = FAGMGGJEEDO.CINPMBKOLKC;
			}
			if (FAGMGGJEEDO.JNPEDGFHPJI != 0)
			{
				JNPEDGFHPJI = FAGMGGJEEDO.JNPEDGFHPJI;
			}
			KPCIJCJDFAF.Add(FAGMGGJEEDO.KPCIJCJDFAF);
			BLKPFODIJDC.Add(FAGMGGJEEDO.BLKPFODIJDC);
			if (FAGMGGJEEDO.HAHLOENHEBP != 0)
			{
				HAHLOENHEBP = FAGMGGJEEDO.HAHLOENHEBP;
			}
			if (FAGMGGJEEDO.KKFLAKIHCOI != 0)
			{
				KKFLAKIHCOI = FAGMGGJEEDO.KKFLAKIHCOI;
			}
			if (FAGMGGJEEDO.NKFHFODFBEO != 0)
			{
				NKFHFODFBEO = FAGMGGJEEDO.NKFHFODFBEO;
			}
			if (FAGMGGJEEDO.KJNLKPLNNJM != 0)
			{
				KJNLKPLNNJM = FAGMGGJEEDO.KJNLKPLNNJM;
			}
			OLIPKAMPHLN.Add(FAGMGGJEEDO.OLIPKAMPHLN);
			if (FAGMGGJEEDO.PLMGFKOPKEE != 0)
			{
				PLMGFKOPKEE = FAGMGGJEEDO.PLMGFKOPKEE;
			}
		}
	}

	[DebuggerNonUserCode]
	public CMJOKLBDPIE()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CINPMBKOLKC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CINPMBKOLKC);
		}
		if (JNPEDGFHPJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JNPEDGFHPJI);
		}
		KPCIJCJDFAF.WriteTo(PIDKCNDGKEF, KPIPBIJNLNA);
		BLKPFODIJDC.WriteTo(PIDKCNDGKEF, LGLMMDHMOCA);
		if (HAHLOENHEBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HAHLOENHEBP);
		}
		if (KKFLAKIHCOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KKFLAKIHCOI);
		}
		if (NKFHFODFBEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NKFHFODFBEO);
		}
		if (KJNLKPLNNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KJNLKPLNNJM);
		}
		OLIPKAMPHLN.WriteTo(PIDKCNDGKEF, DFCLDLOKEMK);
		if (PLMGFKOPKEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(PLMGFKOPKEE);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				CINPMBKOLKC = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				JNPEDGFHPJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				KPCIJCJDFAF.AddEntriesFrom(NJLELAOLJLP, KPIPBIJNLNA);
				break;
			case 48u:
			case 50u:
				BLKPFODIJDC.AddEntriesFrom(NJLELAOLJLP, LGLMMDHMOCA);
				break;
			case 56u:
				HAHLOENHEBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KKFLAKIHCOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NKFHFODFBEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KJNLKPLNNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				OLIPKAMPHLN.AddEntriesFrom(NJLELAOLJLP, DFCLDLOKEMK);
				break;
			case 96u:
				PLMGFKOPKEE = NJLELAOLJLP.ReadUInt32();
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CINPMBKOLKC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CINPMBKOLKC);
		}
		if (JNPEDGFHPJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNPEDGFHPJI);
		}
		num += KPCIJCJDFAF.CalculateSize(KPIPBIJNLNA);
		num += BLKPFODIJDC.CalculateSize(LGLMMDHMOCA);
		if (HAHLOENHEBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAHLOENHEBP);
		}
		if (KKFLAKIHCOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKFLAKIHCOI);
		}
		if (NKFHFODFBEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKFHFODFBEO);
		}
		if (KJNLKPLNNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJNLKPLNNJM);
		}
		num += OLIPKAMPHLN.CalculateSize(DFCLDLOKEMK);
		if (PLMGFKOPKEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLMGFKOPKEE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMJOKLBDPIE);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CINPMBKOLKC.Length != 0)
		{
			num ^= CINPMBKOLKC.GetHashCode();
		}
		if (JNPEDGFHPJI != 0)
		{
			num ^= JNPEDGFHPJI.GetHashCode();
		}
		num ^= KPCIJCJDFAF.GetHashCode();
		num ^= BLKPFODIJDC.GetHashCode();
		if (HAHLOENHEBP != 0)
		{
			num ^= HAHLOENHEBP.GetHashCode();
		}
		if (KKFLAKIHCOI != 0)
		{
			num ^= KKFLAKIHCOI.GetHashCode();
		}
		if (NKFHFODFBEO != 0)
		{
			num ^= NKFHFODFBEO.GetHashCode();
		}
		if (KJNLKPLNNJM != 0)
		{
			num ^= KJNLKPLNNJM.GetHashCode();
		}
		num ^= OLIPKAMPHLN.GetHashCode();
		if (PLMGFKOPKEE != 0)
		{
			num ^= PLMGFKOPKEE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CMJOKLBDPIE(CMJOKLBDPIE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LOFNMDBCKHL = FAGMGGJEEDO.LOFNMDBCKHL;
		AJODKCOPJFF = FAGMGGJEEDO.AJODKCOPJFF;
		KPCIJCJDFAF = FAGMGGJEEDO.KPCIJCJDFAF.Clone();
		BLKPFODIJDC = FAGMGGJEEDO.BLKPFODIJDC.Clone();
		LJCCHEBFLLM = FAGMGGJEEDO.LJCCHEBFLLM;
		HCANEECPFOH = FAGMGGJEEDO.HCANEECPFOH;
		CHAMIIKJOOM = FAGMGGJEEDO.CHAMIIKJOOM;
		MFAOACIDJKP = FAGMGGJEEDO.MFAOACIDJKP;
		OLIPKAMPHLN = FAGMGGJEEDO.OLIPKAMPHLN.Clone();
		CMINIJJGPBC = FAGMGGJEEDO.CMINIJJGPBC;
	}

	[DebuggerNonUserCode]
	public bool Equals(CMJOKLBDPIE FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CINPMBKOLKC != FAGMGGJEEDO.CINPMBKOLKC)
		{
			return false;
		}
		if (JNPEDGFHPJI != FAGMGGJEEDO.JNPEDGFHPJI)
		{
			return false;
		}
		if (!KPCIJCJDFAF.Equals(FAGMGGJEEDO.KPCIJCJDFAF))
		{
			return false;
		}
		if (!BLKPFODIJDC.Equals(FAGMGGJEEDO.BLKPFODIJDC))
		{
			return false;
		}
		if (HAHLOENHEBP != FAGMGGJEEDO.HAHLOENHEBP)
		{
			return false;
		}
		if (KKFLAKIHCOI != FAGMGGJEEDO.KKFLAKIHCOI)
		{
			return false;
		}
		if (NKFHFODFBEO != FAGMGGJEEDO.NKFHFODFBEO)
		{
			return false;
		}
		if (KJNLKPLNNJM != FAGMGGJEEDO.KJNLKPLNNJM)
		{
			return false;
		}
		if (!OLIPKAMPHLN.Equals(FAGMGGJEEDO.OLIPKAMPHLN))
		{
			return false;
		}
		if (PLMGFKOPKEE != FAGMGGJEEDO.PLMGFKOPKEE)
		{
			return false;
		}
		return true;
	}
}
