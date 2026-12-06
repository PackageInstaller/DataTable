using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NLIPJPDNPAP : FNJFJGIKAEC, IMessage<NLIPJPDNPAP>, IMessage, IEquatable<NLIPJPDNPAP>, IDeepCloneable<NLIPJPDNPAP>
{
	private static readonly MessageParser<NLIPJPDNPAP> MMNJJHHIGGP = new MessageParser<NLIPJPDNPAP>(() => new NLIPJPDNPAP());

	public const int MEKHACHLAGF = 1;

	private uint MNLDCBAGAKL;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HLDMJCJLMEB = 3;

	private string PMLDHNLCLIF = "";

	public const int HHDJIIPKNFE = 4;

	private string OJLDFCFNEAB = "";

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int DONMNAHAPEF = 6;

	private int KIADFIHEBOA;

	[DebuggerNonUserCode]
	public static MessageParser<NLIPJPDNPAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFilterReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LJEJOEMNIPO
	{
		get
		{
			return MNLDCBAGAKL;
		}
		set
		{
			MNLDCBAGAKL = value;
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
	public string FCDEHNBJNED
	{
		get
		{
			return PMLDHNLCLIF;
		}
		set
		{
			PMLDHNLCLIF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HBEHKMIGKHP
	{
		get
		{
			return OJLDFCFNEAB;
		}
		set
		{
			OJLDFCFNEAB = ProtoPreconditions.CheckNotNull(value, "value");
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
	public int EAJIPAJNGOG
	{
		get
		{
			return KIADFIHEBOA;
		}
		set
		{
			KIADFIHEBOA = value;
		}
	}

	public uint GEFBMLGCNOA => LJEJOEMNIPO;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string DGNAEEICDBI => FCDEHNBJNED;

	public string FCEEKOELMII => HBEHKMIGKHP;

	public string HJANMMINPGN => GPCAEFFCAME;

	public int EMOKBDNACKN => EAJIPAJNGOG;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LJEJOEMNIPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LJEJOEMNIPO);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (FCDEHNBJNED.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(FCDEHNBJNED);
		}
		if (HBEHKMIGKHP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HBEHKMIGKHP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (EAJIPAJNGOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(EAJIPAJNGOG);
		}
	}

	[DebuggerNonUserCode]
	public NLIPJPDNPAP Clone()
	{
		return new NLIPJPDNPAP(this);
	}

	[DebuggerNonUserCode]
	public NLIPJPDNPAP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NLIPJPDNPAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LJEJOEMNIPO != FAGMGGJEEDO.LJEJOEMNIPO)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (FCDEHNBJNED != FAGMGGJEEDO.FCDEHNBJNED)
		{
			return false;
		}
		if (HBEHKMIGKHP != FAGMGGJEEDO.HBEHKMIGKHP)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (EAJIPAJNGOG != FAGMGGJEEDO.EAJIPAJNGOG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LJEJOEMNIPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJEJOEMNIPO);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (FCDEHNBJNED.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FCDEHNBJNED);
		}
		if (HBEHKMIGKHP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HBEHKMIGKHP);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (EAJIPAJNGOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EAJIPAJNGOG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NLIPJPDNPAP(NLIPJPDNPAP FAGMGGJEEDO)
		: this()
	{
		MNLDCBAGAKL = FAGMGGJEEDO.MNLDCBAGAKL;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		PMLDHNLCLIF = FAGMGGJEEDO.PMLDHNLCLIF;
		OJLDFCFNEAB = FAGMGGJEEDO.OJLDFCFNEAB;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		KIADFIHEBOA = FAGMGGJEEDO.KIADFIHEBOA;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NLIPJPDNPAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LJEJOEMNIPO != 0)
		{
			LJEJOEMNIPO = FAGMGGJEEDO.LJEJOEMNIPO;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.FCDEHNBJNED.Length != 0)
		{
			FCDEHNBJNED = FAGMGGJEEDO.FCDEHNBJNED;
		}
		if (FAGMGGJEEDO.HBEHKMIGKHP.Length != 0)
		{
			HBEHKMIGKHP = FAGMGGJEEDO.HBEHKMIGKHP;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.EAJIPAJNGOG != 0)
		{
			EAJIPAJNGOG = FAGMGGJEEDO.EAJIPAJNGOG;
		}
	}

	public override long GetID()
	{
		return LJEJOEMNIPO;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NLIPJPDNPAP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LJEJOEMNIPO != 0)
		{
			num ^= LJEJOEMNIPO.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (FCDEHNBJNED.Length != 0)
		{
			num ^= FCDEHNBJNED.GetHashCode();
		}
		if (HBEHKMIGKHP.Length != 0)
		{
			num ^= HBEHKMIGKHP.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (EAJIPAJNGOG != 0)
		{
			num ^= EAJIPAJNGOG.GetHashCode();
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
				LJEJOEMNIPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				FCDEHNBJNED = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				HBEHKMIGKHP = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				EAJIPAJNGOG = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
