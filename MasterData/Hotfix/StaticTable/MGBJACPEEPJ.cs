using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MGBJACPEEPJ : FNJFJGIKAEC, IMessage<MGBJACPEEPJ>, IMessage, IEquatable<MGBJACPEEPJ>, IDeepCloneable<MGBJACPEEPJ>
{
	private static readonly MessageParser<MGBJACPEEPJ> MMNJJHHIGGP = new MessageParser<MGBJACPEEPJ>(() => new MGBJACPEEPJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DDDIBKOKHKK = 2;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int KCGDNOCNBBH = 3;

	private string DOKJBIJLMIO = "";

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int MMBEKDPOBDJ = 5;

	private static readonly FieldCodec<uint> JJNNPNCFICM = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> DMNLGKCFFGL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MGBJACPEEPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRepositoryCategoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public string HPFAPHKLHBK
	{
		get
		{
			return DOKJBIJLMIO;
		}
		set
		{
			DOKJBIJLMIO = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<uint> LDDHHGFEBBI => DMNLGKCFFGL;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public string OBLPCHACMBB => HPFAPHKLHBK;

	public string HJANMMINPGN => GPCAEFFCAME;

	public RepeatedField<uint> GFJBMGCOCDC => LDDHHGFEBBI;

	[DebuggerNonUserCode]
	public bool Equals(MGBJACPEEPJ FAGMGGJEEDO)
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
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (HPFAPHKLHBK != FAGMGGJEEDO.HPFAPHKLHBK)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!DMNLGKCFFGL.Equals(FAGMGGJEEDO.DMNLGKCFFGL))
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
			case 18u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 26u:
				HPFAPHKLHBK = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 40u:
			case 42u:
				DMNLGKCFFGL.AddEntriesFrom(NJLELAOLJLP, JJNNPNCFICM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MGBJACPEEPJ(MGBJACPEEPJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		DOKJBIJLMIO = FAGMGGJEEDO.DOKJBIJLMIO;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		DMNLGKCFFGL = FAGMGGJEEDO.DMNLGKCFFGL.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (HPFAPHKLHBK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HPFAPHKLHBK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		DMNLGKCFFGL.WriteTo(PIDKCNDGKEF, JJNNPNCFICM);
	}

	[DebuggerNonUserCode]
	public MGBJACPEEPJ Clone()
	{
		return new MGBJACPEEPJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGBJACPEEPJ);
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
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (HPFAPHKLHBK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HPFAPHKLHBK);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num + DMNLGKCFFGL.CalculateSize(JJNNPNCFICM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGBJACPEEPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.HPFAPHKLHBK.Length != 0)
		{
			HPFAPHKLHBK = FAGMGGJEEDO.HPFAPHKLHBK;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		DMNLGKCFFGL.Add(FAGMGGJEEDO.DMNLGKCFFGL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (HPFAPHKLHBK.Length != 0)
		{
			num ^= HPFAPHKLHBK.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num ^ DMNLGKCFFGL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MGBJACPEEPJ()
	{
	}
}
