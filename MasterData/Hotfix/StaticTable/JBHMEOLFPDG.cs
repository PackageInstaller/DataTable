using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBHMEOLFPDG : FNJFJGIKAEC, IMessage<JBHMEOLFPDG>, IMessage, IEquatable<JBHMEOLFPDG>, IDeepCloneable<JBHMEOLFPDG>
{
	private static readonly MessageParser<JBHMEOLFPDG> MMNJJHHIGGP = new MessageParser<JBHMEOLFPDG>(() => new JBHMEOLFPDG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJOJOCCODOF = 3;

	private uint OKCIGEFNANL;

	public const int IIKELDLOOFM = 4;

	private uint IHHBEMMENOH;

	public const int GFPNHHCDNKD = 5;

	private static readonly MapField<uint, uint>.Codec ENDDKFFLKNL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> GNKEJMDENCH = new MapField<uint, uint>();

	public const int KHFHBKKAOFC = 6;

	private uint POHKJPKLMMP;

	public const int PMEGPKIDKNM = 7;

	private static readonly FieldCodec<uint> EHPOPGMJGHP = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> FLPGMNKHKNB = new RepeatedField<uint>();

	public const int LEKLINALHCH = 8;

	private static readonly FieldCodec<uint> KAADFBOGPEI = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> HPFCGIJFHFB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JBHMEOLFPDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspDifficultyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MKFKIGOPDGB
	{
		get
		{
			return OKCIGEFNANL;
		}
		set
		{
			OKCIGEFNANL = value;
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
	public MapField<uint, uint> LGIBKMJCLAD => GNKEJMDENCH;

	[DebuggerNonUserCode]
	public uint PHGPIAOJIEN
	{
		get
		{
			return POHKJPKLMMP;
		}
		set
		{
			POHKJPKLMMP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PCKOMINCCGN => FLPGMNKHKNB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PPJEMOFDEMF => HPFCGIJFHFB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint FGFDEEDIBAO => MKFKIGOPDGB;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public MapField<uint, uint> HKFMKBEHIHI => LGIBKMJCLAD;

	public uint OGNONGJNGDC => PHGPIAOJIEN;

	public RepeatedField<uint> CGPDAMMKLBI => PCKOMINCCGN;

	public RepeatedField<uint> NNEEJGGGMAN => PPJEMOFDEMF;

	[DebuggerNonUserCode]
	public JBHMEOLFPDG()
	{
	}

	[DebuggerNonUserCode]
	public JBHMEOLFPDG Clone()
	{
		return new JBHMEOLFPDG(this);
	}

	[DebuggerNonUserCode]
	public JBHMEOLFPDG(JBHMEOLFPDG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		GNKEJMDENCH = FAGMGGJEEDO.GNKEJMDENCH.Clone();
		POHKJPKLMMP = FAGMGGJEEDO.POHKJPKLMMP;
		FLPGMNKHKNB = FAGMGGJEEDO.FLPGMNKHKNB.Clone();
		HPFCGIJFHFB = FAGMGGJEEDO.HPFCGIJFHFB.Clone();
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
		if (MKFKIGOPDGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MKFKIGOPDGB);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		GNKEJMDENCH.WriteTo(PIDKCNDGKEF, ENDDKFFLKNL);
		if (PHGPIAOJIEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PHGPIAOJIEN);
		}
		FLPGMNKHKNB.WriteTo(PIDKCNDGKEF, EHPOPGMJGHP);
		HPFCGIJFHFB.WriteTo(PIDKCNDGKEF, KAADFBOGPEI);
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
		if (MKFKIGOPDGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKFKIGOPDGB);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		num += GNKEJMDENCH.CalculateSize(ENDDKFFLKNL);
		if (PHGPIAOJIEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHGPIAOJIEN);
		}
		num += FLPGMNKHKNB.CalculateSize(EHPOPGMJGHP);
		return num + HPFCGIJFHFB.CalculateSize(KAADFBOGPEI);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBHMEOLFPDG);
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
		if (MKFKIGOPDGB != 0)
		{
			num ^= MKFKIGOPDGB.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		num ^= LGIBKMJCLAD.GetHashCode();
		if (PHGPIAOJIEN != 0)
		{
			num ^= PHGPIAOJIEN.GetHashCode();
		}
		num ^= FLPGMNKHKNB.GetHashCode();
		return num ^ HPFCGIJFHFB.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(JBHMEOLFPDG FAGMGGJEEDO)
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
		if (MKFKIGOPDGB != FAGMGGJEEDO.MKFKIGOPDGB)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!LGIBKMJCLAD.Equals(FAGMGGJEEDO.LGIBKMJCLAD))
		{
			return false;
		}
		if (PHGPIAOJIEN != FAGMGGJEEDO.PHGPIAOJIEN)
		{
			return false;
		}
		if (!FLPGMNKHKNB.Equals(FAGMGGJEEDO.FLPGMNKHKNB))
		{
			return false;
		}
		if (!HPFCGIJFHFB.Equals(FAGMGGJEEDO.HPFCGIJFHFB))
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
				MKFKIGOPDGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				GNKEJMDENCH.AddEntriesFrom(NJLELAOLJLP, ENDDKFFLKNL);
				break;
			case 48u:
				PHGPIAOJIEN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				FLPGMNKHKNB.AddEntriesFrom(NJLELAOLJLP, EHPOPGMJGHP);
				break;
			case 64u:
			case 66u:
				HPFCGIJFHFB.AddEntriesFrom(NJLELAOLJLP, KAADFBOGPEI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JBHMEOLFPDG FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.MKFKIGOPDGB != 0)
		{
			MKFKIGOPDGB = FAGMGGJEEDO.MKFKIGOPDGB;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		GNKEJMDENCH.Add(FAGMGGJEEDO.GNKEJMDENCH);
		if (FAGMGGJEEDO.PHGPIAOJIEN != 0)
		{
			PHGPIAOJIEN = FAGMGGJEEDO.PHGPIAOJIEN;
		}
		FLPGMNKHKNB.Add(FAGMGGJEEDO.FLPGMNKHKNB);
		HPFCGIJFHFB.Add(FAGMGGJEEDO.HPFCGIJFHFB);
	}
}
