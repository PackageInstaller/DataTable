using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GFEPCPDPDCC : FNJFJGIKAEC, IMessage<GFEPCPDPDCC>, IMessage, IEquatable<GFEPCPDPDCC>, IDeepCloneable<GFEPCPDPDCC>
{
	private static readonly MessageParser<GFEPCPDPDCC> MMNJJHHIGGP = new MessageParser<GFEPCPDPDCC>(() => new GFEPCPDPDCC());

	public const int BBNDEJANCFO = 1;

	private uint HDDKFCLKJNM;

	public const int NBOCAKIFIFP = 2;

	private string GOAILNJPGKM = "";

	public const int BNHDAFAOCHG = 3;

	private static readonly MapField<uint, uint>.Codec BLKOOPIBLPL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> JLPKPPGANNE = new MapField<uint, uint>();

	public const int DENCCMHCAJJ = 4;

	private static readonly MapField<uint, int>.Codec LJEDJLHGFGF = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<uint, int> KPIEIGECMEG = new MapField<uint, int>();

	public const int HEMOMEJOMGA = 5;

	private static readonly FieldCodec<uint> GDPNDIGMOND = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> NDGIHOMGIHF = new RepeatedField<uint>();

	public const int KIAFNICMDAP = 6;

	private static readonly FieldCodec<uint> LPMOCMEEJBA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LBHMDHPFNIE = new RepeatedField<uint>();

	public const int HHJJMPLLGHH = 7;

	private uint IELNOLAGBKB;

	[DebuggerNonUserCode]
	public static MessageParser<GFEPCPDPDCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestStepReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IHBGFLCFFBE
	{
		get
		{
			return HDDKFCLKJNM;
		}
		set
		{
			HDDKFCLKJNM = value;
		}
	}

	[DebuggerNonUserCode]
	public string LGBNACMBEJD
	{
		get
		{
			return GOAILNJPGKM;
		}
		set
		{
			GOAILNJPGKM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OIHHCJJIKPL => JLPKPPGANNE;

	[DebuggerNonUserCode]
	public MapField<uint, int> AHJGKAKOBFK => KPIEIGECMEG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ENCFOBBJGLE => NDGIHOMGIHF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> NPHLLINGNEK => LBHMDHPFNIE;

	[DebuggerNonUserCode]
	public uint MDKLNKHEMKA
	{
		get
		{
			return IELNOLAGBKB;
		}
		set
		{
			IELNOLAGBKB = value;
		}
	}

	public uint LEDPGDLPMLE => IHBGFLCFFBE;

	public string FIJMMGOOBDM => LGBNACMBEJD;

	public MapField<uint, uint> GKAJJFKLJBJ => OIHHCJJIKPL;

	public MapField<uint, int> PHKFGPNICMB => AHJGKAKOBFK;

	public RepeatedField<uint> CEDPLCFPKBP => ENCFOBBJGLE;

	public RepeatedField<uint> PDBLFLCGHJP => NPHLLINGNEK;

	public uint OPHOGOFNMMP => MDKLNKHEMKA;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IHBGFLCFFBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IHBGFLCFFBE);
		}
		if (LGBNACMBEJD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LGBNACMBEJD);
		}
		JLPKPPGANNE.WriteTo(PIDKCNDGKEF, BLKOOPIBLPL);
		KPIEIGECMEG.WriteTo(PIDKCNDGKEF, LJEDJLHGFGF);
		NDGIHOMGIHF.WriteTo(PIDKCNDGKEF, GDPNDIGMOND);
		LBHMDHPFNIE.WriteTo(PIDKCNDGKEF, LPMOCMEEJBA);
		if (MDKLNKHEMKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MDKLNKHEMKA);
		}
	}

	[DebuggerNonUserCode]
	public GFEPCPDPDCC()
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
				IHBGFLCFFBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LGBNACMBEJD = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				JLPKPPGANNE.AddEntriesFrom(NJLELAOLJLP, BLKOOPIBLPL);
				break;
			case 34u:
				KPIEIGECMEG.AddEntriesFrom(NJLELAOLJLP, LJEDJLHGFGF);
				break;
			case 40u:
			case 42u:
				NDGIHOMGIHF.AddEntriesFrom(NJLELAOLJLP, GDPNDIGMOND);
				break;
			case 48u:
			case 50u:
				LBHMDHPFNIE.AddEntriesFrom(NJLELAOLJLP, LPMOCMEEJBA);
				break;
			case 56u:
				MDKLNKHEMKA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IHBGFLCFFBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IHBGFLCFFBE);
		}
		if (LGBNACMBEJD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LGBNACMBEJD);
		}
		num += JLPKPPGANNE.CalculateSize(BLKOOPIBLPL);
		num += KPIEIGECMEG.CalculateSize(LJEDJLHGFGF);
		num += NDGIHOMGIHF.CalculateSize(GDPNDIGMOND);
		num += LBHMDHPFNIE.CalculateSize(LPMOCMEEJBA);
		if (MDKLNKHEMKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MDKLNKHEMKA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GFEPCPDPDCC Clone()
	{
		return new GFEPCPDPDCC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFEPCPDPDCC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IHBGFLCFFBE != 0)
		{
			num ^= IHBGFLCFFBE.GetHashCode();
		}
		if (LGBNACMBEJD.Length != 0)
		{
			num ^= LGBNACMBEJD.GetHashCode();
		}
		num ^= OIHHCJJIKPL.GetHashCode();
		num ^= AHJGKAKOBFK.GetHashCode();
		num ^= NDGIHOMGIHF.GetHashCode();
		num ^= LBHMDHPFNIE.GetHashCode();
		if (MDKLNKHEMKA != 0)
		{
			num ^= MDKLNKHEMKA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GFEPCPDPDCC(GFEPCPDPDCC FAGMGGJEEDO)
		: this()
	{
		HDDKFCLKJNM = FAGMGGJEEDO.HDDKFCLKJNM;
		GOAILNJPGKM = FAGMGGJEEDO.GOAILNJPGKM;
		JLPKPPGANNE = FAGMGGJEEDO.JLPKPPGANNE.Clone();
		KPIEIGECMEG = FAGMGGJEEDO.KPIEIGECMEG.Clone();
		NDGIHOMGIHF = FAGMGGJEEDO.NDGIHOMGIHF.Clone();
		LBHMDHPFNIE = FAGMGGJEEDO.LBHMDHPFNIE.Clone();
		IELNOLAGBKB = FAGMGGJEEDO.IELNOLAGBKB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GFEPCPDPDCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IHBGFLCFFBE != 0)
			{
				IHBGFLCFFBE = FAGMGGJEEDO.IHBGFLCFFBE;
			}
			if (FAGMGGJEEDO.LGBNACMBEJD.Length != 0)
			{
				LGBNACMBEJD = FAGMGGJEEDO.LGBNACMBEJD;
			}
			JLPKPPGANNE.Add(FAGMGGJEEDO.JLPKPPGANNE);
			KPIEIGECMEG.Add(FAGMGGJEEDO.KPIEIGECMEG);
			NDGIHOMGIHF.Add(FAGMGGJEEDO.NDGIHOMGIHF);
			LBHMDHPFNIE.Add(FAGMGGJEEDO.LBHMDHPFNIE);
			if (FAGMGGJEEDO.MDKLNKHEMKA != 0)
			{
				MDKLNKHEMKA = FAGMGGJEEDO.MDKLNKHEMKA;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GFEPCPDPDCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IHBGFLCFFBE != FAGMGGJEEDO.IHBGFLCFFBE)
		{
			return false;
		}
		if (LGBNACMBEJD != FAGMGGJEEDO.LGBNACMBEJD)
		{
			return false;
		}
		if (!OIHHCJJIKPL.Equals(FAGMGGJEEDO.OIHHCJJIKPL))
		{
			return false;
		}
		if (!AHJGKAKOBFK.Equals(FAGMGGJEEDO.AHJGKAKOBFK))
		{
			return false;
		}
		if (!NDGIHOMGIHF.Equals(FAGMGGJEEDO.NDGIHOMGIHF))
		{
			return false;
		}
		if (!LBHMDHPFNIE.Equals(FAGMGGJEEDO.LBHMDHPFNIE))
		{
			return false;
		}
		if (MDKLNKHEMKA != FAGMGGJEEDO.MDKLNKHEMKA)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return IHBGFLCFFBE;
	}
}
