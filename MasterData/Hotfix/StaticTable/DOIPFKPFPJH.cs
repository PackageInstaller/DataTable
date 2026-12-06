using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DOIPFKPFPJH : FNJFJGIKAEC, IMessage<DOIPFKPFPJH>, IMessage, IEquatable<DOIPFKPFPJH>, IDeepCloneable<DOIPFKPFPJH>
{
	private static readonly MessageParser<DOIPFKPFPJH> MMNJJHHIGGP = new MessageParser<DOIPFKPFPJH>(() => new DOIPFKPFPJH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ODMLCPHIJOB = 2;

	private uint GBKLACOMLBN;

	public const int LHJHACECOLI = 3;

	private string LHHAJFIJJEM = "";

	public const int BBDJJICJJPA = 4;

	private uint NEMJJPOCKBM;

	public const int KLMBHFGGBGL = 5;

	private uint ILMJGEDPJPN;

	public const int HEJDNPFJAJD = 6;

	private static readonly MapField<uint, uint>.Codec EKMDINMFCGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> OMGJGEFHFGD = new MapField<uint, uint>();

	public const int FJBNKAOHKNA = 7;

	private uint FAHNCEHKIIN;

	[DebuggerNonUserCode]
	public static MessageParser<DOIPFKPFPJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalPreRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GBJCGLDIBON
	{
		get
		{
			return GBKLACOMLBN;
		}
		set
		{
			GBKLACOMLBN = value;
		}
	}

	[DebuggerNonUserCode]
	public string MCBCOCPFDOG
	{
		get
		{
			return LHHAJFIJJEM;
		}
		set
		{
			LHHAJFIJJEM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CIBOJMJBJNJ
	{
		get
		{
			return NEMJJPOCKBM;
		}
		set
		{
			NEMJJPOCKBM = value;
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
	public MapField<uint, uint> BAAFFGEDLBK => OMGJGEFHFGD;

	[DebuggerNonUserCode]
	public uint PKNKELPGNKM
	{
		get
		{
			return FAHNCEHKIIN;
		}
		set
		{
			FAHNCEHKIIN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NNOIDBNBAEH => GBJCGLDIBON;

	public string PNPJOMIPCBD => MCBCOCPFDOG;

	public uint KBHJLPGODFN => CIBOJMJBJNJ;

	public uint HBKAGACFDJP => JANBCAGKDBA;

	public MapField<uint, uint> EMPMEEGDDMO => BAAFFGEDLBK;

	public uint LDHPBAIGAGN => PKNKELPGNKM;

	[DebuggerNonUserCode]
	public bool Equals(DOIPFKPFPJH FAGMGGJEEDO)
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
		if (GBJCGLDIBON != FAGMGGJEEDO.GBJCGLDIBON)
		{
			return false;
		}
		if (MCBCOCPFDOG != FAGMGGJEEDO.MCBCOCPFDOG)
		{
			return false;
		}
		if (CIBOJMJBJNJ != FAGMGGJEEDO.CIBOJMJBJNJ)
		{
			return false;
		}
		if (JANBCAGKDBA != FAGMGGJEEDO.JANBCAGKDBA)
		{
			return false;
		}
		if (!BAAFFGEDLBK.Equals(FAGMGGJEEDO.BAAFFGEDLBK))
		{
			return false;
		}
		if (PKNKELPGNKM != FAGMGGJEEDO.PKNKELPGNKM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DOIPFKPFPJH(DOIPFKPFPJH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GBKLACOMLBN = FAGMGGJEEDO.GBKLACOMLBN;
		LHHAJFIJJEM = FAGMGGJEEDO.LHHAJFIJJEM;
		NEMJJPOCKBM = FAGMGGJEEDO.NEMJJPOCKBM;
		ILMJGEDPJPN = FAGMGGJEEDO.ILMJGEDPJPN;
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
		FAHNCEHKIIN = FAGMGGJEEDO.FAHNCEHKIIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GBJCGLDIBON != 0)
		{
			num ^= GBJCGLDIBON.GetHashCode();
		}
		if (MCBCOCPFDOG.Length != 0)
		{
			num ^= MCBCOCPFDOG.GetHashCode();
		}
		if (CIBOJMJBJNJ != 0)
		{
			num ^= CIBOJMJBJNJ.GetHashCode();
		}
		if (JANBCAGKDBA != 0)
		{
			num ^= JANBCAGKDBA.GetHashCode();
		}
		num ^= BAAFFGEDLBK.GetHashCode();
		if (PKNKELPGNKM != 0)
		{
			num ^= PKNKELPGNKM.GetHashCode();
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
			case 16u:
				GBJCGLDIBON = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MCBCOCPFDOG = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				CIBOJMJBJNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JANBCAGKDBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OMGJGEFHFGD.AddEntriesFrom(NJLELAOLJLP, EKMDINMFCGK);
				break;
			case 56u:
				PKNKELPGNKM = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (GBJCGLDIBON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GBJCGLDIBON);
		}
		if (MCBCOCPFDOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MCBCOCPFDOG);
		}
		if (CIBOJMJBJNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JANBCAGKDBA);
		}
		OMGJGEFHFGD.WriteTo(PIDKCNDGKEF, EKMDINMFCGK);
		if (PKNKELPGNKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PKNKELPGNKM);
		}
	}

	[DebuggerNonUserCode]
	public DOIPFKPFPJH()
	{
	}

	[DebuggerNonUserCode]
	public DOIPFKPFPJH Clone()
	{
		return new DOIPFKPFPJH(this);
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
		if (GBJCGLDIBON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBJCGLDIBON);
		}
		if (MCBCOCPFDOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCBCOCPFDOG);
		}
		if (CIBOJMJBJNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIBOJMJBJNJ);
		}
		if (JANBCAGKDBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANBCAGKDBA);
		}
		num += OMGJGEFHFGD.CalculateSize(EKMDINMFCGK);
		if (PKNKELPGNKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKNKELPGNKM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DOIPFKPFPJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GBJCGLDIBON != 0)
			{
				GBJCGLDIBON = FAGMGGJEEDO.GBJCGLDIBON;
			}
			if (FAGMGGJEEDO.MCBCOCPFDOG.Length != 0)
			{
				MCBCOCPFDOG = FAGMGGJEEDO.MCBCOCPFDOG;
			}
			if (FAGMGGJEEDO.CIBOJMJBJNJ != 0)
			{
				CIBOJMJBJNJ = FAGMGGJEEDO.CIBOJMJBJNJ;
			}
			if (FAGMGGJEEDO.JANBCAGKDBA != 0)
			{
				JANBCAGKDBA = FAGMGGJEEDO.JANBCAGKDBA;
			}
			OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
			if (FAGMGGJEEDO.PKNKELPGNKM != 0)
			{
				PKNKELPGNKM = FAGMGGJEEDO.PKNKELPGNKM;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOIPFKPFPJH);
	}
}
