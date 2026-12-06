using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BPICCFGLBGJ : FNJFJGIKAEC, IMessage<BPICCFGLBGJ>, IMessage, IEquatable<BPICCFGLBGJ>, IDeepCloneable<BPICCFGLBGJ>
{
	private static readonly MessageParser<BPICCFGLBGJ> MMNJJHHIGGP = new MessageParser<BPICCFGLBGJ>(() => new BPICCFGLBGJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BNKKNAFEJLO = 2;

	private uint ICFBKCJAPOK;

	public const int GEKOLJAEIBM = 3;

	private static readonly MapField<uint, uint>.Codec MFBBGNMNGNI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> ICKOOCNGEHO = new MapField<uint, uint>();

	public const int MKDECKAJNGN = 4;

	private static readonly MapField<uint, uint>.Codec FBIPDFMGMEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> MCOEJNHBNJK = new MapField<uint, uint>();

	public const int OHOMENOPBCK = 5;

	private string FJKOJLNHJCE = "";

	public const int LJGIINNGDOA = 6;

	private string OFGDDEIEFPC = "";

	[DebuggerNonUserCode]
	public static MessageParser<BPICCFGLBGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TreasureRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> ODOGJLIGNNF => ICKOOCNGEHO;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AGJIEINGDGJ => MCOEJNHBNJK;

	[DebuggerNonUserCode]
	public string NCFLDJHHOAK
	{
		get
		{
			return FJKOJLNHJCE;
		}
		set
		{
			FJKOJLNHJCE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PPEMGEGCDGA
	{
		get
		{
			return OFGDDEIEFPC;
		}
		set
		{
			OFGDDEIEFPC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CGBPBKEOHLI => KJCIKGFCDEP;

	public MapField<uint, uint> INIJCFJPPFG => ODOGJLIGNNF;

	public MapField<uint, uint> LCMNOPGILLF => AGJIEINGDGJ;

	public string JPJPPFNNBDB => NCFLDJHHOAK;

	public string BPFFEKOCCMD => PPEMGEGCDGA;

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
			case 26u:
				ICKOOCNGEHO.AddEntriesFrom(NJLELAOLJLP, MFBBGNMNGNI);
				break;
			case 34u:
				MCOEJNHBNJK.AddEntriesFrom(NJLELAOLJLP, FBIPDFMGMEG);
				break;
			case 42u:
				NCFLDJHHOAK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				PPEMGEGCDGA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BPICCFGLBGJ Clone()
	{
		return new BPICCFGLBGJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPICCFGLBGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			ICKOOCNGEHO.Add(FAGMGGJEEDO.ICKOOCNGEHO);
			MCOEJNHBNJK.Add(FAGMGGJEEDO.MCOEJNHBNJK);
			if (FAGMGGJEEDO.NCFLDJHHOAK.Length != 0)
			{
				NCFLDJHHOAK = FAGMGGJEEDO.NCFLDJHHOAK;
			}
			if (FAGMGGJEEDO.PPEMGEGCDGA.Length != 0)
			{
				PPEMGEGCDGA = FAGMGGJEEDO.PPEMGEGCDGA;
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
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		ICKOOCNGEHO.WriteTo(PIDKCNDGKEF, MFBBGNMNGNI);
		MCOEJNHBNJK.WriteTo(PIDKCNDGKEF, FBIPDFMGMEG);
		if (NCFLDJHHOAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NCFLDJHHOAK);
		}
		if (PPEMGEGCDGA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(PPEMGEGCDGA);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(BPICCFGLBGJ FAGMGGJEEDO)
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
		if (!ODOGJLIGNNF.Equals(FAGMGGJEEDO.ODOGJLIGNNF))
		{
			return false;
		}
		if (!AGJIEINGDGJ.Equals(FAGMGGJEEDO.AGJIEINGDGJ))
		{
			return false;
		}
		if (NCFLDJHHOAK != FAGMGGJEEDO.NCFLDJHHOAK)
		{
			return false;
		}
		if (PPEMGEGCDGA != FAGMGGJEEDO.PPEMGEGCDGA)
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
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		num ^= ODOGJLIGNNF.GetHashCode();
		num ^= AGJIEINGDGJ.GetHashCode();
		if (NCFLDJHHOAK.Length != 0)
		{
			num ^= NCFLDJHHOAK.GetHashCode();
		}
		if (PPEMGEGCDGA.Length != 0)
		{
			num ^= PPEMGEGCDGA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BPICCFGLBGJ(BPICCFGLBGJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		ICKOOCNGEHO = FAGMGGJEEDO.ICKOOCNGEHO.Clone();
		MCOEJNHBNJK = FAGMGGJEEDO.MCOEJNHBNJK.Clone();
		FJKOJLNHJCE = FAGMGGJEEDO.FJKOJLNHJCE;
		OFGDDEIEFPC = FAGMGGJEEDO.OFGDDEIEFPC;
	}

	[DebuggerNonUserCode]
	public BPICCFGLBGJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPICCFGLBGJ);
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
		num += ICKOOCNGEHO.CalculateSize(MFBBGNMNGNI);
		num += MCOEJNHBNJK.CalculateSize(FBIPDFMGMEG);
		if (NCFLDJHHOAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NCFLDJHHOAK);
		}
		if (PPEMGEGCDGA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPEMGEGCDGA);
		}
		return num;
	}
}
