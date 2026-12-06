using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EGOFILAPJBI : FNJFJGIKAEC, IMessage<EGOFILAPJBI>, IMessage, IEquatable<EGOFILAPJBI>, IDeepCloneable<EGOFILAPJBI>
{
	private static readonly MessageParser<EGOFILAPJBI> MMNJJHHIGGP = new MessageParser<EGOFILAPJBI>(() => new EGOFILAPJBI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NPNGGIJEGKN = 2;

	private uint IELHFOIMGDD;

	public const int OLDIFBHJHLO = 3;

	private uint AJJIICKJNOG;

	public const int GNCCNNFLLBM = 4;

	private string AIMOJMJHOEI = "";

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int IOPAJFFOMHP = 6;

	private uint EAAADBDMNKN;

	public const int GFPNHHCDNKD = 7;

	private static readonly MapField<uint, uint>.Codec ENDDKFFLKNL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> GNKEJMDENCH = new MapField<uint, uint>();

	public const int IBBIHMDJMON = 8;

	private uint PCFPMIJGFPO;

	[DebuggerNonUserCode]
	public static MessageParser<EGOFILAPJBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunClassReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KEILHOPCGJC
	{
		get
		{
			return IELHFOIMGDD;
		}
		set
		{
			IELHFOIMGDD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJODPIAFEKM
	{
		get
		{
			return AJJIICKJNOG;
		}
		set
		{
			AJJIICKJNOG = value;
		}
	}

	[DebuggerNonUserCode]
	public string FCBKDOHDMFF
	{
		get
		{
			return AIMOJMJHOEI;
		}
		set
		{
			AIMOJMJHOEI = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint OMNHKBIKLIE
	{
		get
		{
			return EAAADBDMNKN;
		}
		set
		{
			EAAADBDMNKN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> LGIBKMJCLAD => GNKEJMDENCH;

	[DebuggerNonUserCode]
	public uint NJAPFKJDJBP
	{
		get
		{
			return PCFPMIJGFPO;
		}
		set
		{
			PCFPMIJGFPO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NHDPDEKMOBN => KEILHOPCGJC;

	public uint MJIONNECADD => EJODPIAFEKM;

	public string GPBIJEBEGDA => FCBKDOHDMFF;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint NNHEGEKGOAH => OMNHKBIKLIE;

	public MapField<uint, uint> HKFMKBEHIHI => LGIBKMJCLAD;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	[DebuggerNonUserCode]
	public EGOFILAPJBI(EGOFILAPJBI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IELHFOIMGDD = FAGMGGJEEDO.IELHFOIMGDD;
		AJJIICKJNOG = FAGMGGJEEDO.AJJIICKJNOG;
		AIMOJMJHOEI = FAGMGGJEEDO.AIMOJMJHOEI;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		EAAADBDMNKN = FAGMGGJEEDO.EAAADBDMNKN;
		GNKEJMDENCH = FAGMGGJEEDO.GNKEJMDENCH.Clone();
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KEILHOPCGJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEILHOPCGJC);
		}
		if (EJODPIAFEKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJODPIAFEKM);
		}
		if (FCBKDOHDMFF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FCBKDOHDMFF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (OMNHKBIKLIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMNHKBIKLIE);
		}
		num += GNKEJMDENCH.CalculateSize(ENDDKFFLKNL);
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EGOFILAPJBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KEILHOPCGJC != 0)
			{
				KEILHOPCGJC = FAGMGGJEEDO.KEILHOPCGJC;
			}
			if (FAGMGGJEEDO.EJODPIAFEKM != 0)
			{
				EJODPIAFEKM = FAGMGGJEEDO.EJODPIAFEKM;
			}
			if (FAGMGGJEEDO.FCBKDOHDMFF.Length != 0)
			{
				FCBKDOHDMFF = FAGMGGJEEDO.FCBKDOHDMFF;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.OMNHKBIKLIE != 0)
			{
				OMNHKBIKLIE = FAGMGGJEEDO.OMNHKBIKLIE;
			}
			GNKEJMDENCH.Add(FAGMGGJEEDO.GNKEJMDENCH);
			if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
			{
				NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EGOFILAPJBI Clone()
	{
		return new EGOFILAPJBI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EGOFILAPJBI FAGMGGJEEDO)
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
		if (KEILHOPCGJC != FAGMGGJEEDO.KEILHOPCGJC)
		{
			return false;
		}
		if (EJODPIAFEKM != FAGMGGJEEDO.EJODPIAFEKM)
		{
			return false;
		}
		if (FCBKDOHDMFF != FAGMGGJEEDO.FCBKDOHDMFF)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (OMNHKBIKLIE != FAGMGGJEEDO.OMNHKBIKLIE)
		{
			return false;
		}
		if (!LGIBKMJCLAD.Equals(FAGMGGJEEDO.LGIBKMJCLAD))
		{
			return false;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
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
		if (KEILHOPCGJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KEILHOPCGJC);
		}
		if (EJODPIAFEKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EJODPIAFEKM);
		}
		if (FCBKDOHDMFF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FCBKDOHDMFF);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (OMNHKBIKLIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OMNHKBIKLIE);
		}
		GNKEJMDENCH.WriteTo(PIDKCNDGKEF, ENDDKFFLKNL);
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
	}

	[DebuggerNonUserCode]
	public EGOFILAPJBI()
	{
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
				KEILHOPCGJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EJODPIAFEKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				FCBKDOHDMFF = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				OMNHKBIKLIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				GNKEJMDENCH.AddEntriesFrom(NJLELAOLJLP, ENDDKFFLKNL);
				break;
			case 64u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGOFILAPJBI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KEILHOPCGJC != 0)
		{
			num ^= KEILHOPCGJC.GetHashCode();
		}
		if (EJODPIAFEKM != 0)
		{
			num ^= EJODPIAFEKM.GetHashCode();
		}
		if (FCBKDOHDMFF.Length != 0)
		{
			num ^= FCBKDOHDMFF.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (OMNHKBIKLIE != 0)
		{
			num ^= OMNHKBIKLIE.GetHashCode();
		}
		num ^= LGIBKMJCLAD.GetHashCode();
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		return num;
	}
}
