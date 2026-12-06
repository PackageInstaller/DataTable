using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KOBPNDINKPM : FNJFJGIKAEC, IMessage<KOBPNDINKPM>, IMessage, IEquatable<KOBPNDINKPM>, IDeepCloneable<KOBPNDINKPM>
{
	private static readonly MessageParser<KOBPNDINKPM> MMNJJHHIGGP = new MessageParser<KOBPNDINKPM>(() => new KOBPNDINKPM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KJDGCMPNEGF = 3;

	private int DLCJDMPHCIK;

	public const int FILJBCLFFGI = 4;

	private bool MKNGJJJPEKE;

	public const int DOBONPOHPKE = 5;

	private long OLGEKMIJDJJ;

	public const int LJBIJJGOFLL = 6;

	private long OMAJABJDNOB;

	public const int NMIMKCAPDMP = 7;

	private static readonly FieldCodec<uint> PHBGMPOGGBG = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> OFBCBBCCECA = new RepeatedField<uint>();

	public const int IIKELDLOOFM = 8;

	private uint IHHBEMMENOH;

	[DebuggerNonUserCode]
	public static MessageParser<KOBPNDINKPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneModeScheduleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int HPFJDJLMIGD
	{
		get
		{
			return DLCJDMPHCIK;
		}
		set
		{
			DLCJDMPHCIK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NKCBFDFCGKK
	{
		get
		{
			return MKNGJJJPEKE;
		}
		set
		{
			MKNGJJJPEKE = value;
		}
	}

	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public long OLHCEDOOEKK
	{
		get
		{
			return OMAJABJDNOB;
		}
		set
		{
			OMAJABJDNOB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> EABLNAMPHNJ => OFBCBBCCECA;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public int EPCOOECJFFH => HPFJDJLMIGD;

	public bool PAALOAJBFCG => NKCBFDFCGKK;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long GINCOJIAGKC => OLHCEDOOEKK;

	public RepeatedField<uint> NBDHIHAGKAJ => EABLNAMPHNJ;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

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
		if (HPFJDJLMIGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPFJDJLMIGD);
		}
		if (NKCBFDFCGKK)
		{
			num += 2;
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLHCEDOOEKK);
		}
		num += OFBCBBCCECA.CalculateSize(PHBGMPOGGBG);
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOBPNDINKPM);
	}

	[DebuggerNonUserCode]
	public KOBPNDINKPM()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KOBPNDINKPM FAGMGGJEEDO)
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
		if (HPFJDJLMIGD != FAGMGGJEEDO.HPFJDJLMIGD)
		{
			return false;
		}
		if (NKCBFDFCGKK != FAGMGGJEEDO.NKCBFDFCGKK)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (OLHCEDOOEKK != FAGMGGJEEDO.OLHCEDOOEKK)
		{
			return false;
		}
		if (!OFBCBBCCECA.Equals(FAGMGGJEEDO.OFBCBBCCECA))
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				HPFJDJLMIGD = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				NKCBFDFCGKK = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				OLHCEDOOEKK = NJLELAOLJLP.ReadInt64();
				break;
			case 56u:
			case 58u:
				OFBCBBCCECA.AddEntriesFrom(NJLELAOLJLP, PHBGMPOGGBG);
				break;
			case 64u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (HPFJDJLMIGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(HPFJDJLMIGD);
		}
		if (NKCBFDFCGKK)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(NKCBFDFCGKK);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (OLHCEDOOEKK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt64(OLHCEDOOEKK);
		}
		OFBCBBCCECA.WriteTo(PIDKCNDGKEF, PHBGMPOGGBG);
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (HPFJDJLMIGD != 0)
		{
			num ^= HPFJDJLMIGD.GetHashCode();
		}
		if (NKCBFDFCGKK)
		{
			num ^= NKCBFDFCGKK.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (OLHCEDOOEKK != 0L)
		{
			num ^= OLHCEDOOEKK.GetHashCode();
		}
		num ^= OFBCBBCCECA.GetHashCode();
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KOBPNDINKPM FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.HPFJDJLMIGD != 0)
		{
			HPFJDJLMIGD = FAGMGGJEEDO.HPFJDJLMIGD;
		}
		if (FAGMGGJEEDO.NKCBFDFCGKK)
		{
			NKCBFDFCGKK = FAGMGGJEEDO.NKCBFDFCGKK;
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.OLHCEDOOEKK != 0L)
		{
			OLHCEDOOEKK = FAGMGGJEEDO.OLHCEDOOEKK;
		}
		OFBCBBCCECA.Add(FAGMGGJEEDO.OFBCBBCCECA);
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KOBPNDINKPM Clone()
	{
		return new KOBPNDINKPM(this);
	}

	[DebuggerNonUserCode]
	public KOBPNDINKPM(KOBPNDINKPM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		DLCJDMPHCIK = FAGMGGJEEDO.DLCJDMPHCIK;
		MKNGJJJPEKE = FAGMGGJEEDO.MKNGJJJPEKE;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		OMAJABJDNOB = FAGMGGJEEDO.OMAJABJDNOB;
		OFBCBBCCECA = FAGMGGJEEDO.OFBCBBCCECA.Clone();
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
	}
}
