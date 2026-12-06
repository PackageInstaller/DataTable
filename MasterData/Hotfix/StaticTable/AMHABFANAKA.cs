using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMHABFANAKA : FNJFJGIKAEC, IMessage<AMHABFANAKA>, IMessage, IEquatable<AMHABFANAKA>, IDeepCloneable<AMHABFANAKA>
{
	private static readonly MessageParser<AMHABFANAKA> MMNJJHHIGGP = new MessageParser<AMHABFANAKA>(() => new AMHABFANAKA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GMIJBHMMJPH = 2;

	private string JCBGFDPAJJD = "";

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int FDELAJOIECE = 4;

	private uint BFPNPOCNICF;

	public const int NCINFPFKICI = 5;

	private uint JIOBJNKOKNA;

	public const int GGKFBHKANLA = 6;

	private uint ANIGEPFCIAD;

	public const int IIKELDLOOFM = 7;

	private static readonly FieldCodec<uint> NHAOMPPICKB = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> IHHBEMMENOH = new RepeatedField<uint>();

	public const int GKFAKAKPBAG = 8;

	private uint AOPMDFMMAPD;

	public const int PINAEHPCIHD = 9;

	private uint EHIHMNFINNG;

	public const int LBAOFBOFKIH = 10;

	private JHCFGJPMEPJ AFNEFFHBFDK;

	public const int DBDDMPDDNMM = 11;

	private static readonly MapField<uint, uint>.Codec GIHJMNBJAFG = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> OEHJBIAOCNK = new MapField<uint, uint>();

	public const int MMCDNJLAAGL = 12;

	private JPKBLHJDOAI NGJEEAGLOIG;

	public const int CPDONDGIBKH = 13;

	private static readonly FieldCodec<uint> CBFJFIOOEMA = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> ENPLLCPENOF = new RepeatedField<uint>();

	public const int DOEGHHMALIE = 14;

	private static readonly MapField<uint, uint>.Codec LFIIOAOADGO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 114u);

	private readonly MapField<uint, uint> KPFCHJAKOIB = new MapField<uint, uint>();

	public const int KBIAANKKLMJ = 15;

	private static readonly MapField<uint, uint>.Codec OGLMIGPFNMC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 122u);

	private readonly MapField<uint, uint> PJCCJFGDFNM = new MapField<uint, uint>();

	public const int AFOAGINNMCJ = 16;

	private static readonly MapField<uint, uint>.Codec NEFMALBBNBF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 130u);

	private readonly MapField<uint, uint> EJPJOGOBCBC = new MapField<uint, uint>();

	public const int AEJJFKKJLFO = 17;

	private static readonly MapField<uint, uint>.Codec LKJPJCHKNMP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 138u);

	private readonly MapField<uint, uint> KHPDCIJNPMK = new MapField<uint, uint>();

	public const int BPEDFFHMHCP = 18;

	private uint HIBHFHCIEID;

	public const int FOFJMAOKHJB = 19;

	private string CLJPODCMLBA = "";

	public const int GEKMCDOHOIH = 20;

	private string GECMHAOOKJP = "";

	public const int PDCKALFOFBB = 21;

	private string BKKMLHOEOIJ = "";

	public const int BFHBGIAAHHI = 22;

	private uint FCGCFMPCLKO;

	[DebuggerNonUserCode]
	public static MessageParser<AMHABFANAKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DifficultyChapterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = value;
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
	public RepeatedField<uint> IDHNKHMOEHN => IHHBEMMENOH;

	[DebuggerNonUserCode]
	public uint EMKNHDBOBFL
	{
		get
		{
			return AOPMDFMMAPD;
		}
		set
		{
			AOPMDFMMAPD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJJKANCGADC
	{
		get
		{
			return EHIHMNFINNG;
		}
		set
		{
			EHIHMNFINNG = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ GPDLLOHAGIE
	{
		get
		{
			return AFNEFFHBFDK;
		}
		set
		{
			AFNEFFHBFDK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OGHPILFIAFK => OEHJBIAOCNK;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JHEDICMCNEB
	{
		get
		{
			return NGJEEAGLOIG;
		}
		set
		{
			NGJEEAGLOIG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FMKJGOBEIFK => ENPLLCPENOF;

	[DebuggerNonUserCode]
	public MapField<uint, uint> HCEMJKLCMLF => KPFCHJAKOIB;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AOCHOGFPFPH => PJCCJFGDFNM;

	[DebuggerNonUserCode]
	public MapField<uint, uint> EBBAMMFEDOP => EJPJOGOBCBC;

	[DebuggerNonUserCode]
	public MapField<uint, uint> NIGIHFHGOOG => KHPDCIJNPMK;

	[DebuggerNonUserCode]
	public uint FKAHOJPNCNE
	{
		get
		{
			return HIBHFHCIEID;
		}
		set
		{
			HIBHFHCIEID = value;
		}
	}

	[DebuggerNonUserCode]
	public string GLOKPNDBLCH
	{
		get
		{
			return CLJPODCMLBA;
		}
		set
		{
			CLJPODCMLBA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MHBCLONAGEE
	{
		get
		{
			return GECMHAOOKJP;
		}
		set
		{
			GECMHAOOKJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AFMEPJCNMBN
	{
		get
		{
			return BKKMLHOEOIJ;
		}
		set
		{
			BKKMLHOEOIJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CONOJJJGDBJ
	{
		get
		{
			return FCGCFMPCLKO;
		}
		set
		{
			FCGCFMPCLKO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string INBEPFFJIJG => DLNMMODBIIJ;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint PGBOJOIBNEE => FFAHJOPCPBL;

	public uint OPADFCOKLIM => BMPKMJAHGJB;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public RepeatedField<uint> AKJFLNJEBCF => IDHNKHMOEHN;

	public uint LBLIKHCKFBE => EMKNHDBOBFL;

	public uint CHINLKKNLIF => EJJKANCGADC;

	public JHCFGJPMEPJ MHJMDENCIDI => GPDLLOHAGIE;

	public MapField<uint, uint> JBHGLJOEEDI => OGHPILFIAFK;

	public JPKBLHJDOAI PGDJCAMPOBP => JHEDICMCNEB;

	public RepeatedField<uint> INJMNEOMHJB => FMKJGOBEIFK;

	public MapField<uint, uint> CBOGILECBOI => HCEMJKLCMLF;

	public MapField<uint, uint> MBILBGKPBFC => AOCHOGFPFPH;

	public MapField<uint, uint> PABOGICINJO => EBBAMMFEDOP;

	public MapField<uint, uint> OMDHGEBCLDK => NIGIHFHGOOG;

	public uint BBFLKCKKNBP => FKAHOJPNCNE;

	public string CKAKCHJCBGF => GLOKPNDBLCH;

	public string GIMDECGEJFN => MHBCLONAGEE;

	public string IOPGMMMFOBC => AFMEPJCNMBN;

	public uint GANBILGAECK => CONOJJJGDBJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMHABFANAKA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DLNMMODBIIJ.Length != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (FFAHJOPCPBL != 0)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		if (BMPKMJAHGJB != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= IHHBEMMENOH.GetHashCode();
		if (EMKNHDBOBFL != 0)
		{
			num ^= EMKNHDBOBFL.GetHashCode();
		}
		if (EJJKANCGADC != 0)
		{
			num ^= EJJKANCGADC.GetHashCode();
		}
		if (AFNEFFHBFDK != null)
		{
			num ^= GPDLLOHAGIE.GetHashCode();
		}
		num ^= OGHPILFIAFK.GetHashCode();
		if (NGJEEAGLOIG != null)
		{
			num ^= JHEDICMCNEB.GetHashCode();
		}
		num ^= ENPLLCPENOF.GetHashCode();
		num ^= HCEMJKLCMLF.GetHashCode();
		num ^= AOCHOGFPFPH.GetHashCode();
		num ^= EBBAMMFEDOP.GetHashCode();
		num ^= NIGIHFHGOOG.GetHashCode();
		if (FKAHOJPNCNE != 0)
		{
			num ^= FKAHOJPNCNE.GetHashCode();
		}
		if (GLOKPNDBLCH.Length != 0)
		{
			num ^= GLOKPNDBLCH.GetHashCode();
		}
		if (MHBCLONAGEE.Length != 0)
		{
			num ^= MHBCLONAGEE.GetHashCode();
		}
		if (AFMEPJCNMBN.Length != 0)
		{
			num ^= AFMEPJCNMBN.GetHashCode();
		}
		if (CONOJJJGDBJ != 0)
		{
			num ^= CONOJJJGDBJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public AMHABFANAKA Clone()
	{
		return new AMHABFANAKA(this);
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
				DLNMMODBIIJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 32u:
				FFAHJOPCPBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				IHHBEMMENOH.AddEntriesFrom(NJLELAOLJLP, NHAOMPPICKB);
				break;
			case 64u:
				EMKNHDBOBFL = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EJJKANCGADC = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (AFNEFFHBFDK == null)
				{
					AFNEFFHBFDK = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(AFNEFFHBFDK);
				break;
			case 90u:
				OEHJBIAOCNK.AddEntriesFrom(NJLELAOLJLP, GIHJMNBJAFG);
				break;
			case 98u:
				if (NGJEEAGLOIG == null)
				{
					NGJEEAGLOIG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NGJEEAGLOIG);
				break;
			case 104u:
			case 106u:
				ENPLLCPENOF.AddEntriesFrom(NJLELAOLJLP, CBFJFIOOEMA);
				break;
			case 114u:
				KPFCHJAKOIB.AddEntriesFrom(NJLELAOLJLP, LFIIOAOADGO);
				break;
			case 122u:
				PJCCJFGDFNM.AddEntriesFrom(NJLELAOLJLP, OGLMIGPFNMC);
				break;
			case 130u:
				EJPJOGOBCBC.AddEntriesFrom(NJLELAOLJLP, NEFMALBBNBF);
				break;
			case 138u:
				KHPDCIJNPMK.AddEntriesFrom(NJLELAOLJLP, LKJPJCHKNMP);
				break;
			case 144u:
				FKAHOJPNCNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 154u:
				GLOKPNDBLCH = NJLELAOLJLP.ReadString();
				break;
			case 162u:
				MHBCLONAGEE = NJLELAOLJLP.ReadString();
				break;
			case 170u:
				AFMEPJCNMBN = NJLELAOLJLP.ReadString();
				break;
			case 176u:
				CONOJJJGDBJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AMHABFANAKA()
	{
	}

	[DebuggerNonUserCode]
	public AMHABFANAKA(AMHABFANAKA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		BFPNPOCNICF = FAGMGGJEEDO.BFPNPOCNICF;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH.Clone();
		AOPMDFMMAPD = FAGMGGJEEDO.AOPMDFMMAPD;
		EHIHMNFINNG = FAGMGGJEEDO.EHIHMNFINNG;
		GPDLLOHAGIE = ((FAGMGGJEEDO.AFNEFFHBFDK != null) ? FAGMGGJEEDO.GPDLLOHAGIE.Clone() : null);
		OEHJBIAOCNK = FAGMGGJEEDO.OEHJBIAOCNK.Clone();
		JHEDICMCNEB = ((FAGMGGJEEDO.NGJEEAGLOIG != null) ? FAGMGGJEEDO.JHEDICMCNEB.Clone() : null);
		ENPLLCPENOF = FAGMGGJEEDO.ENPLLCPENOF.Clone();
		KPFCHJAKOIB = FAGMGGJEEDO.KPFCHJAKOIB.Clone();
		PJCCJFGDFNM = FAGMGGJEEDO.PJCCJFGDFNM.Clone();
		EJPJOGOBCBC = FAGMGGJEEDO.EJPJOGOBCBC.Clone();
		KHPDCIJNPMK = FAGMGGJEEDO.KHPDCIJNPMK.Clone();
		HIBHFHCIEID = FAGMGGJEEDO.HIBHFHCIEID;
		CLJPODCMLBA = FAGMGGJEEDO.CLJPODCMLBA;
		GECMHAOOKJP = FAGMGGJEEDO.GECMHAOOKJP;
		BKKMLHOEOIJ = FAGMGGJEEDO.BKKMLHOEOIJ;
		FCGCFMPCLKO = FAGMGGJEEDO.FCGCFMPCLKO;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DLNMMODBIIJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DLNMMODBIIJ);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (FFAHJOPCPBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFAHJOPCPBL);
		}
		if (BMPKMJAHGJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMPKMJAHGJB);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += IHHBEMMENOH.CalculateSize(NHAOMPPICKB);
		if (EMKNHDBOBFL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMKNHDBOBFL);
		}
		if (EJJKANCGADC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJJKANCGADC);
		}
		if (AFNEFFHBFDK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GPDLLOHAGIE);
		}
		num += OEHJBIAOCNK.CalculateSize(GIHJMNBJAFG);
		if (NGJEEAGLOIG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JHEDICMCNEB);
		}
		num += ENPLLCPENOF.CalculateSize(CBFJFIOOEMA);
		num += KPFCHJAKOIB.CalculateSize(LFIIOAOADGO);
		num += PJCCJFGDFNM.CalculateSize(OGLMIGPFNMC);
		num += EJPJOGOBCBC.CalculateSize(NEFMALBBNBF);
		num += KHPDCIJNPMK.CalculateSize(LKJPJCHKNMP);
		if (FKAHOJPNCNE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FKAHOJPNCNE);
		}
		if (GLOKPNDBLCH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GLOKPNDBLCH);
		}
		if (MHBCLONAGEE.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MHBCLONAGEE);
		}
		if (AFMEPJCNMBN.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AFMEPJCNMBN);
		}
		if (CONOJJJGDBJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CONOJJJGDBJ);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(AMHABFANAKA FAGMGGJEEDO)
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
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (FFAHJOPCPBL != FAGMGGJEEDO.FFAHJOPCPBL)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!IHHBEMMENOH.Equals(FAGMGGJEEDO.IHHBEMMENOH))
		{
			return false;
		}
		if (EMKNHDBOBFL != FAGMGGJEEDO.EMKNHDBOBFL)
		{
			return false;
		}
		if (EJJKANCGADC != FAGMGGJEEDO.EJJKANCGADC)
		{
			return false;
		}
		if (!object.Equals(GPDLLOHAGIE, FAGMGGJEEDO.GPDLLOHAGIE))
		{
			return false;
		}
		if (!OGHPILFIAFK.Equals(FAGMGGJEEDO.OGHPILFIAFK))
		{
			return false;
		}
		if (!object.Equals(JHEDICMCNEB, FAGMGGJEEDO.JHEDICMCNEB))
		{
			return false;
		}
		if (!ENPLLCPENOF.Equals(FAGMGGJEEDO.ENPLLCPENOF))
		{
			return false;
		}
		if (!HCEMJKLCMLF.Equals(FAGMGGJEEDO.HCEMJKLCMLF))
		{
			return false;
		}
		if (!AOCHOGFPFPH.Equals(FAGMGGJEEDO.AOCHOGFPFPH))
		{
			return false;
		}
		if (!EBBAMMFEDOP.Equals(FAGMGGJEEDO.EBBAMMFEDOP))
		{
			return false;
		}
		if (!NIGIHFHGOOG.Equals(FAGMGGJEEDO.NIGIHFHGOOG))
		{
			return false;
		}
		if (FKAHOJPNCNE != FAGMGGJEEDO.FKAHOJPNCNE)
		{
			return false;
		}
		if (GLOKPNDBLCH != FAGMGGJEEDO.GLOKPNDBLCH)
		{
			return false;
		}
		if (MHBCLONAGEE != FAGMGGJEEDO.MHBCLONAGEE)
		{
			return false;
		}
		if (AFMEPJCNMBN != FAGMGGJEEDO.AFMEPJCNMBN)
		{
			return false;
		}
		if (CONOJJJGDBJ != FAGMGGJEEDO.CONOJJJGDBJ)
		{
			return false;
		}
		return true;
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
		if (DLNMMODBIIJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(DLNMMODBIIJ);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (FFAHJOPCPBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FFAHJOPCPBL);
		}
		if (BMPKMJAHGJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BMPKMJAHGJB);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		IHHBEMMENOH.WriteTo(PIDKCNDGKEF, NHAOMPPICKB);
		if (EMKNHDBOBFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EMKNHDBOBFL);
		}
		if (EJJKANCGADC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EJJKANCGADC);
		}
		if (AFNEFFHBFDK != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(GPDLLOHAGIE);
		}
		OEHJBIAOCNK.WriteTo(PIDKCNDGKEF, GIHJMNBJAFG);
		if (NGJEEAGLOIG != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(JHEDICMCNEB);
		}
		ENPLLCPENOF.WriteTo(PIDKCNDGKEF, CBFJFIOOEMA);
		KPFCHJAKOIB.WriteTo(PIDKCNDGKEF, LFIIOAOADGO);
		PJCCJFGDFNM.WriteTo(PIDKCNDGKEF, OGLMIGPFNMC);
		EJPJOGOBCBC.WriteTo(PIDKCNDGKEF, NEFMALBBNBF);
		KHPDCIJNPMK.WriteTo(PIDKCNDGKEF, LKJPJCHKNMP);
		if (FKAHOJPNCNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(FKAHOJPNCNE);
		}
		if (GLOKPNDBLCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(154, 1);
			PIDKCNDGKEF.WriteString(GLOKPNDBLCH);
		}
		if (MHBCLONAGEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(MHBCLONAGEE);
		}
		if (AFMEPJCNMBN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(AFMEPJCNMBN);
		}
		if (CONOJJJGDBJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteUInt32(CONOJJJGDBJ);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMHABFANAKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DLNMMODBIIJ.Length != 0)
		{
			DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.FFAHJOPCPBL != 0)
		{
			FFAHJOPCPBL = FAGMGGJEEDO.FFAHJOPCPBL;
		}
		if (FAGMGGJEEDO.BMPKMJAHGJB != 0)
		{
			BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		IHHBEMMENOH.Add(FAGMGGJEEDO.IHHBEMMENOH);
		if (FAGMGGJEEDO.EMKNHDBOBFL != 0)
		{
			EMKNHDBOBFL = FAGMGGJEEDO.EMKNHDBOBFL;
		}
		if (FAGMGGJEEDO.EJJKANCGADC != 0)
		{
			EJJKANCGADC = FAGMGGJEEDO.EJJKANCGADC;
		}
		if (FAGMGGJEEDO.AFNEFFHBFDK != null)
		{
			if (AFNEFFHBFDK == null)
			{
				AFNEFFHBFDK = new JHCFGJPMEPJ();
			}
			GPDLLOHAGIE.MergeFrom(FAGMGGJEEDO.GPDLLOHAGIE);
		}
		OEHJBIAOCNK.Add(FAGMGGJEEDO.OEHJBIAOCNK);
		if (FAGMGGJEEDO.NGJEEAGLOIG != null)
		{
			if (NGJEEAGLOIG == null)
			{
				NGJEEAGLOIG = new JPKBLHJDOAI();
			}
			JHEDICMCNEB.MergeFrom(FAGMGGJEEDO.JHEDICMCNEB);
		}
		ENPLLCPENOF.Add(FAGMGGJEEDO.ENPLLCPENOF);
		KPFCHJAKOIB.Add(FAGMGGJEEDO.KPFCHJAKOIB);
		PJCCJFGDFNM.Add(FAGMGGJEEDO.PJCCJFGDFNM);
		EJPJOGOBCBC.Add(FAGMGGJEEDO.EJPJOGOBCBC);
		KHPDCIJNPMK.Add(FAGMGGJEEDO.KHPDCIJNPMK);
		if (FAGMGGJEEDO.FKAHOJPNCNE != 0)
		{
			FKAHOJPNCNE = FAGMGGJEEDO.FKAHOJPNCNE;
		}
		if (FAGMGGJEEDO.GLOKPNDBLCH.Length != 0)
		{
			GLOKPNDBLCH = FAGMGGJEEDO.GLOKPNDBLCH;
		}
		if (FAGMGGJEEDO.MHBCLONAGEE.Length != 0)
		{
			MHBCLONAGEE = FAGMGGJEEDO.MHBCLONAGEE;
		}
		if (FAGMGGJEEDO.AFMEPJCNMBN.Length != 0)
		{
			AFMEPJCNMBN = FAGMGGJEEDO.AFMEPJCNMBN;
		}
		if (FAGMGGJEEDO.CONOJJJGDBJ != 0)
		{
			CONOJJJGDBJ = FAGMGGJEEDO.CONOJJJGDBJ;
		}
	}
}
