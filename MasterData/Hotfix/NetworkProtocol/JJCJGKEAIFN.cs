using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JJCJGKEAIFN : IMessage<JJCJGKEAIFN>, IMessage, IEquatable<JJCJGKEAIFN>, IDeepCloneable<JJCJGKEAIFN>, IBufferMessage
{
	private static readonly MessageParser<JJCJGKEAIFN> MMNJJHHIGGP = new MessageParser<JJCJGKEAIFN>(() => new JJCJGKEAIFN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OGLAIJFCCMC = 1;

	private uint DKPKAHOMFFC;

	public const int IKELKIIPAIK = 2;

	private bool CKPGEJNBNND;

	public const int IALPHNPJONG = 3;

	private uint NPEMPHABCMM;

	public const int BDJOEHJOMKO = 4;

	private static readonly FieldCodec<uint> HACOPIMGNPP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CDMAEIBMENN = new RepeatedField<uint>();

	public const int LJLIHDAHGGB = 5;

	private static readonly FieldCodec<uint> HLMIPKJCAPB = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> PHEIMCDNNGH = new RepeatedField<uint>();

	public const int DFILBPOEHNI = 6;

	private uint CFBNHKFAHBK;

	public const int MFLJCJHLJKK = 7;

	private uint BHCMHGNJHBH;

	public const int DDGEEEFOMFO = 8;

	private static readonly FieldCodec<uint> FIGDJHOLEPB = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> JLHCNPNIJIJ = new RepeatedField<uint>();

	public const int GECKPHMBKLD = 9;

	private uint IABBCJHIHAO;

	public const int ECCFDCDKPLF = 10;

	private uint NGAODNJDPKA;

	public const int IBHFBFIPNHE = 11;

	private static readonly FieldCodec<uint> EOPEAFHCCBM = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> EFADLEKGPEC = new RepeatedField<uint>();

	public const int JAFKCDDFMLN = 12;

	private long LMJELHCFMKE;

	public const int DLDADKIAKFA = 13;

	private uint APCOBBHONFB;

	public const int CCPMFOGGAGH = 14;

	private uint BKNMDBBDPFP;

	public const int KFOLIOAKJFC = 15;

	private uint LPJMOOIKLKP;

	public const int HFGKBFAHCBP = 16;

	private bool ANOFLGBOKHD;

	public const int KJCNNKABMEA = 17;

	private uint HBMKBFCPGHO;

	public const int JJAJOEEAAOA = 18;

	private static readonly FieldCodec<NKBDAEFCAIL> DJPENHNJPCJ = FieldCodec.ForMessage(146u, NKBDAEFCAIL.IDHIIDONIOL);

	private readonly RepeatedField<NKBDAEFCAIL> GJMBHGHGAPJ = new RepeatedField<NKBDAEFCAIL>();

	public const int IDGKKGOEMHM = 19;

	private JFHAGLJNCCK PDCLACNAPNN;

	public const int GOLLLAAEJLK = 20;

	private static readonly MapField<uint, JGJEAHHKGAJ>.Codec EMCKLMAILPM = new MapField<uint, JGJEAHHKGAJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JGJEAHHKGAJ.IDHIIDONIOL), 162u);

	private readonly MapField<uint, JGJEAHHKGAJ> FLONLGBABEG = new MapField<uint, JGJEAHHKGAJ>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JJCJGKEAIFN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NLJHODPHHPH
	{
		get
		{
			return CKPGEJNBNND;
		}
		set
		{
			CKPGEJNBNND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ACGHGENHBGP
	{
		get
		{
			return NPEMPHABCMM;
		}
		set
		{
			NPEMPHABCMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> JCLNOOOAGEN => CDMAEIBMENN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GLCKCPJGNOE => PHEIMCDNNGH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KGIGAJFBBJP
	{
		get
		{
			return CFBNHKFAHBK;
		}
		set
		{
			CFBNHKFAHBK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BAOFFHOIFGH
	{
		get
		{
			return BHCMHGNJHBH;
		}
		set
		{
			BHCMHGNJHBH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GFFEAOIHKEK => JLHCNPNIJIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HONOAMDHNAF
	{
		get
		{
			return IABBCJHIHAO;
		}
		set
		{
			IABBCJHIHAO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EJFAAHPPGEJ
	{
		get
		{
			return NGAODNJDPKA;
		}
		set
		{
			NGAODNJDPKA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FPNLJHEOMGB => EFADLEKGPEC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long BBFGGPAIEJI
	{
		get
		{
			return LMJELHCFMKE;
		}
		set
		{
			LMJELHCFMKE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CENEILHNJBF
	{
		get
		{
			return APCOBBHONFB;
		}
		set
		{
			APCOBBHONFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CMGFBIEMKPI
	{
		get
		{
			return BKNMDBBDPFP;
		}
		set
		{
			BKNMDBBDPFP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IIBEIBFGFAK
	{
		get
		{
			return LPJMOOIKLKP;
		}
		set
		{
			LPJMOOIKLKP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NMGCIHPGCHC
	{
		get
		{
			return ANOFLGBOKHD;
		}
		set
		{
			ANOFLGBOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CLNIKMIGPIE
	{
		get
		{
			return HBMKBFCPGHO;
		}
		set
		{
			HBMKBFCPGHO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NKBDAEFCAIL> OJPJINBFPDP => GJMBHGHGAPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JFHAGLJNCCK FNBPNBPBPOC
	{
		get
		{
			return PDCLACNAPNN;
		}
		set
		{
			PDCLACNAPNN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JGJEAHHKGAJ> MDKIPHLKABF => FLONLGBABEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJCJGKEAIFN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JJCJGKEAIFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		if (FAGMGGJEEDO.NLJHODPHHPH)
		{
			NLJHODPHHPH = FAGMGGJEEDO.NLJHODPHHPH;
		}
		if (FAGMGGJEEDO.ACGHGENHBGP != 0)
		{
			ACGHGENHBGP = FAGMGGJEEDO.ACGHGENHBGP;
		}
		CDMAEIBMENN.Add(FAGMGGJEEDO.CDMAEIBMENN);
		PHEIMCDNNGH.Add(FAGMGGJEEDO.PHEIMCDNNGH);
		if (FAGMGGJEEDO.KGIGAJFBBJP != 0)
		{
			KGIGAJFBBJP = FAGMGGJEEDO.KGIGAJFBBJP;
		}
		if (FAGMGGJEEDO.BAOFFHOIFGH != 0)
		{
			BAOFFHOIFGH = FAGMGGJEEDO.BAOFFHOIFGH;
		}
		JLHCNPNIJIJ.Add(FAGMGGJEEDO.JLHCNPNIJIJ);
		if (FAGMGGJEEDO.HONOAMDHNAF != 0)
		{
			HONOAMDHNAF = FAGMGGJEEDO.HONOAMDHNAF;
		}
		if (FAGMGGJEEDO.EJFAAHPPGEJ != 0)
		{
			EJFAAHPPGEJ = FAGMGGJEEDO.EJFAAHPPGEJ;
		}
		EFADLEKGPEC.Add(FAGMGGJEEDO.EFADLEKGPEC);
		if (FAGMGGJEEDO.BBFGGPAIEJI != 0L)
		{
			BBFGGPAIEJI = FAGMGGJEEDO.BBFGGPAIEJI;
		}
		if (FAGMGGJEEDO.CENEILHNJBF != 0)
		{
			CENEILHNJBF = FAGMGGJEEDO.CENEILHNJBF;
		}
		if (FAGMGGJEEDO.CMGFBIEMKPI != 0)
		{
			CMGFBIEMKPI = FAGMGGJEEDO.CMGFBIEMKPI;
		}
		if (FAGMGGJEEDO.IIBEIBFGFAK != 0)
		{
			IIBEIBFGFAK = FAGMGGJEEDO.IIBEIBFGFAK;
		}
		if (FAGMGGJEEDO.NMGCIHPGCHC)
		{
			NMGCIHPGCHC = FAGMGGJEEDO.NMGCIHPGCHC;
		}
		if (FAGMGGJEEDO.CLNIKMIGPIE != 0)
		{
			CLNIKMIGPIE = FAGMGGJEEDO.CLNIKMIGPIE;
		}
		GJMBHGHGAPJ.Add(FAGMGGJEEDO.GJMBHGHGAPJ);
		if (FAGMGGJEEDO.PDCLACNAPNN != null)
		{
			if (PDCLACNAPNN == null)
			{
				FNBPNBPBPOC = new JFHAGLJNCCK();
			}
			FNBPNBPBPOC.MergeFrom(FAGMGGJEEDO.FNBPNBPBPOC);
		}
		FLONLGBABEG.Add(FAGMGGJEEDO.FLONLGBABEG);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JJCJGKEAIFN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (NLJHODPHHPH != FAGMGGJEEDO.NLJHODPHHPH)
		{
			return false;
		}
		if (ACGHGENHBGP != FAGMGGJEEDO.ACGHGENHBGP)
		{
			return false;
		}
		if (!CDMAEIBMENN.Equals(FAGMGGJEEDO.CDMAEIBMENN))
		{
			return false;
		}
		if (!PHEIMCDNNGH.Equals(FAGMGGJEEDO.PHEIMCDNNGH))
		{
			return false;
		}
		if (KGIGAJFBBJP != FAGMGGJEEDO.KGIGAJFBBJP)
		{
			return false;
		}
		if (BAOFFHOIFGH != FAGMGGJEEDO.BAOFFHOIFGH)
		{
			return false;
		}
		if (!JLHCNPNIJIJ.Equals(FAGMGGJEEDO.JLHCNPNIJIJ))
		{
			return false;
		}
		if (HONOAMDHNAF != FAGMGGJEEDO.HONOAMDHNAF)
		{
			return false;
		}
		if (EJFAAHPPGEJ != FAGMGGJEEDO.EJFAAHPPGEJ)
		{
			return false;
		}
		if (!EFADLEKGPEC.Equals(FAGMGGJEEDO.EFADLEKGPEC))
		{
			return false;
		}
		if (BBFGGPAIEJI != FAGMGGJEEDO.BBFGGPAIEJI)
		{
			return false;
		}
		if (CENEILHNJBF != FAGMGGJEEDO.CENEILHNJBF)
		{
			return false;
		}
		if (CMGFBIEMKPI != FAGMGGJEEDO.CMGFBIEMKPI)
		{
			return false;
		}
		if (IIBEIBFGFAK != FAGMGGJEEDO.IIBEIBFGFAK)
		{
			return false;
		}
		if (NMGCIHPGCHC != FAGMGGJEEDO.NMGCIHPGCHC)
		{
			return false;
		}
		if (CLNIKMIGPIE != FAGMGGJEEDO.CLNIKMIGPIE)
		{
			return false;
		}
		if (!GJMBHGHGAPJ.Equals(FAGMGGJEEDO.GJMBHGHGAPJ))
		{
			return false;
		}
		if (!object.Equals(FNBPNBPBPOC, FAGMGGJEEDO.FNBPNBPBPOC))
		{
			return false;
		}
		if (!MDKIPHLKABF.Equals(FAGMGGJEEDO.MDKIPHLKABF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (NLJHODPHHPH)
		{
			num += 2;
		}
		if (ACGHGENHBGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACGHGENHBGP);
		}
		num += CDMAEIBMENN.CalculateSize(HACOPIMGNPP);
		num += PHEIMCDNNGH.CalculateSize(HLMIPKJCAPB);
		if (KGIGAJFBBJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGIGAJFBBJP);
		}
		if (BAOFFHOIFGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOFFHOIFGH);
		}
		num += JLHCNPNIJIJ.CalculateSize(FIGDJHOLEPB);
		if (HONOAMDHNAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HONOAMDHNAF);
		}
		if (EJFAAHPPGEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJFAAHPPGEJ);
		}
		num += EFADLEKGPEC.CalculateSize(EOPEAFHCCBM);
		if (BBFGGPAIEJI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BBFGGPAIEJI);
		}
		if (CENEILHNJBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CENEILHNJBF);
		}
		if (CMGFBIEMKPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMGFBIEMKPI);
		}
		if (IIBEIBFGFAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBEIBFGFAK);
		}
		if (NMGCIHPGCHC)
		{
			num += 3;
		}
		if (CLNIKMIGPIE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CLNIKMIGPIE);
		}
		num += GJMBHGHGAPJ.CalculateSize(DJPENHNJPCJ);
		if (PDCLACNAPNN != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FNBPNBPBPOC);
		}
		num += FLONLGBABEG.CalculateSize(EMCKLMAILPM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJCJGKEAIFN Clone()
	{
		return new JJCJGKEAIFN(this);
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
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLJHODPHHPH = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				ACGHGENHBGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				CDMAEIBMENN.AddEntriesFrom(ref NJLELAOLJLP, HACOPIMGNPP);
				break;
			case 40u:
			case 42u:
				PHEIMCDNNGH.AddEntriesFrom(ref NJLELAOLJLP, HLMIPKJCAPB);
				break;
			case 48u:
				KGIGAJFBBJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				BAOFFHOIFGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				JLHCNPNIJIJ.AddEntriesFrom(ref NJLELAOLJLP, FIGDJHOLEPB);
				break;
			case 72u:
				HONOAMDHNAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				EJFAAHPPGEJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				EFADLEKGPEC.AddEntriesFrom(ref NJLELAOLJLP, EOPEAFHCCBM);
				break;
			case 96u:
				BBFGGPAIEJI = NJLELAOLJLP.ReadInt64();
				break;
			case 104u:
				CENEILHNJBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				CMGFBIEMKPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				IIBEIBFGFAK = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				NMGCIHPGCHC = NJLELAOLJLP.ReadBool();
				break;
			case 136u:
				CLNIKMIGPIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 146u:
				GJMBHGHGAPJ.AddEntriesFrom(ref NJLELAOLJLP, DJPENHNJPCJ);
				break;
			case 154u:
				if (PDCLACNAPNN == null)
				{
					FNBPNBPBPOC = new JFHAGLJNCCK();
				}
				NJLELAOLJLP.ReadMessage(FNBPNBPBPOC);
				break;
			case 162u:
				FLONLGBABEG.AddEntriesFrom(ref NJLELAOLJLP, EMCKLMAILPM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (NLJHODPHHPH)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(NLJHODPHHPH);
		}
		if (ACGHGENHBGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ACGHGENHBGP);
		}
		CDMAEIBMENN.WriteTo(ref PIDKCNDGKEF, HACOPIMGNPP);
		PHEIMCDNNGH.WriteTo(ref PIDKCNDGKEF, HLMIPKJCAPB);
		if (KGIGAJFBBJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KGIGAJFBBJP);
		}
		if (BAOFFHOIFGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BAOFFHOIFGH);
		}
		JLHCNPNIJIJ.WriteTo(ref PIDKCNDGKEF, FIGDJHOLEPB);
		if (HONOAMDHNAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HONOAMDHNAF);
		}
		if (EJFAAHPPGEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EJFAAHPPGEJ);
		}
		EFADLEKGPEC.WriteTo(ref PIDKCNDGKEF, EOPEAFHCCBM);
		if (BBFGGPAIEJI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt64(BBFGGPAIEJI);
		}
		if (CENEILHNJBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(CENEILHNJBF);
		}
		if (CMGFBIEMKPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(CMGFBIEMKPI);
		}
		if (IIBEIBFGFAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(IIBEIBFGFAK);
		}
		if (NMGCIHPGCHC)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteBool(NMGCIHPGCHC);
		}
		if (CLNIKMIGPIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(CLNIKMIGPIE);
		}
		GJMBHGHGAPJ.WriteTo(ref PIDKCNDGKEF, DJPENHNJPCJ);
		if (PDCLACNAPNN != null)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteMessage(FNBPNBPBPOC);
		}
		FLONLGBABEG.WriteTo(ref PIDKCNDGKEF, EMCKLMAILPM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJCJGKEAIFN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJCJGKEAIFN(JJCJGKEAIFN FAGMGGJEEDO)
		: this()
	{
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		CKPGEJNBNND = FAGMGGJEEDO.CKPGEJNBNND;
		NPEMPHABCMM = FAGMGGJEEDO.NPEMPHABCMM;
		CDMAEIBMENN = FAGMGGJEEDO.CDMAEIBMENN.Clone();
		PHEIMCDNNGH = FAGMGGJEEDO.PHEIMCDNNGH.Clone();
		CFBNHKFAHBK = FAGMGGJEEDO.CFBNHKFAHBK;
		BHCMHGNJHBH = FAGMGGJEEDO.BHCMHGNJHBH;
		JLHCNPNIJIJ = FAGMGGJEEDO.JLHCNPNIJIJ.Clone();
		IABBCJHIHAO = FAGMGGJEEDO.IABBCJHIHAO;
		NGAODNJDPKA = FAGMGGJEEDO.NGAODNJDPKA;
		EFADLEKGPEC = FAGMGGJEEDO.EFADLEKGPEC.Clone();
		LMJELHCFMKE = FAGMGGJEEDO.LMJELHCFMKE;
		APCOBBHONFB = FAGMGGJEEDO.APCOBBHONFB;
		BKNMDBBDPFP = FAGMGGJEEDO.BKNMDBBDPFP;
		LPJMOOIKLKP = FAGMGGJEEDO.LPJMOOIKLKP;
		ANOFLGBOKHD = FAGMGGJEEDO.ANOFLGBOKHD;
		HBMKBFCPGHO = FAGMGGJEEDO.HBMKBFCPGHO;
		GJMBHGHGAPJ = FAGMGGJEEDO.GJMBHGHGAPJ.Clone();
		PDCLACNAPNN = ((FAGMGGJEEDO.PDCLACNAPNN != null) ? FAGMGGJEEDO.PDCLACNAPNN.Clone() : null);
		FLONLGBABEG = FAGMGGJEEDO.FLONLGBABEG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (NLJHODPHHPH)
		{
			num ^= NLJHODPHHPH.GetHashCode();
		}
		if (ACGHGENHBGP != 0)
		{
			num ^= ACGHGENHBGP.GetHashCode();
		}
		num ^= CDMAEIBMENN.GetHashCode();
		num ^= PHEIMCDNNGH.GetHashCode();
		if (KGIGAJFBBJP != 0)
		{
			num ^= KGIGAJFBBJP.GetHashCode();
		}
		if (BAOFFHOIFGH != 0)
		{
			num ^= BAOFFHOIFGH.GetHashCode();
		}
		num ^= JLHCNPNIJIJ.GetHashCode();
		if (HONOAMDHNAF != 0)
		{
			num ^= HONOAMDHNAF.GetHashCode();
		}
		if (EJFAAHPPGEJ != 0)
		{
			num ^= EJFAAHPPGEJ.GetHashCode();
		}
		num ^= EFADLEKGPEC.GetHashCode();
		if (BBFGGPAIEJI != 0L)
		{
			num ^= BBFGGPAIEJI.GetHashCode();
		}
		if (CENEILHNJBF != 0)
		{
			num ^= CENEILHNJBF.GetHashCode();
		}
		if (CMGFBIEMKPI != 0)
		{
			num ^= CMGFBIEMKPI.GetHashCode();
		}
		if (IIBEIBFGFAK != 0)
		{
			num ^= IIBEIBFGFAK.GetHashCode();
		}
		if (NMGCIHPGCHC)
		{
			num ^= NMGCIHPGCHC.GetHashCode();
		}
		if (CLNIKMIGPIE != 0)
		{
			num ^= CLNIKMIGPIE.GetHashCode();
		}
		num ^= GJMBHGHGAPJ.GetHashCode();
		if (PDCLACNAPNN != null)
		{
			num ^= FNBPNBPBPOC.GetHashCode();
		}
		num ^= MDKIPHLKABF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
