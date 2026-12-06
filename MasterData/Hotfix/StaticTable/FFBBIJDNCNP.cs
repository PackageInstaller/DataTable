using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FFBBIJDNCNP : FNJFJGIKAEC, IMessage<FFBBIJDNCNP>, IMessage, IEquatable<FFBBIJDNCNP>, IDeepCloneable<FFBBIJDNCNP>
{
	private static readonly MessageParser<FFBBIJDNCNP> MMNJJHHIGGP = new MessageParser<FFBBIJDNCNP>(() => new FFBBIJDNCNP());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJGFJJBDOBJ = 2;

	private uint JNEDAHGMEDE;

	public const int DIPOMJEAGKB = 3;

	private JPKBLHJDOAI NKDONDIMNPD;

	public const int NDBAOOJHMOK = 4;

	private string NADPBGIAMCD = "";

	public const int FDLJIJGKMJM = 5;

	private string OEFJKLINDPH = "";

	public const int MIEBABELOLP = 6;

	private JPKBLHJDOAI PKFGLLHOABE;

	public const int ABFCMNEBFBD = 7;

	private static readonly MapField<uint, uint>.Codec NMIMLFFPBAO = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> LEBEIGLGKLA = new MapField<uint, uint>();

	public const int FLOBDMBOIBO = 8;

	private long JOMDNIBBNLL;

	public const int OBIJNEEFBCA = 9;

	private long JOOMKMPGJND;

	public const int IDJAIBNKPDI = 10;

	private static readonly FieldCodec<uint> CDPFNPAOCJG = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> POFPOEAENDL = new RepeatedField<uint>();

	public const int OGLAIJFCCMC = 11;

	private uint DKPKAHOMFFC;

	public const int ANLEJBJOGIG = 12;

	private uint LOCMIIJANII;

	public const int ONBIKNGKLKE = 13;

	private bool LLKAPPEJPCE;

	public const int NJJKKGFHHHB = 14;

	private JPKBLHJDOAI IGLOPHALBEO;

	public const int LHJHACECOLI = 15;

	private JPKBLHJDOAI LHHAJFIJJEM;

	public const int NIHNOCKBDPG = 16;

	private uint JMBBMBOMCKB;

	public const int FNEKBPPEKPG = 17;

	private uint KCBKDKKLJIJ;

	[DebuggerNonUserCode]
	public static MessageParser<FFBBIJDNCNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsExclusiveWeaponTaskReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HHAOMBCNEJN
	{
		get
		{
			return JNEDAHGMEDE;
		}
		set
		{
			JNEDAHGMEDE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BACMBJABKBJ
	{
		get
		{
			return NKDONDIMNPD;
		}
		set
		{
			NKDONDIMNPD = value;
		}
	}

	[DebuggerNonUserCode]
	public string HNBAJOBBJHJ
	{
		get
		{
			return NADPBGIAMCD;
		}
		set
		{
			NADPBGIAMCD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ANFOOGKAPNH
	{
		get
		{
			return OEFJKLINDPH;
		}
		set
		{
			OEFJKLINDPH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AFLDMCBPHEA
	{
		get
		{
			return PKFGLLHOABE;
		}
		set
		{
			PKFGLLHOABE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FKPPNGABKOK => LEBEIGLGKLA;

	[DebuggerNonUserCode]
	public long OPNILOIAOMD
	{
		get
		{
			return JOMDNIBBNLL;
		}
		set
		{
			JOMDNIBBNLL = value;
		}
	}

	[DebuggerNonUserCode]
	public long EAFGFACGJOP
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
	public RepeatedField<uint> GKPEDANDCKJ => POFPOEAENDL;

	[DebuggerNonUserCode]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NOMOPDOFFMC
	{
		get
		{
			return LOCMIIJANII;
		}
		set
		{
			LOCMIIJANII = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DNGOFLAHAGG
	{
		get
		{
			return LLKAPPEJPCE;
		}
		set
		{
			LLKAPPEJPCE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MCBCOCPFDOG
	{
		get
		{
			return LHHAJFIJJEM;
		}
		set
		{
			LHHAJFIJJEM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MJCJGJMKAGE
	{
		get
		{
			return JMBBMBOMCKB;
		}
		set
		{
			JMBBMBOMCKB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OINLJGAIAHL
	{
		get
		{
			return KCBKDKKLJIJ;
		}
		set
		{
			KCBKDKKLJIJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HPLPFCECJKG => HHAOMBCNEJN;

	public JPKBLHJDOAI AIDMMIOOJHD => BACMBJABKBJ;

	public string PEFKNNBECBM => HNBAJOBBJHJ;

	public string KGCKPEGLFIA => ANFOOGKAPNH;

	public JPKBLHJDOAI KAJOOPAHFKE => AFLDMCBPHEA;

	public MapField<uint, uint> KONGOGKNNGB => FKPPNGABKOK;

	public long GMLFOLFOMEC => OPNILOIAOMD;

	public long AONOBFFFPFK => EAFGFACGJOP;

	public RepeatedField<uint> NAODINOFJIK => GKPEDANDCKJ;

	public uint JBCIIOFOBAC => BJJDGJBHGNC;

	public uint EPNNPHEFEIH => NOMOPDOFFMC;

	public bool CPKKPCAILHB => DNGOFLAHAGG;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	public JPKBLHJDOAI PNPJOMIPCBD => MCBCOCPFDOG;

	public uint JFBIPEDMBIJ => MJCJGJMKAGE;

	public uint CGEJJBBMAJA => OINLJGAIAHL;

	[DebuggerNonUserCode]
	public FFBBIJDNCNP Clone()
	{
		return new FFBBIJDNCNP(this);
	}

	[DebuggerNonUserCode]
	public FFBBIJDNCNP()
	{
	}

	[DebuggerNonUserCode]
	public FFBBIJDNCNP(FFBBIJDNCNP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JNEDAHGMEDE = FAGMGGJEEDO.JNEDAHGMEDE;
		BACMBJABKBJ = ((FAGMGGJEEDO.NKDONDIMNPD != null) ? FAGMGGJEEDO.BACMBJABKBJ.Clone() : null);
		NADPBGIAMCD = FAGMGGJEEDO.NADPBGIAMCD;
		OEFJKLINDPH = FAGMGGJEEDO.OEFJKLINDPH;
		AFLDMCBPHEA = ((FAGMGGJEEDO.PKFGLLHOABE != null) ? FAGMGGJEEDO.AFLDMCBPHEA.Clone() : null);
		LEBEIGLGKLA = FAGMGGJEEDO.LEBEIGLGKLA.Clone();
		JOMDNIBBNLL = FAGMGGJEEDO.JOMDNIBBNLL;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		POFPOEAENDL = FAGMGGJEEDO.POFPOEAENDL.Clone();
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		LOCMIIJANII = FAGMGGJEEDO.LOCMIIJANII;
		LLKAPPEJPCE = FAGMGGJEEDO.LLKAPPEJPCE;
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
		MCBCOCPFDOG = ((FAGMGGJEEDO.LHHAJFIJJEM != null) ? FAGMGGJEEDO.MCBCOCPFDOG.Clone() : null);
		JMBBMBOMCKB = FAGMGGJEEDO.JMBBMBOMCKB;
		KCBKDKKLJIJ = FAGMGGJEEDO.KCBKDKKLJIJ;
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
				HHAOMBCNEJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (NKDONDIMNPD == null)
				{
					NKDONDIMNPD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NKDONDIMNPD);
				break;
			case 34u:
				HNBAJOBBJHJ = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				ANFOOGKAPNH = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				if (PKFGLLHOABE == null)
				{
					PKFGLLHOABE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PKFGLLHOABE);
				break;
			case 58u:
				LEBEIGLGKLA.AddEntriesFrom(NJLELAOLJLP, NMIMLFFPBAO);
				break;
			case 64u:
				OPNILOIAOMD = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				EAFGFACGJOP = NJLELAOLJLP.ReadInt64();
				break;
			case 80u:
			case 82u:
				POFPOEAENDL.AddEntriesFrom(NJLELAOLJLP, CDPFNPAOCJG);
				break;
			case 88u:
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				NOMOPDOFFMC = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				DNGOFLAHAGG = NJLELAOLJLP.ReadBool();
				break;
			case 114u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			case 122u:
				if (LHHAJFIJJEM == null)
				{
					LHHAJFIJJEM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LHHAJFIJJEM);
				break;
			case 128u:
				MJCJGJMKAGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				OINLJGAIAHL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFBBIJDNCNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HHAOMBCNEJN != 0)
		{
			HHAOMBCNEJN = FAGMGGJEEDO.HHAOMBCNEJN;
		}
		if (FAGMGGJEEDO.NKDONDIMNPD != null)
		{
			if (NKDONDIMNPD == null)
			{
				NKDONDIMNPD = new JPKBLHJDOAI();
			}
			BACMBJABKBJ.MergeFrom(FAGMGGJEEDO.BACMBJABKBJ);
		}
		if (FAGMGGJEEDO.HNBAJOBBJHJ.Length != 0)
		{
			HNBAJOBBJHJ = FAGMGGJEEDO.HNBAJOBBJHJ;
		}
		if (FAGMGGJEEDO.ANFOOGKAPNH.Length != 0)
		{
			ANFOOGKAPNH = FAGMGGJEEDO.ANFOOGKAPNH;
		}
		if (FAGMGGJEEDO.PKFGLLHOABE != null)
		{
			if (PKFGLLHOABE == null)
			{
				PKFGLLHOABE = new JPKBLHJDOAI();
			}
			AFLDMCBPHEA.MergeFrom(FAGMGGJEEDO.AFLDMCBPHEA);
		}
		LEBEIGLGKLA.Add(FAGMGGJEEDO.LEBEIGLGKLA);
		if (FAGMGGJEEDO.OPNILOIAOMD != 0L)
		{
			OPNILOIAOMD = FAGMGGJEEDO.OPNILOIAOMD;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0L)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		POFPOEAENDL.Add(FAGMGGJEEDO.POFPOEAENDL);
		if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
		{
			BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
		}
		if (FAGMGGJEEDO.NOMOPDOFFMC != 0)
		{
			NOMOPDOFFMC = FAGMGGJEEDO.NOMOPDOFFMC;
		}
		if (FAGMGGJEEDO.DNGOFLAHAGG)
		{
			DNGOFLAHAGG = FAGMGGJEEDO.DNGOFLAHAGG;
		}
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
		if (FAGMGGJEEDO.LHHAJFIJJEM != null)
		{
			if (LHHAJFIJJEM == null)
			{
				LHHAJFIJJEM = new JPKBLHJDOAI();
			}
			MCBCOCPFDOG.MergeFrom(FAGMGGJEEDO.MCBCOCPFDOG);
		}
		if (FAGMGGJEEDO.MJCJGJMKAGE != 0)
		{
			MJCJGJMKAGE = FAGMGGJEEDO.MJCJGJMKAGE;
		}
		if (FAGMGGJEEDO.OINLJGAIAHL != 0)
		{
			OINLJGAIAHL = FAGMGGJEEDO.OINLJGAIAHL;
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
		if (HHAOMBCNEJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HHAOMBCNEJN);
		}
		if (NKDONDIMNPD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BACMBJABKBJ);
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(HNBAJOBBJHJ);
		}
		if (ANFOOGKAPNH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(ANFOOGKAPNH);
		}
		if (PKFGLLHOABE != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(AFLDMCBPHEA);
		}
		LEBEIGLGKLA.WriteTo(PIDKCNDGKEF, NMIMLFFPBAO);
		if (OPNILOIAOMD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(OPNILOIAOMD);
		}
		if (EAFGFACGJOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(EAFGFACGJOP);
		}
		POFPOEAENDL.WriteTo(PIDKCNDGKEF, CDPFNPAOCJG);
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		if (NOMOPDOFFMC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NOMOPDOFFMC);
		}
		if (DNGOFLAHAGG)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(DNGOFLAHAGG);
		}
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
		if (LHHAJFIJJEM != null)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteMessage(MCBCOCPFDOG);
		}
		if (MJCJGJMKAGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(MJCJGJMKAGE);
		}
		if (OINLJGAIAHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(OINLJGAIAHL);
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
		if (HHAOMBCNEJN != 0)
		{
			num ^= HHAOMBCNEJN.GetHashCode();
		}
		if (NKDONDIMNPD != null)
		{
			num ^= BACMBJABKBJ.GetHashCode();
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			num ^= HNBAJOBBJHJ.GetHashCode();
		}
		if (ANFOOGKAPNH.Length != 0)
		{
			num ^= ANFOOGKAPNH.GetHashCode();
		}
		if (PKFGLLHOABE != null)
		{
			num ^= AFLDMCBPHEA.GetHashCode();
		}
		num ^= FKPPNGABKOK.GetHashCode();
		if (OPNILOIAOMD != 0L)
		{
			num ^= OPNILOIAOMD.GetHashCode();
		}
		if (EAFGFACGJOP != 0L)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		num ^= POFPOEAENDL.GetHashCode();
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		if (NOMOPDOFFMC != 0)
		{
			num ^= NOMOPDOFFMC.GetHashCode();
		}
		if (DNGOFLAHAGG)
		{
			num ^= DNGOFLAHAGG.GetHashCode();
		}
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		if (LHHAJFIJJEM != null)
		{
			num ^= MCBCOCPFDOG.GetHashCode();
		}
		if (MJCJGJMKAGE != 0)
		{
			num ^= MJCJGJMKAGE.GetHashCode();
		}
		if (OINLJGAIAHL != 0)
		{
			num ^= OINLJGAIAHL.GetHashCode();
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
		if (HHAOMBCNEJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHAOMBCNEJN);
		}
		if (NKDONDIMNPD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BACMBJABKBJ);
		}
		if (HNBAJOBBJHJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNBAJOBBJHJ);
		}
		if (ANFOOGKAPNH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ANFOOGKAPNH);
		}
		if (PKFGLLHOABE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFLDMCBPHEA);
		}
		num += LEBEIGLGKLA.CalculateSize(NMIMLFFPBAO);
		if (OPNILOIAOMD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OPNILOIAOMD);
		}
		if (EAFGFACGJOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EAFGFACGJOP);
		}
		num += POFPOEAENDL.CalculateSize(CDPFNPAOCJG);
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		if (NOMOPDOFFMC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOMOPDOFFMC);
		}
		if (DNGOFLAHAGG)
		{
			num += 2;
		}
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		if (LHHAJFIJJEM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCBCOCPFDOG);
		}
		if (MJCJGJMKAGE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(MJCJGJMKAGE);
		}
		if (OINLJGAIAHL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OINLJGAIAHL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FFBBIJDNCNP FAGMGGJEEDO)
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
		if (HHAOMBCNEJN != FAGMGGJEEDO.HHAOMBCNEJN)
		{
			return false;
		}
		if (!object.Equals(BACMBJABKBJ, FAGMGGJEEDO.BACMBJABKBJ))
		{
			return false;
		}
		if (HNBAJOBBJHJ != FAGMGGJEEDO.HNBAJOBBJHJ)
		{
			return false;
		}
		if (ANFOOGKAPNH != FAGMGGJEEDO.ANFOOGKAPNH)
		{
			return false;
		}
		if (!object.Equals(AFLDMCBPHEA, FAGMGGJEEDO.AFLDMCBPHEA))
		{
			return false;
		}
		if (!FKPPNGABKOK.Equals(FAGMGGJEEDO.FKPPNGABKOK))
		{
			return false;
		}
		if (OPNILOIAOMD != FAGMGGJEEDO.OPNILOIAOMD)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (!POFPOEAENDL.Equals(FAGMGGJEEDO.POFPOEAENDL))
		{
			return false;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (NOMOPDOFFMC != FAGMGGJEEDO.NOMOPDOFFMC)
		{
			return false;
		}
		if (DNGOFLAHAGG != FAGMGGJEEDO.DNGOFLAHAGG)
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		if (!object.Equals(MCBCOCPFDOG, FAGMGGJEEDO.MCBCOCPFDOG))
		{
			return false;
		}
		if (MJCJGJMKAGE != FAGMGGJEEDO.MJCJGJMKAGE)
		{
			return false;
		}
		if (OINLJGAIAHL != FAGMGGJEEDO.OINLJGAIAHL)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFBBIJDNCNP);
	}
}
