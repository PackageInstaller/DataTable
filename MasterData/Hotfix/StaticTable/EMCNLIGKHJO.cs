using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EMCNLIGKHJO : FNJFJGIKAEC, IMessage<EMCNLIGKHJO>, IMessage, IEquatable<EMCNLIGKHJO>, IDeepCloneable<EMCNLIGKHJO>
{
	private static readonly MessageParser<EMCNLIGKHJO> MMNJJHHIGGP = new MessageParser<EMCNLIGKHJO>(() => new EMCNLIGKHJO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OCOGDPOFJIB = 2;

	private uint OOJLOAJKAPJ;

	public const int GNELLPLPLBM = 3;

	private string DKELCPKDLGN = "";

	public const int KAJLDFAOJCO = 4;

	private uint JHJHKODJFGG;

	public const int ENKEAJJFBOI = 5;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int PDCKALFOFBB = 6;

	private static readonly MapField<uint, uint>.Codec EFCPKPDKOFN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> BKKMLHOEOIJ = new MapField<uint, uint>();

	public const int OMCECJLKAKA = 7;

	private static readonly FieldCodec<uint> APEPOACOIOE = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> AOJEBELKCGG = new RepeatedField<uint>();

	public const int NJJKKGFHHHB = 8;

	private JPKBLHJDOAI IGLOPHALBEO;

	[DebuggerNonUserCode]
	public static MessageParser<EMCNLIGKHJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTrainingStageReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KOIMMNKCGEE
	{
		get
		{
			return OOJLOAJKAPJ;
		}
		set
		{
			OOJLOAJKAPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string HMOIJPPIBKP
	{
		get
		{
			return DKELCPKDLGN;
		}
		set
		{
			DKELCPKDLGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NFEIPKBLIIF
	{
		get
		{
			return JHJHKODJFGG;
		}
		set
		{
			JHJHKODJFGG = value;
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
	public MapField<uint, uint> AFMEPJCNMBN => BKKMLHOEOIJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> KLOAHFAOKCP => AOJEBELKCGG;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DDEBGGPJONC => KOIMMNKCGEE;

	public string JILCDOAIGOG => HMOIJPPIBKP;

	public uint AEJEAGFGLIG => NFEIPKBLIIF;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public MapField<uint, uint> IOPGMMMFOBC => AFMEPJCNMBN;

	public RepeatedField<uint> ALIEKLKFKJL => KLOAHFAOKCP;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KOIMMNKCGEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KOIMMNKCGEE);
		}
		if (HMOIJPPIBKP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HMOIJPPIBKP);
		}
		if (NFEIPKBLIIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFEIPKBLIIF);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		num += BKKMLHOEOIJ.CalculateSize(EFCPKPDKOFN);
		num += AOJEBELKCGG.CalculateSize(APEPOACOIOE);
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KOIMMNKCGEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KOIMMNKCGEE);
		}
		if (HMOIJPPIBKP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HMOIJPPIBKP);
		}
		if (NFEIPKBLIIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NFEIPKBLIIF);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		BKKMLHOEOIJ.WriteTo(PIDKCNDGKEF, EFCPKPDKOFN);
		AOJEBELKCGG.WriteTo(PIDKCNDGKEF, APEPOACOIOE);
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMCNLIGKHJO);
	}

	[DebuggerNonUserCode]
	public EMCNLIGKHJO()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KOIMMNKCGEE != 0)
		{
			num ^= KOIMMNKCGEE.GetHashCode();
		}
		if (HMOIJPPIBKP.Length != 0)
		{
			num ^= HMOIJPPIBKP.GetHashCode();
		}
		if (NFEIPKBLIIF != 0)
		{
			num ^= NFEIPKBLIIF.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		num ^= AFMEPJCNMBN.GetHashCode();
		num ^= AOJEBELKCGG.GetHashCode();
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EMCNLIGKHJO Clone()
	{
		return new EMCNLIGKHJO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EMCNLIGKHJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KOIMMNKCGEE != 0)
		{
			KOIMMNKCGEE = FAGMGGJEEDO.KOIMMNKCGEE;
		}
		if (FAGMGGJEEDO.HMOIJPPIBKP.Length != 0)
		{
			HMOIJPPIBKP = FAGMGGJEEDO.HMOIJPPIBKP;
		}
		if (FAGMGGJEEDO.NFEIPKBLIIF != 0)
		{
			NFEIPKBLIIF = FAGMGGJEEDO.NFEIPKBLIIF;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		BKKMLHOEOIJ.Add(FAGMGGJEEDO.BKKMLHOEOIJ);
		AOJEBELKCGG.Add(FAGMGGJEEDO.AOJEBELKCGG);
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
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
			case 16u:
				KOIMMNKCGEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HMOIJPPIBKP = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				NFEIPKBLIIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 50u:
				BKKMLHOEOIJ.AddEntriesFrom(NJLELAOLJLP, EFCPKPDKOFN);
				break;
			case 56u:
			case 58u:
				AOJEBELKCGG.AddEntriesFrom(NJLELAOLJLP, APEPOACOIOE);
				break;
			case 66u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EMCNLIGKHJO FAGMGGJEEDO)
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
		if (KOIMMNKCGEE != FAGMGGJEEDO.KOIMMNKCGEE)
		{
			return false;
		}
		if (HMOIJPPIBKP != FAGMGGJEEDO.HMOIJPPIBKP)
		{
			return false;
		}
		if (NFEIPKBLIIF != FAGMGGJEEDO.NFEIPKBLIIF)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!AFMEPJCNMBN.Equals(FAGMGGJEEDO.AFMEPJCNMBN))
		{
			return false;
		}
		if (!AOJEBELKCGG.Equals(FAGMGGJEEDO.AOJEBELKCGG))
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EMCNLIGKHJO(EMCNLIGKHJO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OOJLOAJKAPJ = FAGMGGJEEDO.OOJLOAJKAPJ;
		DKELCPKDLGN = FAGMGGJEEDO.DKELCPKDLGN;
		JHJHKODJFGG = FAGMGGJEEDO.JHJHKODJFGG;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		BKKMLHOEOIJ = FAGMGGJEEDO.BKKMLHOEOIJ.Clone();
		AOJEBELKCGG = FAGMGGJEEDO.AOJEBELKCGG.Clone();
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
