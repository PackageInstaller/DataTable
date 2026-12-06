using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ODAEGNGHOJG : FNJFJGIKAEC, IMessage<ODAEGNGHOJG>, IMessage, IEquatable<ODAEGNGHOJG>, IDeepCloneable<ODAEGNGHOJG>
{
	private static readonly MessageParser<ODAEGNGHOJG> MMNJJHHIGGP = new MessageParser<ODAEGNGHOJG>(() => new ODAEGNGHOJG());

	public const int DMKFAHEMFBL = 1;

	private uint BGHFHPGJCHI;

	public const int FGLNKOMNFAA = 2;

	private JPKBLHJDOAI FCOJBMPHJFD;

	public const int OAGMJJIGLHF = 3;

	private string EMPOALIKOMG = "";

	public const int ENKEAJJFBOI = 4;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int LGIHDGMONIJ = 5;

	private static readonly FieldCodec<uint> HNIDAPCFODH = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CINBABBIKHJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ODAEGNGHOJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookModifierReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AFGFCCFFEFI
	{
		get
		{
			return BGHFHPGJCHI;
		}
		set
		{
			BGHFHPGJCHI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CLEPCENDDDA
	{
		get
		{
			return FCOJBMPHJFD;
		}
		set
		{
			FCOJBMPHJFD = value;
		}
	}

	[DebuggerNonUserCode]
	public string MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<uint> NOHHKBLJFPM => CINBABBIKHJ;

	public uint CJBMPKBMIOI => AFGFCCFFEFI;

	public JPKBLHJDOAI DOBECFGDNCH => CLEPCENDDDA;

	public string MOELFJNGPDD => MCECGOJNAPA;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public RepeatedField<uint> KHCLLNAPLNJ => NOHHKBLJFPM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AFGFCCFFEFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AFGFCCFFEFI);
		}
		if (FCOJBMPHJFD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CLEPCENDDDA);
		}
		if (MCECGOJNAPA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCECGOJNAPA);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		return num + CINBABBIKHJ.CalculateSize(HNIDAPCFODH);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODAEGNGHOJG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AFGFCCFFEFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AFGFCCFFEFI);
		}
		if (FCOJBMPHJFD != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(CLEPCENDDDA);
		}
		if (MCECGOJNAPA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MCECGOJNAPA);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		CINBABBIKHJ.WriteTo(PIDKCNDGKEF, HNIDAPCFODH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODAEGNGHOJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AFGFCCFFEFI != 0)
		{
			AFGFCCFFEFI = FAGMGGJEEDO.AFGFCCFFEFI;
		}
		if (FAGMGGJEEDO.FCOJBMPHJFD != null)
		{
			if (FCOJBMPHJFD == null)
			{
				FCOJBMPHJFD = new JPKBLHJDOAI();
			}
			CLEPCENDDDA.MergeFrom(FAGMGGJEEDO.CLEPCENDDDA);
		}
		if (FAGMGGJEEDO.MCECGOJNAPA.Length != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		CINBABBIKHJ.Add(FAGMGGJEEDO.CINBABBIKHJ);
	}

	[DebuggerNonUserCode]
	public ODAEGNGHOJG(ODAEGNGHOJG FAGMGGJEEDO)
		: this()
	{
		BGHFHPGJCHI = FAGMGGJEEDO.BGHFHPGJCHI;
		CLEPCENDDDA = ((FAGMGGJEEDO.FCOJBMPHJFD != null) ? FAGMGGJEEDO.CLEPCENDDDA.Clone() : null);
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		CINBABBIKHJ = FAGMGGJEEDO.CINBABBIKHJ.Clone();
	}

	[DebuggerNonUserCode]
	public ODAEGNGHOJG Clone()
	{
		return new ODAEGNGHOJG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AFGFCCFFEFI != 0)
		{
			num ^= AFGFCCFFEFI.GetHashCode();
		}
		if (FCOJBMPHJFD != null)
		{
			num ^= CLEPCENDDDA.GetHashCode();
		}
		if (MCECGOJNAPA.Length != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		return num ^ CINBABBIKHJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ODAEGNGHOJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AFGFCCFFEFI != FAGMGGJEEDO.AFGFCCFFEFI)
		{
			return false;
		}
		if (!object.Equals(CLEPCENDDDA, FAGMGGJEEDO.CLEPCENDDDA))
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!CINBABBIKHJ.Equals(FAGMGGJEEDO.CINBABBIKHJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ODAEGNGHOJG()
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
				AFGFCCFFEFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (FCOJBMPHJFD == null)
				{
					FCOJBMPHJFD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FCOJBMPHJFD);
				break;
			case 26u:
				MCECGOJNAPA = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 40u:
			case 42u:
				CINBABBIKHJ.AddEntriesFrom(NJLELAOLJLP, HNIDAPCFODH);
				break;
			}
		}
	}

	public override long GetID()
	{
		return AFGFCCFFEFI;
	}
}
