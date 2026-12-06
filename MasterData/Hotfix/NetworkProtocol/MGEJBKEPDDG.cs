using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MGEJBKEPDDG : IMessage<MGEJBKEPDDG>, IMessage, IEquatable<MGEJBKEPDDG>, IDeepCloneable<MGEJBKEPDDG>, IBufferMessage
{
	private static readonly MessageParser<MGEJBKEPDDG> MMNJJHHIGGP = new MessageParser<MGEJBKEPDDG>(() => new MGEJBKEPDDG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KCLKLCIGNEM = 1;

	private string CJDMNHDHKLE = "";

	public const int MLLOFKNAGOD = 2;

	private bool ICLGIKNKNMJ;

	public const int CHJLIEMIOEH = 3;

	private uint GNNCFECACID;

	public const int BHKDKLCMJHE = 4;

	private int FFBOJOCBFNN;

	public const int GKLEDFAHKLP = 5;

	private string COPPHGAENLB = "";

	public const int KDNDIOKOEIB = 6;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int DONENAMGJOF = 7;

	private string OKAHPFHGICI = "";

	public const int LFCNFINBELN = 8;

	private string MJNGCJFFEKE = "";

	public const int IJFHMAPOOEH = 9;

	private uint KMHCLLAPHFM;

	public const int EGMMAFAEJOB = 10;

	private string FNJAFDIBDLK = "";

	public const int GHLPGLMLKEG = 11;

	private uint AFIEKLAFENK;

	public const int ECLKOGFOPII = 12;

	private uint HFKKKJOOMBP;

	public const int GMFPOEBMEOP = 13;

	private int LHPGKOOHJLE;

	public const int LKMBKAAOIPK = 14;

	private int ONMEJPHDOOE;

	public const int FDFKBHBOOIE = 15;

	private int AHHNGKPIILF;

	public const int IKCFCKHHLFH = 16;

	private uint KOBPMDMLEJO;

	public const int EOCKIENNHEI = 17;

	private string KIKLMJMPCPM = "";

	public const int APHFKFPBNHA = 18;

	private string GBNAHBDHBDI = "";

	public const int NNEKHFLAADK = 19;

	private string KNFPGEHGIDN = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MGEJBKEPDDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(59);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string PHFLBOFBCPL
	{
		get
		{
			return CJDMNHDHKLE;
		}
		set
		{
			CJDMNHDHKLE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NIBOMOLJALA
	{
		get
		{
			return ICLGIKNKNMJ;
		}
		set
		{
			ICLGIKNKNMJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FPLAAHCJOOB
	{
		get
		{
			return GNNCFECACID;
		}
		set
		{
			GNNCFECACID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int AGPCGFCBALE
	{
		get
		{
			return FFBOJOCBFNN;
		}
		set
		{
			FFBOJOCBFNN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BBMIFNHGGPJ
	{
		get
		{
			return COPPHGAENLB;
		}
		set
		{
			COPPHGAENLB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string NBPPJHMEIBG
	{
		get
		{
			return OKAHPFHGICI;
		}
		set
		{
			OKAHPFHGICI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EENNFMCDAIE
	{
		get
		{
			return MJNGCJFFEKE;
		}
		set
		{
			MJNGCJFFEKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KNNLILLLHAJ
	{
		get
		{
			return KMHCLLAPHFM;
		}
		set
		{
			KMHCLLAPHFM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string HBGMBEPNEAE
	{
		get
		{
			return FNJAFDIBDLK;
		}
		set
		{
			FNJAFDIBDLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NCOHKANKFLD
	{
		get
		{
			return LHPGKOOHJLE;
		}
		set
		{
			LHPGKOOHJLE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OOJBHIDABJL
	{
		get
		{
			return ONMEJPHDOOE;
		}
		set
		{
			ONMEJPHDOOE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MNLPMGLNLEE
	{
		get
		{
			return AHHNGKPIILF;
		}
		set
		{
			AHHNGKPIILF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NMNILIOKKFP
	{
		get
		{
			return KOBPMDMLEJO;
		}
		set
		{
			KOBPMDMLEJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OFHIMLEBHFK
	{
		get
		{
			return KIKLMJMPCPM;
		}
		set
		{
			KIKLMJMPCPM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MCNMDFHODDO
	{
		get
		{
			return GBNAHBDHBDI;
		}
		set
		{
			GBNAHBDHBDI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MPPPKLDDBCH
	{
		get
		{
			return KNFPGEHGIDN;
		}
		set
		{
			KNFPGEHGIDN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PHFLBOFBCPL.Length != 0)
		{
			num ^= PHFLBOFBCPL.GetHashCode();
		}
		if (NIBOMOLJALA)
		{
			num ^= NIBOMOLJALA.GetHashCode();
		}
		if (FPLAAHCJOOB != 0)
		{
			num ^= FPLAAHCJOOB.GetHashCode();
		}
		if (AGPCGFCBALE != 0)
		{
			num ^= AGPCGFCBALE.GetHashCode();
		}
		if (BBMIFNHGGPJ.Length != 0)
		{
			num ^= BBMIFNHGGPJ.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (NBPPJHMEIBG.Length != 0)
		{
			num ^= NBPPJHMEIBG.GetHashCode();
		}
		if (EENNFMCDAIE.Length != 0)
		{
			num ^= EENNFMCDAIE.GetHashCode();
		}
		if (KNNLILLLHAJ != 0)
		{
			num ^= KNNLILLLHAJ.GetHashCode();
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			num ^= HBGMBEPNEAE.GetHashCode();
		}
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (NCOHKANKFLD != 0)
		{
			num ^= NCOHKANKFLD.GetHashCode();
		}
		if (OOJBHIDABJL != 0)
		{
			num ^= OOJBHIDABJL.GetHashCode();
		}
		if (MNLPMGLNLEE != 0)
		{
			num ^= MNLPMGLNLEE.GetHashCode();
		}
		if (NMNILIOKKFP != 0)
		{
			num ^= NMNILIOKKFP.GetHashCode();
		}
		if (OFHIMLEBHFK.Length != 0)
		{
			num ^= OFHIMLEBHFK.GetHashCode();
		}
		if (MCNMDFHODDO.Length != 0)
		{
			num ^= MCNMDFHODDO.GetHashCode();
		}
		if (MPPPKLDDBCH.Length != 0)
		{
			num ^= MPPPKLDDBCH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			case 10u:
				PHFLBOFBCPL = NJLELAOLJLP.ReadString();
				break;
			case 16u:
				NIBOMOLJALA = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				FPLAAHCJOOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AGPCGFCBALE = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				BBMIFNHGGPJ = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 58u:
				NBPPJHMEIBG = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				EENNFMCDAIE = NJLELAOLJLP.ReadString();
				break;
			case 72u:
				KNNLILLLHAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				HBGMBEPNEAE = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				NCOHKANKFLD = NJLELAOLJLP.ReadInt32();
				break;
			case 112u:
				OOJBHIDABJL = NJLELAOLJLP.ReadInt32();
				break;
			case 120u:
				MNLPMGLNLEE = NJLELAOLJLP.ReadInt32();
				break;
			case 128u:
				NMNILIOKKFP = NJLELAOLJLP.ReadUInt32();
				break;
			case 138u:
				OFHIMLEBHFK = NJLELAOLJLP.ReadString();
				break;
			case 146u:
				MCNMDFHODDO = NJLELAOLJLP.ReadString();
				break;
			case 154u:
				MPPPKLDDBCH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGEJBKEPDDG Clone()
	{
		return new MGEJBKEPDDG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MGEJBKEPDDG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MGEJBKEPDDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PHFLBOFBCPL.Length != 0)
			{
				PHFLBOFBCPL = FAGMGGJEEDO.PHFLBOFBCPL;
			}
			if (FAGMGGJEEDO.NIBOMOLJALA)
			{
				NIBOMOLJALA = FAGMGGJEEDO.NIBOMOLJALA;
			}
			if (FAGMGGJEEDO.FPLAAHCJOOB != 0)
			{
				FPLAAHCJOOB = FAGMGGJEEDO.FPLAAHCJOOB;
			}
			if (FAGMGGJEEDO.AGPCGFCBALE != 0)
			{
				AGPCGFCBALE = FAGMGGJEEDO.AGPCGFCBALE;
			}
			if (FAGMGGJEEDO.BBMIFNHGGPJ.Length != 0)
			{
				BBMIFNHGGPJ = FAGMGGJEEDO.BBMIFNHGGPJ;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			if (FAGMGGJEEDO.NBPPJHMEIBG.Length != 0)
			{
				NBPPJHMEIBG = FAGMGGJEEDO.NBPPJHMEIBG;
			}
			if (FAGMGGJEEDO.EENNFMCDAIE.Length != 0)
			{
				EENNFMCDAIE = FAGMGGJEEDO.EENNFMCDAIE;
			}
			if (FAGMGGJEEDO.KNNLILLLHAJ != 0)
			{
				KNNLILLLHAJ = FAGMGGJEEDO.KNNLILLLHAJ;
			}
			if (FAGMGGJEEDO.HBGMBEPNEAE.Length != 0)
			{
				HBGMBEPNEAE = FAGMGGJEEDO.HBGMBEPNEAE;
			}
			if (FAGMGGJEEDO.APCHGALNNDA != 0)
			{
				APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.NCOHKANKFLD != 0)
			{
				NCOHKANKFLD = FAGMGGJEEDO.NCOHKANKFLD;
			}
			if (FAGMGGJEEDO.OOJBHIDABJL != 0)
			{
				OOJBHIDABJL = FAGMGGJEEDO.OOJBHIDABJL;
			}
			if (FAGMGGJEEDO.MNLPMGLNLEE != 0)
			{
				MNLPMGLNLEE = FAGMGGJEEDO.MNLPMGLNLEE;
			}
			if (FAGMGGJEEDO.NMNILIOKKFP != 0)
			{
				NMNILIOKKFP = FAGMGGJEEDO.NMNILIOKKFP;
			}
			if (FAGMGGJEEDO.OFHIMLEBHFK.Length != 0)
			{
				OFHIMLEBHFK = FAGMGGJEEDO.OFHIMLEBHFK;
			}
			if (FAGMGGJEEDO.MCNMDFHODDO.Length != 0)
			{
				MCNMDFHODDO = FAGMGGJEEDO.MCNMDFHODDO;
			}
			if (FAGMGGJEEDO.MPPPKLDDBCH.Length != 0)
			{
				MPPPKLDDBCH = FAGMGGJEEDO.MPPPKLDDBCH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGEJBKEPDDG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PHFLBOFBCPL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PHFLBOFBCPL);
		}
		if (NIBOMOLJALA)
		{
			num += 2;
		}
		if (FPLAAHCJOOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPLAAHCJOOB);
		}
		if (AGPCGFCBALE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AGPCGFCBALE);
		}
		if (BBMIFNHGGPJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BBMIFNHGGPJ);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (NBPPJHMEIBG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NBPPJHMEIBG);
		}
		if (EENNFMCDAIE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EENNFMCDAIE);
		}
		if (KNNLILLLHAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNNLILLLHAJ);
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HBGMBEPNEAE);
		}
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (NCOHKANKFLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NCOHKANKFLD);
		}
		if (OOJBHIDABJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OOJBHIDABJL);
		}
		if (MNLPMGLNLEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MNLPMGLNLEE);
		}
		if (NMNILIOKKFP != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NMNILIOKKFP);
		}
		if (OFHIMLEBHFK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OFHIMLEBHFK);
		}
		if (MCNMDFHODDO.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MCNMDFHODDO);
		}
		if (MPPPKLDDBCH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MPPPKLDDBCH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PHFLBOFBCPL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(PHFLBOFBCPL);
		}
		if (NIBOMOLJALA)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(NIBOMOLJALA);
		}
		if (FPLAAHCJOOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FPLAAHCJOOB);
		}
		if (AGPCGFCBALE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(AGPCGFCBALE);
		}
		if (BBMIFNHGGPJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BBMIFNHGGPJ);
		}
		CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
		if (NBPPJHMEIBG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NBPPJHMEIBG);
		}
		if (EENNFMCDAIE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(EENNFMCDAIE);
		}
		if (KNNLILLLHAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(KNNLILLLHAJ);
		}
		if (HBGMBEPNEAE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(HBGMBEPNEAE);
		}
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (NCOHKANKFLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(NCOHKANKFLD);
		}
		if (OOJBHIDABJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteInt32(OOJBHIDABJL);
		}
		if (MNLPMGLNLEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteInt32(MNLPMGLNLEE);
		}
		if (NMNILIOKKFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(NMNILIOKKFP);
		}
		if (OFHIMLEBHFK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(138, 1);
			PIDKCNDGKEF.WriteString(OFHIMLEBHFK);
		}
		if (MCNMDFHODDO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(MCNMDFHODDO);
		}
		if (MPPPKLDDBCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(MPPPKLDDBCH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MGEJBKEPDDG(MGEJBKEPDDG FAGMGGJEEDO)
		: this()
	{
		CJDMNHDHKLE = FAGMGGJEEDO.CJDMNHDHKLE;
		ICLGIKNKNMJ = FAGMGGJEEDO.ICLGIKNKNMJ;
		GNNCFECACID = FAGMGGJEEDO.GNNCFECACID;
		FFBOJOCBFNN = FAGMGGJEEDO.FFBOJOCBFNN;
		COPPHGAENLB = FAGMGGJEEDO.COPPHGAENLB;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		OKAHPFHGICI = FAGMGGJEEDO.OKAHPFHGICI;
		MJNGCJFFEKE = FAGMGGJEEDO.MJNGCJFFEKE;
		KMHCLLAPHFM = FAGMGGJEEDO.KMHCLLAPHFM;
		FNJAFDIBDLK = FAGMGGJEEDO.FNJAFDIBDLK;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		LHPGKOOHJLE = FAGMGGJEEDO.LHPGKOOHJLE;
		ONMEJPHDOOE = FAGMGGJEEDO.ONMEJPHDOOE;
		AHHNGKPIILF = FAGMGGJEEDO.AHHNGKPIILF;
		KOBPMDMLEJO = FAGMGGJEEDO.KOBPMDMLEJO;
		KIKLMJMPCPM = FAGMGGJEEDO.KIKLMJMPCPM;
		GBNAHBDHBDI = FAGMGGJEEDO.GBNAHBDHBDI;
		KNFPGEHGIDN = FAGMGGJEEDO.KNFPGEHGIDN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MGEJBKEPDDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PHFLBOFBCPL != FAGMGGJEEDO.PHFLBOFBCPL)
		{
			return false;
		}
		if (NIBOMOLJALA != FAGMGGJEEDO.NIBOMOLJALA)
		{
			return false;
		}
		if (FPLAAHCJOOB != FAGMGGJEEDO.FPLAAHCJOOB)
		{
			return false;
		}
		if (AGPCGFCBALE != FAGMGGJEEDO.AGPCGFCBALE)
		{
			return false;
		}
		if (BBMIFNHGGPJ != FAGMGGJEEDO.BBMIFNHGGPJ)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (NBPPJHMEIBG != FAGMGGJEEDO.NBPPJHMEIBG)
		{
			return false;
		}
		if (EENNFMCDAIE != FAGMGGJEEDO.EENNFMCDAIE)
		{
			return false;
		}
		if (KNNLILLLHAJ != FAGMGGJEEDO.KNNLILLLHAJ)
		{
			return false;
		}
		if (HBGMBEPNEAE != FAGMGGJEEDO.HBGMBEPNEAE)
		{
			return false;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (NCOHKANKFLD != FAGMGGJEEDO.NCOHKANKFLD)
		{
			return false;
		}
		if (OOJBHIDABJL != FAGMGGJEEDO.OOJBHIDABJL)
		{
			return false;
		}
		if (MNLPMGLNLEE != FAGMGGJEEDO.MNLPMGLNLEE)
		{
			return false;
		}
		if (NMNILIOKKFP != FAGMGGJEEDO.NMNILIOKKFP)
		{
			return false;
		}
		if (OFHIMLEBHFK != FAGMGGJEEDO.OFHIMLEBHFK)
		{
			return false;
		}
		if (MCNMDFHODDO != FAGMGGJEEDO.MCNMDFHODDO)
		{
			return false;
		}
		if (MPPPKLDDBCH != FAGMGGJEEDO.MPPPKLDDBCH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
