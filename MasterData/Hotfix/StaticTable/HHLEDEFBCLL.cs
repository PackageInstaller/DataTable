using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HHLEDEFBCLL : FNJFJGIKAEC, IMessage<HHLEDEFBCLL>, IMessage, IEquatable<HHLEDEFBCLL>, IDeepCloneable<HHLEDEFBCLL>
{
	private static readonly MessageParser<HHLEDEFBCLL> MMNJJHHIGGP = new MessageParser<HHLEDEFBCLL>(() => new HHLEDEFBCLL());

	public const int GGKFBHKANLA = 1;

	private uint ANIGEPFCIAD;

	public const int EJCNFIBOCGI = 2;

	private static readonly FieldCodec<uint> DDIGHKIHJAO = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MMEJLDDCBHN = new RepeatedField<uint>();

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int FLCOGDEICEM = 4;

	private string FEMDOFCDPMN = "";

	public const int EFHDOMDDEID = 5;

	private string MIBMAGDNIKG = "";

	public const int JDDLHHLJMBH = 6;

	private uint LLHJONBMOBC;

	[DebuggerNonUserCode]
	public static MessageParser<HHLEDEFBCLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantSpeedReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OBLBODLCIME => MMEJLDDCBHN;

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
	public string APAGODJHEON
	{
		get
		{
			return FEMDOFCDPMN;
		}
		set
		{
			FEMDOFCDPMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AFGPANDAPKH
	{
		get
		{
			return MIBMAGDNIKG;
		}
		set
		{
			MIBMAGDNIKG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CIFMIIHBPHG
	{
		get
		{
			return LLHJONBMOBC;
		}
		set
		{
			LLHJONBMOBC = value;
		}
	}

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public RepeatedField<uint> JIFBANCPDBM => OBLBODLCIME;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string PGIMOHJPJPO => APAGODJHEON;

	public string EGAFBPABJHB => AFGPANDAPKH;

	public uint JHDDKEMDEPJ => CIFMIIHBPHG;

	[DebuggerNonUserCode]
	public HHLEDEFBCLL()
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MMEJLDDCBHN.AddEntriesFrom(NJLELAOLJLP, DDIGHKIHJAO);
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				APAGODJHEON = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				AFGPANDAPKH = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				CIFMIIHBPHG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		MMEJLDDCBHN.WriteTo(PIDKCNDGKEF, DDIGHKIHJAO);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (APAGODJHEON.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(APAGODJHEON);
		}
		if (AFGPANDAPKH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AFGPANDAPKH);
		}
		if (CIFMIIHBPHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CIFMIIHBPHG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHLEDEFBCLL);
	}

	[DebuggerNonUserCode]
	public HHLEDEFBCLL(HHLEDEFBCLL FAGMGGJEEDO)
		: this()
	{
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		MMEJLDDCBHN = FAGMGGJEEDO.MMEJLDDCBHN.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		FEMDOFCDPMN = FAGMGGJEEDO.FEMDOFCDPMN;
		MIBMAGDNIKG = FAGMGGJEEDO.MIBMAGDNIKG;
		LLHJONBMOBC = FAGMGGJEEDO.LLHJONBMOBC;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HHLEDEFBCLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		MMEJLDDCBHN.Add(FAGMGGJEEDO.MMEJLDDCBHN);
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.APAGODJHEON.Length != 0)
		{
			APAGODJHEON = FAGMGGJEEDO.APAGODJHEON;
		}
		if (FAGMGGJEEDO.AFGPANDAPKH.Length != 0)
		{
			AFGPANDAPKH = FAGMGGJEEDO.AFGPANDAPKH;
		}
		if (FAGMGGJEEDO.CIFMIIHBPHG != 0)
		{
			CIFMIIHBPHG = FAGMGGJEEDO.CIFMIIHBPHG;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HHLEDEFBCLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!MMEJLDDCBHN.Equals(FAGMGGJEEDO.MMEJLDDCBHN))
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (APAGODJHEON != FAGMGGJEEDO.APAGODJHEON)
		{
			return false;
		}
		if (AFGPANDAPKH != FAGMGGJEEDO.AFGPANDAPKH)
		{
			return false;
		}
		if (CIFMIIHBPHG != FAGMGGJEEDO.CIFMIIHBPHG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= MMEJLDDCBHN.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (APAGODJHEON.Length != 0)
		{
			num ^= APAGODJHEON.GetHashCode();
		}
		if (AFGPANDAPKH.Length != 0)
		{
			num ^= AFGPANDAPKH.GetHashCode();
		}
		if (CIFMIIHBPHG != 0)
		{
			num ^= CIFMIIHBPHG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += MMEJLDDCBHN.CalculateSize(DDIGHKIHJAO);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (APAGODJHEON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(APAGODJHEON);
		}
		if (AFGPANDAPKH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFGPANDAPKH);
		}
		if (CIFMIIHBPHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CIFMIIHBPHG);
		}
		return num;
	}

	public override long GetID()
	{
		return CBLHHMLLKCE;
	}

	[DebuggerNonUserCode]
	public HHLEDEFBCLL Clone()
	{
		return new HHLEDEFBCLL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
