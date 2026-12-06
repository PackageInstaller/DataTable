using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MDNMEPDBPPO : FNJFJGIKAEC, IMessage<MDNMEPDBPPO>, IMessage, IEquatable<MDNMEPDBPPO>, IDeepCloneable<MDNMEPDBPPO>
{
	private static readonly MessageParser<MDNMEPDBPPO> MMNJJHHIGGP = new MessageParser<MDNMEPDBPPO>(() => new MDNMEPDBPPO());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int GMIJBHMMJPH = 2;

	private uint JCBGFDPAJJD;

	public const int JCPFIHABGJF = 3;

	private uint EBCFFIJJPBG;

	public const int HLKLGBALDDP = 4;

	private static readonly MapField<uint, uint>.Codec LGNKEJMBPPI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> NIDHOKPBEGA = new MapField<uint, uint>();

	public const int JGJBFHNHPBM = 5;

	private static readonly FieldCodec<double> KLJAHPCHENG = FieldCodec.ForDouble(42u);

	private readonly RepeatedField<double> BEDEGMPKHKL = new RepeatedField<double>();

	public const int HGDPAEDOMCG = 6;

	private static readonly FieldCodec<double> OMOENGCFOMH = FieldCodec.ForDouble(50u);

	private readonly RepeatedField<double> NPLJLMHKGDE = new RepeatedField<double>();

	public const int IBDANEAIKPI = 7;

	private uint JFCMEMECAFO;

	public const int PPGMDFOOFIF = 8;

	private double HDOCGGGLFKF;

	public const int MPANFCPKEHH = 9;

	private uint EOBINFJCCEP;

	public const int KLCEJLFCPKN = 10;

	private static readonly FieldCodec<string> OFHCOKFLHBI = FieldCodec.ForString(82u);

	private readonly RepeatedField<string> EJHCIGCKKHG = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<MDNMEPDBPPO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OrderConfigSpReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FMGJGOFLDAA => NIDHOKPBEGA;

	[DebuggerNonUserCode]
	public RepeatedField<double> LFMOOFKPNOD => BEDEGMPKHKL;

	[DebuggerNonUserCode]
	public RepeatedField<double> OIHOGHDOJED => NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public uint JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	[DebuggerNonUserCode]
	public double DMAACACPCKB
	{
		get
		{
			return HDOCGGGLFKF;
		}
		set
		{
			HDOCGGGLFKF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDBCBCBCJIK
	{
		get
		{
			return EOBINFJCCEP;
		}
		set
		{
			EOBINFJCCEP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> LEMDDNIPBDM => EJHCIGCKKHG;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint INBEPFFJIJG => DLNMMODBIIJ;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	public MapField<uint, uint> AIMEPFPBMJJ => FMGJGOFLDAA;

	public RepeatedField<double> OIHPJCIMIEF => LFMOOFKPNOD;

	public RepeatedField<double> HKBKMKOIBMD => OIHOGHDOJED;

	public uint GMLNMKJCLGK => JENMMJFKBCO;

	public double JNCNIBJMIFK => DMAACACPCKB;

	public uint JLCKABEDKDB => DDBCBCBCJIK;

	public RepeatedField<string> PLMHMFLBDJA => LEMDDNIPBDM;

	[DebuggerNonUserCode]
	public void MergeFrom(MDNMEPDBPPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			NIDHOKPBEGA.Add(FAGMGGJEEDO.NIDHOKPBEGA);
			BEDEGMPKHKL.Add(FAGMGGJEEDO.BEDEGMPKHKL);
			NPLJLMHKGDE.Add(FAGMGGJEEDO.NPLJLMHKGDE);
			if (FAGMGGJEEDO.JENMMJFKBCO != 0)
			{
				JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
			}
			if (FAGMGGJEEDO.DMAACACPCKB != 0.0)
			{
				DMAACACPCKB = FAGMGGJEEDO.DMAACACPCKB;
			}
			if (FAGMGGJEEDO.DDBCBCBCJIK != 0)
			{
				DDBCBCBCJIK = FAGMGGJEEDO.DDBCBCBCJIK;
			}
			EJHCIGCKKHG.Add(FAGMGGJEEDO.EJHCIGCKKHG);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NIDHOKPBEGA.AddEntriesFrom(NJLELAOLJLP, LGNKEJMBPPI);
				break;
			case 41u:
			case 42u:
				BEDEGMPKHKL.AddEntriesFrom(NJLELAOLJLP, KLJAHPCHENG);
				break;
			case 49u:
			case 50u:
				NPLJLMHKGDE.AddEntriesFrom(NJLELAOLJLP, OMOENGCFOMH);
				break;
			case 56u:
				JENMMJFKBCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 65u:
				DMAACACPCKB = NJLELAOLJLP.ReadDouble();
				break;
			case 72u:
				DDBCBCBCJIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				EJHCIGCKKHG.AddEntriesFrom(NJLELAOLJLP, OFHCOKFLHBI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDNMEPDBPPO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		NIDHOKPBEGA.WriteTo(PIDKCNDGKEF, LGNKEJMBPPI);
		BEDEGMPKHKL.WriteTo(PIDKCNDGKEF, KLJAHPCHENG);
		NPLJLMHKGDE.WriteTo(PIDKCNDGKEF, OMOENGCFOMH);
		if (JENMMJFKBCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JENMMJFKBCO);
		}
		if (DMAACACPCKB != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(65);
			PIDKCNDGKEF.WriteDouble(DMAACACPCKB);
		}
		if (DDBCBCBCJIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DDBCBCBCJIK);
		}
		EJHCIGCKKHG.WriteTo(PIDKCNDGKEF, OFHCOKFLHBI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		num ^= FMGJGOFLDAA.GetHashCode();
		num ^= BEDEGMPKHKL.GetHashCode();
		num ^= NPLJLMHKGDE.GetHashCode();
		if (JENMMJFKBCO != 0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (DMAACACPCKB != 0.0)
		{
			num ^= DMAACACPCKB.GetHashCode();
		}
		if (DDBCBCBCJIK != 0)
		{
			num ^= DDBCBCBCJIK.GetHashCode();
		}
		return num ^ EJHCIGCKKHG.GetHashCode();
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public bool Equals(MDNMEPDBPPO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (!FMGJGOFLDAA.Equals(FAGMGGJEEDO.FMGJGOFLDAA))
		{
			return false;
		}
		if (!BEDEGMPKHKL.Equals(FAGMGGJEEDO.BEDEGMPKHKL))
		{
			return false;
		}
		if (!NPLJLMHKGDE.Equals(FAGMGGJEEDO.NPLJLMHKGDE))
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (DMAACACPCKB != FAGMGGJEEDO.DMAACACPCKB)
		{
			return false;
		}
		if (DDBCBCBCJIK != FAGMGGJEEDO.DDBCBCBCJIK)
		{
			return false;
		}
		if (!EJHCIGCKKHG.Equals(FAGMGGJEEDO.EJHCIGCKKHG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MDNMEPDBPPO(MDNMEPDBPPO FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		NIDHOKPBEGA = FAGMGGJEEDO.NIDHOKPBEGA.Clone();
		BEDEGMPKHKL = FAGMGGJEEDO.BEDEGMPKHKL.Clone();
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE.Clone();
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		HDOCGGGLFKF = FAGMGGJEEDO.HDOCGGGLFKF;
		EOBINFJCCEP = FAGMGGJEEDO.EOBINFJCCEP;
		EJHCIGCKKHG = FAGMGGJEEDO.EJHCIGCKKHG.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MDNMEPDBPPO()
	{
	}

	[DebuggerNonUserCode]
	public MDNMEPDBPPO Clone()
	{
		return new MDNMEPDBPPO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		num += NIDHOKPBEGA.CalculateSize(LGNKEJMBPPI);
		num += BEDEGMPKHKL.CalculateSize(KLJAHPCHENG);
		num += NPLJLMHKGDE.CalculateSize(OMOENGCFOMH);
		if (JENMMJFKBCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JENMMJFKBCO);
		}
		if (DMAACACPCKB != 0.0)
		{
			num += 9;
		}
		if (DDBCBCBCJIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDBCBCBCJIK);
		}
		return num + EJHCIGCKKHG.CalculateSize(OFHCOKFLHBI);
	}
}
