using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AEGAPKJHEHC : FNJFJGIKAEC, IMessage<AEGAPKJHEHC>, IMessage, IEquatable<AEGAPKJHEHC>, IDeepCloneable<AEGAPKJHEHC>
{
	private static readonly MessageParser<AEGAPKJHEHC> MMNJJHHIGGP = new MessageParser<AEGAPKJHEHC>(() => new AEGAPKJHEHC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int MMBEKDPOBDJ = 3;

	private static readonly FieldCodec<uint> JJNNPNCFICM = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DMNLGKCFFGL = new RepeatedField<uint>();

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int LLKCMLOGOJJ = 6;

	private string NBFCIDDEGOD = "";

	public const int OLPFPJJEJFB = 7;

	private static readonly FieldCodec<uint> HKDEBJFAEJM = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> EMIGAAMDPJO = new RepeatedField<uint>();

	public const int GMEHMENAJJF = 8;

	private uint AJIIIOMNMFG;

	[DebuggerNonUserCode]
	public static MessageParser<AEGAPKJHEHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OutfitCollectionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> LDDHHGFEBBI => DMNLGKCFFGL;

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
	public string MJOAABAJNGP
	{
		get
		{
			return NBFCIDDEGOD;
		}
		set
		{
			NBFCIDDEGOD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> COAHHEFIFAA => EMIGAAMDPJO;

	[DebuggerNonUserCode]
	public uint EMPOKACGGIL
	{
		get
		{
			return AJIIIOMNMFG;
		}
		set
		{
			AJIIIOMNMFG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> GFJBMGCOCDC => LDDHHGFEBBI;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string OHJFIOCNMOI => MJOAABAJNGP;

	public RepeatedField<uint> KCEPAOONDPK => COAHHEFIFAA;

	public uint CPOBCKGEGEK => EMPOKACGGIL;

	[DebuggerNonUserCode]
	public AEGAPKJHEHC()
	{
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
		num ^= DMNLGKCFFGL.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (MJOAABAJNGP.Length != 0)
		{
			num ^= MJOAABAJNGP.GetHashCode();
		}
		num ^= EMIGAAMDPJO.GetHashCode();
		if (EMPOKACGGIL != 0)
		{
			num ^= EMPOKACGGIL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AEGAPKJHEHC Clone()
	{
		return new AEGAPKJHEHC(this);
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
		num += DMNLGKCFFGL.CalculateSize(JJNNPNCFICM);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (MJOAABAJNGP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MJOAABAJNGP);
		}
		num += EMIGAAMDPJO.CalculateSize(HKDEBJFAEJM);
		if (EMPOKACGGIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMPOKACGGIL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AEGAPKJHEHC(AEGAPKJHEHC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		DMNLGKCFFGL = FAGMGGJEEDO.DMNLGKCFFGL.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		NBFCIDDEGOD = FAGMGGJEEDO.NBFCIDDEGOD;
		EMIGAAMDPJO = FAGMGGJEEDO.EMIGAAMDPJO.Clone();
		AJIIIOMNMFG = FAGMGGJEEDO.AJIIIOMNMFG;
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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				DMNLGKCFFGL.AddEntriesFrom(NJLELAOLJLP, JJNNPNCFICM);
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				MJOAABAJNGP = NJLELAOLJLP.ReadString();
				break;
			case 56u:
			case 58u:
				EMIGAAMDPJO.AddEntriesFrom(NJLELAOLJLP, HKDEBJFAEJM);
				break;
			case 64u:
				EMPOKACGGIL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEGAPKJHEHC);
	}

	[DebuggerNonUserCode]
	public bool Equals(AEGAPKJHEHC FAGMGGJEEDO)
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
		if (!DMNLGKCFFGL.Equals(FAGMGGJEEDO.DMNLGKCFFGL))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (MJOAABAJNGP != FAGMGGJEEDO.MJOAABAJNGP)
		{
			return false;
		}
		if (!EMIGAAMDPJO.Equals(FAGMGGJEEDO.EMIGAAMDPJO))
		{
			return false;
		}
		if (EMPOKACGGIL != FAGMGGJEEDO.EMPOKACGGIL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEGAPKJHEHC FAGMGGJEEDO)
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
		DMNLGKCFFGL.Add(FAGMGGJEEDO.DMNLGKCFFGL);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.MJOAABAJNGP.Length != 0)
		{
			MJOAABAJNGP = FAGMGGJEEDO.MJOAABAJNGP;
		}
		EMIGAAMDPJO.Add(FAGMGGJEEDO.EMIGAAMDPJO);
		if (FAGMGGJEEDO.EMPOKACGGIL != 0)
		{
			EMPOKACGGIL = FAGMGGJEEDO.EMPOKACGGIL;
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		DMNLGKCFFGL.WriteTo(PIDKCNDGKEF, JJNNPNCFICM);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (MJOAABAJNGP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MJOAABAJNGP);
		}
		EMIGAAMDPJO.WriteTo(PIDKCNDGKEF, HKDEBJFAEJM);
		if (EMPOKACGGIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EMPOKACGGIL);
		}
	}
}
