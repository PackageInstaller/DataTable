using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ANJGPPHLCLF : FNJFJGIKAEC, IMessage<ANJGPPHLCLF>, IMessage, IEquatable<ANJGPPHLCLF>, IDeepCloneable<ANJGPPHLCLF>
{
	private static readonly MessageParser<ANJGPPHLCLF> MMNJJHHIGGP = new MessageParser<ANJGPPHLCLF>(() => new ANJGPPHLCLF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int CDOKELDFFAG = 3;

	private bool ABAOCBHCHEP;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PNNJJMADLFC = 5;

	private JPKBLHJDOAI IJCJIDOGIDC;

	public const int MJOJOCCODOF = 6;

	private static readonly FieldCodec<uint> JIMAMEGCJMB = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> OKCIGEFNANL = new RepeatedField<uint>();

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int LLMJCBECOLP = 8;

	private uint EMCFGGHMOND;

	[DebuggerNonUserCode]
	public static MessageParser<ANJGPPHLCLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TargetPracticeGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public bool OKOFBOKLICL
	{
		get
		{
			return ABAOCBHCHEP;
		}
		set
		{
			ABAOCBHCHEP = value;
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
	public JPKBLHJDOAI PCGODFCMJED
	{
		get
		{
			return IJCJIDOGIDC;
		}
		set
		{
			IJCJIDOGIDC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MKFKIGOPDGB => OKCIGEFNANL;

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
	public uint BGNGHDPGLFL
	{
		get
		{
			return EMCFGGHMOND;
		}
		set
		{
			EMCFGGHMOND = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public bool DIJPMCDBIFM => OKOFBOKLICL;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI FJJJFBGJMGN => PCGODFCMJED;

	public RepeatedField<uint> FGFDEEDIBAO => MKFKIGOPDGB;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint FEEFMPNHIOM => BGNGHDPGLFL;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (OKOFBOKLICL)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(OKOFBOKLICL);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (IJCJIDOGIDC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PCGODFCMJED);
		}
		OKCIGEFNANL.WriteTo(PIDKCNDGKEF, JIMAMEGCJMB);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (BGNGHDPGLFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BGNGHDPGLFL);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ANJGPPHLCLF FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (OKOFBOKLICL != FAGMGGJEEDO.OKOFBOKLICL)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(PCGODFCMJED, FAGMGGJEEDO.PCGODFCMJED))
		{
			return false;
		}
		if (!OKCIGEFNANL.Equals(FAGMGGJEEDO.OKCIGEFNANL))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (BGNGHDPGLFL != FAGMGGJEEDO.BGNGHDPGLFL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANJGPPHLCLF);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OKOFBOKLICL = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				if (IJCJIDOGIDC == null)
				{
					IJCJIDOGIDC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IJCJIDOGIDC);
				break;
			case 48u:
			case 50u:
				OKCIGEFNANL.AddEntriesFrom(NJLELAOLJLP, JIMAMEGCJMB);
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				BGNGHDPGLFL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public ANJGPPHLCLF(ANJGPPHLCLF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ABAOCBHCHEP = FAGMGGJEEDO.ABAOCBHCHEP;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		PCGODFCMJED = ((FAGMGGJEEDO.IJCJIDOGIDC != null) ? FAGMGGJEEDO.PCGODFCMJED.Clone() : null);
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		EMCFGGHMOND = FAGMGGJEEDO.EMCFGGHMOND;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ANJGPPHLCLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.OKOFBOKLICL)
		{
			OKOFBOKLICL = FAGMGGJEEDO.OKOFBOKLICL;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.IJCJIDOGIDC != null)
		{
			if (IJCJIDOGIDC == null)
			{
				IJCJIDOGIDC = new JPKBLHJDOAI();
			}
			PCGODFCMJED.MergeFrom(FAGMGGJEEDO.PCGODFCMJED);
		}
		OKCIGEFNANL.Add(FAGMGGJEEDO.OKCIGEFNANL);
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.BGNGHDPGLFL != 0)
		{
			BGNGHDPGLFL = FAGMGGJEEDO.BGNGHDPGLFL;
		}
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (OKOFBOKLICL)
		{
			num += 2;
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (IJCJIDOGIDC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PCGODFCMJED);
		}
		num += OKCIGEFNANL.CalculateSize(JIMAMEGCJMB);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (BGNGHDPGLFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGNGHDPGLFL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (OKOFBOKLICL)
		{
			num ^= OKOFBOKLICL.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IJCJIDOGIDC != null)
		{
			num ^= PCGODFCMJED.GetHashCode();
		}
		num ^= OKCIGEFNANL.GetHashCode();
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (BGNGHDPGLFL != 0)
		{
			num ^= BGNGHDPGLFL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ANJGPPHLCLF Clone()
	{
		return new ANJGPPHLCLF(this);
	}

	[DebuggerNonUserCode]
	public ANJGPPHLCLF()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
