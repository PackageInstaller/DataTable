using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKHABBCCACK : FNJFJGIKAEC, IMessage<OKHABBCCACK>, IMessage, IEquatable<OKHABBCCACK>, IDeepCloneable<OKHABBCCACK>
{
	private static readonly MessageParser<OKHABBCCACK> MMNJJHHIGGP = new MessageParser<OKHABBCCACK>(() => new OKHABBCCACK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int CAPJAIGIDND = 4;

	private uint CFOANOIFCCK;

	public const int GEKOLJAEIBM = 5;

	private static readonly MapField<uint, uint>.Codec MFBBGNMNGNI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> ICKOOCNGEHO = new MapField<uint, uint>();

	public const int HHDDNJLJDGK = 6;

	private uint ODELKHLNIIO;

	public const int MKDECKAJNGN = 7;

	private static readonly MapField<uint, uint>.Codec FBIPDFMGMEG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> MCOEJNHBNJK = new MapField<uint, uint>();

	public const int JAMNLHOEEGL = 8;

	private uint GOCNMGFEBEG;

	[DebuggerNonUserCode]
	public static MessageParser<OKHABBCCACK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackBpRewardGoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AALIKJJLHFN
	{
		get
		{
			return CFOANOIFCCK;
		}
		set
		{
			CFOANOIFCCK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ODOGJLIGNNF => ICKOOCNGEHO;

	[DebuggerNonUserCode]
	public uint NEHELCAKFBI
	{
		get
		{
			return ODELKHLNIIO;
		}
		set
		{
			ODELKHLNIIO = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> AGJIEINGDGJ => MCOEJNHBNJK;

	[DebuggerNonUserCode]
	public uint JPKNGHLHNCO
	{
		get
		{
			return GOCNMGFEBEG;
		}
		set
		{
			GOCNMGFEBEG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint PGPOONBIEMN => AALIKJJLHFN;

	public MapField<uint, uint> INIJCFJPPFG => ODOGJLIGNNF;

	public uint DLKGMIMIAGB => NEHELCAKFBI;

	public MapField<uint, uint> LCMNOPGILLF => AGJIEINGDGJ;

	public uint FOIDCGONOKG => JPKNGHLHNCO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (AALIKJJLHFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AALIKJJLHFN);
		}
		num += ICKOOCNGEHO.CalculateSize(MFBBGNMNGNI);
		if (NEHELCAKFBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHELCAKFBI);
		}
		num += MCOEJNHBNJK.CalculateSize(FBIPDFMGMEG);
		if (JPKNGHLHNCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPKNGHLHNCO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OKHABBCCACK Clone()
	{
		return new OKHABBCCACK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKHABBCCACK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (AALIKJJLHFN != 0)
		{
			num ^= AALIKJJLHFN.GetHashCode();
		}
		num ^= ODOGJLIGNNF.GetHashCode();
		if (NEHELCAKFBI != 0)
		{
			num ^= NEHELCAKFBI.GetHashCode();
		}
		num ^= AGJIEINGDGJ.GetHashCode();
		if (JPKNGHLHNCO != 0)
		{
			num ^= JPKNGHLHNCO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OKHABBCCACK FAGMGGJEEDO)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (AALIKJJLHFN != FAGMGGJEEDO.AALIKJJLHFN)
		{
			return false;
		}
		if (!ODOGJLIGNNF.Equals(FAGMGGJEEDO.ODOGJLIGNNF))
		{
			return false;
		}
		if (NEHELCAKFBI != FAGMGGJEEDO.NEHELCAKFBI)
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
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (AALIKJJLHFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AALIKJJLHFN);
		}
		ICKOOCNGEHO.WriteTo(PIDKCNDGKEF, MFBBGNMNGNI);
		if (NEHELCAKFBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NEHELCAKFBI);
		}
		MCOEJNHBNJK.WriteTo(PIDKCNDGKEF, FBIPDFMGMEG);
		if (JPKNGHLHNCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JPKNGHLHNCO);
		}
	}

	[DebuggerNonUserCode]
	public OKHABBCCACK()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKHABBCCACK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.AALIKJJLHFN != 0)
			{
				AALIKJJLHFN = FAGMGGJEEDO.AALIKJJLHFN;
			}
			ICKOOCNGEHO.Add(FAGMGGJEEDO.ICKOOCNGEHO);
			if (FAGMGGJEEDO.NEHELCAKFBI != 0)
			{
				NEHELCAKFBI = FAGMGGJEEDO.NEHELCAKFBI;
			}
			MCOEJNHBNJK.Add(FAGMGGJEEDO.MCOEJNHBNJK);
			if (FAGMGGJEEDO.JPKNGHLHNCO != 0)
			{
				JPKNGHLHNCO = FAGMGGJEEDO.JPKNGHLHNCO;
			}
		}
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
			case 16u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AALIKJJLHFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				ICKOOCNGEHO.AddEntriesFrom(NJLELAOLJLP, MFBBGNMNGNI);
				break;
			case 48u:
				NEHELCAKFBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				MCOEJNHBNJK.AddEntriesFrom(NJLELAOLJLP, FBIPDFMGMEG);
				break;
			case 64u:
				JPKNGHLHNCO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OKHABBCCACK(OKHABBCCACK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		CFOANOIFCCK = FAGMGGJEEDO.CFOANOIFCCK;
		ICKOOCNGEHO = FAGMGGJEEDO.ICKOOCNGEHO.Clone();
		ODELKHLNIIO = FAGMGGJEEDO.ODELKHLNIIO;
		MCOEJNHBNJK = FAGMGGJEEDO.MCOEJNHBNJK.Clone();
		GOCNMGFEBEG = FAGMGGJEEDO.GOCNMGFEBEG;
	}
}
