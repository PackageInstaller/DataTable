using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOEEDENLMHN : FNJFJGIKAEC, IMessage<HOEEDENLMHN>, IMessage, IEquatable<HOEEDENLMHN>, IDeepCloneable<HOEEDENLMHN>
{
	private static readonly MessageParser<HOEEDENLMHN> MMNJJHHIGGP = new MessageParser<HOEEDENLMHN>(() => new HOEEDENLMHN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BNKKNAFEJLO = 2;

	private uint ICFBKCJAPOK;

	public const int GPAHCEKJFDJ = 3;

	private uint KNKIHEFAGNA;

	public const int OHKNLDFPCNL = 4;

	private uint CEHCEGNHEPK;

	public const int GEKOLJAEIBM = 5;

	private static readonly MapField<uint, uint>.Codec MFBBGNMNGNI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> ICKOOCNGEHO = new MapField<uint, uint>();

	public const int MKDECKAJNGN = 6;

	private static readonly MapField<uint, uint>.Codec FBIPDFMGMEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> MCOEJNHBNJK = new MapField<uint, uint>();

	public const int JAMNLHOEEGL = 7;

	private string GOCNMGFEBEG = "";

	public const int IBJLIJALMAF = 8;

	private JHCFGJPMEPJ KGBIFCFFJJD;

	public const int HBMPFBMINGD = 9;

	private JHCFGJPMEPJ AAGGDDDAIHF;

	[DebuggerNonUserCode]
	public static MessageParser<HOEEDENLMHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BpRewardDescReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PCILPNCKCPP
	{
		get
		{
			return KNKIHEFAGNA;
		}
		set
		{
			KNKIHEFAGNA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIKHBNBOL
	{
		get
		{
			return CEHCEGNHEPK;
		}
		set
		{
			CEHCEGNHEPK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ODOGJLIGNNF => ICKOOCNGEHO;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AGJIEINGDGJ => MCOEJNHBNJK;

	[DebuggerNonUserCode]
	public string JPKNGHLHNCO
	{
		get
		{
			return GOCNMGFEBEG;
		}
		set
		{
			GOCNMGFEBEG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ AKHDPDGEFBL
	{
		get
		{
			return KGBIFCFFJJD;
		}
		set
		{
			KGBIFCFFJJD = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ PFNIIMDGLOJ
	{
		get
		{
			return AAGGDDDAIHF;
		}
		set
		{
			AAGGDDDAIHF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CGBPBKEOHLI => KJCIKGFCDEP;

	public uint LDEGPPKONFJ => PCILPNCKCPP;

	public uint BOJBKLPJDMB => LDGIKHBNBOL;

	public MapField<uint, uint> INIJCFJPPFG => ODOGJLIGNNF;

	public MapField<uint, uint> LCMNOPGILLF => AGJIEINGDGJ;

	public string FOIDCGONOKG => JPKNGHLHNCO;

	public JHCFGJPMEPJ IIPFNOLMBLK => AKHDPDGEFBL;

	public JHCFGJPMEPJ FJAKANCAHKB => PFNIIMDGLOJ;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HOEEDENLMHN Clone()
	{
		return new HOEEDENLMHN(this);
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
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PCILPNCKCPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LDGIKHBNBOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				ICKOOCNGEHO.AddEntriesFrom(NJLELAOLJLP, MFBBGNMNGNI);
				break;
			case 50u:
				MCOEJNHBNJK.AddEntriesFrom(NJLELAOLJLP, FBIPDFMGMEG);
				break;
			case 58u:
				JPKNGHLHNCO = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (KGBIFCFFJJD == null)
				{
					KGBIFCFFJJD = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(KGBIFCFFJJD);
				break;
			case 74u:
				if (AAGGDDDAIHF == null)
				{
					AAGGDDDAIHF = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(AAGGDDDAIHF);
				break;
			}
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
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (PCILPNCKCPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCILPNCKCPP);
		}
		if (LDGIKHBNBOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIKHBNBOL);
		}
		num += ICKOOCNGEHO.CalculateSize(MFBBGNMNGNI);
		num += MCOEJNHBNJK.CalculateSize(FBIPDFMGMEG);
		if (JPKNGHLHNCO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JPKNGHLHNCO);
		}
		if (KGBIFCFFJJD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKHDPDGEFBL);
		}
		if (AAGGDDDAIHF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PFNIIMDGLOJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HOEEDENLMHN(HOEEDENLMHN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA;
		CEHCEGNHEPK = FAGMGGJEEDO.CEHCEGNHEPK;
		ICKOOCNGEHO = FAGMGGJEEDO.ICKOOCNGEHO.Clone();
		MCOEJNHBNJK = FAGMGGJEEDO.MCOEJNHBNJK.Clone();
		GOCNMGFEBEG = FAGMGGJEEDO.GOCNMGFEBEG;
		AKHDPDGEFBL = ((FAGMGGJEEDO.KGBIFCFFJJD != null) ? FAGMGGJEEDO.AKHDPDGEFBL.Clone() : null);
		PFNIIMDGLOJ = ((FAGMGGJEEDO.AAGGDDDAIHF != null) ? FAGMGGJEEDO.PFNIIMDGLOJ.Clone() : null);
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
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (PCILPNCKCPP != 0)
		{
			num ^= PCILPNCKCPP.GetHashCode();
		}
		if (LDGIKHBNBOL != 0)
		{
			num ^= LDGIKHBNBOL.GetHashCode();
		}
		num ^= ODOGJLIGNNF.GetHashCode();
		num ^= AGJIEINGDGJ.GetHashCode();
		if (JPKNGHLHNCO.Length != 0)
		{
			num ^= JPKNGHLHNCO.GetHashCode();
		}
		if (KGBIFCFFJJD != null)
		{
			num ^= AKHDPDGEFBL.GetHashCode();
		}
		if (AAGGDDDAIHF != null)
		{
			num ^= PFNIIMDGLOJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HOEEDENLMHN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOEEDENLMHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
		{
			KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
		}
		if (FAGMGGJEEDO.PCILPNCKCPP != 0)
		{
			PCILPNCKCPP = FAGMGGJEEDO.PCILPNCKCPP;
		}
		if (FAGMGGJEEDO.LDGIKHBNBOL != 0)
		{
			LDGIKHBNBOL = FAGMGGJEEDO.LDGIKHBNBOL;
		}
		ICKOOCNGEHO.Add(FAGMGGJEEDO.ICKOOCNGEHO);
		MCOEJNHBNJK.Add(FAGMGGJEEDO.MCOEJNHBNJK);
		if (FAGMGGJEEDO.JPKNGHLHNCO.Length != 0)
		{
			JPKNGHLHNCO = FAGMGGJEEDO.JPKNGHLHNCO;
		}
		if (FAGMGGJEEDO.KGBIFCFFJJD != null)
		{
			if (KGBIFCFFJJD == null)
			{
				KGBIFCFFJJD = new JHCFGJPMEPJ();
			}
			AKHDPDGEFBL.MergeFrom(FAGMGGJEEDO.AKHDPDGEFBL);
		}
		if (FAGMGGJEEDO.AAGGDDDAIHF != null)
		{
			if (AAGGDDDAIHF == null)
			{
				AAGGDDDAIHF = new JHCFGJPMEPJ();
			}
			PFNIIMDGLOJ.MergeFrom(FAGMGGJEEDO.PFNIIMDGLOJ);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HOEEDENLMHN FAGMGGJEEDO)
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
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (PCILPNCKCPP != FAGMGGJEEDO.PCILPNCKCPP)
		{
			return false;
		}
		if (LDGIKHBNBOL != FAGMGGJEEDO.LDGIKHBNBOL)
		{
			return false;
		}
		if (!ODOGJLIGNNF.Equals(FAGMGGJEEDO.ODOGJLIGNNF))
		{
			return false;
		}
		if (!AGJIEINGDGJ.Equals(FAGMGGJEEDO.AGJIEINGDGJ))
		{
			return false;
		}
		if (JPKNGHLHNCO != FAGMGGJEEDO.JPKNGHLHNCO)
		{
			return false;
		}
		if (!object.Equals(AKHDPDGEFBL, FAGMGGJEEDO.AKHDPDGEFBL))
		{
			return false;
		}
		if (!object.Equals(PFNIIMDGLOJ, FAGMGGJEEDO.PFNIIMDGLOJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOEEDENLMHN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (PCILPNCKCPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PCILPNCKCPP);
		}
		if (LDGIKHBNBOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LDGIKHBNBOL);
		}
		ICKOOCNGEHO.WriteTo(PIDKCNDGKEF, MFBBGNMNGNI);
		MCOEJNHBNJK.WriteTo(PIDKCNDGKEF, FBIPDFMGMEG);
		if (JPKNGHLHNCO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JPKNGHLHNCO);
		}
		if (KGBIFCFFJJD != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(AKHDPDGEFBL);
		}
		if (AAGGDDDAIHF != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(PFNIIMDGLOJ);
		}
	}
}
