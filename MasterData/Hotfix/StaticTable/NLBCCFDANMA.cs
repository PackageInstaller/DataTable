using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NLBCCFDANMA : FNJFJGIKAEC, IMessage<NLBCCFDANMA>, IMessage, IEquatable<NLBCCFDANMA>, IDeepCloneable<NLBCCFDANMA>
{
	private static readonly MessageParser<NLBCCFDANMA> MMNJJHHIGGP = new MessageParser<NLBCCFDANMA>(() => new NLBCCFDANMA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int OLPDLHNOIFC = 3;

	private static readonly FieldCodec<double> FCCCLKNMELO = FieldCodec.ForDouble(26u);

	private readonly RepeatedField<double> KJIPAGEKEGF = new RepeatedField<double>();

	public const int FFADALLOPFH = 4;

	private static readonly FieldCodec<double> FDHMKMJCNNG = FieldCodec.ForDouble(34u);

	private readonly RepeatedField<double> BFKIJFPFLLB = new RepeatedField<double>();

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<NLBCCFDANMA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LngPointReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<double> PJAPLBCIPOE => KJIPAGEKEGF;

	[DebuggerNonUserCode]
	public RepeatedField<double> FKDFJLILEJC => BFKIJFPFLLB;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<double> ALCKIKOOMPO => PJAPLBCIPOE;

	public RepeatedField<double> AFIFDOPFHNK => FKDFJLILEJC;

	public string HJANMMINPGN => GPCAEFFCAME;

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
		num ^= KJIPAGEKEGF.GetHashCode();
		num ^= BFKIJFPFLLB.GetHashCode();
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLBCCFDANMA FAGMGGJEEDO)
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
			KJIPAGEKEGF.Add(FAGMGGJEEDO.KJIPAGEKEGF);
			BFKIJFPFLLB.Add(FAGMGGJEEDO.BFKIJFPFLLB);
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		KJIPAGEKEGF.WriteTo(PIDKCNDGKEF, FCCCLKNMELO);
		BFKIJFPFLLB.WriteTo(PIDKCNDGKEF, FDHMKMJCNNG);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLBCCFDANMA);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(NLBCCFDANMA FAGMGGJEEDO)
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
		if (!KJIPAGEKEGF.Equals(FAGMGGJEEDO.KJIPAGEKEGF))
		{
			return false;
		}
		if (!BFKIJFPFLLB.Equals(FAGMGGJEEDO.BFKIJFPFLLB))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		num += KJIPAGEKEGF.CalculateSize(FCCCLKNMELO);
		num += BFKIJFPFLLB.CalculateSize(FDHMKMJCNNG);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
			case 25u:
			case 26u:
				KJIPAGEKEGF.AddEntriesFrom(NJLELAOLJLP, FCCCLKNMELO);
				break;
			case 33u:
			case 34u:
				BFKIJFPFLLB.AddEntriesFrom(NJLELAOLJLP, FDHMKMJCNNG);
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NLBCCFDANMA()
	{
	}

	[DebuggerNonUserCode]
	public NLBCCFDANMA Clone()
	{
		return new NLBCCFDANMA(this);
	}

	[DebuggerNonUserCode]
	public NLBCCFDANMA(NLBCCFDANMA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		KJIPAGEKEGF = FAGMGGJEEDO.KJIPAGEKEGF.Clone();
		BFKIJFPFLLB = FAGMGGJEEDO.BFKIJFPFLLB.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}
}
