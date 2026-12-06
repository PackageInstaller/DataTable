using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MBPIAGIDPDK : FNJFJGIKAEC, IMessage<MBPIAGIDPDK>, IMessage, IEquatable<MBPIAGIDPDK>, IDeepCloneable<MBPIAGIDPDK>
{
	private static readonly MessageParser<MBPIAGIDPDK> MMNJJHHIGGP = new MessageParser<MBPIAGIDPDK>(() => new MBPIAGIDPDK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DGGGMMDLHCE = 2;

	private uint NONMHGHFFIC;

	public const int BNKKNAFEJLO = 3;

	private static readonly FieldCodec<uint> PJLILCJPJDO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ICFBKCJAPOK = new RepeatedField<uint>();

	public const int PNIJODPOANO = 4;

	private static readonly FieldCodec<uint> KFEFMDBOKBJ = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> OEOAFAFMBPD = new RepeatedField<uint>();

	public const int IFFGALMACMD = 5;

	private static readonly MapField<uint, uint>.Codec PMLJPJKKDEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> DKNJIJEDHED = new MapField<uint, uint>();

	public const int NLELIPKBPLI = 6;

	private JPKBLHJDOAI MKGPIEPILCE;

	public const int PHGMMEJBFOJ = 7;

	private uint HLBBOFIMJLE;

	[DebuggerNonUserCode]
	public static MessageParser<MBPIAGIDPDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyCycleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PCMMOEJPPCC
	{
		get
		{
			return NONMHGHFFIC;
		}
		set
		{
			NONMHGHFFIC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KJCIKGFCDEP => ICFBKCJAPOK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> EAGMCKIKIIG => OEOAFAFMBPD;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GIJFAJPEMMA => DKNJIJEDHED;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IFCLNLIOCFE
	{
		get
		{
			return MKGPIEPILCE;
		}
		set
		{
			MKGPIEPILCE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint POMHMFADGKP
	{
		get
		{
			return HLBBOFIMJLE;
		}
		set
		{
			HLBBOFIMJLE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BNMOFKOHMOO => PCMMOEJPPCC;

	public RepeatedField<uint> CGBPBKEOHLI => KJCIKGFCDEP;

	public RepeatedField<uint> IPJKIHJPPJM => EAGMCKIKIIG;

	public MapField<uint, uint> BCOPOLNMIFO => GIJFAJPEMMA;

	public JPKBLHJDOAI BCNFPBGOCEO => IFCLNLIOCFE;

	public uint GHFDKBNBHDF => POMHMFADGKP;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MBPIAGIDPDK()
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
		if (PCMMOEJPPCC != 0)
		{
			num ^= PCMMOEJPPCC.GetHashCode();
		}
		num ^= ICFBKCJAPOK.GetHashCode();
		num ^= OEOAFAFMBPD.GetHashCode();
		num ^= GIJFAJPEMMA.GetHashCode();
		if (MKGPIEPILCE != null)
		{
			num ^= IFCLNLIOCFE.GetHashCode();
		}
		if (POMHMFADGKP != 0)
		{
			num ^= POMHMFADGKP.GetHashCode();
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
		if (PCMMOEJPPCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PCMMOEJPPCC);
		}
		ICFBKCJAPOK.WriteTo(PIDKCNDGKEF, PJLILCJPJDO);
		OEOAFAFMBPD.WriteTo(PIDKCNDGKEF, KFEFMDBOKBJ);
		DKNJIJEDHED.WriteTo(PIDKCNDGKEF, PMLJPJKKDEL);
		if (MKGPIEPILCE != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(IFCLNLIOCFE);
		}
		if (POMHMFADGKP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(POMHMFADGKP);
		}
	}

	[DebuggerNonUserCode]
	public MBPIAGIDPDK(MBPIAGIDPDK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NONMHGHFFIC = FAGMGGJEEDO.NONMHGHFFIC;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK.Clone();
		OEOAFAFMBPD = FAGMGGJEEDO.OEOAFAFMBPD.Clone();
		DKNJIJEDHED = FAGMGGJEEDO.DKNJIJEDHED.Clone();
		IFCLNLIOCFE = ((FAGMGGJEEDO.MKGPIEPILCE != null) ? FAGMGGJEEDO.IFCLNLIOCFE.Clone() : null);
		HLBBOFIMJLE = FAGMGGJEEDO.HLBBOFIMJLE;
	}

	[DebuggerNonUserCode]
	public MBPIAGIDPDK Clone()
	{
		return new MBPIAGIDPDK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(MBPIAGIDPDK FAGMGGJEEDO)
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
		if (PCMMOEJPPCC != FAGMGGJEEDO.PCMMOEJPPCC)
		{
			return false;
		}
		if (!ICFBKCJAPOK.Equals(FAGMGGJEEDO.ICFBKCJAPOK))
		{
			return false;
		}
		if (!OEOAFAFMBPD.Equals(FAGMGGJEEDO.OEOAFAFMBPD))
		{
			return false;
		}
		if (!GIJFAJPEMMA.Equals(FAGMGGJEEDO.GIJFAJPEMMA))
		{
			return false;
		}
		if (!object.Equals(IFCLNLIOCFE, FAGMGGJEEDO.IFCLNLIOCFE))
		{
			return false;
		}
		if (POMHMFADGKP != FAGMGGJEEDO.POMHMFADGKP)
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
			case 16u:
				PCMMOEJPPCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				ICFBKCJAPOK.AddEntriesFrom(NJLELAOLJLP, PJLILCJPJDO);
				break;
			case 32u:
			case 34u:
				OEOAFAFMBPD.AddEntriesFrom(NJLELAOLJLP, KFEFMDBOKBJ);
				break;
			case 42u:
				DKNJIJEDHED.AddEntriesFrom(NJLELAOLJLP, PMLJPJKKDEL);
				break;
			case 50u:
				if (MKGPIEPILCE == null)
				{
					MKGPIEPILCE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKGPIEPILCE);
				break;
			case 56u:
				POMHMFADGKP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBPIAGIDPDK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MBPIAGIDPDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PCMMOEJPPCC != 0)
		{
			PCMMOEJPPCC = FAGMGGJEEDO.PCMMOEJPPCC;
		}
		ICFBKCJAPOK.Add(FAGMGGJEEDO.ICFBKCJAPOK);
		OEOAFAFMBPD.Add(FAGMGGJEEDO.OEOAFAFMBPD);
		DKNJIJEDHED.Add(FAGMGGJEEDO.DKNJIJEDHED);
		if (FAGMGGJEEDO.MKGPIEPILCE != null)
		{
			if (MKGPIEPILCE == null)
			{
				MKGPIEPILCE = new JPKBLHJDOAI();
			}
			IFCLNLIOCFE.MergeFrom(FAGMGGJEEDO.IFCLNLIOCFE);
		}
		if (FAGMGGJEEDO.POMHMFADGKP != 0)
		{
			POMHMFADGKP = FAGMGGJEEDO.POMHMFADGKP;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PCMMOEJPPCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCMMOEJPPCC);
		}
		num += ICFBKCJAPOK.CalculateSize(PJLILCJPJDO);
		num += OEOAFAFMBPD.CalculateSize(KFEFMDBOKBJ);
		num += DKNJIJEDHED.CalculateSize(PMLJPJKKDEL);
		if (MKGPIEPILCE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IFCLNLIOCFE);
		}
		if (POMHMFADGKP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POMHMFADGKP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
