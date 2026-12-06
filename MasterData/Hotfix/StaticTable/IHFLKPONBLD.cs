using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IHFLKPONBLD : FNJFJGIKAEC, IMessage<IHFLKPONBLD>, IMessage, IEquatable<IHFLKPONBLD>, IDeepCloneable<IHFLKPONBLD>
{
	private static readonly MessageParser<IHFLKPONBLD> MMNJJHHIGGP = new MessageParser<IHFLKPONBLD>(() => new IHFLKPONBLD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EHJLGLJHIFM = 2;

	private string ENCHIEIIEPG = "";

	public const int FDKHLMIMDFN = 3;

	private uint KNMOEHPGIFE;

	public const int EIFHHIDGEHA = 4;

	private bool AMFECHEEBNL;

	public const int MGBOCPHHGMN = 5;

	private string CDLFMJGAMNC = "";

	public const int JDLDKLKNKOC = 6;

	private uint JHKDLEKAJKO;

	public const int NMEJHFOEFIG = 7;

	private uint PHHKBLAPOLN;

	public const int KKMIFCNAHEK = 8;

	private string KBCDADAOALN = "";

	public const int DPKBJGLGBBE = 9;

	private static readonly FieldCodec<double> NFHANNPJNAO = FieldCodec.ForDouble(74u);

	private readonly RepeatedField<double> GGMLMMFIAJD = new RepeatedField<double>();

	public const int PHNENLELBGP = 10;

	private static readonly FieldCodec<uint> NNDFHLPECON = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> IGIMPBBGAPC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IHFLKPONBLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LngItemReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CJHHMFPOHGD
	{
		get
		{
			return ENCHIEIIEPG;
		}
		set
		{
			ENCHIEIIEPG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public bool NLIKBMIDKFO
	{
		get
		{
			return AMFECHEEBNL;
		}
		set
		{
			AMFECHEEBNL = value;
		}
	}

	[DebuggerNonUserCode]
	public string MBCCGBJCCKM
	{
		get
		{
			return CDLFMJGAMNC;
		}
		set
		{
			CDLFMJGAMNC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CCOJLPCHDJC
	{
		get
		{
			return JHKDLEKAJKO;
		}
		set
		{
			JHKDLEKAJKO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PCHJHNEAPGG
	{
		get
		{
			return PHHKBLAPOLN;
		}
		set
		{
			PHHKBLAPOLN = value;
		}
	}

	[DebuggerNonUserCode]
	public string GBIECFBLGON
	{
		get
		{
			return KBCDADAOALN;
		}
		set
		{
			KBCDADAOALN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<double> FPHBLBOMIPJ => GGMLMMFIAJD;

	[DebuggerNonUserCode]
	public RepeatedField<uint> CHMOHKJFIAL => IGIMPBBGAPC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string EAJAOJPAMGL => CJHHMFPOHGD;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public bool LEOBHFJKNEM => NLIKBMIDKFO;

	public string NGGAGLCLPCC => MBCCGBJCCKM;

	public uint LKLPMOHMOJM => CCOJLPCHDJC;

	public uint LGBKMADJNPD => PCHJHNEAPGG;

	public string ODAOOAPPEPN => GBIECFBLGON;

	public RepeatedField<double> DFJECEHFKNF => FPHBLBOMIPJ;

	public RepeatedField<uint> KJKLMMMNADA => CHMOHKJFIAL;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CJHHMFPOHGD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CJHHMFPOHGD);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (NLIKBMIDKFO)
		{
			num += 2;
		}
		if (MBCCGBJCCKM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBCCGBJCCKM);
		}
		if (CCOJLPCHDJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCOJLPCHDJC);
		}
		if (PCHJHNEAPGG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCHJHNEAPGG);
		}
		if (GBIECFBLGON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GBIECFBLGON);
		}
		num += GGMLMMFIAJD.CalculateSize(NFHANNPJNAO);
		return num + IGIMPBBGAPC.CalculateSize(NNDFHLPECON);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CJHHMFPOHGD.Length != 0)
		{
			num ^= CJHHMFPOHGD.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (NLIKBMIDKFO)
		{
			num ^= NLIKBMIDKFO.GetHashCode();
		}
		if (MBCCGBJCCKM.Length != 0)
		{
			num ^= MBCCGBJCCKM.GetHashCode();
		}
		if (CCOJLPCHDJC != 0)
		{
			num ^= CCOJLPCHDJC.GetHashCode();
		}
		if (PCHJHNEAPGG != 0)
		{
			num ^= PCHJHNEAPGG.GetHashCode();
		}
		if (GBIECFBLGON.Length != 0)
		{
			num ^= GBIECFBLGON.GetHashCode();
		}
		num ^= GGMLMMFIAJD.GetHashCode();
		return num ^ IGIMPBBGAPC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(IHFLKPONBLD FAGMGGJEEDO)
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
		if (CJHHMFPOHGD != FAGMGGJEEDO.CJHHMFPOHGD)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (NLIKBMIDKFO != FAGMGGJEEDO.NLIKBMIDKFO)
		{
			return false;
		}
		if (MBCCGBJCCKM != FAGMGGJEEDO.MBCCGBJCCKM)
		{
			return false;
		}
		if (CCOJLPCHDJC != FAGMGGJEEDO.CCOJLPCHDJC)
		{
			return false;
		}
		if (PCHJHNEAPGG != FAGMGGJEEDO.PCHJHNEAPGG)
		{
			return false;
		}
		if (GBIECFBLGON != FAGMGGJEEDO.GBIECFBLGON)
		{
			return false;
		}
		if (!GGMLMMFIAJD.Equals(FAGMGGJEEDO.GGMLMMFIAJD))
		{
			return false;
		}
		if (!IGIMPBBGAPC.Equals(FAGMGGJEEDO.IGIMPBBGAPC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IHFLKPONBLD(IHFLKPONBLD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ENCHIEIIEPG = FAGMGGJEEDO.ENCHIEIIEPG;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		AMFECHEEBNL = FAGMGGJEEDO.AMFECHEEBNL;
		CDLFMJGAMNC = FAGMGGJEEDO.CDLFMJGAMNC;
		JHKDLEKAJKO = FAGMGGJEEDO.JHKDLEKAJKO;
		PHHKBLAPOLN = FAGMGGJEEDO.PHHKBLAPOLN;
		KBCDADAOALN = FAGMGGJEEDO.KBCDADAOALN;
		GGMLMMFIAJD = FAGMGGJEEDO.GGMLMMFIAJD.Clone();
		IGIMPBBGAPC = FAGMGGJEEDO.IGIMPBBGAPC.Clone();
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
				CJHHMFPOHGD = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NLIKBMIDKFO = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				MBCCGBJCCKM = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				CCOJLPCHDJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PCHJHNEAPGG = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				GBIECFBLGON = NJLELAOLJLP.ReadString();
				break;
			case 73u:
			case 74u:
				GGMLMMFIAJD.AddEntriesFrom(NJLELAOLJLP, NFHANNPJNAO);
				break;
			case 80u:
			case 82u:
				IGIMPBBGAPC.AddEntriesFrom(NJLELAOLJLP, NNDFHLPECON);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IHFLKPONBLD Clone()
	{
		return new IHFLKPONBLD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CJHHMFPOHGD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CJHHMFPOHGD);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (NLIKBMIDKFO)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(NLIKBMIDKFO);
		}
		if (MBCCGBJCCKM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MBCCGBJCCKM);
		}
		if (CCOJLPCHDJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CCOJLPCHDJC);
		}
		if (PCHJHNEAPGG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PCHJHNEAPGG);
		}
		if (GBIECFBLGON.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GBIECFBLGON);
		}
		GGMLMMFIAJD.WriteTo(PIDKCNDGKEF, NFHANNPJNAO);
		IGIMPBBGAPC.WriteTo(PIDKCNDGKEF, NNDFHLPECON);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHFLKPONBLD);
	}

	[DebuggerNonUserCode]
	public IHFLKPONBLD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHFLKPONBLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CJHHMFPOHGD.Length != 0)
			{
				CJHHMFPOHGD = FAGMGGJEEDO.CJHHMFPOHGD;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.NLIKBMIDKFO)
			{
				NLIKBMIDKFO = FAGMGGJEEDO.NLIKBMIDKFO;
			}
			if (FAGMGGJEEDO.MBCCGBJCCKM.Length != 0)
			{
				MBCCGBJCCKM = FAGMGGJEEDO.MBCCGBJCCKM;
			}
			if (FAGMGGJEEDO.CCOJLPCHDJC != 0)
			{
				CCOJLPCHDJC = FAGMGGJEEDO.CCOJLPCHDJC;
			}
			if (FAGMGGJEEDO.PCHJHNEAPGG != 0)
			{
				PCHJHNEAPGG = FAGMGGJEEDO.PCHJHNEAPGG;
			}
			if (FAGMGGJEEDO.GBIECFBLGON.Length != 0)
			{
				GBIECFBLGON = FAGMGGJEEDO.GBIECFBLGON;
			}
			GGMLMMFIAJD.Add(FAGMGGJEEDO.GGMLMMFIAJD);
			IGIMPBBGAPC.Add(FAGMGGJEEDO.IGIMPBBGAPC);
		}
	}
}
