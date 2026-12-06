using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MJLNJIKDHOI : FNJFJGIKAEC, IMessage<MJLNJIKDHOI>, IMessage, IEquatable<MJLNJIKDHOI>, IDeepCloneable<MJLNJIKDHOI>
{
	private static readonly MessageParser<MJLNJIKDHOI> MMNJJHHIGGP = new MessageParser<MJLNJIKDHOI>(() => new MJLNJIKDHOI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int DCNILFMJKJN = 3;

	private string LBMHDAOMMEB = "";

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int MBKDANLEPDK = 5;

	private uint GCMIOPOCHGH;

	public const int LAJALFJENKH = 6;

	private uint PIHDDFKBLJN;

	public const int FHGEJMOOOPP = 7;

	private uint DJPBNDKBKDG;

	public const int OOEKOFPHGPN = 8;

	private uint PMFOJDAEJLI;

	public const int LHJCAMPLNKK = 9;

	private string NIJMCIDOGPF = "";

	public const int ICCBJFMIOOC = 10;

	private int HGLKEGDMLDJ;

	public const int HGOLJHAIELA = 11;

	private int HGMPBEGKDBD;

	public const int CGKPOKOBBHL = 12;

	private bool KEPOOKBAJFP;

	public const int BKCAODGJMEM = 13;

	private static readonly MapField<uint, uint>.Codec JCMLDCNKODG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 106u);

	private readonly MapField<uint, uint> MEOMOMLDLOP = new MapField<uint, uint>();

	public const int BNNINKBAEFE = 14;

	private static readonly FieldCodec<uint> JDOALCJPBEP = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> AONOKKFPGDF = new RepeatedField<uint>();

	public const int NOMLOFEHAPB = 15;

	private static readonly FieldCodec<uint> MLOEBJBENAD = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> FHNHJIAGHHC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MJLNJIKDHOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponPartReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GODAONHBEOA
	{
		get
		{
			return DJPBNDKBKDG;
		}
		set
		{
			DJPBNDKBKDG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGFFDOPINBC
	{
		get
		{
			return PMFOJDAEJLI;
		}
		set
		{
			PMFOJDAEJLI = value;
		}
	}

	[DebuggerNonUserCode]
	public string GHKKEBHDKIN
	{
		get
		{
			return NIJMCIDOGPF;
		}
		set
		{
			NIJMCIDOGPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int EIBEEDFFBAP
	{
		get
		{
			return HGLKEGDMLDJ;
		}
		set
		{
			HGLKEGDMLDJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PHFOMMINOOO
	{
		get
		{
			return HGMPBEGKDBD;
		}
		set
		{
			HGMPBEGKDBD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EMKMDJPGEMM
	{
		get
		{
			return KEPOOKBAJFP;
		}
		set
		{
			KEPOOKBAJFP = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OHLKJJKKMGN => MEOMOMLDLOP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LDEAEEHCANP => AONOKKFPGDF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HOHEFNPLCLH => FHNHJIAGHHC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string JNKJGPLPKNN => CBKAMNBKFLA;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint NDOJMNEIEEA => GODAONHBEOA;

	public uint KEGMNDBDHMH => MGFFDOPINBC;

	public string EDHHFIMBJMN => GHKKEBHDKIN;

	public int MIMPMOCHLBC => EIBEEDFFBAP;

	public int MFIMPNHHOPH => PHFOMMINOOO;

	public bool PPIJEEDEFHG => EMKMDJPGEMM;

	public MapField<uint, uint> EKOMNDDBNIL => OHLKJJKKMGN;

	public RepeatedField<uint> PMOJLLEDJOC => LDEAEEHCANP;

	public RepeatedField<uint> CHNGIMPJNKH => HOHEFNPLCLH;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CBKAMNBKFLA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (GODAONHBEOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GODAONHBEOA);
		}
		if (MGFFDOPINBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(MGFFDOPINBC);
		}
		if (GHKKEBHDKIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GHKKEBHDKIN);
		}
		if (EIBEEDFFBAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt32(EIBEEDFFBAP);
		}
		if (PHFOMMINOOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteInt32(PHFOMMINOOO);
		}
		if (EMKMDJPGEMM)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(EMKMDJPGEMM);
		}
		MEOMOMLDLOP.WriteTo(PIDKCNDGKEF, JCMLDCNKODG);
		AONOKKFPGDF.WriteTo(PIDKCNDGKEF, JDOALCJPBEP);
		FHNHJIAGHHC.WriteTo(PIDKCNDGKEF, MLOEBJBENAD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MJLNJIKDHOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.CBKAMNBKFLA.Length != 0)
			{
				CBKAMNBKFLA = FAGMGGJEEDO.CBKAMNBKFLA;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.GODAONHBEOA != 0)
			{
				GODAONHBEOA = FAGMGGJEEDO.GODAONHBEOA;
			}
			if (FAGMGGJEEDO.MGFFDOPINBC != 0)
			{
				MGFFDOPINBC = FAGMGGJEEDO.MGFFDOPINBC;
			}
			if (FAGMGGJEEDO.GHKKEBHDKIN.Length != 0)
			{
				GHKKEBHDKIN = FAGMGGJEEDO.GHKKEBHDKIN;
			}
			if (FAGMGGJEEDO.EIBEEDFFBAP != 0)
			{
				EIBEEDFFBAP = FAGMGGJEEDO.EIBEEDFFBAP;
			}
			if (FAGMGGJEEDO.PHFOMMINOOO != 0)
			{
				PHFOMMINOOO = FAGMGGJEEDO.PHFOMMINOOO;
			}
			if (FAGMGGJEEDO.EMKMDJPGEMM)
			{
				EMKMDJPGEMM = FAGMGGJEEDO.EMKMDJPGEMM;
			}
			MEOMOMLDLOP.Add(FAGMGGJEEDO.MEOMOMLDLOP);
			AONOKKFPGDF.Add(FAGMGGJEEDO.AONOKKFPGDF);
			FHNHJIAGHHC.Add(FAGMGGJEEDO.FHNHJIAGHHC);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MJLNJIKDHOI FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CBKAMNBKFLA != FAGMGGJEEDO.CBKAMNBKFLA)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (GODAONHBEOA != FAGMGGJEEDO.GODAONHBEOA)
		{
			return false;
		}
		if (MGFFDOPINBC != FAGMGGJEEDO.MGFFDOPINBC)
		{
			return false;
		}
		if (GHKKEBHDKIN != FAGMGGJEEDO.GHKKEBHDKIN)
		{
			return false;
		}
		if (EIBEEDFFBAP != FAGMGGJEEDO.EIBEEDFFBAP)
		{
			return false;
		}
		if (PHFOMMINOOO != FAGMGGJEEDO.PHFOMMINOOO)
		{
			return false;
		}
		if (EMKMDJPGEMM != FAGMGGJEEDO.EMKMDJPGEMM)
		{
			return false;
		}
		if (!OHLKJJKKMGN.Equals(FAGMGGJEEDO.OHLKJJKKMGN))
		{
			return false;
		}
		if (!AONOKKFPGDF.Equals(FAGMGGJEEDO.AONOKKFPGDF))
		{
			return false;
		}
		if (!FHNHJIAGHHC.Equals(FAGMGGJEEDO.FHNHJIAGHHC))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MJLNJIKDHOI Clone()
	{
		return new MJLNJIKDHOI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MJLNJIKDHOI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKAMNBKFLA);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (GODAONHBEOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GODAONHBEOA);
		}
		if (MGFFDOPINBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGFFDOPINBC);
		}
		if (GHKKEBHDKIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHKKEBHDKIN);
		}
		if (EIBEEDFFBAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EIBEEDFFBAP);
		}
		if (PHFOMMINOOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PHFOMMINOOO);
		}
		if (EMKMDJPGEMM)
		{
			num += 2;
		}
		num += MEOMOMLDLOP.CalculateSize(JCMLDCNKODG);
		num += AONOKKFPGDF.CalculateSize(JDOALCJPBEP);
		return num + FHNHJIAGHHC.CalculateSize(MLOEBJBENAD);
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				CBKAMNBKFLA = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GODAONHBEOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MGFFDOPINBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				GHKKEBHDKIN = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				EIBEEDFFBAP = NJLELAOLJLP.ReadInt32();
				break;
			case 88u:
				PHFOMMINOOO = NJLELAOLJLP.ReadInt32();
				break;
			case 96u:
				EMKMDJPGEMM = NJLELAOLJLP.ReadBool();
				break;
			case 106u:
				MEOMOMLDLOP.AddEntriesFrom(NJLELAOLJLP, JCMLDCNKODG);
				break;
			case 112u:
			case 114u:
				AONOKKFPGDF.AddEntriesFrom(NJLELAOLJLP, JDOALCJPBEP);
				break;
			case 120u:
			case 122u:
				FHNHJIAGHHC.AddEntriesFrom(NJLELAOLJLP, MLOEBJBENAD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public MJLNJIKDHOI(MJLNJIKDHOI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		LBMHDAOMMEB = FAGMGGJEEDO.LBMHDAOMMEB;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		DJPBNDKBKDG = FAGMGGJEEDO.DJPBNDKBKDG;
		PMFOJDAEJLI = FAGMGGJEEDO.PMFOJDAEJLI;
		NIJMCIDOGPF = FAGMGGJEEDO.NIJMCIDOGPF;
		HGLKEGDMLDJ = FAGMGGJEEDO.HGLKEGDMLDJ;
		HGMPBEGKDBD = FAGMGGJEEDO.HGMPBEGKDBD;
		KEPOOKBAJFP = FAGMGGJEEDO.KEPOOKBAJFP;
		MEOMOMLDLOP = FAGMGGJEEDO.MEOMOMLDLOP.Clone();
		AONOKKFPGDF = FAGMGGJEEDO.AONOKKFPGDF.Clone();
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (GODAONHBEOA != 0)
		{
			num ^= GODAONHBEOA.GetHashCode();
		}
		if (MGFFDOPINBC != 0)
		{
			num ^= MGFFDOPINBC.GetHashCode();
		}
		if (GHKKEBHDKIN.Length != 0)
		{
			num ^= GHKKEBHDKIN.GetHashCode();
		}
		if (EIBEEDFFBAP != 0)
		{
			num ^= EIBEEDFFBAP.GetHashCode();
		}
		if (PHFOMMINOOO != 0)
		{
			num ^= PHFOMMINOOO.GetHashCode();
		}
		if (EMKMDJPGEMM)
		{
			num ^= EMKMDJPGEMM.GetHashCode();
		}
		num ^= OHLKJJKKMGN.GetHashCode();
		num ^= AONOKKFPGDF.GetHashCode();
		return num ^ FHNHJIAGHHC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MJLNJIKDHOI()
	{
	}
}
