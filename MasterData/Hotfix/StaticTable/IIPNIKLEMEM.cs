using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IIPNIKLEMEM : FNJFJGIKAEC, IMessage<IIPNIKLEMEM>, IMessage, IEquatable<IIPNIKLEMEM>, IDeepCloneable<IIPNIKLEMEM>
{
	private static readonly MessageParser<IIPNIKLEMEM> MMNJJHHIGGP = new MessageParser<IIPNIKLEMEM>(() => new IIPNIKLEMEM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int COFKAKMLFGO = 2;

	private uint PBJMDGGFMAC;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int OBIJNEEFBCA = 5;

	private uint JOOMKMPGJND;

	public const int EPGNGPNLICG = 6;

	private uint KAHEDEPMEAF;

	public const int GMFLNGODDIG = 7;

	private uint FFDOIIONJGM;

	public const int FEOFEBBCHEH = 8;

	private static readonly FieldCodec<uint> CCKAOJOEBLI = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> HBOPBKMNLJF = new RepeatedField<uint>();

	public const int KODBACAHHNN = 9;

	private string MMELBPOPIKE = "";

	public const int BKGPHNAPFMN = 10;

	private uint KDAJCEADNDE;

	public const int LGGHMEGCALN = 11;

	private static readonly FieldCodec<uint> CJMCFKJHAAE = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> MJLALMLBKDN = new RepeatedField<uint>();

	public const int AMJKAABCDEE = 12;

	private uint JFMKKONBMDH;

	public const int KHLLKGABKOE = 13;

	private uint DCAHDIFBIOI;

	[DebuggerNonUserCode]
	public static MessageParser<IIPNIKLEMEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MissionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PPKCPCNMHNA
	{
		get
		{
			return PBJMDGGFMAC;
		}
		set
		{
			PBJMDGGFMAC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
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
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JIPNOOOEAKC
	{
		get
		{
			return KAHEDEPMEAF;
		}
		set
		{
			KAHEDEPMEAF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KDKJGGCCMGL
	{
		get
		{
			return FFDOIIONJGM;
		}
		set
		{
			FFDOIIONJGM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GPCLGILBBBI => HBOPBKMNLJF;

	[DebuggerNonUserCode]
	public string HKNPMDEDDLE
	{
		get
		{
			return MMELBPOPIKE;
		}
		set
		{
			MMELBPOPIKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GPJFGHNPILB
	{
		get
		{
			return KDAJCEADNDE;
		}
		set
		{
			KDAJCEADNDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OBABGIKACIM => MJLALMLBKDN;

	[DebuggerNonUserCode]
	public uint PDBIHBFPIJF
	{
		get
		{
			return JFMKKONBMDH;
		}
		set
		{
			JFMKKONBMDH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLFJFHKMJDB
	{
		get
		{
			return DCAHDIFBIOI;
		}
		set
		{
			DCAHDIFBIOI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JLBPPCKLMMJ => PPKCPCNMHNA;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public uint BMMNGPHLPLM => JIPNOOOEAKC;

	public uint FAGBIDBAJKD => KDKJGGCCMGL;

	public RepeatedField<uint> PNBHJNPDBFH => GPCLGILBBBI;

	public string HFNENAHFCDM => HKNPMDEDDLE;

	public uint INEFIDJFIOM => GPJFGHNPILB;

	public RepeatedField<uint> DPDJMCJOHHP => OBABGIKACIM;

	public uint MNOMOLEFKEH => PDBIHBFPIJF;

	public uint HEBFFNLBPHH => NLFJFHKMJDB;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PPKCPCNMHNA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPKCPCNMHNA);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		if (JIPNOOOEAKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPNOOOEAKC);
		}
		if (KDKJGGCCMGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDKJGGCCMGL);
		}
		num += HBOPBKMNLJF.CalculateSize(CCKAOJOEBLI);
		if (HKNPMDEDDLE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HKNPMDEDDLE);
		}
		if (GPJFGHNPILB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPJFGHNPILB);
		}
		num += MJLALMLBKDN.CalculateSize(CJMCFKJHAAE);
		if (PDBIHBFPIJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PDBIHBFPIJF);
		}
		if (NLFJFHKMJDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLFJFHKMJDB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IIPNIKLEMEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PPKCPCNMHNA != 0)
		{
			PPKCPCNMHNA = FAGMGGJEEDO.PPKCPCNMHNA;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.JIPNOOOEAKC != 0)
		{
			JIPNOOOEAKC = FAGMGGJEEDO.JIPNOOOEAKC;
		}
		if (FAGMGGJEEDO.KDKJGGCCMGL != 0)
		{
			KDKJGGCCMGL = FAGMGGJEEDO.KDKJGGCCMGL;
		}
		HBOPBKMNLJF.Add(FAGMGGJEEDO.HBOPBKMNLJF);
		if (FAGMGGJEEDO.HKNPMDEDDLE.Length != 0)
		{
			HKNPMDEDDLE = FAGMGGJEEDO.HKNPMDEDDLE;
		}
		if (FAGMGGJEEDO.GPJFGHNPILB != 0)
		{
			GPJFGHNPILB = FAGMGGJEEDO.GPJFGHNPILB;
		}
		MJLALMLBKDN.Add(FAGMGGJEEDO.MJLALMLBKDN);
		if (FAGMGGJEEDO.PDBIHBFPIJF != 0)
		{
			PDBIHBFPIJF = FAGMGGJEEDO.PDBIHBFPIJF;
		}
		if (FAGMGGJEEDO.NLFJFHKMJDB != 0)
		{
			NLFJFHKMJDB = FAGMGGJEEDO.NLFJFHKMJDB;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IIPNIKLEMEM FAGMGGJEEDO)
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
		if (PPKCPCNMHNA != FAGMGGJEEDO.PPKCPCNMHNA)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (JIPNOOOEAKC != FAGMGGJEEDO.JIPNOOOEAKC)
		{
			return false;
		}
		if (KDKJGGCCMGL != FAGMGGJEEDO.KDKJGGCCMGL)
		{
			return false;
		}
		if (!HBOPBKMNLJF.Equals(FAGMGGJEEDO.HBOPBKMNLJF))
		{
			return false;
		}
		if (HKNPMDEDDLE != FAGMGGJEEDO.HKNPMDEDDLE)
		{
			return false;
		}
		if (GPJFGHNPILB != FAGMGGJEEDO.GPJFGHNPILB)
		{
			return false;
		}
		if (!MJLALMLBKDN.Equals(FAGMGGJEEDO.MJLALMLBKDN))
		{
			return false;
		}
		if (PDBIHBFPIJF != FAGMGGJEEDO.PDBIHBFPIJF)
		{
			return false;
		}
		if (NLFJFHKMJDB != FAGMGGJEEDO.NLFJFHKMJDB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IIPNIKLEMEM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PPKCPCNMHNA != 0)
		{
			num ^= PPKCPCNMHNA.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (JIPNOOOEAKC != 0)
		{
			num ^= JIPNOOOEAKC.GetHashCode();
		}
		if (KDKJGGCCMGL != 0)
		{
			num ^= KDKJGGCCMGL.GetHashCode();
		}
		num ^= HBOPBKMNLJF.GetHashCode();
		if (HKNPMDEDDLE.Length != 0)
		{
			num ^= HKNPMDEDDLE.GetHashCode();
		}
		if (GPJFGHNPILB != 0)
		{
			num ^= GPJFGHNPILB.GetHashCode();
		}
		num ^= MJLALMLBKDN.GetHashCode();
		if (PDBIHBFPIJF != 0)
		{
			num ^= PDBIHBFPIJF.GetHashCode();
		}
		if (NLFJFHKMJDB != 0)
		{
			num ^= NLFJFHKMJDB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IIPNIKLEMEM);
	}

	[DebuggerNonUserCode]
	public IIPNIKLEMEM Clone()
	{
		return new IIPNIKLEMEM(this);
	}

	[DebuggerNonUserCode]
	public IIPNIKLEMEM(IIPNIKLEMEM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PBJMDGGFMAC = FAGMGGJEEDO.PBJMDGGFMAC;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		KAHEDEPMEAF = FAGMGGJEEDO.KAHEDEPMEAF;
		FFDOIIONJGM = FAGMGGJEEDO.FFDOIIONJGM;
		HBOPBKMNLJF = FAGMGGJEEDO.HBOPBKMNLJF.Clone();
		MMELBPOPIKE = FAGMGGJEEDO.MMELBPOPIKE;
		KDAJCEADNDE = FAGMGGJEEDO.KDAJCEADNDE;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN.Clone();
		JFMKKONBMDH = FAGMGGJEEDO.JFMKKONBMDH;
		DCAHDIFBIOI = FAGMGGJEEDO.DCAHDIFBIOI;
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
				PPKCPCNMHNA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JIPNOOOEAKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KDKJGGCCMGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				HBOPBKMNLJF.AddEntriesFrom(NJLELAOLJLP, CCKAOJOEBLI);
				break;
			case 74u:
				HKNPMDEDDLE = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				GPJFGHNPILB = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
			case 90u:
				MJLALMLBKDN.AddEntriesFrom(NJLELAOLJLP, CJMCFKJHAAE);
				break;
			case 96u:
				PDBIHBFPIJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				NLFJFHKMJDB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PPKCPCNMHNA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PPKCPCNMHNA);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		if (JIPNOOOEAKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JIPNOOOEAKC);
		}
		if (KDKJGGCCMGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KDKJGGCCMGL);
		}
		HBOPBKMNLJF.WriteTo(PIDKCNDGKEF, CCKAOJOEBLI);
		if (HKNPMDEDDLE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(HKNPMDEDDLE);
		}
		if (GPJFGHNPILB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(GPJFGHNPILB);
		}
		MJLALMLBKDN.WriteTo(PIDKCNDGKEF, CJMCFKJHAAE);
		if (PDBIHBFPIJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(PDBIHBFPIJF);
		}
		if (NLFJFHKMJDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(NLFJFHKMJDB);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
