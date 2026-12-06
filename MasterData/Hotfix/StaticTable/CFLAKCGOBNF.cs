using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CFLAKCGOBNF : FNJFJGIKAEC, IMessage<CFLAKCGOBNF>, IMessage, IEquatable<CFLAKCGOBNF>, IDeepCloneable<CFLAKCGOBNF>
{
	private static readonly MessageParser<CFLAKCGOBNF> MMNJJHHIGGP = new MessageParser<CFLAKCGOBNF>(() => new CFLAKCGOBNF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int MPHGNDOJGJL = 4;

	private string AAMBBAAKFPD = "";

	public const int AOEJFCLPCMN = 5;

	private uint DLNOLOJPOCC;

	public const int LONHGKOIJAF = 6;

	private uint LBEPENDPEEC;

	public const int OAGMJJIGLHF = 7;

	private uint EMPOALIKOMG;

	public const int MHMKHLLBLAG = 8;

	private uint BBFMEGMPIEK;

	public const int KLKKDEJDHJN = 9;

	private uint PENPNMBMIPM;

	public const int DMNLHNDMPEE = 10;

	private string OBEHFIEPMOH = "";

	public const int OIJNMOOPNAN = 11;

	private static readonly FieldCodec<uint> HBNDPNEKDON = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> PDGGPCFCOME = new RepeatedField<uint>();

	public const int LEADGHHPNNC = 12;

	private uint FHDEBEGDPHN;

	public const int HKKDANKNMPB = 13;

	private static readonly FieldCodec<uint> NMNNFHPFFPF = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> EIKAILEMIFK = new RepeatedField<uint>();

	public const int NGLGJFMJDOM = 14;

	private static readonly FieldCodec<uint> MIHDBFEKFIB = FieldCodec.ForUInt32(114u);

	private readonly RepeatedField<uint> OKAJBAPNPHH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CFLAKCGOBNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSkillConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public string OMGONBCDMMF
	{
		get
		{
			return AAMBBAAKFPD;
		}
		set
		{
			AAMBBAAKFPD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MAAGJJPCFPA
	{
		get
		{
			return DLNOLOJPOCC;
		}
		set
		{
			DLNOLOJPOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PAPHLBBFPLC
	{
		get
		{
			return LBEPENDPEEC;
		}
		set
		{
			LBEPENDPEEC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFMEINEPBBE
	{
		get
		{
			return PENPNMBMIPM;
		}
		set
		{
			PENPNMBMIPM = value;
		}
	}

	[DebuggerNonUserCode]
	public string GCMPOAKJKEI
	{
		get
		{
			return OBEHFIEPMOH;
		}
		set
		{
			OBEHFIEPMOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GHBFNNNIIAO => PDGGPCFCOME;

	[DebuggerNonUserCode]
	public uint FGJEJFGGFHH
	{
		get
		{
			return FHDEBEGDPHN;
		}
		set
		{
			FHDEBEGDPHN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> LIAMCLKGCGJ => EIKAILEMIFK;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FPFDNCINCAC => OKAJBAPNPHH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string LDAEJGIFEKO => OMGONBCDMMF;

	public uint HDPFGMBBLBP => MAAGJJPCFPA;

	public uint FFPNENFMAIB => PAPHLBBFPLC;

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public uint IEELGIJIDAL => KKGEHCPMFDC;

	public uint FJGNLLKNIHD => HFMEINEPBBE;

	public string AKBCMAECIMG => GCMPOAKJKEI;

	public RepeatedField<uint> KOEGFMJFHOB => GHBFNNNIIAO;

	public uint CJAFLFKACJK => FGJEJFGGFHH;

	public RepeatedField<uint> EOCFHPJIDGE => LIAMCLKGCGJ;

	public RepeatedField<uint> CGLONGMADII => FPFDNCINCAC;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (OMGONBCDMMF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OMGONBCDMMF);
		}
		if (MAAGJJPCFPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MAAGJJPCFPA);
		}
		if (PAPHLBBFPLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PAPHLBBFPLC);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (KKGEHCPMFDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KKGEHCPMFDC);
		}
		if (HFMEINEPBBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(GCMPOAKJKEI);
		}
		PDGGPCFCOME.WriteTo(PIDKCNDGKEF, HBNDPNEKDON);
		if (FGJEJFGGFHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(FGJEJFGGFHH);
		}
		EIKAILEMIFK.WriteTo(PIDKCNDGKEF, NMNNFHPFFPF);
		OKAJBAPNPHH.WriteTo(PIDKCNDGKEF, MIHDBFEKFIB);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CFLAKCGOBNF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFLAKCGOBNF);
	}

	[DebuggerNonUserCode]
	public bool Equals(CFLAKCGOBNF FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (OMGONBCDMMF != FAGMGGJEEDO.OMGONBCDMMF)
		{
			return false;
		}
		if (MAAGJJPCFPA != FAGMGGJEEDO.MAAGJJPCFPA)
		{
			return false;
		}
		if (PAPHLBBFPLC != FAGMGGJEEDO.PAPHLBBFPLC)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (KKGEHCPMFDC != FAGMGGJEEDO.KKGEHCPMFDC)
		{
			return false;
		}
		if (HFMEINEPBBE != FAGMGGJEEDO.HFMEINEPBBE)
		{
			return false;
		}
		if (GCMPOAKJKEI != FAGMGGJEEDO.GCMPOAKJKEI)
		{
			return false;
		}
		if (!PDGGPCFCOME.Equals(FAGMGGJEEDO.PDGGPCFCOME))
		{
			return false;
		}
		if (FGJEJFGGFHH != FAGMGGJEEDO.FGJEJFGGFHH)
		{
			return false;
		}
		if (!EIKAILEMIFK.Equals(FAGMGGJEEDO.EIKAILEMIFK))
		{
			return false;
		}
		if (!OKAJBAPNPHH.Equals(FAGMGGJEEDO.OKAJBAPNPHH))
		{
			return false;
		}
		return true;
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 34u:
				OMGONBCDMMF = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				MAAGJJPCFPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PAPHLBBFPLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KKGEHCPMFDC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HFMEINEPBBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				GCMPOAKJKEI = NJLELAOLJLP.ReadString();
				break;
			case 88u:
			case 90u:
				PDGGPCFCOME.AddEntriesFrom(NJLELAOLJLP, HBNDPNEKDON);
				break;
			case 96u:
				FGJEJFGGFHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
			case 106u:
				EIKAILEMIFK.AddEntriesFrom(NJLELAOLJLP, NMNNFHPFFPF);
				break;
			case 112u:
			case 114u:
				OKAJBAPNPHH.AddEntriesFrom(NJLELAOLJLP, MIHDBFEKFIB);
				break;
			}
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (OMGONBCDMMF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OMGONBCDMMF);
		}
		if (MAAGJJPCFPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MAAGJJPCFPA);
		}
		if (PAPHLBBFPLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAPHLBBFPLC);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (KKGEHCPMFDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGEHCPMFDC);
		}
		if (HFMEINEPBBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GCMPOAKJKEI);
		}
		num += PDGGPCFCOME.CalculateSize(HBNDPNEKDON);
		if (FGJEJFGGFHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGJEJFGGFHH);
		}
		num += EIKAILEMIFK.CalculateSize(NMNNFHPFFPF);
		return num + OKAJBAPNPHH.CalculateSize(MIHDBFEKFIB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CFLAKCGOBNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.OMGONBCDMMF.Length != 0)
		{
			OMGONBCDMMF = FAGMGGJEEDO.OMGONBCDMMF;
		}
		if (FAGMGGJEEDO.MAAGJJPCFPA != 0)
		{
			MAAGJJPCFPA = FAGMGGJEEDO.MAAGJJPCFPA;
		}
		if (FAGMGGJEEDO.PAPHLBBFPLC != 0)
		{
			PAPHLBBFPLC = FAGMGGJEEDO.PAPHLBBFPLC;
		}
		if (FAGMGGJEEDO.MCECGOJNAPA != 0)
		{
			MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
		}
		if (FAGMGGJEEDO.KKGEHCPMFDC != 0)
		{
			KKGEHCPMFDC = FAGMGGJEEDO.KKGEHCPMFDC;
		}
		if (FAGMGGJEEDO.HFMEINEPBBE != 0)
		{
			HFMEINEPBBE = FAGMGGJEEDO.HFMEINEPBBE;
		}
		if (FAGMGGJEEDO.GCMPOAKJKEI.Length != 0)
		{
			GCMPOAKJKEI = FAGMGGJEEDO.GCMPOAKJKEI;
		}
		PDGGPCFCOME.Add(FAGMGGJEEDO.PDGGPCFCOME);
		if (FAGMGGJEEDO.FGJEJFGGFHH != 0)
		{
			FGJEJFGGFHH = FAGMGGJEEDO.FGJEJFGGFHH;
		}
		EIKAILEMIFK.Add(FAGMGGJEEDO.EIKAILEMIFK);
		OKAJBAPNPHH.Add(FAGMGGJEEDO.OKAJBAPNPHH);
	}

	[DebuggerNonUserCode]
	public CFLAKCGOBNF(CFLAKCGOBNF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		AAMBBAAKFPD = FAGMGGJEEDO.AAMBBAAKFPD;
		DLNOLOJPOCC = FAGMGGJEEDO.DLNOLOJPOCC;
		LBEPENDPEEC = FAGMGGJEEDO.LBEPENDPEEC;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		BBFMEGMPIEK = FAGMGGJEEDO.BBFMEGMPIEK;
		PENPNMBMIPM = FAGMGGJEEDO.PENPNMBMIPM;
		OBEHFIEPMOH = FAGMGGJEEDO.OBEHFIEPMOH;
		PDGGPCFCOME = FAGMGGJEEDO.PDGGPCFCOME.Clone();
		FHDEBEGDPHN = FAGMGGJEEDO.FHDEBEGDPHN;
		EIKAILEMIFK = FAGMGGJEEDO.EIKAILEMIFK.Clone();
		OKAJBAPNPHH = FAGMGGJEEDO.OKAJBAPNPHH.Clone();
	}

	[DebuggerNonUserCode]
	public CFLAKCGOBNF Clone()
	{
		return new CFLAKCGOBNF(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (OMGONBCDMMF.Length != 0)
		{
			num ^= OMGONBCDMMF.GetHashCode();
		}
		if (MAAGJJPCFPA != 0)
		{
			num ^= MAAGJJPCFPA.GetHashCode();
		}
		if (PAPHLBBFPLC != 0)
		{
			num ^= PAPHLBBFPLC.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (KKGEHCPMFDC != 0)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		if (HFMEINEPBBE != 0)
		{
			num ^= HFMEINEPBBE.GetHashCode();
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num ^= GCMPOAKJKEI.GetHashCode();
		}
		num ^= PDGGPCFCOME.GetHashCode();
		if (FGJEJFGGFHH != 0)
		{
			num ^= FGJEJFGGFHH.GetHashCode();
		}
		num ^= EIKAILEMIFK.GetHashCode();
		return num ^ OKAJBAPNPHH.GetHashCode();
	}
}
