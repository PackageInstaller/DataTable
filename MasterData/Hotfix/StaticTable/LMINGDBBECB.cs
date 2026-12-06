using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMINGDBBECB : FNJFJGIKAEC, IMessage<LMINGDBBECB>, IMessage, IEquatable<LMINGDBBECB>, IDeepCloneable<LMINGDBBECB>
{
	private static readonly MessageParser<LMINGDBBECB> MMNJJHHIGGP = new MessageParser<LMINGDBBECB>(() => new LMINGDBBECB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int LPDMKABEHLJ = 3;

	private uint PPEKMLDDNND;

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int NOMLOFEHAPB = 5;

	private uint FHNHJIAGHHC;

	public const int PHEAKBMKAII = 6;

	private uint HNNNJHBEOPO;

	public const int CJPJNAOJDDD = 7;

	private static readonly FieldCodec<uint> GDPIEHCOMND = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> AIOLGDLMFCI = new RepeatedField<uint>();

	public const int FAJCPONILCO = 8;

	private uint AGIOGBBMIPL;

	public const int GMCLNDIHPGH = 9;

	private static readonly FieldCodec<uint> FFOKNLDAPEH = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> OAJBLHOBPJI = new RepeatedField<uint>();

	public const int ILGNCEKLDCI = 10;

	private uint JNLKMFNAODC;

	public const int PJMNNNMAEAP = 11;

	private static readonly MapField<uint, uint>.Codec ANIILPEGCFP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> NENMLKLCFHF = new MapField<uint, uint>();

	public const int BLPCLJOMIFF = 12;

	private uint GOANGODKIFA;

	public const int PJBPJMPBJGL = 13;

	private bool JJPCBHMMJEJ;

	[DebuggerNonUserCode]
	public static MessageParser<LMINGDBBECB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSettlementDisplayReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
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
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HOHEFNPLCLH
	{
		get
		{
			return FHNHJIAGHHC;
		}
		set
		{
			FHNHJIAGHHC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AJBKNKILCPL
	{
		get
		{
			return HNNNJHBEOPO;
		}
		set
		{
			HNNNJHBEOPO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JGFJALEAGJM => AIOLGDLMFCI;

	[DebuggerNonUserCode]
	public uint CMNLKANEFNO
	{
		get
		{
			return AGIOGBBMIPL;
		}
		set
		{
			AGIOGBBMIPL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BLKIFJEDFLL => OAJBLHOBPJI;

	[DebuggerNonUserCode]
	public uint LCGJGHODNLB
	{
		get
		{
			return JNLKMFNAODC;
		}
		set
		{
			JNLKMFNAODC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ICJONJNACNG => NENMLKLCFHF;

	[DebuggerNonUserCode]
	public uint JODMODJEBCG
	{
		get
		{
			return GOANGODKIFA;
		}
		set
		{
			GOANGODKIFA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool HPDKHEDKEFP
	{
		get
		{
			return JJPCBHMMJEJ;
		}
		set
		{
			JJPCBHMMJEJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint CHNGIMPJNKH => HOHEFNPLCLH;

	public uint DBPAPJMNOAH => AJBKNKILCPL;

	public RepeatedField<uint> PHBCGJMFMLO => JGFJALEAGJM;

	public uint IDHCNIDDDNG => CMNLKANEFNO;

	public RepeatedField<uint> JPLPDKCLJNK => BLKIFJEDFLL;

	public uint NFNNCOGKONI => LCGJGHODNLB;

	public MapField<uint, uint> FJNNILBEKFJ => ICJONJNACNG;

	public uint EJEAFLAIJLG => JODMODJEBCG;

	public bool BELBFACBIAH => HPDKHEDKEFP;

	[DebuggerNonUserCode]
	public bool Equals(LMINGDBBECB FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
		{
			return false;
		}
		if (AJBKNKILCPL != FAGMGGJEEDO.AJBKNKILCPL)
		{
			return false;
		}
		if (!AIOLGDLMFCI.Equals(FAGMGGJEEDO.AIOLGDLMFCI))
		{
			return false;
		}
		if (CMNLKANEFNO != FAGMGGJEEDO.CMNLKANEFNO)
		{
			return false;
		}
		if (!OAJBLHOBPJI.Equals(FAGMGGJEEDO.OAJBLHOBPJI))
		{
			return false;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		if (!ICJONJNACNG.Equals(FAGMGGJEEDO.ICJONJNACNG))
		{
			return false;
		}
		if (JODMODJEBCG != FAGMGGJEEDO.JODMODJEBCG)
		{
			return false;
		}
		if (HPDKHEDKEFP != FAGMGGJEEDO.HPDKHEDKEFP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (HOHEFNPLCLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
		}
		if (AJBKNKILCPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AJBKNKILCPL);
		}
		AIOLGDLMFCI.WriteTo(PIDKCNDGKEF, GDPIEHCOMND);
		if (CMNLKANEFNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CMNLKANEFNO);
		}
		OAJBLHOBPJI.WriteTo(PIDKCNDGKEF, FFOKNLDAPEH);
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
		}
		NENMLKLCFHF.WriteTo(PIDKCNDGKEF, ANIILPEGCFP);
		if (JODMODJEBCG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(JODMODJEBCG);
		}
		if (HPDKHEDKEFP)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(HPDKHEDKEFP);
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
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (HOHEFNPLCLH != 0)
		{
			num ^= HOHEFNPLCLH.GetHashCode();
		}
		if (AJBKNKILCPL != 0)
		{
			num ^= AJBKNKILCPL.GetHashCode();
		}
		num ^= AIOLGDLMFCI.GetHashCode();
		if (CMNLKANEFNO != 0)
		{
			num ^= CMNLKANEFNO.GetHashCode();
		}
		num ^= OAJBLHOBPJI.GetHashCode();
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		num ^= ICJONJNACNG.GetHashCode();
		if (JODMODJEBCG != 0)
		{
			num ^= JODMODJEBCG.GetHashCode();
		}
		if (HPDKHEDKEFP)
		{
			num ^= HPDKHEDKEFP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (HOHEFNPLCLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
		}
		if (AJBKNKILCPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AJBKNKILCPL);
		}
		num += AIOLGDLMFCI.CalculateSize(GDPIEHCOMND);
		if (CMNLKANEFNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMNLKANEFNO);
		}
		num += OAJBLHOBPJI.CalculateSize(FFOKNLDAPEH);
		if (LCGJGHODNLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		num += NENMLKLCFHF.CalculateSize(ANIILPEGCFP);
		if (JODMODJEBCG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JODMODJEBCG);
		}
		if (HPDKHEDKEFP)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMINGDBBECB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
			{
				HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
			}
			if (FAGMGGJEEDO.AJBKNKILCPL != 0)
			{
				AJBKNKILCPL = FAGMGGJEEDO.AJBKNKILCPL;
			}
			AIOLGDLMFCI.Add(FAGMGGJEEDO.AIOLGDLMFCI);
			if (FAGMGGJEEDO.CMNLKANEFNO != 0)
			{
				CMNLKANEFNO = FAGMGGJEEDO.CMNLKANEFNO;
			}
			OAJBLHOBPJI.Add(FAGMGGJEEDO.OAJBLHOBPJI);
			if (FAGMGGJEEDO.LCGJGHODNLB != 0)
			{
				LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
			}
			NENMLKLCFHF.Add(FAGMGGJEEDO.NENMLKLCFHF);
			if (FAGMGGJEEDO.JODMODJEBCG != 0)
			{
				JODMODJEBCG = FAGMGGJEEDO.JODMODJEBCG;
			}
			if (FAGMGGJEEDO.HPDKHEDKEFP)
			{
				HPDKHEDKEFP = FAGMGGJEEDO.HPDKHEDKEFP;
			}
		}
	}

	[DebuggerNonUserCode]
	public LMINGDBBECB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMINGDBBECB);
	}

	[DebuggerNonUserCode]
	public LMINGDBBECB(LMINGDBBECB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
		HNNNJHBEOPO = FAGMGGJEEDO.HNNNJHBEOPO;
		AIOLGDLMFCI = FAGMGGJEEDO.AIOLGDLMFCI.Clone();
		AGIOGBBMIPL = FAGMGGJEEDO.AGIOGBBMIPL;
		OAJBLHOBPJI = FAGMGGJEEDO.OAJBLHOBPJI.Clone();
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
		NENMLKLCFHF = FAGMGGJEEDO.NENMLKLCFHF.Clone();
		GOANGODKIFA = FAGMGGJEEDO.GOANGODKIFA;
		JJPCBHMMJEJ = FAGMGGJEEDO.JJPCBHMMJEJ;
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AJBKNKILCPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				AIOLGDLMFCI.AddEntriesFrom(NJLELAOLJLP, GDPIEHCOMND);
				break;
			case 64u:
				CMNLKANEFNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				OAJBLHOBPJI.AddEntriesFrom(NJLELAOLJLP, FFOKNLDAPEH);
				break;
			case 80u:
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				NENMLKLCFHF.AddEntriesFrom(NJLELAOLJLP, ANIILPEGCFP);
				break;
			case 96u:
				JODMODJEBCG = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				HPDKHEDKEFP = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LMINGDBBECB Clone()
	{
		return new LMINGDBBECB(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
