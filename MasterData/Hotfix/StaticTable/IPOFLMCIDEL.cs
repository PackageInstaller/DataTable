using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPOFLMCIDEL : FNJFJGIKAEC, IMessage<IPOFLMCIDEL>, IMessage, IEquatable<IPOFLMCIDEL>, IDeepCloneable<IPOFLMCIDEL>
{
	private static readonly MessageParser<IPOFLMCIDEL> MMNJJHHIGGP = new MessageParser<IPOFLMCIDEL>(() => new IPOFLMCIDEL());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int NCINFPFKICI = 3;

	private string JIOBJNKOKNA = "";

	public const int BGKOLIOFAJK = 4;

	private uint LFNJFGIMFHM;

	public const int EEOGBIFIHKG = 5;

	private static readonly FieldCodec<uint> IBKLDOBMDNE = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IMDJFAGKMGD = new RepeatedField<uint>();

	public const int DLIDOPPJGDH = 6;

	private string HCBJODBMHIK = "";

	public const int GAEDICHLDBF = 7;

	private string CHNJOCFOGGD = "";

	public const int LLNNHFIALPG = 8;

	private static readonly FieldCodec<uint> KFPLAIEEJFM = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> ODHNBMAOGDA = new RepeatedField<uint>();

	public const int DHJGLCKBLFC = 9;

	private uint ENNJLLLJGBC;

	[DebuggerNonUserCode]
	public static MessageParser<IPOFLMCIDEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIobjDepotReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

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
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MBBACMGANGM
	{
		get
		{
			return LFNJFGIMFHM;
		}
		set
		{
			LFNJFGIMFHM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DFDLCIEFJNF => IMDJFAGKMGD;

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JFBFGOGKOIH
	{
		get
		{
			return CHNJOCFOGGD;
		}
		set
		{
			CHNJOCFOGGD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PAHBAAHGMHP => ODHNBMAOGDA;

	[DebuggerNonUserCode]
	public uint HHCCAHJMEKB
	{
		get
		{
			return ENNJLLLJGBC;
		}
		set
		{
			ENNJLLLJGBC = value;
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public uint LLKOLAIIBDB => MBBACMGANGM;

	public RepeatedField<uint> ECFOPJMNFDP => DFDLCIEFJNF;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public string NJDPBBKEGJK => JFBFGOGKOIH;

	public RepeatedField<uint> OMCAIALPDBI => PAHBAAHGMHP;

	public uint NJIJLOFCGGO => HHCCAHJMEKB;

	[DebuggerNonUserCode]
	public IPOFLMCIDEL(IPOFLMCIDEL FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
		IMDJFAGKMGD = FAGMGGJEEDO.IMDJFAGKMGD.Clone();
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		CHNJOCFOGGD = FAGMGGJEEDO.CHNJOCFOGGD;
		ODHNBMAOGDA = FAGMGGJEEDO.ODHNBMAOGDA.Clone();
		ENNJLLLJGBC = FAGMGGJEEDO.ENNJLLLJGBC;
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public bool Equals(IPOFLMCIDEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		if (!IMDJFAGKMGD.Equals(FAGMGGJEEDO.IMDJFAGKMGD))
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (JFBFGOGKOIH != FAGMGGJEEDO.JFBFGOGKOIH)
		{
			return false;
		}
		if (!ODHNBMAOGDA.Equals(FAGMGGJEEDO.ODHNBMAOGDA))
		{
			return false;
		}
		if (HHCCAHJMEKB != FAGMGGJEEDO.HHCCAHJMEKB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IPOFLMCIDEL Clone()
	{
		return new IPOFLMCIDEL(this);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				MBBACMGANGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				IMDJFAGKMGD.AddEntriesFrom(NJLELAOLJLP, IBKLDOBMDNE);
				break;
			case 50u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				JFBFGOGKOIH = NJLELAOLJLP.ReadString();
				break;
			case 64u:
			case 66u:
				ODHNBMAOGDA.AddEntriesFrom(NJLELAOLJLP, KFPLAIEEJFM);
				break;
			case 72u:
				HHCCAHJMEKB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPOFLMCIDEL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (MBBACMGANGM != 0)
		{
			num ^= MBBACMGANGM.GetHashCode();
		}
		num ^= IMDJFAGKMGD.GetHashCode();
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (JFBFGOGKOIH.Length != 0)
		{
			num ^= JFBFGOGKOIH.GetHashCode();
		}
		num ^= ODHNBMAOGDA.GetHashCode();
		if (HHCCAHJMEKB != 0)
		{
			num ^= HHCCAHJMEKB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPOFLMCIDEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.MBBACMGANGM != 0)
			{
				MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
			}
			IMDJFAGKMGD.Add(FAGMGGJEEDO.IMDJFAGKMGD);
			if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			if (FAGMGGJEEDO.JFBFGOGKOIH.Length != 0)
			{
				JFBFGOGKOIH = FAGMGGJEEDO.JFBFGOGKOIH;
			}
			ODHNBMAOGDA.Add(FAGMGGJEEDO.ODHNBMAOGDA);
			if (FAGMGGJEEDO.HHCCAHJMEKB != 0)
			{
				HHCCAHJMEKB = FAGMGGJEEDO.HHCCAHJMEKB;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (MBBACMGANGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MBBACMGANGM);
		}
		IMDJFAGKMGD.WriteTo(PIDKCNDGKEF, IBKLDOBMDNE);
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (JFBFGOGKOIH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(JFBFGOGKOIH);
		}
		ODHNBMAOGDA.WriteTo(PIDKCNDGKEF, KFPLAIEEJFM);
		if (HHCCAHJMEKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HHCCAHJMEKB);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (MBBACMGANGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBBACMGANGM);
		}
		num += IMDJFAGKMGD.CalculateSize(IBKLDOBMDNE);
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (JFBFGOGKOIH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JFBFGOGKOIH);
		}
		num += ODHNBMAOGDA.CalculateSize(KFPLAIEEJFM);
		if (HHCCAHJMEKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHCCAHJMEKB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IPOFLMCIDEL()
	{
	}
}
