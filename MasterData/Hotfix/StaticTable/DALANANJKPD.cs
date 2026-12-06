using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DALANANJKPD : FNJFJGIKAEC, IMessage<DALANANJKPD>, IMessage, IEquatable<DALANANJKPD>, IDeepCloneable<DALANANJKPD>
{
	private static readonly MessageParser<DALANANJKPD> MMNJJHHIGGP = new MessageParser<DALANANJKPD>(() => new DALANANJKPD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MDEBBNPGAJJ = 3;

	private uint KLOAJHMENFF;

	public const int KADEALCILOG = 4;

	private uint DECEIHBIIIP;

	public const int BMBCGDLGOKO = 5;

	private static readonly FieldCodec<uint> LLBJILLBKOC = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> DHMLMNPDEMC = new RepeatedField<uint>();

	public const int HKKKCBGPEBO = 6;

	private uint FEJJBALAEIF;

	public const int CFELELNDCFO = 7;

	private string EIDLOKFJOMO = "";

	public const int LDGGECNKMGA = 8;

	private uint MGLFKKHFBKB;

	public const int HNKOBGGLIPN = 9;

	private uint MGMNHEFHBJN;

	public const int DENMDFAAIOP = 10;

	private string EJIGAEHIIEA = "";

	public const int DODGDNHNMKJ = 11;

	private string DPMGFECHDCN = "";

	public const int EFIHLDMLFPB = 12;

	private uint AGMLANMDAEJ;

	public const int FPBHBDIBKCD = 13;

	private uint CLMEMPANAAA;

	public const int KLALFJHOIHM = 14;

	private string ABMOJMKHNFE = "";

	public const int IALILPICPCB = 15;

	private static readonly FieldCodec<uint> BDLOBHBILIE = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> PHPMHOJNJJA = new RepeatedField<uint>();

	public const int PDEABGDNDLJ = 16;

	private uint HCOBPDIAFAB;

	[DebuggerNonUserCode]
	public static MessageParser<DALANANJKPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MIGCHIKPBIL
	{
		get
		{
			return KLOAJHMENFF;
		}
		set
		{
			KLOAJHMENFF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BMLEAEAAOPK
	{
		get
		{
			return DECEIHBIIIP;
		}
		set
		{
			DECEIHBIIIP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FOPMADAGIDE => DHMLMNPDEMC;

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public string NKALKLGKJIG
	{
		get
		{
			return EIDLOKFJOMO;
		}
		set
		{
			EIDLOKFJOMO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EMFOMOKILMP
	{
		get
		{
			return MGLFKKHFBKB;
		}
		set
		{
			MGLFKKHFBKB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JIMDMDDKNKO
	{
		get
		{
			return MGMNHEFHBJN;
		}
		set
		{
			MGMNHEFHBJN = value;
		}
	}

	[DebuggerNonUserCode]
	public string BOGEJNHEPIK
	{
		get
		{
			return EJIGAEHIIEA;
		}
		set
		{
			EJIGAEHIIEA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FPCGNDGNFMN
	{
		get
		{
			return DPMGFECHDCN;
		}
		set
		{
			DPMGFECHDCN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GFOGAHMHBMP
	{
		get
		{
			return AGMLANMDAEJ;
		}
		set
		{
			AGMLANMDAEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MNCPMABIAOG
	{
		get
		{
			return CLMEMPANAAA;
		}
		set
		{
			CLMEMPANAAA = value;
		}
	}

	[DebuggerNonUserCode]
	public string AEDCADDCJAC
	{
		get
		{
			return ABMOJMKHNFE;
		}
		set
		{
			ABMOJMKHNFE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MICBJJJCMMA => PHPMHOJNJJA;

	[DebuggerNonUserCode]
	public uint MGHHBFMPNOF
	{
		get
		{
			return HCOBPDIAFAB;
		}
		set
		{
			HCOBPDIAFAB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint IDFIBFNELBG => MIGCHIKPBIL;

	public uint EJNGLLMEPID => BMLEAEAAOPK;

	public RepeatedField<uint> DJLAMPPNPGE => FOPMADAGIDE;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public string JPGBIOKKLKF => NKALKLGKJIG;

	public uint EIPFGEKIOAE => EMFOMOKILMP;

	public uint DHKENHGHDHA => JIMDMDDKNKO;

	public string HCACBJKHKPB => BOGEJNHEPIK;

	public string LCFMEAJMBMB => FPCGNDGNFMN;

	public uint DAJEJNAGDLM => GFOGAHMHBMP;

	public uint IAFOPLPHIDP => MNCPMABIAOG;

	public string EOFGJJCLCEC => AEDCADDCJAC;

	public RepeatedField<uint> ICAODFNHIHF => MICBJJJCMMA;

	public uint GFIBEGDGFLA => MGHHBFMPNOF;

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
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
		}
		if (BMLEAEAAOPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMLEAEAAOPK);
		}
		num += DHMLMNPDEMC.CalculateSize(LLBJILLBKOC);
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		if (NKALKLGKJIG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NKALKLGKJIG);
		}
		if (EMFOMOKILMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EMFOMOKILMP);
		}
		if (JIMDMDDKNKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIMDMDDKNKO);
		}
		if (BOGEJNHEPIK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BOGEJNHEPIK);
		}
		if (FPCGNDGNFMN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FPCGNDGNFMN);
		}
		if (GFOGAHMHBMP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GFOGAHMHBMP);
		}
		if (MNCPMABIAOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNCPMABIAOG);
		}
		if (AEDCADDCJAC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEDCADDCJAC);
		}
		num += PHPMHOJNJJA.CalculateSize(BDLOBHBILIE);
		if (MGHHBFMPNOF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MGHHBFMPNOF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DALANANJKPD FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
		{
			MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
		}
		if (FAGMGGJEEDO.BMLEAEAAOPK != 0)
		{
			BMLEAEAAOPK = FAGMGGJEEDO.BMLEAEAAOPK;
		}
		DHMLMNPDEMC.Add(FAGMGGJEEDO.DHMLMNPDEMC);
		if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
		{
			GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
		}
		if (FAGMGGJEEDO.NKALKLGKJIG.Length != 0)
		{
			NKALKLGKJIG = FAGMGGJEEDO.NKALKLGKJIG;
		}
		if (FAGMGGJEEDO.EMFOMOKILMP != 0)
		{
			EMFOMOKILMP = FAGMGGJEEDO.EMFOMOKILMP;
		}
		if (FAGMGGJEEDO.JIMDMDDKNKO != 0)
		{
			JIMDMDDKNKO = FAGMGGJEEDO.JIMDMDDKNKO;
		}
		if (FAGMGGJEEDO.BOGEJNHEPIK.Length != 0)
		{
			BOGEJNHEPIK = FAGMGGJEEDO.BOGEJNHEPIK;
		}
		if (FAGMGGJEEDO.FPCGNDGNFMN.Length != 0)
		{
			FPCGNDGNFMN = FAGMGGJEEDO.FPCGNDGNFMN;
		}
		if (FAGMGGJEEDO.GFOGAHMHBMP != 0)
		{
			GFOGAHMHBMP = FAGMGGJEEDO.GFOGAHMHBMP;
		}
		if (FAGMGGJEEDO.MNCPMABIAOG != 0)
		{
			MNCPMABIAOG = FAGMGGJEEDO.MNCPMABIAOG;
		}
		if (FAGMGGJEEDO.AEDCADDCJAC.Length != 0)
		{
			AEDCADDCJAC = FAGMGGJEEDO.AEDCADDCJAC;
		}
		PHPMHOJNJJA.Add(FAGMGGJEEDO.PHPMHOJNJJA);
		if (FAGMGGJEEDO.MGHHBFMPNOF != 0)
		{
			MGHHBFMPNOF = FAGMGGJEEDO.MGHHBFMPNOF;
		}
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
			case 24u:
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BMLEAEAAOPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				DHMLMNPDEMC.AddEntriesFrom(NJLELAOLJLP, LLBJILLBKOC);
				break;
			case 48u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				NKALKLGKJIG = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				EMFOMOKILMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				JIMDMDDKNKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				BOGEJNHEPIK = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				FPCGNDGNFMN = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				GFOGAHMHBMP = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				MNCPMABIAOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				AEDCADDCJAC = NJLELAOLJLP.ReadString();
				break;
			case 120u:
			case 122u:
				PHPMHOJNJJA.AddEntriesFrom(NJLELAOLJLP, BDLOBHBILIE);
				break;
			case 128u:
				MGHHBFMPNOF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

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
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
		if (BMLEAEAAOPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BMLEAEAAOPK);
		}
		DHMLMNPDEMC.WriteTo(PIDKCNDGKEF, LLBJILLBKOC);
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		if (NKALKLGKJIG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(NKALKLGKJIG);
		}
		if (EMFOMOKILMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EMFOMOKILMP);
		}
		if (JIMDMDDKNKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JIMDMDDKNKO);
		}
		if (BOGEJNHEPIK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(BOGEJNHEPIK);
		}
		if (FPCGNDGNFMN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(FPCGNDGNFMN);
		}
		if (GFOGAHMHBMP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(GFOGAHMHBMP);
		}
		if (MNCPMABIAOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(MNCPMABIAOG);
		}
		if (AEDCADDCJAC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(AEDCADDCJAC);
		}
		PHPMHOJNJJA.WriteTo(PIDKCNDGKEF, BDLOBHBILIE);
		if (MGHHBFMPNOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(MGHHBFMPNOF);
		}
	}

	[DebuggerNonUserCode]
	public DALANANJKPD()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(DALANANJKPD FAGMGGJEEDO)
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
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		if (BMLEAEAAOPK != FAGMGGJEEDO.BMLEAEAAOPK)
		{
			return false;
		}
		if (!DHMLMNPDEMC.Equals(FAGMGGJEEDO.DHMLMNPDEMC))
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (NKALKLGKJIG != FAGMGGJEEDO.NKALKLGKJIG)
		{
			return false;
		}
		if (EMFOMOKILMP != FAGMGGJEEDO.EMFOMOKILMP)
		{
			return false;
		}
		if (JIMDMDDKNKO != FAGMGGJEEDO.JIMDMDDKNKO)
		{
			return false;
		}
		if (BOGEJNHEPIK != FAGMGGJEEDO.BOGEJNHEPIK)
		{
			return false;
		}
		if (FPCGNDGNFMN != FAGMGGJEEDO.FPCGNDGNFMN)
		{
			return false;
		}
		if (GFOGAHMHBMP != FAGMGGJEEDO.GFOGAHMHBMP)
		{
			return false;
		}
		if (MNCPMABIAOG != FAGMGGJEEDO.MNCPMABIAOG)
		{
			return false;
		}
		if (AEDCADDCJAC != FAGMGGJEEDO.AEDCADDCJAC)
		{
			return false;
		}
		if (!PHPMHOJNJJA.Equals(FAGMGGJEEDO.PHPMHOJNJJA))
		{
			return false;
		}
		if (MGHHBFMPNOF != FAGMGGJEEDO.MGHHBFMPNOF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DALANANJKPD(DALANANJKPD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
		DECEIHBIIIP = FAGMGGJEEDO.DECEIHBIIIP;
		DHMLMNPDEMC = FAGMGGJEEDO.DHMLMNPDEMC.Clone();
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		EIDLOKFJOMO = FAGMGGJEEDO.EIDLOKFJOMO;
		MGLFKKHFBKB = FAGMGGJEEDO.MGLFKKHFBKB;
		MGMNHEFHBJN = FAGMGGJEEDO.MGMNHEFHBJN;
		EJIGAEHIIEA = FAGMGGJEEDO.EJIGAEHIIEA;
		DPMGFECHDCN = FAGMGGJEEDO.DPMGFECHDCN;
		AGMLANMDAEJ = FAGMGGJEEDO.AGMLANMDAEJ;
		CLMEMPANAAA = FAGMGGJEEDO.CLMEMPANAAA;
		ABMOJMKHNFE = FAGMGGJEEDO.ABMOJMKHNFE;
		PHPMHOJNJJA = FAGMGGJEEDO.PHPMHOJNJJA.Clone();
		HCOBPDIAFAB = FAGMGGJEEDO.HCOBPDIAFAB;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DALANANJKPD);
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
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		if (BMLEAEAAOPK != 0)
		{
			num ^= BMLEAEAAOPK.GetHashCode();
		}
		num ^= DHMLMNPDEMC.GetHashCode();
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		if (NKALKLGKJIG.Length != 0)
		{
			num ^= NKALKLGKJIG.GetHashCode();
		}
		if (EMFOMOKILMP != 0)
		{
			num ^= EMFOMOKILMP.GetHashCode();
		}
		if (JIMDMDDKNKO != 0)
		{
			num ^= JIMDMDDKNKO.GetHashCode();
		}
		if (BOGEJNHEPIK.Length != 0)
		{
			num ^= BOGEJNHEPIK.GetHashCode();
		}
		if (FPCGNDGNFMN.Length != 0)
		{
			num ^= FPCGNDGNFMN.GetHashCode();
		}
		if (GFOGAHMHBMP != 0)
		{
			num ^= GFOGAHMHBMP.GetHashCode();
		}
		if (MNCPMABIAOG != 0)
		{
			num ^= MNCPMABIAOG.GetHashCode();
		}
		if (AEDCADDCJAC.Length != 0)
		{
			num ^= AEDCADDCJAC.GetHashCode();
		}
		num ^= PHPMHOJNJJA.GetHashCode();
		if (MGHHBFMPNOF != 0)
		{
			num ^= MGHHBFMPNOF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DALANANJKPD Clone()
	{
		return new DALANANJKPD(this);
	}
}
