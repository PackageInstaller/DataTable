using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FMDFEKMJECB : FNJFJGIKAEC, IMessage<FMDFEKMJECB>, IMessage, IEquatable<FMDFEKMJECB>, IDeepCloneable<FMDFEKMJECB>
{
	private static readonly MessageParser<FMDFEKMJECB> MMNJJHHIGGP = new MessageParser<FMDFEKMJECB>(() => new FMDFEKMJECB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EHJLGLJHIFM = 2;

	private string ENCHIEIIEPG = "";

	public const int CDHAHFHMKMJ = 3;

	private string KAEDFKPDEKH = "";

	public const int KFMJHJHAEAB = 4;

	private uint BGPOJFCKDCN;

	public const int OFBJPNLLDHP = 5;

	private string AKOMHHLPDNB = "";

	public const int JDLDKLKNKOC = 6;

	private uint JHKDLEKAJKO;

	public const int KKMIFCNAHEK = 7;

	private string KBCDADAOALN = "";

	public const int DPKBJGLGBBE = 8;

	private static readonly FieldCodec<double> NFHANNPJNAO = FieldCodec.ForDouble(66u);

	private readonly RepeatedField<double> GGMLMMFIAJD = new RepeatedField<double>();

	public const int PHNENLELBGP = 9;

	private static readonly FieldCodec<uint> NNDFHLPECON = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> IGIMPBBGAPC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FMDFEKMJECB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LngGiftReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OJBADDCFKGM
	{
		get
		{
			return KAEDFKPDEKH;
		}
		set
		{
			KAEDFKPDEKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NGOJOCAPCHO
	{
		get
		{
			return BGPOJFCKDCN;
		}
		set
		{
			BGPOJFCKDCN = value;
		}
	}

	[DebuggerNonUserCode]
	public string OCIPEFDNGOB
	{
		get
		{
			return AKOMHHLPDNB;
		}
		set
		{
			AKOMHHLPDNB = ProtoPreconditions.CheckNotNull(value, "value");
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

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public uint GNCPDBHPMIB => NGOJOCAPCHO;

	public string MICLJJNHJEA => OCIPEFDNGOB;

	public uint LKLPMOHMOJM => CCOJLPCHDJC;

	public string ODAOOAPPEPN => GBIECFBLGON;

	public RepeatedField<double> DFJECEHFKNF => FPHBLBOMIPJ;

	public RepeatedField<uint> KJKLMMMNADA => CHMOHKJFIAL;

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
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		if (NGOJOCAPCHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGOJOCAPCHO);
		}
		if (OCIPEFDNGOB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OCIPEFDNGOB);
		}
		if (CCOJLPCHDJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCOJLPCHDJC);
		}
		if (GBIECFBLGON.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GBIECFBLGON);
		}
		num += GGMLMMFIAJD.CalculateSize(NFHANNPJNAO);
		return num + IGIMPBBGAPC.CalculateSize(NNDFHLPECON);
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
			case 26u:
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				NGOJOCAPCHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				OCIPEFDNGOB = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				CCOJLPCHDJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				GBIECFBLGON = NJLELAOLJLP.ReadString();
				break;
			case 65u:
			case 66u:
				GGMLMMFIAJD.AddEntriesFrom(NJLELAOLJLP, NFHANNPJNAO);
				break;
			case 72u:
			case 74u:
				IGIMPBBGAPC.AddEntriesFrom(NJLELAOLJLP, NNDFHLPECON);
				break;
			}
		}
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
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		if (NGOJOCAPCHO != 0)
		{
			num ^= NGOJOCAPCHO.GetHashCode();
		}
		if (OCIPEFDNGOB.Length != 0)
		{
			num ^= OCIPEFDNGOB.GetHashCode();
		}
		if (CCOJLPCHDJC != 0)
		{
			num ^= CCOJLPCHDJC.GetHashCode();
		}
		if (GBIECFBLGON.Length != 0)
		{
			num ^= GBIECFBLGON.GetHashCode();
		}
		num ^= GGMLMMFIAJD.GetHashCode();
		return num ^ IGIMPBBGAPC.GetHashCode();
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
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		if (NGOJOCAPCHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NGOJOCAPCHO);
		}
		if (OCIPEFDNGOB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OCIPEFDNGOB);
		}
		if (CCOJLPCHDJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CCOJLPCHDJC);
		}
		if (GBIECFBLGON.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GBIECFBLGON);
		}
		GGMLMMFIAJD.WriteTo(PIDKCNDGKEF, NFHANNPJNAO);
		IGIMPBBGAPC.WriteTo(PIDKCNDGKEF, NNDFHLPECON);
	}

	[DebuggerNonUserCode]
	public FMDFEKMJECB(FMDFEKMJECB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ENCHIEIIEPG = FAGMGGJEEDO.ENCHIEIIEPG;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		BGPOJFCKDCN = FAGMGGJEEDO.BGPOJFCKDCN;
		AKOMHHLPDNB = FAGMGGJEEDO.AKOMHHLPDNB;
		JHKDLEKAJKO = FAGMGGJEEDO.JHKDLEKAJKO;
		KBCDADAOALN = FAGMGGJEEDO.KBCDADAOALN;
		GGMLMMFIAJD = FAGMGGJEEDO.GGMLMMFIAJD.Clone();
		IGIMPBBGAPC = FAGMGGJEEDO.IGIMPBBGAPC.Clone();
	}

	[DebuggerNonUserCode]
	public FMDFEKMJECB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FMDFEKMJECB FAGMGGJEEDO)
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
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (NGOJOCAPCHO != FAGMGGJEEDO.NGOJOCAPCHO)
		{
			return false;
		}
		if (OCIPEFDNGOB != FAGMGGJEEDO.OCIPEFDNGOB)
		{
			return false;
		}
		if (CCOJLPCHDJC != FAGMGGJEEDO.CCOJLPCHDJC)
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
	public void MergeFrom(FMDFEKMJECB FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
			{
				OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
			}
			if (FAGMGGJEEDO.NGOJOCAPCHO != 0)
			{
				NGOJOCAPCHO = FAGMGGJEEDO.NGOJOCAPCHO;
			}
			if (FAGMGGJEEDO.OCIPEFDNGOB.Length != 0)
			{
				OCIPEFDNGOB = FAGMGGJEEDO.OCIPEFDNGOB;
			}
			if (FAGMGGJEEDO.CCOJLPCHDJC != 0)
			{
				CCOJLPCHDJC = FAGMGGJEEDO.CCOJLPCHDJC;
			}
			if (FAGMGGJEEDO.GBIECFBLGON.Length != 0)
			{
				GBIECFBLGON = FAGMGGJEEDO.GBIECFBLGON;
			}
			GGMLMMFIAJD.Add(FAGMGGJEEDO.GGMLMMFIAJD);
			IGIMPBBGAPC.Add(FAGMGGJEEDO.IGIMPBBGAPC);
		}
	}

	[DebuggerNonUserCode]
	public FMDFEKMJECB Clone()
	{
		return new FMDFEKMJECB(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FMDFEKMJECB);
	}
}
