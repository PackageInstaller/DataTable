using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GJMOCMIDCCI : FNJFJGIKAEC, IMessage<GJMOCMIDCCI>, IMessage, IEquatable<GJMOCMIDCCI>, IDeepCloneable<GJMOCMIDCCI>
{
	private static readonly MessageParser<GJMOCMIDCCI> MMNJJHHIGGP = new MessageParser<GJMOCMIDCCI>(() => new GJMOCMIDCCI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int LAJALFJENKH = 3;

	private uint PIHDDFKBLJN;

	public const int LGPCFGBBGOD = 4;

	private uint NLPAJGABLHA;

	public const int NEFNFDJALIN = 5;

	private string KJPNKEBDNPE = "";

	public const int IIKELDLOOFM = 6;

	private uint IHHBEMMENOH;

	public const int LFDNOIAAHCH = 7;

	private bool IHNJPJGFMNH;

	[DebuggerNonUserCode]
	public static MessageParser<GJMOCMIDCCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityLimitEntranceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKACNEEAPKN
	{
		get
		{
			return NLPAJGABLHA;
		}
		set
		{
			NLPAJGABLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public string IENFAKKIPEM
	{
		get
		{
			return KJPNKEBDNPE;
		}
		set
		{
			KJPNKEBDNPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JNFJBACGKBP
	{
		get
		{
			return IHNJPJGFMNH;
		}
		set
		{
			IHNJPJGFMNH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint DEFHJKLNAAJ => MKACNEEAPKN;

	public string GMMOMGEMNBG => IENFAKKIPEM;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public bool POEDAONIJLD => JNFJBACGKBP;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (MKACNEEAPKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MKACNEEAPKN);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IENFAKKIPEM);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (JNFJBACGKBP)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(JNFJBACGKBP);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJMOCMIDCCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.MKACNEEAPKN != 0)
		{
			MKACNEEAPKN = FAGMGGJEEDO.MKACNEEAPKN;
		}
		if (FAGMGGJEEDO.IENFAKKIPEM.Length != 0)
		{
			IENFAKKIPEM = FAGMGGJEEDO.IENFAKKIPEM;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.JNFJBACGKBP)
		{
			JNFJBACGKBP = FAGMGGJEEDO.JNFJBACGKBP;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GJMOCMIDCCI(GJMOCMIDCCI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		NLPAJGABLHA = FAGMGGJEEDO.NLPAJGABLHA;
		KJPNKEBDNPE = FAGMGGJEEDO.KJPNKEBDNPE;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		IHNJPJGFMNH = FAGMGGJEEDO.IHNJPJGFMNH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJMOCMIDCCI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (MKACNEEAPKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKACNEEAPKN);
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IENFAKKIPEM);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (JNFJBACGKBP)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GJMOCMIDCCI FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (MKACNEEAPKN != FAGMGGJEEDO.MKACNEEAPKN)
		{
			return false;
		}
		if (IENFAKKIPEM != FAGMGGJEEDO.IENFAKKIPEM)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (JNFJBACGKBP != FAGMGGJEEDO.JNFJBACGKBP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (MKACNEEAPKN != 0)
		{
			num ^= MKACNEEAPKN.GetHashCode();
		}
		if (IENFAKKIPEM.Length != 0)
		{
			num ^= IENFAKKIPEM.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (JNFJBACGKBP)
		{
			num ^= JNFJBACGKBP.GetHashCode();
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MKACNEEAPKN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				IENFAKKIPEM = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JNFJBACGKBP = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GJMOCMIDCCI()
	{
	}

	[DebuggerNonUserCode]
	public GJMOCMIDCCI Clone()
	{
		return new GJMOCMIDCCI(this);
	}
}
