using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MEGCAEFGOOC : FNJFJGIKAEC, IMessage<MEGCAEFGOOC>, IMessage, IEquatable<MEGCAEFGOOC>, IDeepCloneable<MEGCAEFGOOC>
{
	private static readonly MessageParser<MEGCAEFGOOC> MMNJJHHIGGP = new MessageParser<MEGCAEFGOOC>(() => new MEGCAEFGOOC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AKIKOIJLKDM = 2;

	private uint HKPNHKPDALJ;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int GBICMMOKGKL = 4;

	private static readonly MapField<string, string>.Codec IEJNNPHGJOE = new MapField<string, string>.Codec(FieldCodec.ForString(10u), FieldCodec.ForString(18u), 34u);

	private readonly MapField<string, string> NOIKBMKNGPH = new MapField<string, string>();

	public const int PCOHKLDAGIG = 5;

	private uint MNJKIFFDCGF;

	public const int NCINFPFKICI = 6;

	private static readonly FieldCodec<double> IPCOLLPEHEB = FieldCodec.ForDouble(50u);

	private readonly RepeatedField<double> JIOBJNKOKNA = new RepeatedField<double>();

	public const int CNIENCLALDL = 7;

	private static readonly FieldCodec<double> NPOIGAKHBLA = FieldCodec.ForDouble(58u);

	private readonly RepeatedField<double> NFLIBCHKOEM = new RepeatedField<double>();

	public const int BGKOLIOFAJK = 8;

	private static readonly FieldCodec<double> MFKDFKPNECJ = FieldCodec.ForDouble(66u);

	private readonly RepeatedField<double> LFNJFGIMFHM = new RepeatedField<double>();

	public const int PIPIHIGOOKO = 9;

	private static readonly MapField<uint, string>.Codec INCEJPCKAAM = new MapField<uint, string>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForString(18u), 74u);

	private readonly MapField<uint, string> KMHBADJJCNP = new MapField<uint, string>();

	public const int CAFEGBAGEFN = 10;

	private uint LOAENAGFBHH;

	public const int MBLKNPHKEEJ = 11;

	private string DFPAOACJJKP = "";

	public const int PJEPHEPEMLJ = 12;

	private bool LGLENPJDCGN;

	[DebuggerNonUserCode]
	public static MessageParser<MEGCAEFGOOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityPlatformActorReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MAGGIFBPLNC
	{
		get
		{
			return HKPNHKPDALJ;
		}
		set
		{
			HKPNHKPDALJ = value;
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
	public MapField<string, string> NEMCFNGIKKB => NOIKBMKNGPH;

	[DebuggerNonUserCode]
	public uint IAFJDOGNNLM
	{
		get
		{
			return MNJKIFFDCGF;
		}
		set
		{
			MNJKIFFDCGF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> BMPKMJAHGJB => JIOBJNKOKNA;

	[DebuggerNonUserCode]
	public RepeatedField<double> OJCMHBFMPAM => NFLIBCHKOEM;

	[DebuggerNonUserCode]
	public RepeatedField<double> MBBACMGANGM => LFNJFGIMFHM;

	[DebuggerNonUserCode]
	public MapField<uint, string> KGCGOMHGGGG => KMHBADJJCNP;

	[DebuggerNonUserCode]
	public uint JILLNHKEAKG
	{
		get
		{
			return LOAENAGFBHH;
		}
		set
		{
			LOAENAGFBHH = value;
		}
	}

	[DebuggerNonUserCode]
	public string GEPGONNMGBP
	{
		get
		{
			return DFPAOACJJKP;
		}
		set
		{
			DFPAOACJJKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool OKCOGEMNMOH
	{
		get
		{
			return LGLENPJDCGN;
		}
		set
		{
			LGLENPJDCGN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LPMIOKGKPDM => MAGGIFBPLNC;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public MapField<string, string> KADMGCKFHND => NEMCFNGIKKB;

	public uint CIKJEHLNBCI => IAFJDOGNNLM;

	public RepeatedField<double> OPADFCOKLIM => BMPKMJAHGJB;

	public RepeatedField<double> NLEPJEHDPIN => OJCMHBFMPAM;

	public RepeatedField<double> LLKOLAIIBDB => MBBACMGANGM;

	public MapField<uint, string> LKBKJBOPILJ => KGCGOMHGGGG;

	public uint BCOFIECKBCB => JILLNHKEAKG;

	public string OEGJLBAHNMI => GEPGONNMGBP;

	public bool JIFOJEBIKCJ => OKCOGEMNMOH;

	[DebuggerNonUserCode]
	public bool Equals(MEGCAEFGOOC FAGMGGJEEDO)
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
		if (MAGGIFBPLNC != FAGMGGJEEDO.MAGGIFBPLNC)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!NEMCFNGIKKB.Equals(FAGMGGJEEDO.NEMCFNGIKKB))
		{
			return false;
		}
		if (IAFJDOGNNLM != FAGMGGJEEDO.IAFJDOGNNLM)
		{
			return false;
		}
		if (!JIOBJNKOKNA.Equals(FAGMGGJEEDO.JIOBJNKOKNA))
		{
			return false;
		}
		if (!NFLIBCHKOEM.Equals(FAGMGGJEEDO.NFLIBCHKOEM))
		{
			return false;
		}
		if (!LFNJFGIMFHM.Equals(FAGMGGJEEDO.LFNJFGIMFHM))
		{
			return false;
		}
		if (!KGCGOMHGGGG.Equals(FAGMGGJEEDO.KGCGOMHGGGG))
		{
			return false;
		}
		if (JILLNHKEAKG != FAGMGGJEEDO.JILLNHKEAKG)
		{
			return false;
		}
		if (GEPGONNMGBP != FAGMGGJEEDO.GEPGONNMGBP)
		{
			return false;
		}
		if (OKCOGEMNMOH != FAGMGGJEEDO.OKCOGEMNMOH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MAGGIFBPLNC != 0)
		{
			num ^= MAGGIFBPLNC.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= NEMCFNGIKKB.GetHashCode();
		if (IAFJDOGNNLM != 0)
		{
			num ^= IAFJDOGNNLM.GetHashCode();
		}
		num ^= JIOBJNKOKNA.GetHashCode();
		num ^= NFLIBCHKOEM.GetHashCode();
		num ^= LFNJFGIMFHM.GetHashCode();
		num ^= KGCGOMHGGGG.GetHashCode();
		if (JILLNHKEAKG != 0)
		{
			num ^= JILLNHKEAKG.GetHashCode();
		}
		if (GEPGONNMGBP.Length != 0)
		{
			num ^= GEPGONNMGBP.GetHashCode();
		}
		if (OKCOGEMNMOH)
		{
			num ^= OKCOGEMNMOH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MEGCAEFGOOC Clone()
	{
		return new MEGCAEFGOOC(this);
	}

	[DebuggerNonUserCode]
	public MEGCAEFGOOC(MEGCAEFGOOC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HKPNHKPDALJ = FAGMGGJEEDO.HKPNHKPDALJ;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NOIKBMKNGPH = FAGMGGJEEDO.NOIKBMKNGPH.Clone();
		MNJKIFFDCGF = FAGMGGJEEDO.MNJKIFFDCGF;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA.Clone();
		NFLIBCHKOEM = FAGMGGJEEDO.NFLIBCHKOEM.Clone();
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM.Clone();
		KMHBADJJCNP = FAGMGGJEEDO.KMHBADJJCNP.Clone();
		LOAENAGFBHH = FAGMGGJEEDO.LOAENAGFBHH;
		DFPAOACJJKP = FAGMGGJEEDO.DFPAOACJJKP;
		LGLENPJDCGN = FAGMGGJEEDO.LGLENPJDCGN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MAGGIFBPLNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAGGIFBPLNC);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += NOIKBMKNGPH.CalculateSize(IEJNNPHGJOE);
		if (IAFJDOGNNLM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAFJDOGNNLM);
		}
		num += JIOBJNKOKNA.CalculateSize(IPCOLLPEHEB);
		num += NFLIBCHKOEM.CalculateSize(NPOIGAKHBLA);
		num += LFNJFGIMFHM.CalculateSize(MFKDFKPNECJ);
		num += KMHBADJJCNP.CalculateSize(INCEJPCKAAM);
		if (JILLNHKEAKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JILLNHKEAKG);
		}
		if (GEPGONNMGBP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GEPGONNMGBP);
		}
		if (OKCOGEMNMOH)
		{
			num += 2;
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
		if (MAGGIFBPLNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MAGGIFBPLNC);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		NOIKBMKNGPH.WriteTo(PIDKCNDGKEF, IEJNNPHGJOE);
		if (IAFJDOGNNLM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IAFJDOGNNLM);
		}
		JIOBJNKOKNA.WriteTo(PIDKCNDGKEF, IPCOLLPEHEB);
		NFLIBCHKOEM.WriteTo(PIDKCNDGKEF, NPOIGAKHBLA);
		LFNJFGIMFHM.WriteTo(PIDKCNDGKEF, MFKDFKPNECJ);
		KMHBADJJCNP.WriteTo(PIDKCNDGKEF, INCEJPCKAAM);
		if (JILLNHKEAKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JILLNHKEAKG);
		}
		if (GEPGONNMGBP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(GEPGONNMGBP);
		}
		if (OKCOGEMNMOH)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(OKCOGEMNMOH);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MEGCAEFGOOC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MEGCAEFGOOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MAGGIFBPLNC != 0)
			{
				MAGGIFBPLNC = FAGMGGJEEDO.MAGGIFBPLNC;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			NOIKBMKNGPH.Add(FAGMGGJEEDO.NOIKBMKNGPH);
			if (FAGMGGJEEDO.IAFJDOGNNLM != 0)
			{
				IAFJDOGNNLM = FAGMGGJEEDO.IAFJDOGNNLM;
			}
			JIOBJNKOKNA.Add(FAGMGGJEEDO.JIOBJNKOKNA);
			NFLIBCHKOEM.Add(FAGMGGJEEDO.NFLIBCHKOEM);
			LFNJFGIMFHM.Add(FAGMGGJEEDO.LFNJFGIMFHM);
			KMHBADJJCNP.Add(FAGMGGJEEDO.KMHBADJJCNP);
			if (FAGMGGJEEDO.JILLNHKEAKG != 0)
			{
				JILLNHKEAKG = FAGMGGJEEDO.JILLNHKEAKG;
			}
			if (FAGMGGJEEDO.GEPGONNMGBP.Length != 0)
			{
				GEPGONNMGBP = FAGMGGJEEDO.GEPGONNMGBP;
			}
			if (FAGMGGJEEDO.OKCOGEMNMOH)
			{
				OKCOGEMNMOH = FAGMGGJEEDO.OKCOGEMNMOH;
			}
		}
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
				MAGGIFBPLNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NOIKBMKNGPH.AddEntriesFrom(NJLELAOLJLP, IEJNNPHGJOE);
				break;
			case 40u:
				IAFJDOGNNLM = NJLELAOLJLP.ReadUInt32();
				break;
			case 49u:
			case 50u:
				JIOBJNKOKNA.AddEntriesFrom(NJLELAOLJLP, IPCOLLPEHEB);
				break;
			case 57u:
			case 58u:
				NFLIBCHKOEM.AddEntriesFrom(NJLELAOLJLP, NPOIGAKHBLA);
				break;
			case 65u:
			case 66u:
				LFNJFGIMFHM.AddEntriesFrom(NJLELAOLJLP, MFKDFKPNECJ);
				break;
			case 74u:
				KMHBADJJCNP.AddEntriesFrom(NJLELAOLJLP, INCEJPCKAAM);
				break;
			case 80u:
				JILLNHKEAKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				GEPGONNMGBP = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				OKCOGEMNMOH = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEGCAEFGOOC);
	}
}
