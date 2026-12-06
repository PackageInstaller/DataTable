using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HEJNPPNGCGB : FNJFJGIKAEC, IMessage<HEJNPPNGCGB>, IMessage, IEquatable<HEJNPPNGCGB>, IDeepCloneable<HEJNPPNGCGB>
{
	private static readonly MessageParser<HEJNPPNGCGB> MMNJJHHIGGP = new MessageParser<HEJNPPNGCGB>(() => new HEJNPPNGCGB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KONLBBJILLL = 2;

	private uint NOFGHPGMGED;

	public const int KNFKEMIMAKJ = 3;

	private uint INIKPGNNPIB;

	public const int OCCKDENGBFJ = 4;

	private string KNINCNNGGLL = "";

	public const int NGEEHAJADEK = 5;

	private uint KNKLGJNIBBP;

	public const int FLMEDHFLOHE = 6;

	private string KGMJLOLJOGK = "";

	public const int JCNLAJELEIA = 7;

	private static readonly FieldCodec<uint> LANIACBBMHL = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> GAOGFOMMBDA = new RepeatedField<uint>();

	public const int PCONFBLLKLI = 8;

	private bool BDGLBKNHIKP;

	[DebuggerNonUserCode]
	public static MessageParser<HEJNPPNGCGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeAvatarActReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMAPAFHFMIK
	{
		get
		{
			return NOFGHPGMGED;
		}
		set
		{
			NOFGHPGMGED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CKDHEAJMPMI
	{
		get
		{
			return INIKPGNNPIB;
		}
		set
		{
			INIKPGNNPIB = value;
		}
	}

	[DebuggerNonUserCode]
	public string BDMJIKFEPGI
	{
		get
		{
			return KNINCNNGGLL;
		}
		set
		{
			KNINCNNGGLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OCACJCALONG
	{
		get
		{
			return KNKLGJNIBBP;
		}
		set
		{
			KNKLGJNIBBP = value;
		}
	}

	[DebuggerNonUserCode]
	public string DCCHALOLABO
	{
		get
		{
			return KGMJLOLJOGK;
		}
		set
		{
			KGMJLOLJOGK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ODFNNDKHJOC => GAOGFOMMBDA;

	[DebuggerNonUserCode]
	public bool ILJAGGEBBPE
	{
		get
		{
			return BDGLBKNHIKP;
		}
		set
		{
			BDGLBKNHIKP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OBLCBPDOBOI => OMAPAFHFMIK;

	public uint KGPAJGNMILN => CKDHEAJMPMI;

	public string IDBCAKBKFMN => BDMJIKFEPGI;

	public uint GCGBHEGOKCF => OCACJCALONG;

	public string ODJIGFLBPAH => DCCHALOLABO;

	public RepeatedField<uint> AJKJLCIDBCL => ODFNNDKHJOC;

	public bool EIJJJNEBLLN => ILJAGGEBBPE;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMAPAFHFMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMAPAFHFMIK);
		}
		if (CKDHEAJMPMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CKDHEAJMPMI);
		}
		if (BDMJIKFEPGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BDMJIKFEPGI);
		}
		if (OCACJCALONG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OCACJCALONG);
		}
		if (DCCHALOLABO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DCCHALOLABO);
		}
		GAOGFOMMBDA.WriteTo(PIDKCNDGKEF, LANIACBBMHL);
		if (ILJAGGEBBPE)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(ILJAGGEBBPE);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HEJNPPNGCGB Clone()
	{
		return new HEJNPPNGCGB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HEJNPPNGCGB FAGMGGJEEDO)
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
		if (OMAPAFHFMIK != FAGMGGJEEDO.OMAPAFHFMIK)
		{
			return false;
		}
		if (CKDHEAJMPMI != FAGMGGJEEDO.CKDHEAJMPMI)
		{
			return false;
		}
		if (BDMJIKFEPGI != FAGMGGJEEDO.BDMJIKFEPGI)
		{
			return false;
		}
		if (OCACJCALONG != FAGMGGJEEDO.OCACJCALONG)
		{
			return false;
		}
		if (DCCHALOLABO != FAGMGGJEEDO.DCCHALOLABO)
		{
			return false;
		}
		if (!GAOGFOMMBDA.Equals(FAGMGGJEEDO.GAOGFOMMBDA))
		{
			return false;
		}
		if (ILJAGGEBBPE != FAGMGGJEEDO.ILJAGGEBBPE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMAPAFHFMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMAPAFHFMIK);
		}
		if (CKDHEAJMPMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKDHEAJMPMI);
		}
		if (BDMJIKFEPGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BDMJIKFEPGI);
		}
		if (OCACJCALONG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCACJCALONG);
		}
		if (DCCHALOLABO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCCHALOLABO);
		}
		num += GAOGFOMMBDA.CalculateSize(LANIACBBMHL);
		if (ILJAGGEBBPE)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HEJNPPNGCGB(HEJNPPNGCGB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NOFGHPGMGED = FAGMGGJEEDO.NOFGHPGMGED;
		INIKPGNNPIB = FAGMGGJEEDO.INIKPGNNPIB;
		KNINCNNGGLL = FAGMGGJEEDO.KNINCNNGGLL;
		KNKLGJNIBBP = FAGMGGJEEDO.KNKLGJNIBBP;
		KGMJLOLJOGK = FAGMGGJEEDO.KGMJLOLJOGK;
		GAOGFOMMBDA = FAGMGGJEEDO.GAOGFOMMBDA.Clone();
		BDGLBKNHIKP = FAGMGGJEEDO.BDGLBKNHIKP;
	}

	[DebuggerNonUserCode]
	public HEJNPPNGCGB()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEJNPPNGCGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMAPAFHFMIK != 0)
			{
				OMAPAFHFMIK = FAGMGGJEEDO.OMAPAFHFMIK;
			}
			if (FAGMGGJEEDO.CKDHEAJMPMI != 0)
			{
				CKDHEAJMPMI = FAGMGGJEEDO.CKDHEAJMPMI;
			}
			if (FAGMGGJEEDO.BDMJIKFEPGI.Length != 0)
			{
				BDMJIKFEPGI = FAGMGGJEEDO.BDMJIKFEPGI;
			}
			if (FAGMGGJEEDO.OCACJCALONG != 0)
			{
				OCACJCALONG = FAGMGGJEEDO.OCACJCALONG;
			}
			if (FAGMGGJEEDO.DCCHALOLABO.Length != 0)
			{
				DCCHALOLABO = FAGMGGJEEDO.DCCHALOLABO;
			}
			GAOGFOMMBDA.Add(FAGMGGJEEDO.GAOGFOMMBDA);
			if (FAGMGGJEEDO.ILJAGGEBBPE)
			{
				ILJAGGEBBPE = FAGMGGJEEDO.ILJAGGEBBPE;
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
		if (OMAPAFHFMIK != 0)
		{
			num ^= OMAPAFHFMIK.GetHashCode();
		}
		if (CKDHEAJMPMI != 0)
		{
			num ^= CKDHEAJMPMI.GetHashCode();
		}
		if (BDMJIKFEPGI.Length != 0)
		{
			num ^= BDMJIKFEPGI.GetHashCode();
		}
		if (OCACJCALONG != 0)
		{
			num ^= OCACJCALONG.GetHashCode();
		}
		if (DCCHALOLABO.Length != 0)
		{
			num ^= DCCHALOLABO.GetHashCode();
		}
		num ^= GAOGFOMMBDA.GetHashCode();
		if (ILJAGGEBBPE)
		{
			num ^= ILJAGGEBBPE.GetHashCode();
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
				OMAPAFHFMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CKDHEAJMPMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BDMJIKFEPGI = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				OCACJCALONG = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				DCCHALOLABO = NJLELAOLJLP.ReadString();
				break;
			case 56u:
			case 58u:
				GAOGFOMMBDA.AddEntriesFrom(NJLELAOLJLP, LANIACBBMHL);
				break;
			case 64u:
				ILJAGGEBBPE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEJNPPNGCGB);
	}
}
