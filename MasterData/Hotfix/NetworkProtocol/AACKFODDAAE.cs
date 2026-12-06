using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AACKFODDAAE : IMessage<AACKFODDAAE>, IMessage, IEquatable<AACKFODDAAE>, IDeepCloneable<AACKFODDAAE>, IBufferMessage
{
	private static readonly MessageParser<AACKFODDAAE> MMNJJHHIGGP = new MessageParser<AACKFODDAAE>(() => new AACKFODDAAE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private MACHNDJCPKC GCMIOPOCHGH;

	public const int KCDKCJOFIOA = 3;

	private uint NCILNDHBPDN;

	public const int DDDIBKOKHKK = 4;

	private string CBEDEOEGADN = "";

	public const int FGHBIEJGPAL = 5;

	private string PNAEENDMOFE = "";

	public const int BBDKAJJOBMD = 6;

	private string AHFOEFMJCKO = "";

	public const int ANBMPKPAJHJ = 7;

	private static readonly FieldCodec<string> PPGIPNGAHFC = FieldCodec.ForString(58u);

	private readonly RepeatedField<string> EOAMFLPENCC = new RepeatedField<string>();

	public const int KGLCOLHFPGN = 8;

	private static readonly MapField<uint, uint>.Codec JBMBJPKCGCL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 66u);

	private readonly MapField<uint, uint> BHCJLMHECNO = new MapField<uint, uint>();

	public const int OAKCNAEHDKL = 9;

	private bool IILHLCPIEPD;

	public const int CBNKIINBPBN = 10;

	private bool BOCPDMLIOAL;

	public const int IHCCFCDAEKF = 11;

	private long AIIEGIJABGJ;

	public const int FEFNOIHIMIH = 12;

	private long ILEPBFECLBB;

	public const int JMBCGCMKIOM = 13;

	private long GEKPBBJPFIP;

	public const int GMPEIMPOHBJ = 14;

	private uint ONKDEGMAKEK;

	public const int KLGAHKOFEPM = 15;

	private HLGKKHKENHK NHBLLLNIHPJ;

	public const int AFBILECICOJ = 16;

	private uint DGOKNPMBAIG;

	public const int IOIBDEELJNC = 17;

	private uint KAKGMCFADBE;

	public const int AKMOCFLPOFC = 18;

	private uint DNDINBKGJBP;

	public const int KMCPPOODAGP = 19;

	private static readonly FieldCodec<LJOCJPFGOHP> AOKLJFJBGDO = FieldCodec.ForMessage(154u, LJOCJPFGOHP.IDHIIDONIOL);

	private readonly RepeatedField<LJOCJPFGOHP> GLCGFBMHBDK = new RepeatedField<LJOCJPFGOHP>();

	public const int BMIIFBCFKCP = 20;

	private static readonly MapField<string, string>.Codec MJKGAMLBDBC = new MapField<string, string>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 162u);

	private readonly MapField<string, string> MAJCEIDMINN = new MapField<string, string>();

	public const int JMAHPBDFFEA = 21;

	private static readonly MapField<string, string>.Codec HMBKLILGGHG = new MapField<string, string>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 170u);

	private readonly MapField<string, string> GNAFADPLJFP = new MapField<string, string>();

	public const int FBKHOEJMBDI = 22;

	private static readonly MapField<string, string>.Codec BJMDFBIFLDH = new MapField<string, string>.Codec(FieldCodec.ForString(10u, ""), FieldCodec.ForString(18u, ""), 178u);

	private readonly MapField<string, string> NEKJFCLBAHE = new MapField<string, string>();

	public const int BBAOCKNKCOA = 23;

	private string GLOGJBCLANO = "";

	public const int OFMNPDLEDOH = 24;

	private static readonly FieldCodec<CKNBAEMJBAB> JEJHECFBKKF = FieldCodec.ForMessage(194u, CKNBAEMJBAB.IDHIIDONIOL);

	private readonly RepeatedField<CKNBAEMJBAB> FABBCGCHLAB = new RepeatedField<CKNBAEMJBAB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AACKFODDAAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MailReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MACHNDJCPKC NLCEOGLCJCH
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
	[GeneratedCode("protoc", null)]
	public uint AANGJHHACCO
	{
		get
		{
			return NCILNDHBPDN;
		}
		set
		{
			NCILNDHBPDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string NBHANCLADBI
	{
		get
		{
			return AHFOEFMJCKO;
		}
		set
		{
			AHFOEFMJCKO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> MGFILLAGFJK => EOAMFLPENCC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GOKHHONJOKF => BHCJLMHECNO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DIIELFEDCEA
	{
		get
		{
			return IILHLCPIEPD;
		}
		set
		{
			IILHLCPIEPD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AKOLJNEPNDO
	{
		get
		{
			return BOCPDMLIOAL;
		}
		set
		{
			BOCPDMLIOAL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DNKNKPIAHHK
	{
		get
		{
			return AIIEGIJABGJ;
		}
		set
		{
			AIIEGIJABGJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long FHDHKCANPLA
	{
		get
		{
			return ILEPBFECLBB;
		}
		set
		{
			ILEPBFECLBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MJMBPMBHEFN
	{
		get
		{
			return GEKPBBJPFIP;
		}
		set
		{
			GEKPBBJPFIP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PGLIFEADPLM
	{
		get
		{
			return ONKDEGMAKEK;
		}
		set
		{
			ONKDEGMAKEK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HLGKKHKENHK EIPOJCHHEAN
	{
		get
		{
			return NHBLLLNIHPJ;
		}
		set
		{
			NHBLLLNIHPJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PLJCADJHJBA
	{
		get
		{
			return DGOKNPMBAIG;
		}
		set
		{
			DGOKNPMBAIG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LCCCCCEEOMD
	{
		get
		{
			return KAKGMCFADBE;
		}
		set
		{
			KAKGMCFADBE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FDDBNMCOHML
	{
		get
		{
			return DNDINBKGJBP;
		}
		set
		{
			DNDINBKGJBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LJOCJPFGOHP> GBOBCLFGJMH => GLCGFBMHBDK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, string> LOMKDOCJJHK => MAJCEIDMINN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<string, string> OIDCBOAHCGH => GNAFADPLJFP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<string, string> EJLOLFJIOGI => NEKJFCLBAHE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DIBPOBMLOMN
	{
		get
		{
			return GLOGJBCLANO;
		}
		set
		{
			GLOGJBCLANO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CKNBAEMJBAB> IJIOGGFPGAN => FABBCGCHLAB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AACKFODDAAE FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (AANGJHHACCO != FAGMGGJEEDO.AANGJHHACCO)
		{
			return false;
		}
		if (GOLAOIABNFD != FAGMGGJEEDO.GOLAOIABNFD)
		{
			return false;
		}
		if (NGKDJOAJPGD != FAGMGGJEEDO.NGKDJOAJPGD)
		{
			return false;
		}
		if (NBHANCLADBI != FAGMGGJEEDO.NBHANCLADBI)
		{
			return false;
		}
		if (!EOAMFLPENCC.Equals(FAGMGGJEEDO.EOAMFLPENCC))
		{
			return false;
		}
		if (!GOKHHONJOKF.Equals(FAGMGGJEEDO.GOKHHONJOKF))
		{
			return false;
		}
		if (DIIELFEDCEA != FAGMGGJEEDO.DIIELFEDCEA)
		{
			return false;
		}
		if (AKOLJNEPNDO != FAGMGGJEEDO.AKOLJNEPNDO)
		{
			return false;
		}
		if (DNKNKPIAHHK != FAGMGGJEEDO.DNKNKPIAHHK)
		{
			return false;
		}
		if (FHDHKCANPLA != FAGMGGJEEDO.FHDHKCANPLA)
		{
			return false;
		}
		if (MJMBPMBHEFN != FAGMGGJEEDO.MJMBPMBHEFN)
		{
			return false;
		}
		if (PGLIFEADPLM != FAGMGGJEEDO.PGLIFEADPLM)
		{
			return false;
		}
		if (EIPOJCHHEAN != FAGMGGJEEDO.EIPOJCHHEAN)
		{
			return false;
		}
		if (PLJCADJHJBA != FAGMGGJEEDO.PLJCADJHJBA)
		{
			return false;
		}
		if (LCCCCCEEOMD != FAGMGGJEEDO.LCCCCCEEOMD)
		{
			return false;
		}
		if (FDDBNMCOHML != FAGMGGJEEDO.FDDBNMCOHML)
		{
			return false;
		}
		if (!GLCGFBMHBDK.Equals(FAGMGGJEEDO.GLCGFBMHBDK))
		{
			return false;
		}
		if (!LOMKDOCJJHK.Equals(FAGMGGJEEDO.LOMKDOCJJHK))
		{
			return false;
		}
		if (!OIDCBOAHCGH.Equals(FAGMGGJEEDO.OIDCBOAHCGH))
		{
			return false;
		}
		if (!EJLOLFJIOGI.Equals(FAGMGGJEEDO.EJLOLFJIOGI))
		{
			return false;
		}
		if (DIBPOBMLOMN != FAGMGGJEEDO.DIBPOBMLOMN)
		{
			return false;
		}
		if (!FABBCGCHLAB.Equals(FAGMGGJEEDO.FABBCGCHLAB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AACKFODDAAE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != MACHNDJCPKC.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (AANGJHHACCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AANGJHHACCO);
		}
		if (GOLAOIABNFD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GOLAOIABNFD);
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(NGKDJOAJPGD);
		}
		if (NBHANCLADBI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(NBHANCLADBI);
		}
		EOAMFLPENCC.WriteTo(ref PIDKCNDGKEF, PPGIPNGAHFC);
		BHCJLMHECNO.WriteTo(ref PIDKCNDGKEF, JBMBJPKCGCL);
		if (DIIELFEDCEA)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(DIIELFEDCEA);
		}
		if (AKOLJNEPNDO)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(AKOLJNEPNDO);
		}
		if (DNKNKPIAHHK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt64(DNKNKPIAHHK);
		}
		if (FHDHKCANPLA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt64(FHDHKCANPLA);
		}
		if (MJMBPMBHEFN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt64(MJMBPMBHEFN);
		}
		if (PGLIFEADPLM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(PGLIFEADPLM);
		}
		if (EIPOJCHHEAN != HLGKKHKENHK.None)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteEnum((int)EIPOJCHHEAN);
		}
		if (PLJCADJHJBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(PLJCADJHJBA);
		}
		if (LCCCCCEEOMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(LCCCCCEEOMD);
		}
		if (FDDBNMCOHML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(FDDBNMCOHML);
		}
		GLCGFBMHBDK.WriteTo(ref PIDKCNDGKEF, AOKLJFJBGDO);
		MAJCEIDMINN.WriteTo(ref PIDKCNDGKEF, MJKGAMLBDBC);
		GNAFADPLJFP.WriteTo(ref PIDKCNDGKEF, HMBKLILGGHG);
		NEKJFCLBAHE.WriteTo(ref PIDKCNDGKEF, BJMDFBIFLDH);
		if (DIBPOBMLOMN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteString(DIBPOBMLOMN);
		}
		FABBCGCHLAB.WriteTo(ref PIDKCNDGKEF, JEJHECFBKKF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AACKFODDAAE Clone()
	{
		return new AACKFODDAAE(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = (MACHNDJCPKC)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				AANGJHHACCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				GOLAOIABNFD = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				NGKDJOAJPGD = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				NBHANCLADBI = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				EOAMFLPENCC.AddEntriesFrom(ref NJLELAOLJLP, PPGIPNGAHFC);
				break;
			case 66u:
				BHCJLMHECNO.AddEntriesFrom(ref NJLELAOLJLP, JBMBJPKCGCL);
				break;
			case 72u:
				DIIELFEDCEA = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				AKOLJNEPNDO = NJLELAOLJLP.ReadBool();
				break;
			case 88u:
				DNKNKPIAHHK = NJLELAOLJLP.ReadInt64();
				break;
			case 96u:
				FHDHKCANPLA = NJLELAOLJLP.ReadInt64();
				break;
			case 104u:
				MJMBPMBHEFN = NJLELAOLJLP.ReadInt64();
				break;
			case 112u:
				PGLIFEADPLM = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				EIPOJCHHEAN = (HLGKKHKENHK)NJLELAOLJLP.ReadEnum();
				break;
			case 128u:
				PLJCADJHJBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				LCCCCCEEOMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				FDDBNMCOHML = NJLELAOLJLP.ReadUInt32();
				break;
			case 154u:
				GLCGFBMHBDK.AddEntriesFrom(ref NJLELAOLJLP, AOKLJFJBGDO);
				break;
			case 162u:
				MAJCEIDMINN.AddEntriesFrom(ref NJLELAOLJLP, MJKGAMLBDBC);
				break;
			case 170u:
				GNAFADPLJFP.AddEntriesFrom(ref NJLELAOLJLP, HMBKLILGGHG);
				break;
			case 178u:
				NEKJFCLBAHE.AddEntriesFrom(ref NJLELAOLJLP, BJMDFBIFLDH);
				break;
			case 186u:
				DIBPOBMLOMN = NJLELAOLJLP.ReadString();
				break;
			case 194u:
				FABBCGCHLAB.AddEntriesFrom(ref NJLELAOLJLP, JEJHECFBKKF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != MACHNDJCPKC.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (AANGJHHACCO != 0)
		{
			num ^= AANGJHHACCO.GetHashCode();
		}
		if (GOLAOIABNFD.Length != 0)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		if (NBHANCLADBI.Length != 0)
		{
			num ^= NBHANCLADBI.GetHashCode();
		}
		num ^= EOAMFLPENCC.GetHashCode();
		num ^= GOKHHONJOKF.GetHashCode();
		if (DIIELFEDCEA)
		{
			num ^= DIIELFEDCEA.GetHashCode();
		}
		if (AKOLJNEPNDO)
		{
			num ^= AKOLJNEPNDO.GetHashCode();
		}
		if (DNKNKPIAHHK != 0L)
		{
			num ^= DNKNKPIAHHK.GetHashCode();
		}
		if (FHDHKCANPLA != 0L)
		{
			num ^= FHDHKCANPLA.GetHashCode();
		}
		if (MJMBPMBHEFN != 0L)
		{
			num ^= MJMBPMBHEFN.GetHashCode();
		}
		if (PGLIFEADPLM != 0)
		{
			num ^= PGLIFEADPLM.GetHashCode();
		}
		if (EIPOJCHHEAN != HLGKKHKENHK.None)
		{
			num ^= EIPOJCHHEAN.GetHashCode();
		}
		if (PLJCADJHJBA != 0)
		{
			num ^= PLJCADJHJBA.GetHashCode();
		}
		if (LCCCCCEEOMD != 0)
		{
			num ^= LCCCCCEEOMD.GetHashCode();
		}
		if (FDDBNMCOHML != 0)
		{
			num ^= FDDBNMCOHML.GetHashCode();
		}
		num ^= GLCGFBMHBDK.GetHashCode();
		num ^= LOMKDOCJJHK.GetHashCode();
		num ^= OIDCBOAHCGH.GetHashCode();
		num ^= EJLOLFJIOGI.GetHashCode();
		if (DIBPOBMLOMN.Length != 0)
		{
			num ^= DIBPOBMLOMN.GetHashCode();
		}
		num ^= FABBCGCHLAB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AACKFODDAAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != MACHNDJCPKC.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.AANGJHHACCO != 0)
			{
				AANGJHHACCO = FAGMGGJEEDO.AANGJHHACCO;
			}
			if (FAGMGGJEEDO.GOLAOIABNFD.Length != 0)
			{
				GOLAOIABNFD = FAGMGGJEEDO.GOLAOIABNFD;
			}
			if (FAGMGGJEEDO.NGKDJOAJPGD.Length != 0)
			{
				NGKDJOAJPGD = FAGMGGJEEDO.NGKDJOAJPGD;
			}
			if (FAGMGGJEEDO.NBHANCLADBI.Length != 0)
			{
				NBHANCLADBI = FAGMGGJEEDO.NBHANCLADBI;
			}
			EOAMFLPENCC.Add(FAGMGGJEEDO.EOAMFLPENCC);
			BHCJLMHECNO.Add(FAGMGGJEEDO.BHCJLMHECNO);
			if (FAGMGGJEEDO.DIIELFEDCEA)
			{
				DIIELFEDCEA = FAGMGGJEEDO.DIIELFEDCEA;
			}
			if (FAGMGGJEEDO.AKOLJNEPNDO)
			{
				AKOLJNEPNDO = FAGMGGJEEDO.AKOLJNEPNDO;
			}
			if (FAGMGGJEEDO.DNKNKPIAHHK != 0L)
			{
				DNKNKPIAHHK = FAGMGGJEEDO.DNKNKPIAHHK;
			}
			if (FAGMGGJEEDO.FHDHKCANPLA != 0L)
			{
				FHDHKCANPLA = FAGMGGJEEDO.FHDHKCANPLA;
			}
			if (FAGMGGJEEDO.MJMBPMBHEFN != 0L)
			{
				MJMBPMBHEFN = FAGMGGJEEDO.MJMBPMBHEFN;
			}
			if (FAGMGGJEEDO.PGLIFEADPLM != 0)
			{
				PGLIFEADPLM = FAGMGGJEEDO.PGLIFEADPLM;
			}
			if (FAGMGGJEEDO.EIPOJCHHEAN != HLGKKHKENHK.None)
			{
				EIPOJCHHEAN = FAGMGGJEEDO.EIPOJCHHEAN;
			}
			if (FAGMGGJEEDO.PLJCADJHJBA != 0)
			{
				PLJCADJHJBA = FAGMGGJEEDO.PLJCADJHJBA;
			}
			if (FAGMGGJEEDO.LCCCCCEEOMD != 0)
			{
				LCCCCCEEOMD = FAGMGGJEEDO.LCCCCCEEOMD;
			}
			if (FAGMGGJEEDO.FDDBNMCOHML != 0)
			{
				FDDBNMCOHML = FAGMGGJEEDO.FDDBNMCOHML;
			}
			GLCGFBMHBDK.Add(FAGMGGJEEDO.GLCGFBMHBDK);
			MAJCEIDMINN.Add(FAGMGGJEEDO.MAJCEIDMINN);
			GNAFADPLJFP.Add(FAGMGGJEEDO.GNAFADPLJFP);
			NEKJFCLBAHE.Add(FAGMGGJEEDO.NEKJFCLBAHE);
			if (FAGMGGJEEDO.DIBPOBMLOMN.Length != 0)
			{
				DIBPOBMLOMN = FAGMGGJEEDO.DIBPOBMLOMN;
			}
			FABBCGCHLAB.Add(FAGMGGJEEDO.FABBCGCHLAB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AACKFODDAAE(AACKFODDAAE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		NCILNDHBPDN = FAGMGGJEEDO.NCILNDHBPDN;
		CBEDEOEGADN = FAGMGGJEEDO.CBEDEOEGADN;
		PNAEENDMOFE = FAGMGGJEEDO.PNAEENDMOFE;
		AHFOEFMJCKO = FAGMGGJEEDO.AHFOEFMJCKO;
		EOAMFLPENCC = FAGMGGJEEDO.EOAMFLPENCC.Clone();
		BHCJLMHECNO = FAGMGGJEEDO.BHCJLMHECNO.Clone();
		IILHLCPIEPD = FAGMGGJEEDO.IILHLCPIEPD;
		BOCPDMLIOAL = FAGMGGJEEDO.BOCPDMLIOAL;
		AIIEGIJABGJ = FAGMGGJEEDO.AIIEGIJABGJ;
		ILEPBFECLBB = FAGMGGJEEDO.ILEPBFECLBB;
		GEKPBBJPFIP = FAGMGGJEEDO.GEKPBBJPFIP;
		ONKDEGMAKEK = FAGMGGJEEDO.ONKDEGMAKEK;
		NHBLLLNIHPJ = FAGMGGJEEDO.NHBLLLNIHPJ;
		DGOKNPMBAIG = FAGMGGJEEDO.DGOKNPMBAIG;
		KAKGMCFADBE = FAGMGGJEEDO.KAKGMCFADBE;
		DNDINBKGJBP = FAGMGGJEEDO.DNDINBKGJBP;
		GLCGFBMHBDK = FAGMGGJEEDO.GLCGFBMHBDK.Clone();
		MAJCEIDMINN = FAGMGGJEEDO.MAJCEIDMINN.Clone();
		GNAFADPLJFP = FAGMGGJEEDO.GNAFADPLJFP.Clone();
		NEKJFCLBAHE = FAGMGGJEEDO.NEKJFCLBAHE.Clone();
		GLOGJBCLANO = FAGMGGJEEDO.GLOGJBCLANO;
		FABBCGCHLAB = FAGMGGJEEDO.FABBCGCHLAB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AACKFODDAAE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != MACHNDJCPKC.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (AANGJHHACCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AANGJHHACCO);
		}
		if (GOLAOIABNFD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GOLAOIABNFD);
		}
		if (NGKDJOAJPGD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGKDJOAJPGD);
		}
		if (NBHANCLADBI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBHANCLADBI);
		}
		num += EOAMFLPENCC.CalculateSize(PPGIPNGAHFC);
		num += BHCJLMHECNO.CalculateSize(JBMBJPKCGCL);
		if (DIIELFEDCEA)
		{
			num += 2;
		}
		if (AKOLJNEPNDO)
		{
			num += 2;
		}
		if (DNKNKPIAHHK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DNKNKPIAHHK);
		}
		if (FHDHKCANPLA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FHDHKCANPLA);
		}
		if (MJMBPMBHEFN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MJMBPMBHEFN);
		}
		if (PGLIFEADPLM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGLIFEADPLM);
		}
		if (EIPOJCHHEAN != HLGKKHKENHK.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EIPOJCHHEAN);
		}
		if (PLJCADJHJBA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PLJCADJHJBA);
		}
		if (LCCCCCEEOMD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LCCCCCEEOMD);
		}
		if (FDDBNMCOHML != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FDDBNMCOHML);
		}
		num += GLCGFBMHBDK.CalculateSize(AOKLJFJBGDO);
		num += MAJCEIDMINN.CalculateSize(MJKGAMLBDBC);
		num += GNAFADPLJFP.CalculateSize(HMBKLILGGHG);
		num += NEKJFCLBAHE.CalculateSize(BJMDFBIFLDH);
		if (DIBPOBMLOMN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DIBPOBMLOMN);
		}
		num += FABBCGCHLAB.CalculateSize(JEJHECFBKKF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
