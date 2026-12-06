using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLBBKFACMCG : FNJFJGIKAEC, IMessage<BLBBKFACMCG>, IMessage, IEquatable<BLBBKFACMCG>, IDeepCloneable<BLBBKFACMCG>
{
	private static readonly MessageParser<BLBBKFACMCG> MMNJJHHIGGP = new MessageParser<BLBBKFACMCG>(() => new BLBBKFACMCG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int ACIHJGLNHDJ = 4;

	private string CHOICDFGOIC = "";

	public const int OHECBOKFBIB = 5;

	private string GACFJOPPFOM = "";

	public const int PEGCNJOIFOE = 6;

	private static readonly FieldCodec<uint> HMCMMBEEBDN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> HIOGGCJMOND = new RepeatedField<uint>();

	public const int JDHIBBANGNM = 7;

	private uint HBAMCJGBMBE;

	public const int BKOEAAKNLKJ = 8;

	private string IDIEJBEEKHG = "";

	public const int PNCMJKNONNE = 9;

	private string KJEGAJAABEL = "";

	public const int GEPDFIIGFEL = 10;

	private string KLAHHHLJHNM = "";

	public const int OMELGHDIBBP = 11;

	private string CFPGPBCFLDH = "";

	public const int GCEMJOKGGPC = 12;

	private string GNEJHAEGMMF = "";

	public const int BLMABLIPFNG = 13;

	private string NNBGOGJJLJP = "";

	public const int GLGBOFACCNC = 14;

	private string GCPHLOIELHH = "";

	[DebuggerNonUserCode]
	public static MessageParser<BLBBKFACMCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarrackFormationReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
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
	public string BCLFDHBDNBD
	{
		get
		{
			return CHOICDFGOIC;
		}
		set
		{
			CHOICDFGOIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MAJFIHMMLCN
	{
		get
		{
			return GACFJOPPFOM;
		}
		set
		{
			GACFJOPPFOM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IHJBNJEDDCN => HIOGGCJMOND;

	[DebuggerNonUserCode]
	public uint KJEFJKMKOMK
	{
		get
		{
			return HBAMCJGBMBE;
		}
		set
		{
			HBAMCJGBMBE = value;
		}
	}

	[DebuggerNonUserCode]
	public string KFBFMDMIEBJ
	{
		get
		{
			return IDIEJBEEKHG;
		}
		set
		{
			IDIEJBEEKHG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KILMGAPCJMA
	{
		get
		{
			return KJEGAJAABEL;
		}
		set
		{
			KJEGAJAABEL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KKNFJLHGALG
	{
		get
		{
			return KLAHHHLJHNM;
		}
		set
		{
			KLAHHHLJHNM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NFNCKHFPDMA
	{
		get
		{
			return CFPGPBCFLDH;
		}
		set
		{
			CFPGPBCFLDH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KEJHKPAJBLP
	{
		get
		{
			return GNEJHAEGMMF;
		}
		set
		{
			GNEJHAEGMMF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KOMFPEPLOIJ
	{
		get
		{
			return NNBGOGJJLJP;
		}
		set
		{
			NNBGOGJJLJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HIBHAKDLLGO
	{
		get
		{
			return GCPHLOIELHH;
		}
		set
		{
			GCPHLOIELHH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string KKGNAJDPLFF => BCLFDHBDNBD;

	public string ALDHNIOGJJF => MAJFIHMMLCN;

	public RepeatedField<uint> AIDMFFPFLEH => IHJBNJEDDCN;

	public uint FAOMLINJCDO => KJEFJKMKOMK;

	public string NJKNPOHFKNO => KFBFMDMIEBJ;

	public string BBHJNEDKBKD => KILMGAPCJMA;

	public string FFDDKAJOEMI => KKNFJLHGALG;

	public string IPNNLOHMNPN => NFNCKHFPDMA;

	public string FFOCNMKEBKE => KEJHKPAJBLP;

	public string FDAFMFLBPKM => KOMFPEPLOIJ;

	public string PKHMGFHBHPO => HIBHAKDLLGO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BLBBKFACMCG(BLBBKFACMCG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		CHOICDFGOIC = FAGMGGJEEDO.CHOICDFGOIC;
		GACFJOPPFOM = FAGMGGJEEDO.GACFJOPPFOM;
		HIOGGCJMOND = FAGMGGJEEDO.HIOGGCJMOND.Clone();
		HBAMCJGBMBE = FAGMGGJEEDO.HBAMCJGBMBE;
		IDIEJBEEKHG = FAGMGGJEEDO.IDIEJBEEKHG;
		KJEGAJAABEL = FAGMGGJEEDO.KJEGAJAABEL;
		KLAHHHLJHNM = FAGMGGJEEDO.KLAHHHLJHNM;
		CFPGPBCFLDH = FAGMGGJEEDO.CFPGPBCFLDH;
		GNEJHAEGMMF = FAGMGGJEEDO.GNEJHAEGMMF;
		NNBGOGJJLJP = FAGMGGJEEDO.NNBGOGJJLJP;
		GCPHLOIELHH = FAGMGGJEEDO.GCPHLOIELHH;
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
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BCLFDHBDNBD = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				MAJFIHMMLCN = NJLELAOLJLP.ReadString();
				break;
			case 48u:
			case 50u:
				HIOGGCJMOND.AddEntriesFrom(NJLELAOLJLP, HMCMMBEEBDN);
				break;
			case 56u:
				KJEFJKMKOMK = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				KFBFMDMIEBJ = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				KILMGAPCJMA = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				KKNFJLHGALG = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				NFNCKHFPDMA = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				KEJHKPAJBLP = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				KOMFPEPLOIJ = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				HIBHAKDLLGO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BLBBKFACMCG FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (BCLFDHBDNBD != FAGMGGJEEDO.BCLFDHBDNBD)
		{
			return false;
		}
		if (MAJFIHMMLCN != FAGMGGJEEDO.MAJFIHMMLCN)
		{
			return false;
		}
		if (!HIOGGCJMOND.Equals(FAGMGGJEEDO.HIOGGCJMOND))
		{
			return false;
		}
		if (KJEFJKMKOMK != FAGMGGJEEDO.KJEFJKMKOMK)
		{
			return false;
		}
		if (KFBFMDMIEBJ != FAGMGGJEEDO.KFBFMDMIEBJ)
		{
			return false;
		}
		if (KILMGAPCJMA != FAGMGGJEEDO.KILMGAPCJMA)
		{
			return false;
		}
		if (KKNFJLHGALG != FAGMGGJEEDO.KKNFJLHGALG)
		{
			return false;
		}
		if (NFNCKHFPDMA != FAGMGGJEEDO.NFNCKHFPDMA)
		{
			return false;
		}
		if (KEJHKPAJBLP != FAGMGGJEEDO.KEJHKPAJBLP)
		{
			return false;
		}
		if (KOMFPEPLOIJ != FAGMGGJEEDO.KOMFPEPLOIJ)
		{
			return false;
		}
		if (HIBHAKDLLGO != FAGMGGJEEDO.HIBHAKDLLGO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLBBKFACMCG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLBBKFACMCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.BCLFDHBDNBD.Length != 0)
			{
				BCLFDHBDNBD = FAGMGGJEEDO.BCLFDHBDNBD;
			}
			if (FAGMGGJEEDO.MAJFIHMMLCN.Length != 0)
			{
				MAJFIHMMLCN = FAGMGGJEEDO.MAJFIHMMLCN;
			}
			HIOGGCJMOND.Add(FAGMGGJEEDO.HIOGGCJMOND);
			if (FAGMGGJEEDO.KJEFJKMKOMK != 0)
			{
				KJEFJKMKOMK = FAGMGGJEEDO.KJEFJKMKOMK;
			}
			if (FAGMGGJEEDO.KFBFMDMIEBJ.Length != 0)
			{
				KFBFMDMIEBJ = FAGMGGJEEDO.KFBFMDMIEBJ;
			}
			if (FAGMGGJEEDO.KILMGAPCJMA.Length != 0)
			{
				KILMGAPCJMA = FAGMGGJEEDO.KILMGAPCJMA;
			}
			if (FAGMGGJEEDO.KKNFJLHGALG.Length != 0)
			{
				KKNFJLHGALG = FAGMGGJEEDO.KKNFJLHGALG;
			}
			if (FAGMGGJEEDO.NFNCKHFPDMA.Length != 0)
			{
				NFNCKHFPDMA = FAGMGGJEEDO.NFNCKHFPDMA;
			}
			if (FAGMGGJEEDO.KEJHKPAJBLP.Length != 0)
			{
				KEJHKPAJBLP = FAGMGGJEEDO.KEJHKPAJBLP;
			}
			if (FAGMGGJEEDO.KOMFPEPLOIJ.Length != 0)
			{
				KOMFPEPLOIJ = FAGMGGJEEDO.KOMFPEPLOIJ;
			}
			if (FAGMGGJEEDO.HIBHAKDLLGO.Length != 0)
			{
				HIBHAKDLLGO = FAGMGGJEEDO.HIBHAKDLLGO;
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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (BCLFDHBDNBD.Length != 0)
		{
			num ^= BCLFDHBDNBD.GetHashCode();
		}
		if (MAJFIHMMLCN.Length != 0)
		{
			num ^= MAJFIHMMLCN.GetHashCode();
		}
		num ^= HIOGGCJMOND.GetHashCode();
		if (KJEFJKMKOMK != 0)
		{
			num ^= KJEFJKMKOMK.GetHashCode();
		}
		if (KFBFMDMIEBJ.Length != 0)
		{
			num ^= KFBFMDMIEBJ.GetHashCode();
		}
		if (KILMGAPCJMA.Length != 0)
		{
			num ^= KILMGAPCJMA.GetHashCode();
		}
		if (KKNFJLHGALG.Length != 0)
		{
			num ^= KKNFJLHGALG.GetHashCode();
		}
		if (NFNCKHFPDMA.Length != 0)
		{
			num ^= NFNCKHFPDMA.GetHashCode();
		}
		if (KEJHKPAJBLP.Length != 0)
		{
			num ^= KEJHKPAJBLP.GetHashCode();
		}
		if (KOMFPEPLOIJ.Length != 0)
		{
			num ^= KOMFPEPLOIJ.GetHashCode();
		}
		if (HIBHAKDLLGO.Length != 0)
		{
			num ^= HIBHAKDLLGO.GetHashCode();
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
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (BCLFDHBDNBD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BCLFDHBDNBD);
		}
		if (MAJFIHMMLCN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(MAJFIHMMLCN);
		}
		HIOGGCJMOND.WriteTo(PIDKCNDGKEF, HMCMMBEEBDN);
		if (KJEFJKMKOMK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KJEFJKMKOMK);
		}
		if (KFBFMDMIEBJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(KFBFMDMIEBJ);
		}
		if (KILMGAPCJMA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(KILMGAPCJMA);
		}
		if (KKNFJLHGALG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(KKNFJLHGALG);
		}
		if (NFNCKHFPDMA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(NFNCKHFPDMA);
		}
		if (KEJHKPAJBLP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(KEJHKPAJBLP);
		}
		if (KOMFPEPLOIJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(KOMFPEPLOIJ);
		}
		if (HIBHAKDLLGO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(HIBHAKDLLGO);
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
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (BCLFDHBDNBD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCLFDHBDNBD);
		}
		if (MAJFIHMMLCN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MAJFIHMMLCN);
		}
		num += HIOGGCJMOND.CalculateSize(HMCMMBEEBDN);
		if (KJEFJKMKOMK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJEFJKMKOMK);
		}
		if (KFBFMDMIEBJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KFBFMDMIEBJ);
		}
		if (KILMGAPCJMA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KILMGAPCJMA);
		}
		if (KKNFJLHGALG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KKNFJLHGALG);
		}
		if (NFNCKHFPDMA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NFNCKHFPDMA);
		}
		if (KEJHKPAJBLP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KEJHKPAJBLP);
		}
		if (KOMFPEPLOIJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KOMFPEPLOIJ);
		}
		if (HIBHAKDLLGO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HIBHAKDLLGO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BLBBKFACMCG Clone()
	{
		return new BLBBKFACMCG(this);
	}

	[DebuggerNonUserCode]
	public BLBBKFACMCG()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
