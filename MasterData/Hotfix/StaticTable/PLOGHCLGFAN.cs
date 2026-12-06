using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLOGHCLGFAN : FNJFJGIKAEC, IMessage<PLOGHCLGFAN>, IMessage, IEquatable<PLOGHCLGFAN>, IDeepCloneable<PLOGHCLGFAN>
{
	private static readonly MessageParser<PLOGHCLGFAN> MMNJJHHIGGP = new MessageParser<PLOGHCLGFAN>(() => new PLOGHCLGFAN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EGMBCNJLEEI = 2;

	private static readonly MapField<uint, uint>.Codec JACFBFCDNNA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> BHKECGOLJJA = new MapField<uint, uint>();

	public const int NKCLBCOINDA = 3;

	private static readonly MapField<uint, uint>.Codec MDBMFKOBKDD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> NKFCLKIPEMC = new MapField<uint, uint>();

	public const int HHKJBDAABMN = 4;

	private static readonly MapField<uint, uint>.Codec DPMOKDBHNFK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> MGJHNAENMHM = new MapField<uint, uint>();

	public const int FFBCFPLMJDJ = 5;

	private static readonly MapField<uint, uint>.Codec LIKHJAJDMPP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> PKNHPIJFCGL = new MapField<uint, uint>();

	public const int POIBLBDKELN = 6;

	private static readonly MapField<uint, uint>.Codec AJALPEOPNIA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> CKLKJGADGKB = new MapField<uint, uint>();

	public const int NCBDMAFMGKN = 7;

	private static readonly MapField<uint, uint>.Codec FABEACDKDOJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> EGIGGKLGBNK = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PLOGHCLGFAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponRecoverReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> IPPAFPBMKDH => BHKECGOLJJA;

	[DebuggerNonUserCode]
	public MapField<uint, uint> IKKDFONEMDJ => NKFCLKIPEMC;

	[DebuggerNonUserCode]
	public MapField<uint, uint> HPHIFHEFPKN => MGJHNAENMHM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> HJLIAGIIEJF => PKNHPIJFCGL;

	[DebuggerNonUserCode]
	public MapField<uint, uint> FMJNMJDNBKA => CKLKJGADGKB;

	[DebuggerNonUserCode]
	public MapField<uint, uint> OAMGFABBIJB => EGIGGKLGBNK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> MBHBPKOFBMO => IPPAFPBMKDH;

	public MapField<uint, uint> NFLMBJKMAMI => IKKDFONEMDJ;

	public MapField<uint, uint> PDIKEAKJGHM => HPHIFHEFPKN;

	public MapField<uint, uint> BONDKEHIGNL => HJLIAGIIEJF;

	public MapField<uint, uint> BGMJENFFILL => FMJNMJDNBKA;

	public MapField<uint, uint> FGFNBMEGCIP => OAMGFABBIJB;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		BHKECGOLJJA.WriteTo(PIDKCNDGKEF, JACFBFCDNNA);
		NKFCLKIPEMC.WriteTo(PIDKCNDGKEF, MDBMFKOBKDD);
		MGJHNAENMHM.WriteTo(PIDKCNDGKEF, DPMOKDBHNFK);
		PKNHPIJFCGL.WriteTo(PIDKCNDGKEF, LIKHJAJDMPP);
		CKLKJGADGKB.WriteTo(PIDKCNDGKEF, AJALPEOPNIA);
		EGIGGKLGBNK.WriteTo(PIDKCNDGKEF, FABEACDKDOJ);
	}

	[DebuggerNonUserCode]
	public PLOGHCLGFAN Clone()
	{
		return new PLOGHCLGFAN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLOGHCLGFAN);
	}

	[DebuggerNonUserCode]
	public PLOGHCLGFAN()
	{
	}

	[DebuggerNonUserCode]
	public PLOGHCLGFAN(PLOGHCLGFAN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BHKECGOLJJA = FAGMGGJEEDO.BHKECGOLJJA.Clone();
		NKFCLKIPEMC = FAGMGGJEEDO.NKFCLKIPEMC.Clone();
		MGJHNAENMHM = FAGMGGJEEDO.MGJHNAENMHM.Clone();
		PKNHPIJFCGL = FAGMGGJEEDO.PKNHPIJFCGL.Clone();
		CKLKJGADGKB = FAGMGGJEEDO.CKLKJGADGKB.Clone();
		EGIGGKLGBNK = FAGMGGJEEDO.EGIGGKLGBNK.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				BHKECGOLJJA.AddEntriesFrom(NJLELAOLJLP, JACFBFCDNNA);
				break;
			case 26u:
				NKFCLKIPEMC.AddEntriesFrom(NJLELAOLJLP, MDBMFKOBKDD);
				break;
			case 34u:
				MGJHNAENMHM.AddEntriesFrom(NJLELAOLJLP, DPMOKDBHNFK);
				break;
			case 42u:
				PKNHPIJFCGL.AddEntriesFrom(NJLELAOLJLP, LIKHJAJDMPP);
				break;
			case 50u:
				CKLKJGADGKB.AddEntriesFrom(NJLELAOLJLP, AJALPEOPNIA);
				break;
			case 58u:
				EGIGGKLGBNK.AddEntriesFrom(NJLELAOLJLP, FABEACDKDOJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLOGHCLGFAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			BHKECGOLJJA.Add(FAGMGGJEEDO.BHKECGOLJJA);
			NKFCLKIPEMC.Add(FAGMGGJEEDO.NKFCLKIPEMC);
			MGJHNAENMHM.Add(FAGMGGJEEDO.MGJHNAENMHM);
			PKNHPIJFCGL.Add(FAGMGGJEEDO.PKNHPIJFCGL);
			CKLKJGADGKB.Add(FAGMGGJEEDO.CKLKJGADGKB);
			EGIGGKLGBNK.Add(FAGMGGJEEDO.EGIGGKLGBNK);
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
		num += BHKECGOLJJA.CalculateSize(JACFBFCDNNA);
		num += NKFCLKIPEMC.CalculateSize(MDBMFKOBKDD);
		num += MGJHNAENMHM.CalculateSize(DPMOKDBHNFK);
		num += PKNHPIJFCGL.CalculateSize(LIKHJAJDMPP);
		num += CKLKJGADGKB.CalculateSize(AJALPEOPNIA);
		return num + EGIGGKLGBNK.CalculateSize(FABEACDKDOJ);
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
		num ^= IPPAFPBMKDH.GetHashCode();
		num ^= IKKDFONEMDJ.GetHashCode();
		num ^= HPHIFHEFPKN.GetHashCode();
		num ^= HJLIAGIIEJF.GetHashCode();
		num ^= FMJNMJDNBKA.GetHashCode();
		return num ^ OAMGFABBIJB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(PLOGHCLGFAN FAGMGGJEEDO)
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
		if (!IPPAFPBMKDH.Equals(FAGMGGJEEDO.IPPAFPBMKDH))
		{
			return false;
		}
		if (!IKKDFONEMDJ.Equals(FAGMGGJEEDO.IKKDFONEMDJ))
		{
			return false;
		}
		if (!HPHIFHEFPKN.Equals(FAGMGGJEEDO.HPHIFHEFPKN))
		{
			return false;
		}
		if (!HJLIAGIIEJF.Equals(FAGMGGJEEDO.HJLIAGIIEJF))
		{
			return false;
		}
		if (!FMJNMJDNBKA.Equals(FAGMGGJEEDO.FMJNMJDNBKA))
		{
			return false;
		}
		if (!OAMGFABBIJB.Equals(FAGMGGJEEDO.OAMGFABBIJB))
		{
			return false;
		}
		return true;
	}
}
