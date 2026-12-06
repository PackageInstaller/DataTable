using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class POFDMGPCKEO : IMessage<POFDMGPCKEO>, IMessage, IEquatable<POFDMGPCKEO>, IDeepCloneable<POFDMGPCKEO>, IBufferMessage
{
	private static readonly MessageParser<POFDMGPCKEO> MMNJJHHIGGP = new MessageParser<POFDMGPCKEO>(() => new POFDMGPCKEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BFMIPOMKCLA = 1;

	private uint IHFMBNPIHDE;

	public const int BNKKNAFEJLO = 2;

	private uint ICFBKCJAPOK;

	public const int KNPLGCJIAMO = 3;

	private ulong FNBDIEJNGMI;

	public const int PNOFBLHLOIM = 4;

	private KBAHHGBMFGB ENGLNJNNAOJ;

	public const int OHDLDDKACKN = 5;

	private int OHEKKFEFIIN;

	public const int IDCEKCIKJBB = 6;

	private uint GNMMKACGAII;

	public const int CGNGAMBBICN = 7;

	private uint LANJDJMLNKF;

	public const int OLLOBBHPNKM = 8;

	private uint CBOAIEEOBNM;

	public const int ANADBPNHGPA = 9;

	private uint PPCJKDOCPOP;

	public const int NKHICNLHKKL = 10;

	private uint KJFFJBDOECA;

	public const int KEHCMPGADPE = 11;

	private uint OLEFDDHDKAI;

	public const int DJCNKOOCHBG = 12;

	private uint JLNHDKEIEIP;

	public const int NOAJKHKNJNF = 13;

	private uint KDFEOOPMIOI;

	public const int HAFFEOEJMEE = 14;

	private uint LDAILIBMODM;

	public const int DCMHKEBOFNM = 15;

	private static readonly MapField<uint, uint>.Codec PKBONHDJNCE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 122u);

	private readonly MapField<uint, uint> APJAOHHPMNH = new MapField<uint, uint>();

	public const int GHIFMDKICNB = 16;

	private uint NEBEOEIEGAI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<POFDMGPCKEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(66);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AICJDAFFBNB
	{
		get
		{
			return IHFMBNPIHDE;
		}
		set
		{
			IHFMBNPIHDE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBAHHGBMFGB OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JPKGADFIJAC
	{
		get
		{
			return GNMMKACGAII;
		}
		set
		{
			GNMMKACGAII = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HOIIAPEPJDH
	{
		get
		{
			return LANJDJMLNKF;
		}
		set
		{
			LANJDJMLNKF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EOHFODJLHEL
	{
		get
		{
			return CBOAIEEOBNM;
		}
		set
		{
			CBOAIEEOBNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NLPGFBPLMDI
	{
		get
		{
			return PPCJKDOCPOP;
		}
		set
		{
			PPCJKDOCPOP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OODKJDPJFKO
	{
		get
		{
			return KJFFJBDOECA;
		}
		set
		{
			KJFFJBDOECA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MNHJFBHPPPD
	{
		get
		{
			return OLEFDDHDKAI;
		}
		set
		{
			OLEFDDHDKAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MIECDBJKBEE
	{
		get
		{
			return JLNHDKEIEIP;
		}
		set
		{
			JLNHDKEIEIP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EMKKAJGGAKF
	{
		get
		{
			return KDFEOOPMIOI;
		}
		set
		{
			KDFEOOPMIOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GBAFCPPJMGE
	{
		get
		{
			return LDAILIBMODM;
		}
		set
		{
			LDAILIBMODM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NEKALLFOMHL => APJAOHHPMNH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(POFDMGPCKEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AICJDAFFBNB != FAGMGGJEEDO.AICJDAFFBNB)
		{
			return false;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (JPKGADFIJAC != FAGMGGJEEDO.JPKGADFIJAC)
		{
			return false;
		}
		if (HOIIAPEPJDH != FAGMGGJEEDO.HOIIAPEPJDH)
		{
			return false;
		}
		if (EOHFODJLHEL != FAGMGGJEEDO.EOHFODJLHEL)
		{
			return false;
		}
		if (NLPGFBPLMDI != FAGMGGJEEDO.NLPGFBPLMDI)
		{
			return false;
		}
		if (OODKJDPJFKO != FAGMGGJEEDO.OODKJDPJFKO)
		{
			return false;
		}
		if (MNHJFBHPPPD != FAGMGGJEEDO.MNHJFBHPPPD)
		{
			return false;
		}
		if (MIECDBJKBEE != FAGMGGJEEDO.MIECDBJKBEE)
		{
			return false;
		}
		if (EMKKAJGGAKF != FAGMGGJEEDO.EMKKAJGGAKF)
		{
			return false;
		}
		if (GBAFCPPJMGE != FAGMGGJEEDO.GBAFCPPJMGE)
		{
			return false;
		}
		if (!NEKALLFOMHL.Equals(FAGMGGJEEDO.NEKALLFOMHL))
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				AICJDAFFBNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				OFCHBADIANN = (KBAHHGBMFGB)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				JPKGADFIJAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				HOIIAPEPJDH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				EOHFODJLHEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NLPGFBPLMDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				OODKJDPJFKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MNHJFBHPPPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				MIECDBJKBEE = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				EMKKAJGGAKF = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				GBAFCPPJMGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 122u:
				APJAOHHPMNH.AddEntriesFrom(ref NJLELAOLJLP, PKBONHDJNCE);
				break;
			case 128u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public POFDMGPCKEO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POFDMGPCKEO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public POFDMGPCKEO(POFDMGPCKEO FAGMGGJEEDO)
		: this()
	{
		IHFMBNPIHDE = FAGMGGJEEDO.IHFMBNPIHDE;
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		GNMMKACGAII = FAGMGGJEEDO.GNMMKACGAII;
		LANJDJMLNKF = FAGMGGJEEDO.LANJDJMLNKF;
		CBOAIEEOBNM = FAGMGGJEEDO.CBOAIEEOBNM;
		PPCJKDOCPOP = FAGMGGJEEDO.PPCJKDOCPOP;
		KJFFJBDOECA = FAGMGGJEEDO.KJFFJBDOECA;
		OLEFDDHDKAI = FAGMGGJEEDO.OLEFDDHDKAI;
		JLNHDKEIEIP = FAGMGGJEEDO.JLNHDKEIEIP;
		KDFEOOPMIOI = FAGMGGJEEDO.KDFEOOPMIOI;
		LDAILIBMODM = FAGMGGJEEDO.LDAILIBMODM;
		APJAOHHPMNH = FAGMGGJEEDO.APJAOHHPMNH.Clone();
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AICJDAFFBNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICJDAFFBNB);
		}
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (OFCHBADIANN != KBAHHGBMFGB.ThemeCruiseNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KMJFHKHIHJC);
		}
		if (JPKGADFIJAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPKGADFIJAC);
		}
		if (HOIIAPEPJDH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOIIAPEPJDH);
		}
		if (EOHFODJLHEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOHFODJLHEL);
		}
		if (NLPGFBPLMDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLPGFBPLMDI);
		}
		if (OODKJDPJFKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OODKJDPJFKO);
		}
		if (MNHJFBHPPPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNHJFBHPPPD);
		}
		if (MIECDBJKBEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIECDBJKBEE);
		}
		if (EMKKAJGGAKF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMKKAJGGAKF);
		}
		if (GBAFCPPJMGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBAFCPPJMGE);
		}
		num += APJAOHHPMNH.CalculateSize(PKBONHDJNCE);
		if (FHIJJKLFAHG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(POFDMGPCKEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AICJDAFFBNB != 0)
			{
				AICJDAFFBNB = FAGMGGJEEDO.AICJDAFFBNB;
			}
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.OFCHBADIANN != KBAHHGBMFGB.ThemeCruiseNone)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.JPKGADFIJAC != 0)
			{
				JPKGADFIJAC = FAGMGGJEEDO.JPKGADFIJAC;
			}
			if (FAGMGGJEEDO.HOIIAPEPJDH != 0)
			{
				HOIIAPEPJDH = FAGMGGJEEDO.HOIIAPEPJDH;
			}
			if (FAGMGGJEEDO.EOHFODJLHEL != 0)
			{
				EOHFODJLHEL = FAGMGGJEEDO.EOHFODJLHEL;
			}
			if (FAGMGGJEEDO.NLPGFBPLMDI != 0)
			{
				NLPGFBPLMDI = FAGMGGJEEDO.NLPGFBPLMDI;
			}
			if (FAGMGGJEEDO.OODKJDPJFKO != 0)
			{
				OODKJDPJFKO = FAGMGGJEEDO.OODKJDPJFKO;
			}
			if (FAGMGGJEEDO.MNHJFBHPPPD != 0)
			{
				MNHJFBHPPPD = FAGMGGJEEDO.MNHJFBHPPPD;
			}
			if (FAGMGGJEEDO.MIECDBJKBEE != 0)
			{
				MIECDBJKBEE = FAGMGGJEEDO.MIECDBJKBEE;
			}
			if (FAGMGGJEEDO.EMKKAJGGAKF != 0)
			{
				EMKKAJGGAKF = FAGMGGJEEDO.EMKKAJGGAKF;
			}
			if (FAGMGGJEEDO.GBAFCPPJMGE != 0)
			{
				GBAFCPPJMGE = FAGMGGJEEDO.GBAFCPPJMGE;
			}
			APJAOHHPMNH.Add(FAGMGGJEEDO.APJAOHHPMNH);
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AICJDAFFBNB != 0)
		{
			num ^= AICJDAFFBNB.GetHashCode();
		}
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OFCHBADIANN != KBAHHGBMFGB.ThemeCruiseNone)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (JPKGADFIJAC != 0)
		{
			num ^= JPKGADFIJAC.GetHashCode();
		}
		if (HOIIAPEPJDH != 0)
		{
			num ^= HOIIAPEPJDH.GetHashCode();
		}
		if (EOHFODJLHEL != 0)
		{
			num ^= EOHFODJLHEL.GetHashCode();
		}
		if (NLPGFBPLMDI != 0)
		{
			num ^= NLPGFBPLMDI.GetHashCode();
		}
		if (OODKJDPJFKO != 0)
		{
			num ^= OODKJDPJFKO.GetHashCode();
		}
		if (MNHJFBHPPPD != 0)
		{
			num ^= MNHJFBHPPPD.GetHashCode();
		}
		if (MIECDBJKBEE != 0)
		{
			num ^= MIECDBJKBEE.GetHashCode();
		}
		if (EMKKAJGGAKF != 0)
		{
			num ^= EMKKAJGGAKF.GetHashCode();
		}
		if (GBAFCPPJMGE != 0)
		{
			num ^= GBAFCPPJMGE.GetHashCode();
		}
		num ^= NEKALLFOMHL.GetHashCode();
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AICJDAFFBNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AICJDAFFBNB);
		}
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (OFCHBADIANN != KBAHHGBMFGB.ThemeCruiseNone)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(KMJFHKHIHJC);
		}
		if (JPKGADFIJAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JPKGADFIJAC);
		}
		if (HOIIAPEPJDH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(HOIIAPEPJDH);
		}
		if (EOHFODJLHEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EOHFODJLHEL);
		}
		if (NLPGFBPLMDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NLPGFBPLMDI);
		}
		if (OODKJDPJFKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OODKJDPJFKO);
		}
		if (MNHJFBHPPPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MNHJFBHPPPD);
		}
		if (MIECDBJKBEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(MIECDBJKBEE);
		}
		if (EMKKAJGGAKF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(EMKKAJGGAKF);
		}
		if (GBAFCPPJMGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(GBAFCPPJMGE);
		}
		APJAOHHPMNH.WriteTo(ref PIDKCNDGKEF, PKBONHDJNCE);
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POFDMGPCKEO Clone()
	{
		return new POFDMGPCKEO(this);
	}
}
