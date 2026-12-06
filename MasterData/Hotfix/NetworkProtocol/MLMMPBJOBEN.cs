using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MLMMPBJOBEN : IMessage<MLMMPBJOBEN>, IMessage, IEquatable<MLMMPBJOBEN>, IDeepCloneable<MLMMPBJOBEN>, IBufferMessage
{
	private static readonly MessageParser<MLMMPBJOBEN> MMNJJHHIGGP = new MessageParser<MLMMPBJOBEN>(() => new MLMMPBJOBEN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LDEDPMCNDGJ = 1;

	private BNDOBNBJFBP CKOGDKBLCGM;

	public const int CDIKEFLMNFE = 2;

	private static readonly FieldCodec<EMFDJNIMGAF> HICHHOMLFNL = FieldCodec.ForMessage(18u, EMFDJNIMGAF.IDHIIDONIOL);

	private readonly RepeatedField<EMFDJNIMGAF> OLCLAMHHMHK = new RepeatedField<EMFDJNIMGAF>();

	public const int LKPBJFDBGIJ = 3;

	private static readonly FieldCodec<EBJLDLOODEO> CDJAKNNAJPL = FieldCodec.ForMessage(26u, EBJLDLOODEO.IDHIIDONIOL);

	private readonly RepeatedField<EBJLDLOODEO> BBNALJPIKLN = new RepeatedField<EBJLDLOODEO>();

	public const int JGGGFLKIDGM = 4;

	private uint PFILIFOKECD;

	public const int MGOBGABJPAH = 5;

	private uint ECDFHGINCPC;

	public const int NEJDAPNKDBB = 6;

	private uint AFGNKBAMKGA;

	public const int IPBLBPLHKOM = 7;

	private uint DAJNDGBGPIG;

	public const int JMCJEGIBDFJ = 8;

	private FDBKJONNMOI ENNAGGKPKNC;

	public const int GFEPDLLMBIK = 9;

	private MEJIDMNBFLE IKJABADJMGB;

	public const int DOAGBCDHLDD = 10;

	private static readonly MapField<int, int>.Codec FNFMGOAJLMO = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 82u);

	private readonly MapField<int, int> CFOIGNNLJKA = new MapField<int, int>();

	public const int IJGCPFCDCCE = 12;

	private static readonly FieldCodec<JIEKPGFNHBG> MFHGNACOPIP = FieldCodec.ForMessage(98u, JIEKPGFNHBG.IDHIIDONIOL);

	private readonly RepeatedField<JIEKPGFNHBG> BJKFGHDDMOB = new RepeatedField<JIEKPGFNHBG>();

	public const int FKHBAFDMFGC = 13;

	private static readonly FieldCodec<ENBBJLEAKBK> KNGDDDDCFII = FieldCodec.ForMessage(106u, ENBBJLEAKBK.IDHIIDONIOL);

	private readonly RepeatedField<ENBBJLEAKBK> OFDBKJBILOJ = new RepeatedField<ENBBJLEAKBK>();

	public const int KHHNKIGDAJH = 14;

	private HOCICFJDOOF GNMLLCBMMHJ;

	public const int CJKNAADOOHC = 15;

	private uint MEOKILPIJBK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MLMMPBJOBEN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP BEGGJMADLDC
	{
		get
		{
			return CKOGDKBLCGM;
		}
		set
		{
			CKOGDKBLCGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EMFDJNIMGAF> MHHLPMPBCDJ => OLCLAMHHMHK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EBJLDLOODEO> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GMGEDDECHJL
	{
		get
		{
			return PFILIFOKECD;
		}
		set
		{
			PFILIFOKECD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JAJFNHGFEDC
	{
		get
		{
			return AFGNKBAMKGA;
		}
		set
		{
			AFGNKBAMKGA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DFOPDBCGOLI
	{
		get
		{
			return DAJNDGBGPIG;
		}
		set
		{
			DAJNDGBGPIG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDBKJONNMOI HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MEJIDMNBFLE EKKCDMOBMPC
	{
		get
		{
			return IKJABADJMGB;
		}
		set
		{
			IKJABADJMGB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, int> BJFDDEHMDIB => CFOIGNNLJKA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JIEKPGFNHBG> IGBFDFABMCG => BJKFGHDDMOB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ENBBJLEAKBK> NBLBIEOHDHL => OFDBKJBILOJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOCICFJDOOF FJOPLGINCKO
	{
		get
		{
			return GNMLLCBMMHJ;
		}
		set
		{
			GNMLLCBMMHJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MLMMPBJOBEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CKOGDKBLCGM != null)
		{
			if (CKOGDKBLCGM == null)
			{
				BEGGJMADLDC = new BNDOBNBJFBP();
			}
			BEGGJMADLDC.MergeFrom(FAGMGGJEEDO.BEGGJMADLDC);
		}
		OLCLAMHHMHK.Add(FAGMGGJEEDO.OLCLAMHHMHK);
		BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
		if (FAGMGGJEEDO.GMGEDDECHJL != 0)
		{
			GMGEDDECHJL = FAGMGGJEEDO.GMGEDDECHJL;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.JAJFNHGFEDC != 0)
		{
			JAJFNHGFEDC = FAGMGGJEEDO.JAJFNHGFEDC;
		}
		if (FAGMGGJEEDO.DFOPDBCGOLI != 0)
		{
			DFOPDBCGOLI = FAGMGGJEEDO.DFOPDBCGOLI;
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new FDBKJONNMOI();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		if (FAGMGGJEEDO.IKJABADJMGB != null)
		{
			if (IKJABADJMGB == null)
			{
				EKKCDMOBMPC = new MEJIDMNBFLE();
			}
			EKKCDMOBMPC.MergeFrom(FAGMGGJEEDO.EKKCDMOBMPC);
		}
		CFOIGNNLJKA.Add(FAGMGGJEEDO.CFOIGNNLJKA);
		BJKFGHDDMOB.Add(FAGMGGJEEDO.BJKFGHDDMOB);
		OFDBKJBILOJ.Add(FAGMGGJEEDO.OFDBKJBILOJ);
		if (FAGMGGJEEDO.GNMLLCBMMHJ != null)
		{
			if (GNMLLCBMMHJ == null)
			{
				FJOPLGINCKO = new HOCICFJDOOF();
			}
			FJOPLGINCKO.MergeFrom(FAGMGGJEEDO.FJOPLGINCKO);
		}
		if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
		{
			ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLMMPBJOBEN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CKOGDKBLCGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BEGGJMADLDC);
		}
		OLCLAMHHMHK.WriteTo(ref PIDKCNDGKEF, HICHHOMLFNL);
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
		if (GMGEDDECHJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GMGEDDECHJL);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (JAJFNHGFEDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JAJFNHGFEDC);
		}
		if (DFOPDBCGOLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DFOPDBCGOLI);
		}
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (IKJABADJMGB != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(EKKCDMOBMPC);
		}
		CFOIGNNLJKA.WriteTo(ref PIDKCNDGKEF, FNFMGOAJLMO);
		BJKFGHDDMOB.WriteTo(ref PIDKCNDGKEF, MFHGNACOPIP);
		OFDBKJBILOJ.WriteTo(ref PIDKCNDGKEF, KNGDDDDCFII);
		if (GNMLLCBMMHJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(FJOPLGINCKO);
		}
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLMMPBJOBEN Clone()
	{
		return new MLMMPBJOBEN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLMMPBJOBEN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CKOGDKBLCGM != null)
		{
			num ^= BEGGJMADLDC.GetHashCode();
		}
		num ^= OLCLAMHHMHK.GetHashCode();
		num ^= BBNALJPIKLN.GetHashCode();
		if (GMGEDDECHJL != 0)
		{
			num ^= GMGEDDECHJL.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (JAJFNHGFEDC != 0)
		{
			num ^= JAJFNHGFEDC.GetHashCode();
		}
		if (DFOPDBCGOLI != 0)
		{
			num ^= DFOPDBCGOLI.GetHashCode();
		}
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (IKJABADJMGB != null)
		{
			num ^= EKKCDMOBMPC.GetHashCode();
		}
		num ^= BJFDDEHMDIB.GetHashCode();
		num ^= BJKFGHDDMOB.GetHashCode();
		num ^= OFDBKJBILOJ.GetHashCode();
		if (GNMLLCBMMHJ != null)
		{
			num ^= FJOPLGINCKO.GetHashCode();
		}
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MLMMPBJOBEN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BEGGJMADLDC, FAGMGGJEEDO.BEGGJMADLDC))
		{
			return false;
		}
		if (!OLCLAMHHMHK.Equals(FAGMGGJEEDO.OLCLAMHHMHK))
		{
			return false;
		}
		if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
		{
			return false;
		}
		if (GMGEDDECHJL != FAGMGGJEEDO.GMGEDDECHJL)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (JAJFNHGFEDC != FAGMGGJEEDO.JAJFNHGFEDC)
		{
			return false;
		}
		if (DFOPDBCGOLI != FAGMGGJEEDO.DFOPDBCGOLI)
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (!object.Equals(EKKCDMOBMPC, FAGMGGJEEDO.EKKCDMOBMPC))
		{
			return false;
		}
		if (!BJFDDEHMDIB.Equals(FAGMGGJEEDO.BJFDDEHMDIB))
		{
			return false;
		}
		if (!BJKFGHDDMOB.Equals(FAGMGGJEEDO.BJKFGHDDMOB))
		{
			return false;
		}
		if (!OFDBKJBILOJ.Equals(FAGMGGJEEDO.OFDBKJBILOJ))
		{
			return false;
		}
		if (!object.Equals(FJOPLGINCKO, FAGMGGJEEDO.FJOPLGINCKO))
		{
			return false;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MLMMPBJOBEN(MLMMPBJOBEN FAGMGGJEEDO)
		: this()
	{
		CKOGDKBLCGM = ((FAGMGGJEEDO.CKOGDKBLCGM != null) ? FAGMGGJEEDO.CKOGDKBLCGM.Clone() : null);
		OLCLAMHHMHK = FAGMGGJEEDO.OLCLAMHHMHK.Clone();
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		PFILIFOKECD = FAGMGGJEEDO.PFILIFOKECD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		AFGNKBAMKGA = FAGMGGJEEDO.AFGNKBAMKGA;
		DAJNDGBGPIG = FAGMGGJEEDO.DAJNDGBGPIG;
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		IKJABADJMGB = ((FAGMGGJEEDO.IKJABADJMGB != null) ? FAGMGGJEEDO.IKJABADJMGB.Clone() : null);
		CFOIGNNLJKA = FAGMGGJEEDO.CFOIGNNLJKA.Clone();
		BJKFGHDDMOB = FAGMGGJEEDO.BJKFGHDDMOB.Clone();
		OFDBKJBILOJ = FAGMGGJEEDO.OFDBKJBILOJ.Clone();
		GNMLLCBMMHJ = ((FAGMGGJEEDO.GNMLLCBMMHJ != null) ? FAGMGGJEEDO.GNMLLCBMMHJ.Clone() : null);
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				if (CKOGDKBLCGM == null)
				{
					BEGGJMADLDC = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(BEGGJMADLDC);
				break;
			case 18u:
				OLCLAMHHMHK.AddEntriesFrom(ref NJLELAOLJLP, HICHHOMLFNL);
				break;
			case 26u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
				break;
			case 32u:
				GMGEDDECHJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JAJFNHGFEDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				DFOPDBCGOLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new FDBKJONNMOI();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 74u:
				if (IKJABADJMGB == null)
				{
					EKKCDMOBMPC = new MEJIDMNBFLE();
				}
				NJLELAOLJLP.ReadMessage(EKKCDMOBMPC);
				break;
			case 82u:
				CFOIGNNLJKA.AddEntriesFrom(ref NJLELAOLJLP, FNFMGOAJLMO);
				break;
			case 98u:
				BJKFGHDDMOB.AddEntriesFrom(ref NJLELAOLJLP, MFHGNACOPIP);
				break;
			case 106u:
				OFDBKJBILOJ.AddEntriesFrom(ref NJLELAOLJLP, KNGDDDDCFII);
				break;
			case 114u:
				if (GNMLLCBMMHJ == null)
				{
					FJOPLGINCKO = new HOCICFJDOOF();
				}
				NJLELAOLJLP.ReadMessage(FJOPLGINCKO);
				break;
			case 120u:
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CKOGDKBLCGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEGGJMADLDC);
		}
		num += OLCLAMHHMHK.CalculateSize(HICHHOMLFNL);
		num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
		if (GMGEDDECHJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMGEDDECHJL);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (JAJFNHGFEDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAJFNHGFEDC);
		}
		if (DFOPDBCGOLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DFOPDBCGOLI);
		}
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (IKJABADJMGB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EKKCDMOBMPC);
		}
		num += CFOIGNNLJKA.CalculateSize(FNFMGOAJLMO);
		num += BJKFGHDDMOB.CalculateSize(MFHGNACOPIP);
		num += OFDBKJBILOJ.CalculateSize(KNGDDDDCFII);
		if (GNMLLCBMMHJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FJOPLGINCKO);
		}
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
