using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PFGEECIGOMK : FNJFJGIKAEC, IMessage<PFGEECIGOMK>, IMessage, IEquatable<PFGEECIGOMK>, IDeepCloneable<PFGEECIGOMK>
{
	private static readonly MessageParser<PFGEECIGOMK> MMNJJHHIGGP = new MessageParser<PFGEECIGOMK>(() => new PFGEECIGOMK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ACJAFJGHHOB = 2;

	private double JFKHCJECFKB;

	public const int OJNOFPEILAA = 3;

	private static readonly FieldCodec<double> GBIKLIDKKDD = FieldCodec.ForDouble(26u);

	private readonly RepeatedField<double> PKAKKJBBDMM = new RepeatedField<double>();

	public const int HEFICPKLHKO = 4;

	private static readonly FieldCodec<double> JIDBGJIGDDA = FieldCodec.ForDouble(34u);

	private readonly RepeatedField<double> DJBFNEHMMBK = new RepeatedField<double>();

	public const int EDJPIHPCALO = 5;

	private static readonly FieldCodec<double> IFEHGEMDGBI = FieldCodec.ForDouble(42u);

	private readonly RepeatedField<double> BJMDMALACBJ = new RepeatedField<double>();

	public const int CMIENHOPFPB = 6;

	private uint MFGGBEALJGP;

	public const int LIAJNGCDFIL = 7;

	private static readonly FieldCodec<double> CFEILDDDMPA = FieldCodec.ForDouble(58u);

	private readonly RepeatedField<double> PDKCONLPOCA = new RepeatedField<double>();

	public const int GPJHCGGMAOF = 8;

	private static readonly FieldCodec<double> FPAKHFDBGFN = FieldCodec.ForDouble(66u);

	private readonly RepeatedField<double> OAHKHLBPHHE = new RepeatedField<double>();

	public const int DHHOOGFKNHB = 9;

	private uint AKPJMONEPDN;

	public const int IAOECFCJMGK = 10;

	private uint OIIALMAHOJD;

	[DebuggerNonUserCode]
	public static MessageParser<PFGEECIGOMK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleCameraPlanReflection.Descriptor.MessageTypes.get_Item(0);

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
	public double MBPHCHFGEJC
	{
		get
		{
			return JFKHCJECFKB;
		}
		set
		{
			JFKHCJECFKB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> LPNFECJHPAN => PKAKKJBBDMM;

	[DebuggerNonUserCode]
	public RepeatedField<double> CKGFLJLBELD => DJBFNEHMMBK;

	[DebuggerNonUserCode]
	public RepeatedField<double> DMPNAHIDLAB => BJMDMALACBJ;

	[DebuggerNonUserCode]
	public uint DAEBCHFLIBI
	{
		get
		{
			return MFGGBEALJGP;
		}
		set
		{
			MFGGBEALJGP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> KODLJEHCMKO => PDKCONLPOCA;

	[DebuggerNonUserCode]
	public RepeatedField<double> KOHJLAFMKAP => OAHKHLBPHHE;

	[DebuggerNonUserCode]
	public uint JNLBOELMCBC
	{
		get
		{
			return AKPJMONEPDN;
		}
		set
		{
			AKPJMONEPDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGMMPPBFCEK
	{
		get
		{
			return OIIALMAHOJD;
		}
		set
		{
			OIIALMAHOJD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public double KFGNCMFAFDE => MBPHCHFGEJC;

	public RepeatedField<double> PPONCKNBFIM => LPNFECJHPAN;

	public RepeatedField<double> ANHAHNCDPAF => CKGFLJLBELD;

	public RepeatedField<double> GOJJGFMBOFP => DMPNAHIDLAB;

	public uint DCPFNLNEDKE => DAEBCHFLIBI;

	public RepeatedField<double> JAOPBLPKICI => KODLJEHCMKO;

	public RepeatedField<double> FGHNFLDJLMB => KOHJLAFMKAP;

	public uint GMNKONCKDPA => JNLBOELMCBC;

	public uint DOBDLBEIHCF => IGMMPPBFCEK;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MBPHCHFGEJC != 0.0)
		{
			num ^= MBPHCHFGEJC.GetHashCode();
		}
		num ^= PKAKKJBBDMM.GetHashCode();
		num ^= DJBFNEHMMBK.GetHashCode();
		num ^= BJMDMALACBJ.GetHashCode();
		if (DAEBCHFLIBI != 0)
		{
			num ^= DAEBCHFLIBI.GetHashCode();
		}
		num ^= PDKCONLPOCA.GetHashCode();
		num ^= OAHKHLBPHHE.GetHashCode();
		if (JNLBOELMCBC != 0)
		{
			num ^= JNLBOELMCBC.GetHashCode();
		}
		if (IGMMPPBFCEK != 0)
		{
			num ^= IGMMPPBFCEK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFGEECIGOMK);
	}

	[DebuggerNonUserCode]
	public bool Equals(PFGEECIGOMK FAGMGGJEEDO)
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
		if (MBPHCHFGEJC != FAGMGGJEEDO.MBPHCHFGEJC)
		{
			return false;
		}
		if (!PKAKKJBBDMM.Equals(FAGMGGJEEDO.PKAKKJBBDMM))
		{
			return false;
		}
		if (!DJBFNEHMMBK.Equals(FAGMGGJEEDO.DJBFNEHMMBK))
		{
			return false;
		}
		if (!BJMDMALACBJ.Equals(FAGMGGJEEDO.BJMDMALACBJ))
		{
			return false;
		}
		if (DAEBCHFLIBI != FAGMGGJEEDO.DAEBCHFLIBI)
		{
			return false;
		}
		if (!PDKCONLPOCA.Equals(FAGMGGJEEDO.PDKCONLPOCA))
		{
			return false;
		}
		if (!OAHKHLBPHHE.Equals(FAGMGGJEEDO.OAHKHLBPHHE))
		{
			return false;
		}
		if (JNLBOELMCBC != FAGMGGJEEDO.JNLBOELMCBC)
		{
			return false;
		}
		if (IGMMPPBFCEK != FAGMGGJEEDO.IGMMPPBFCEK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PFGEECIGOMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MBPHCHFGEJC != 0.0)
			{
				MBPHCHFGEJC = FAGMGGJEEDO.MBPHCHFGEJC;
			}
			PKAKKJBBDMM.Add(FAGMGGJEEDO.PKAKKJBBDMM);
			DJBFNEHMMBK.Add(FAGMGGJEEDO.DJBFNEHMMBK);
			BJMDMALACBJ.Add(FAGMGGJEEDO.BJMDMALACBJ);
			if (FAGMGGJEEDO.DAEBCHFLIBI != 0)
			{
				DAEBCHFLIBI = FAGMGGJEEDO.DAEBCHFLIBI;
			}
			PDKCONLPOCA.Add(FAGMGGJEEDO.PDKCONLPOCA);
			OAHKHLBPHHE.Add(FAGMGGJEEDO.OAHKHLBPHHE);
			if (FAGMGGJEEDO.JNLBOELMCBC != 0)
			{
				JNLBOELMCBC = FAGMGGJEEDO.JNLBOELMCBC;
			}
			if (FAGMGGJEEDO.IGMMPPBFCEK != 0)
			{
				IGMMPPBFCEK = FAGMGGJEEDO.IGMMPPBFCEK;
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
		if (MBPHCHFGEJC != 0.0)
		{
			num += 9;
		}
		num += PKAKKJBBDMM.CalculateSize(GBIKLIDKKDD);
		num += DJBFNEHMMBK.CalculateSize(JIDBGJIGDDA);
		num += BJMDMALACBJ.CalculateSize(IFEHGEMDGBI);
		if (DAEBCHFLIBI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DAEBCHFLIBI);
		}
		num += PDKCONLPOCA.CalculateSize(CFEILDDDMPA);
		num += OAHKHLBPHHE.CalculateSize(FPAKHFDBGFN);
		if (JNLBOELMCBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNLBOELMCBC);
		}
		if (IGMMPPBFCEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGMMPPBFCEK);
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
		if (MBPHCHFGEJC != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(MBPHCHFGEJC);
		}
		PKAKKJBBDMM.WriteTo(PIDKCNDGKEF, GBIKLIDKKDD);
		DJBFNEHMMBK.WriteTo(PIDKCNDGKEF, JIDBGJIGDDA);
		BJMDMALACBJ.WriteTo(PIDKCNDGKEF, IFEHGEMDGBI);
		if (DAEBCHFLIBI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DAEBCHFLIBI);
		}
		PDKCONLPOCA.WriteTo(PIDKCNDGKEF, CFEILDDDMPA);
		OAHKHLBPHHE.WriteTo(PIDKCNDGKEF, FPAKHFDBGFN);
		if (JNLBOELMCBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JNLBOELMCBC);
		}
		if (IGMMPPBFCEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IGMMPPBFCEK);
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
			case 17u:
				MBPHCHFGEJC = NJLELAOLJLP.ReadDouble();
				break;
			case 25u:
			case 26u:
				PKAKKJBBDMM.AddEntriesFrom(NJLELAOLJLP, GBIKLIDKKDD);
				break;
			case 33u:
			case 34u:
				DJBFNEHMMBK.AddEntriesFrom(NJLELAOLJLP, JIDBGJIGDDA);
				break;
			case 41u:
			case 42u:
				BJMDMALACBJ.AddEntriesFrom(NJLELAOLJLP, IFEHGEMDGBI);
				break;
			case 48u:
				DAEBCHFLIBI = NJLELAOLJLP.ReadUInt32();
				break;
			case 57u:
			case 58u:
				PDKCONLPOCA.AddEntriesFrom(NJLELAOLJLP, CFEILDDDMPA);
				break;
			case 65u:
			case 66u:
				OAHKHLBPHHE.AddEntriesFrom(NJLELAOLJLP, FPAKHFDBGFN);
				break;
			case 72u:
				JNLBOELMCBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				IGMMPPBFCEK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PFGEECIGOMK Clone()
	{
		return new PFGEECIGOMK(this);
	}

	[DebuggerNonUserCode]
	public PFGEECIGOMK(PFGEECIGOMK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JFKHCJECFKB = FAGMGGJEEDO.JFKHCJECFKB;
		PKAKKJBBDMM = FAGMGGJEEDO.PKAKKJBBDMM.Clone();
		DJBFNEHMMBK = FAGMGGJEEDO.DJBFNEHMMBK.Clone();
		BJMDMALACBJ = FAGMGGJEEDO.BJMDMALACBJ.Clone();
		MFGGBEALJGP = FAGMGGJEEDO.MFGGBEALJGP;
		PDKCONLPOCA = FAGMGGJEEDO.PDKCONLPOCA.Clone();
		OAHKHLBPHHE = FAGMGGJEEDO.OAHKHLBPHHE.Clone();
		AKPJMONEPDN = FAGMGGJEEDO.AKPJMONEPDN;
		OIIALMAHOJD = FAGMGGJEEDO.OIIALMAHOJD;
	}

	[DebuggerNonUserCode]
	public PFGEECIGOMK()
	{
	}
}
