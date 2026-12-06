using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AOKOAENIODH : FNJFJGIKAEC, IMessage<AOKOAENIODH>, IMessage, IEquatable<AOKOAENIODH>, IDeepCloneable<AOKOAENIODH>
{
	private static readonly MessageParser<AOKOAENIODH> MMNJJHHIGGP = new MessageParser<AOKOAENIODH>(() => new AOKOAENIODH());

	public const int BEGBLHENJHM = 1;

	private uint LOFIGDBOIND;

	public const int GLCEODGAIGD = 2;

	private JPKBLHJDOAI LIMNJKFAJBE;

	public const int FPFAMMGFECD = 3;

	private uint DGCFLAINEPE;

	public const int KGIKJEBAOMK = 4;

	private static readonly FieldCodec<uint> OGACNPEGIAM = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> LHDFIHLAPLG = new RepeatedField<uint>();

	public const int CLJFGLOCKFE = 5;

	private static readonly FieldCodec<uint> HLJNMOEOKGL = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> JKKPHAEMIDL = new RepeatedField<uint>();

	public const int CPOCKMGOBIF = 6;

	private static readonly FieldCodec<uint> AEBFNBPBHPG = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> HANIHMEBKPA = new RepeatedField<uint>();

	public const int LKMFBFFEDAK = 7;

	private uint JIBLHLBHOCC;

	public const int DMOFOHOMNAO = 8;

	private uint LCIPHPEOJEG;

	public const int FOJODNGLHFE = 9;

	private string HFLFPFCLECL = "";

	public const int JBOOFJOHLPI = 10;

	private string LIBEELICNIK = "";

	public const int LNNMNEKJEKM = 11;

	private string MPCMCIDHOFA = "";

	public const int JEJIGNEMGFM = 12;

	private uint PLIINJNKMDK;

	public const int MOHFEIEBICE = 13;

	private bool PKLCEHJKDJP;

	public const int PINDMCPMONJ = 14;

	private uint MBMCOJLNKIJ;

	[DebuggerNonUserCode]
	public static MessageParser<AOKOAENIODH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestTargetReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AEBGIGLHENM
	{
		get
		{
			return LOFIGDBOIND;
		}
		set
		{
			LOFIGDBOIND = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI APFFCLMCJAH
	{
		get
		{
			return LIMNJKFAJBE;
		}
		set
		{
			LIMNJKFAJBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DLNHNEEPNMM
	{
		get
		{
			return DGCFLAINEPE;
		}
		set
		{
			DGCFLAINEPE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KCPDELNALEP => LHDFIHLAPLG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ILBBMHBECGI => JKKPHAEMIDL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> AJPFKBFNHIG => HANIHMEBKPA;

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
	public uint EOMCGNBHKAF
	{
		get
		{
			return LCIPHPEOJEG;
		}
		set
		{
			LCIPHPEOJEG = value;
		}
	}

	[DebuggerNonUserCode]
	public string BNJLBAHAFJC
	{
		get
		{
			return HFLFPFCLECL;
		}
		set
		{
			HFLFPFCLECL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FNCDHELAEDN
	{
		get
		{
			return LIBEELICNIK;
		}
		set
		{
			LIBEELICNIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string APIFJCINMMB
	{
		get
		{
			return MPCMCIDHOFA;
		}
		set
		{
			MPCMCIDHOFA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OKNAGMPDDFK
	{
		get
		{
			return PLIINJNKMDK;
		}
		set
		{
			PLIINJNKMDK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ALCNIHLIIDM
	{
		get
		{
			return PKLCEHJKDJP;
		}
		set
		{
			PKLCEHJKDJP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JKAPICPOAGO
	{
		get
		{
			return MBMCOJLNKIJ;
		}
		set
		{
			MBMCOJLNKIJ = value;
		}
	}

	public uint PBCFNHDFBKI => AEBGIGLHENM;

	public JPKBLHJDOAI NJMEEHFJBDF => APFFCLMCJAH;

	public uint LOAHMCHNFJN => DLNHNEEPNMM;

	public RepeatedField<uint> CPLLCMOCKMI => KCPDELNALEP;

	public RepeatedField<uint> KCKIAJDCBPA => ILBBMHBECGI;

	public RepeatedField<uint> GADFCKHHHOE => AJPFKBFNHIG;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint DFCKEGLOKNN => EOMCGNBHKAF;

	public string AIKOEBEIHPM => BNJLBAHAFJC;

	public string HALLANOGNDC => FNCDHELAEDN;

	public string LJBNJKCNDOM => APIFJCINMMB;

	public uint PBIPMMHIDBI => OKNAGMPDDFK;

	public bool IEPJMIFCGBD => ALCNIHLIIDM;

	public uint BKKAPDGPHJN => JKAPICPOAGO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AOKOAENIODH(AOKOAENIODH FAGMGGJEEDO)
		: this()
	{
		LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
		APFFCLMCJAH = ((FAGMGGJEEDO.LIMNJKFAJBE != null) ? FAGMGGJEEDO.APFFCLMCJAH.Clone() : null);
		DGCFLAINEPE = FAGMGGJEEDO.DGCFLAINEPE;
		LHDFIHLAPLG = FAGMGGJEEDO.LHDFIHLAPLG.Clone();
		JKKPHAEMIDL = FAGMGGJEEDO.JKKPHAEMIDL.Clone();
		HANIHMEBKPA = FAGMGGJEEDO.HANIHMEBKPA.Clone();
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		LCIPHPEOJEG = FAGMGGJEEDO.LCIPHPEOJEG;
		HFLFPFCLECL = FAGMGGJEEDO.HFLFPFCLECL;
		LIBEELICNIK = FAGMGGJEEDO.LIBEELICNIK;
		MPCMCIDHOFA = FAGMGGJEEDO.MPCMCIDHOFA;
		PLIINJNKMDK = FAGMGGJEEDO.PLIINJNKMDK;
		PKLCEHJKDJP = FAGMGGJEEDO.PKLCEHJKDJP;
		MBMCOJLNKIJ = FAGMGGJEEDO.MBMCOJLNKIJ;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AEBGIGLHENM != 0)
		{
			num ^= AEBGIGLHENM.GetHashCode();
		}
		if (LIMNJKFAJBE != null)
		{
			num ^= APFFCLMCJAH.GetHashCode();
		}
		if (DLNHNEEPNMM != 0)
		{
			num ^= DLNHNEEPNMM.GetHashCode();
		}
		num ^= LHDFIHLAPLG.GetHashCode();
		num ^= JKKPHAEMIDL.GetHashCode();
		num ^= HANIHMEBKPA.GetHashCode();
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (EOMCGNBHKAF != 0)
		{
			num ^= EOMCGNBHKAF.GetHashCode();
		}
		if (BNJLBAHAFJC.Length != 0)
		{
			num ^= BNJLBAHAFJC.GetHashCode();
		}
		if (FNCDHELAEDN.Length != 0)
		{
			num ^= FNCDHELAEDN.GetHashCode();
		}
		if (APIFJCINMMB.Length != 0)
		{
			num ^= APIFJCINMMB.GetHashCode();
		}
		if (OKNAGMPDDFK != 0)
		{
			num ^= OKNAGMPDDFK.GetHashCode();
		}
		if (ALCNIHLIIDM)
		{
			num ^= ALCNIHLIIDM.GetHashCode();
		}
		if (JKAPICPOAGO != 0)
		{
			num ^= JKAPICPOAGO.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return AEBGIGLHENM;
	}

	[DebuggerNonUserCode]
	public AOKOAENIODH Clone()
	{
		return new AOKOAENIODH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AEBGIGLHENM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEBGIGLHENM);
		}
		if (LIMNJKFAJBE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(APFFCLMCJAH);
		}
		if (DLNHNEEPNMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNHNEEPNMM);
		}
		num += LHDFIHLAPLG.CalculateSize(OGACNPEGIAM);
		num += JKKPHAEMIDL.CalculateSize(HLJNMOEOKGL);
		num += HANIHMEBKPA.CalculateSize(AEBFNBPBHPG);
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (EOMCGNBHKAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOMCGNBHKAF);
		}
		if (BNJLBAHAFJC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BNJLBAHAFJC);
		}
		if (FNCDHELAEDN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FNCDHELAEDN);
		}
		if (APIFJCINMMB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(APIFJCINMMB);
		}
		if (OKNAGMPDDFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKNAGMPDDFK);
		}
		if (ALCNIHLIIDM)
		{
			num += 2;
		}
		if (JKAPICPOAGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKAPICPOAGO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AOKOAENIODH);
	}

	[DebuggerNonUserCode]
	public AOKOAENIODH()
	{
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
				AEBGIGLHENM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (LIMNJKFAJBE == null)
				{
					LIMNJKFAJBE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LIMNJKFAJBE);
				break;
			case 24u:
				DLNHNEEPNMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				LHDFIHLAPLG.AddEntriesFrom(NJLELAOLJLP, OGACNPEGIAM);
				break;
			case 40u:
			case 42u:
				JKKPHAEMIDL.AddEntriesFrom(NJLELAOLJLP, HLJNMOEOKGL);
				break;
			case 48u:
			case 50u:
				HANIHMEBKPA.AddEntriesFrom(NJLELAOLJLP, AEBFNBPBHPG);
				break;
			case 56u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				EOMCGNBHKAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				BNJLBAHAFJC = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				FNCDHELAEDN = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				APIFJCINMMB = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				OKNAGMPDDFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				ALCNIHLIIDM = NJLELAOLJLP.ReadBool();
				break;
			case 112u:
				JKAPICPOAGO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AOKOAENIODH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
		{
			return false;
		}
		if (!object.Equals(APFFCLMCJAH, FAGMGGJEEDO.APFFCLMCJAH))
		{
			return false;
		}
		if (DLNHNEEPNMM != FAGMGGJEEDO.DLNHNEEPNMM)
		{
			return false;
		}
		if (!LHDFIHLAPLG.Equals(FAGMGGJEEDO.LHDFIHLAPLG))
		{
			return false;
		}
		if (!JKKPHAEMIDL.Equals(FAGMGGJEEDO.JKKPHAEMIDL))
		{
			return false;
		}
		if (!HANIHMEBKPA.Equals(FAGMGGJEEDO.HANIHMEBKPA))
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (EOMCGNBHKAF != FAGMGGJEEDO.EOMCGNBHKAF)
		{
			return false;
		}
		if (BNJLBAHAFJC != FAGMGGJEEDO.BNJLBAHAFJC)
		{
			return false;
		}
		if (FNCDHELAEDN != FAGMGGJEEDO.FNCDHELAEDN)
		{
			return false;
		}
		if (APIFJCINMMB != FAGMGGJEEDO.APIFJCINMMB)
		{
			return false;
		}
		if (OKNAGMPDDFK != FAGMGGJEEDO.OKNAGMPDDFK)
		{
			return false;
		}
		if (ALCNIHLIIDM != FAGMGGJEEDO.ALCNIHLIIDM)
		{
			return false;
		}
		if (JKAPICPOAGO != FAGMGGJEEDO.JKAPICPOAGO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AOKOAENIODH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AEBGIGLHENM != 0)
		{
			AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
		}
		if (FAGMGGJEEDO.LIMNJKFAJBE != null)
		{
			if (LIMNJKFAJBE == null)
			{
				LIMNJKFAJBE = new JPKBLHJDOAI();
			}
			APFFCLMCJAH.MergeFrom(FAGMGGJEEDO.APFFCLMCJAH);
		}
		if (FAGMGGJEEDO.DLNHNEEPNMM != 0)
		{
			DLNHNEEPNMM = FAGMGGJEEDO.DLNHNEEPNMM;
		}
		LHDFIHLAPLG.Add(FAGMGGJEEDO.LHDFIHLAPLG);
		JKKPHAEMIDL.Add(FAGMGGJEEDO.JKKPHAEMIDL);
		HANIHMEBKPA.Add(FAGMGGJEEDO.HANIHMEBKPA);
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.EOMCGNBHKAF != 0)
		{
			EOMCGNBHKAF = FAGMGGJEEDO.EOMCGNBHKAF;
		}
		if (FAGMGGJEEDO.BNJLBAHAFJC.Length != 0)
		{
			BNJLBAHAFJC = FAGMGGJEEDO.BNJLBAHAFJC;
		}
		if (FAGMGGJEEDO.FNCDHELAEDN.Length != 0)
		{
			FNCDHELAEDN = FAGMGGJEEDO.FNCDHELAEDN;
		}
		if (FAGMGGJEEDO.APIFJCINMMB.Length != 0)
		{
			APIFJCINMMB = FAGMGGJEEDO.APIFJCINMMB;
		}
		if (FAGMGGJEEDO.OKNAGMPDDFK != 0)
		{
			OKNAGMPDDFK = FAGMGGJEEDO.OKNAGMPDDFK;
		}
		if (FAGMGGJEEDO.ALCNIHLIIDM)
		{
			ALCNIHLIIDM = FAGMGGJEEDO.ALCNIHLIIDM;
		}
		if (FAGMGGJEEDO.JKAPICPOAGO != 0)
		{
			JKAPICPOAGO = FAGMGGJEEDO.JKAPICPOAGO;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AEBGIGLHENM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AEBGIGLHENM);
		}
		if (LIMNJKFAJBE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(APFFCLMCJAH);
		}
		if (DLNHNEEPNMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DLNHNEEPNMM);
		}
		LHDFIHLAPLG.WriteTo(PIDKCNDGKEF, OGACNPEGIAM);
		JKKPHAEMIDL.WriteTo(PIDKCNDGKEF, HLJNMOEOKGL);
		HANIHMEBKPA.WriteTo(PIDKCNDGKEF, AEBFNBPBHPG);
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (EOMCGNBHKAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EOMCGNBHKAF);
		}
		if (BNJLBAHAFJC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(BNJLBAHAFJC);
		}
		if (FNCDHELAEDN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(FNCDHELAEDN);
		}
		if (APIFJCINMMB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(APIFJCINMMB);
		}
		if (OKNAGMPDDFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OKNAGMPDDFK);
		}
		if (ALCNIHLIIDM)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(ALCNIHLIIDM);
		}
		if (JKAPICPOAGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(JKAPICPOAGO);
		}
	}
}
