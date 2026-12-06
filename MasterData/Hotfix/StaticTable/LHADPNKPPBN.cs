using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LHADPNKPPBN : FNJFJGIKAEC, IMessage<LHADPNKPPBN>, IMessage, IEquatable<LHADPNKPPBN>, IDeepCloneable<LHADPNKPPBN>
{
	private static readonly MessageParser<LHADPNKPPBN> MMNJJHHIGGP = new MessageParser<LHADPNKPPBN>(() => new LHADPNKPPBN());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int DFNBFKIHACB = 2;

	private string GHCDGIGLJGB = "";

	public const int GIFANIKDJHK = 3;

	private string CACCNGJBEOL = "";

	public const int EAEHBOLPHJF = 4;

	private double DCNPMBOCFDC;

	public const int MNHOCEDDIAB = 5;

	private double NDACIAGIPKL;

	public const int BBEGLMAOJAG = 6;

	private string PKKCEIAHBMJ = "";

	public const int NDKEAHNHOPJ = 7;

	private string AENOKPNNPMB = "";

	public const int JHCEFAOJFMN = 8;

	private string MAEOBBFKDIJ = "";

	public const int KJAIGOOGNGO = 9;

	private static readonly FieldCodec<uint> KKHGBIJECKP = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> GIBELEBBDNM = new RepeatedField<uint>();

	public const int MBHBDMNMFLE = 10;

	private uint BNJHHPIMMMP;

	public const int DMFMGEKJAHC = 11;

	private string ILDOAIHMJPD = "";

	public const int KBLLJCANMOH = 12;

	private string PAHBPGEGHDB = "";

	public const int NANBLHAHFAJ = 13;

	private string HJLLADEGFOB = "";

	public const int IGCADMFBLPF = 14;

	private uint BJFJGNJLNDG;

	public const int LPKJOADPODD = 15;

	private uint KGILAEADHFM;

	public const int BPFMNNLNNPL = 16;

	private uint IKJFGAEEBEI;

	public const int PPDOBFPBJPO = 17;

	private uint FGNPAKGFNLN;

	public const int LBOMEEGDMLJ = 18;

	private uint BNLHAFFAJCF;

	public const int KIJKOMEOJIA = 19;

	private uint DCHDHILNBHH;

	[DebuggerNonUserCode]
	public static MessageParser<LHADPNKPPBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunGlobalConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public string CMCJALDIJMN
	{
		get
		{
			return GHCDGIGLJGB;
		}
		set
		{
			GHCDGIGLJGB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DJHDKAJFDCD
	{
		get
		{
			return CACCNGJBEOL;
		}
		set
		{
			CACCNGJBEOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double JMEMMDFNENH
	{
		get
		{
			return DCNPMBOCFDC;
		}
		set
		{
			DCNPMBOCFDC = value;
		}
	}

	[DebuggerNonUserCode]
	public double AMACMPCECII
	{
		get
		{
			return NDACIAGIPKL;
		}
		set
		{
			NDACIAGIPKL = value;
		}
	}

	[DebuggerNonUserCode]
	public string JGIIGDGPGBG
	{
		get
		{
			return PKKCEIAHBMJ;
		}
		set
		{
			PKKCEIAHBMJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ANNLEPAJFNA
	{
		get
		{
			return AENOKPNNPMB;
		}
		set
		{
			AENOKPNNPMB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DCEKCJLGKLN
	{
		get
		{
			return MAEOBBFKDIJ;
		}
		set
		{
			MAEOBBFKDIJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IGGNKHCDMKI => GIBELEBBDNM;

	[DebuggerNonUserCode]
	public uint FPHJOIBBJDD
	{
		get
		{
			return BNJHHPIMMMP;
		}
		set
		{
			BNJHHPIMMMP = value;
		}
	}

	[DebuggerNonUserCode]
	public string KLOABMBLPEJ
	{
		get
		{
			return ILDOAIHMJPD;
		}
		set
		{
			ILDOAIHMJPD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PJCPEMPEAOA
	{
		get
		{
			return PAHBPGEGHDB;
		}
		set
		{
			PAHBPGEGHDB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ANBHJGHJIJM
	{
		get
		{
			return HJLLADEGFOB;
		}
		set
		{
			HJLLADEGFOB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JOOBDOAFFML
	{
		get
		{
			return BJFJGNJLNDG;
		}
		set
		{
			BJFJGNJLNDG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFOJCNNDIMP
	{
		get
		{
			return KGILAEADHFM;
		}
		set
		{
			KGILAEADHFM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMHGFOAIMDO
	{
		get
		{
			return IKJFGAEEBEI;
		}
		set
		{
			IKJFGAEEBEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BNFBLKFFJAA
	{
		get
		{
			return FGNPAKGFNLN;
		}
		set
		{
			FGNPAKGFNLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGIENCFCPME
	{
		get
		{
			return BNLHAFFAJCF;
		}
		set
		{
			BNLHAFFAJCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AHGKFBEFHLB
	{
		get
		{
			return DCHDHILNBHH;
		}
		set
		{
			DCHDHILNBHH = value;
		}
	}

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public string FMDKDFOCNMK => CMCJALDIJMN;

	public string NPLKLFPABHC => DJHDKAJFDCD;

	public double HNFCEGMCAJB => JMEMMDFNENH;

	public double IEKCJBDIMAI => AMACMPCECII;

	public string JNFMBELLJAC => JGIIGDGPGBG;

	public string IEHCADBBCCJ => ANNLEPAJFNA;

	public string LIFFCECIDCA => DCEKCJLGKLN;

	public RepeatedField<uint> DNOCGPLHIND => IGGNKHCDMKI;

	public uint BEIOHNNPAHO => FPHJOIBBJDD;

	public string AKBGBPFOEAF => KLOABMBLPEJ;

	public string FPFIEKMDNFP => PJCPEMPEAOA;

	public string BMABIJMOGJM => ANBHJGHJIJM;

	public uint HKKHJJNADCI => JOOBDOAFFML;

	public uint LAOKHEIKIHM => HFOJCNNDIMP;

	public uint HBGMBMIGKIO => GMHGFOAIMDO;

	public uint FDBEKJELOLI => BNFBLKFFJAA;

	public uint CEKMLBKJKBG => KGIENCFCPME;

	public uint BJBAANGFLPF => AHGKFBEFHLB;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LHADPNKPPBN);
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public LHADPNKPPBN(LHADPNKPPBN FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		GHCDGIGLJGB = FAGMGGJEEDO.GHCDGIGLJGB;
		CACCNGJBEOL = FAGMGGJEEDO.CACCNGJBEOL;
		DCNPMBOCFDC = FAGMGGJEEDO.DCNPMBOCFDC;
		NDACIAGIPKL = FAGMGGJEEDO.NDACIAGIPKL;
		PKKCEIAHBMJ = FAGMGGJEEDO.PKKCEIAHBMJ;
		AENOKPNNPMB = FAGMGGJEEDO.AENOKPNNPMB;
		MAEOBBFKDIJ = FAGMGGJEEDO.MAEOBBFKDIJ;
		GIBELEBBDNM = FAGMGGJEEDO.GIBELEBBDNM.Clone();
		BNJHHPIMMMP = FAGMGGJEEDO.BNJHHPIMMMP;
		ILDOAIHMJPD = FAGMGGJEEDO.ILDOAIHMJPD;
		PAHBPGEGHDB = FAGMGGJEEDO.PAHBPGEGHDB;
		HJLLADEGFOB = FAGMGGJEEDO.HJLLADEGFOB;
		BJFJGNJLNDG = FAGMGGJEEDO.BJFJGNJLNDG;
		KGILAEADHFM = FAGMGGJEEDO.KGILAEADHFM;
		IKJFGAEEBEI = FAGMGGJEEDO.IKJFGAEEBEI;
		FGNPAKGFNLN = FAGMGGJEEDO.FGNPAKGFNLN;
		BNLHAFFAJCF = FAGMGGJEEDO.BNLHAFFAJCF;
		DCHDHILNBHH = FAGMGGJEEDO.DCHDHILNBHH;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LHADPNKPPBN Clone()
	{
		return new LHADPNKPPBN(this);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				CMCJALDIJMN = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				DJHDKAJFDCD = NJLELAOLJLP.ReadString();
				break;
			case 33u:
				JMEMMDFNENH = NJLELAOLJLP.ReadDouble();
				break;
			case 41u:
				AMACMPCECII = NJLELAOLJLP.ReadDouble();
				break;
			case 50u:
				JGIIGDGPGBG = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				ANNLEPAJFNA = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				DCEKCJLGKLN = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				GIBELEBBDNM.AddEntriesFrom(NJLELAOLJLP, KKHGBIJECKP);
				break;
			case 80u:
				FPHJOIBBJDD = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				KLOABMBLPEJ = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				PJCPEMPEAOA = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				ANBHJGHJIJM = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				JOOBDOAFFML = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				HFOJCNNDIMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				GMHGFOAIMDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				BNFBLKFFJAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				KGIENCFCPME = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				AHGKFBEFHLB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (CMCJALDIJMN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CMCJALDIJMN);
		}
		if (DJHDKAJFDCD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DJHDKAJFDCD);
		}
		if (JMEMMDFNENH != 0.0)
		{
			num += 9;
		}
		if (AMACMPCECII != 0.0)
		{
			num += 9;
		}
		if (JGIIGDGPGBG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JGIIGDGPGBG);
		}
		if (ANNLEPAJFNA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ANNLEPAJFNA);
		}
		if (DCEKCJLGKLN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCEKCJLGKLN);
		}
		num += GIBELEBBDNM.CalculateSize(KKHGBIJECKP);
		if (FPHJOIBBJDD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPHJOIBBJDD);
		}
		if (KLOABMBLPEJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KLOABMBLPEJ);
		}
		if (PJCPEMPEAOA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PJCPEMPEAOA);
		}
		if (ANBHJGHJIJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ANBHJGHJIJM);
		}
		if (JOOBDOAFFML != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOOBDOAFFML);
		}
		if (HFOJCNNDIMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFOJCNNDIMP);
		}
		if (GMHGFOAIMDO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GMHGFOAIMDO);
		}
		if (BNFBLKFFJAA != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BNFBLKFFJAA);
		}
		if (KGIENCFCPME != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KGIENCFCPME);
		}
		if (AHGKFBEFHLB != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(AHGKFBEFHLB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LHADPNKPPBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (CMCJALDIJMN != FAGMGGJEEDO.CMCJALDIJMN)
		{
			return false;
		}
		if (DJHDKAJFDCD != FAGMGGJEEDO.DJHDKAJFDCD)
		{
			return false;
		}
		if (JMEMMDFNENH != FAGMGGJEEDO.JMEMMDFNENH)
		{
			return false;
		}
		if (AMACMPCECII != FAGMGGJEEDO.AMACMPCECII)
		{
			return false;
		}
		if (JGIIGDGPGBG != FAGMGGJEEDO.JGIIGDGPGBG)
		{
			return false;
		}
		if (ANNLEPAJFNA != FAGMGGJEEDO.ANNLEPAJFNA)
		{
			return false;
		}
		if (DCEKCJLGKLN != FAGMGGJEEDO.DCEKCJLGKLN)
		{
			return false;
		}
		if (!GIBELEBBDNM.Equals(FAGMGGJEEDO.GIBELEBBDNM))
		{
			return false;
		}
		if (FPHJOIBBJDD != FAGMGGJEEDO.FPHJOIBBJDD)
		{
			return false;
		}
		if (KLOABMBLPEJ != FAGMGGJEEDO.KLOABMBLPEJ)
		{
			return false;
		}
		if (PJCPEMPEAOA != FAGMGGJEEDO.PJCPEMPEAOA)
		{
			return false;
		}
		if (ANBHJGHJIJM != FAGMGGJEEDO.ANBHJGHJIJM)
		{
			return false;
		}
		if (JOOBDOAFFML != FAGMGGJEEDO.JOOBDOAFFML)
		{
			return false;
		}
		if (HFOJCNNDIMP != FAGMGGJEEDO.HFOJCNNDIMP)
		{
			return false;
		}
		if (GMHGFOAIMDO != FAGMGGJEEDO.GMHGFOAIMDO)
		{
			return false;
		}
		if (BNFBLKFFJAA != FAGMGGJEEDO.BNFBLKFFJAA)
		{
			return false;
		}
		if (KGIENCFCPME != FAGMGGJEEDO.KGIENCFCPME)
		{
			return false;
		}
		if (AHGKFBEFHLB != FAGMGGJEEDO.AHGKFBEFHLB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LHADPNKPPBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.CMCJALDIJMN.Length != 0)
			{
				CMCJALDIJMN = FAGMGGJEEDO.CMCJALDIJMN;
			}
			if (FAGMGGJEEDO.DJHDKAJFDCD.Length != 0)
			{
				DJHDKAJFDCD = FAGMGGJEEDO.DJHDKAJFDCD;
			}
			if (FAGMGGJEEDO.JMEMMDFNENH != 0.0)
			{
				JMEMMDFNENH = FAGMGGJEEDO.JMEMMDFNENH;
			}
			if (FAGMGGJEEDO.AMACMPCECII != 0.0)
			{
				AMACMPCECII = FAGMGGJEEDO.AMACMPCECII;
			}
			if (FAGMGGJEEDO.JGIIGDGPGBG.Length != 0)
			{
				JGIIGDGPGBG = FAGMGGJEEDO.JGIIGDGPGBG;
			}
			if (FAGMGGJEEDO.ANNLEPAJFNA.Length != 0)
			{
				ANNLEPAJFNA = FAGMGGJEEDO.ANNLEPAJFNA;
			}
			if (FAGMGGJEEDO.DCEKCJLGKLN.Length != 0)
			{
				DCEKCJLGKLN = FAGMGGJEEDO.DCEKCJLGKLN;
			}
			GIBELEBBDNM.Add(FAGMGGJEEDO.GIBELEBBDNM);
			if (FAGMGGJEEDO.FPHJOIBBJDD != 0)
			{
				FPHJOIBBJDD = FAGMGGJEEDO.FPHJOIBBJDD;
			}
			if (FAGMGGJEEDO.KLOABMBLPEJ.Length != 0)
			{
				KLOABMBLPEJ = FAGMGGJEEDO.KLOABMBLPEJ;
			}
			if (FAGMGGJEEDO.PJCPEMPEAOA.Length != 0)
			{
				PJCPEMPEAOA = FAGMGGJEEDO.PJCPEMPEAOA;
			}
			if (FAGMGGJEEDO.ANBHJGHJIJM.Length != 0)
			{
				ANBHJGHJIJM = FAGMGGJEEDO.ANBHJGHJIJM;
			}
			if (FAGMGGJEEDO.JOOBDOAFFML != 0)
			{
				JOOBDOAFFML = FAGMGGJEEDO.JOOBDOAFFML;
			}
			if (FAGMGGJEEDO.HFOJCNNDIMP != 0)
			{
				HFOJCNNDIMP = FAGMGGJEEDO.HFOJCNNDIMP;
			}
			if (FAGMGGJEEDO.GMHGFOAIMDO != 0)
			{
				GMHGFOAIMDO = FAGMGGJEEDO.GMHGFOAIMDO;
			}
			if (FAGMGGJEEDO.BNFBLKFFJAA != 0)
			{
				BNFBLKFFJAA = FAGMGGJEEDO.BNFBLKFFJAA;
			}
			if (FAGMGGJEEDO.KGIENCFCPME != 0)
			{
				KGIENCFCPME = FAGMGGJEEDO.KGIENCFCPME;
			}
			if (FAGMGGJEEDO.AHGKFBEFHLB != 0)
			{
				AHGKFBEFHLB = FAGMGGJEEDO.AHGKFBEFHLB;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (CMCJALDIJMN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CMCJALDIJMN);
		}
		if (DJHDKAJFDCD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DJHDKAJFDCD);
		}
		if (JMEMMDFNENH != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(JMEMMDFNENH);
		}
		if (AMACMPCECII != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(AMACMPCECII);
		}
		if (JGIIGDGPGBG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JGIIGDGPGBG);
		}
		if (ANNLEPAJFNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(ANNLEPAJFNA);
		}
		if (DCEKCJLGKLN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(DCEKCJLGKLN);
		}
		GIBELEBBDNM.WriteTo(PIDKCNDGKEF, KKHGBIJECKP);
		if (FPHJOIBBJDD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FPHJOIBBJDD);
		}
		if (KLOABMBLPEJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(KLOABMBLPEJ);
		}
		if (PJCPEMPEAOA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(PJCPEMPEAOA);
		}
		if (ANBHJGHJIJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(ANBHJGHJIJM);
		}
		if (JOOBDOAFFML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(JOOBDOAFFML);
		}
		if (HFOJCNNDIMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(HFOJCNNDIMP);
		}
		if (GMHGFOAIMDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(GMHGFOAIMDO);
		}
		if (BNFBLKFFJAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(BNFBLKFFJAA);
		}
		if (KGIENCFCPME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(KGIENCFCPME);
		}
		if (AHGKFBEFHLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(AHGKFBEFHLB);
		}
	}

	[DebuggerNonUserCode]
	public LHADPNKPPBN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (CMCJALDIJMN.Length != 0)
		{
			num ^= CMCJALDIJMN.GetHashCode();
		}
		if (DJHDKAJFDCD.Length != 0)
		{
			num ^= DJHDKAJFDCD.GetHashCode();
		}
		if (JMEMMDFNENH != 0.0)
		{
			num ^= JMEMMDFNENH.GetHashCode();
		}
		if (AMACMPCECII != 0.0)
		{
			num ^= AMACMPCECII.GetHashCode();
		}
		if (JGIIGDGPGBG.Length != 0)
		{
			num ^= JGIIGDGPGBG.GetHashCode();
		}
		if (ANNLEPAJFNA.Length != 0)
		{
			num ^= ANNLEPAJFNA.GetHashCode();
		}
		if (DCEKCJLGKLN.Length != 0)
		{
			num ^= DCEKCJLGKLN.GetHashCode();
		}
		num ^= GIBELEBBDNM.GetHashCode();
		if (FPHJOIBBJDD != 0)
		{
			num ^= FPHJOIBBJDD.GetHashCode();
		}
		if (KLOABMBLPEJ.Length != 0)
		{
			num ^= KLOABMBLPEJ.GetHashCode();
		}
		if (PJCPEMPEAOA.Length != 0)
		{
			num ^= PJCPEMPEAOA.GetHashCode();
		}
		if (ANBHJGHJIJM.Length != 0)
		{
			num ^= ANBHJGHJIJM.GetHashCode();
		}
		if (JOOBDOAFFML != 0)
		{
			num ^= JOOBDOAFFML.GetHashCode();
		}
		if (HFOJCNNDIMP != 0)
		{
			num ^= HFOJCNNDIMP.GetHashCode();
		}
		if (GMHGFOAIMDO != 0)
		{
			num ^= GMHGFOAIMDO.GetHashCode();
		}
		if (BNFBLKFFJAA != 0)
		{
			num ^= BNFBLKFFJAA.GetHashCode();
		}
		if (KGIENCFCPME != 0)
		{
			num ^= KGIENCFCPME.GetHashCode();
		}
		if (AHGKFBEFHLB != 0)
		{
			num ^= AHGKFBEFHLB.GetHashCode();
		}
		return num;
	}
}
