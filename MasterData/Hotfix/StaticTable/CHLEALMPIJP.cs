using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHLEALMPIJP : FNJFJGIKAEC, IMessage<CHLEALMPIJP>, IMessage, IEquatable<CHLEALMPIJP>, IDeepCloneable<CHLEALMPIJP>
{
	private static readonly MessageParser<CHLEALMPIJP> MMNJJHHIGGP = new MessageParser<CHLEALMPIJP>(() => new CHLEALMPIJP());

	public const int BEGBLHENJHM = 1;

	private uint LOFIGDBOIND;

	public const int GLCEODGAIGD = 2;

	private JPKBLHJDOAI LIMNJKFAJBE;

	public const int GIMGIILNPPJ = 3;

	private uint BGFODNKHJGD;

	public const int DDFDBNDJAMA = 4;

	private DLCIMLGEAID AJKNLAIIMND;

	public const int APBADFDLGNE = 5;

	private uint MNMIOPHHKFJ;

	public const int AKCLMIOAPLE = 6;

	private static readonly FieldCodec<uint> BLCFLAMHAPK = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> NJEHCDIOBNF = new RepeatedField<uint>();

	public const int FBACIIFIOEA = 7;

	private uint DJEDBDHHHIC;

	public const int LPPDGHOLOGD = 8;

	private uint GMENJFEMBEO;

	public const int HIPNKDMEGJO = 9;

	private bool AOPMEDKJIOH;

	[DebuggerNonUserCode]
	public static MessageParser<CHLEALMPIJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestTargetReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LGDLOANHHGP
	{
		get
		{
			return BGFODNKHJGD;
		}
		set
		{
			BGFODNKHJGD = value;
		}
	}

	[DebuggerNonUserCode]
	public DLCIMLGEAID NHGJFHDBOKM
	{
		get
		{
			return AJKNLAIIMND;
		}
		set
		{
			AJKNLAIIMND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OAEDAFBLDFB
	{
		get
		{
			return MNMIOPHHKFJ;
		}
		set
		{
			MNMIOPHHKFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CFGPILKHIMN => NJEHCDIOBNF;

	[DebuggerNonUserCode]
	public uint LJDFOFDHOKE
	{
		get
		{
			return DJEDBDHHHIC;
		}
		set
		{
			DJEDBDHHHIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LECEFHDHPNI
	{
		get
		{
			return GMENJFEMBEO;
		}
		set
		{
			GMENJFEMBEO = value;
		}
	}

	[DebuggerNonUserCode]
	public bool KEFBMKIPGOP
	{
		get
		{
			return AOPMEDKJIOH;
		}
		set
		{
			AOPMEDKJIOH = value;
		}
	}

	public uint PBCFNHDFBKI => AEBGIGLHENM;

	public JPKBLHJDOAI NJMEEHFJBDF => APFFCLMCJAH;

	public uint BIIHIOPKGLG => LGDLOANHHGP;

	public DLCIMLGEAID KOHNNDEHHJJ => NHGJFHDBOKM;

	public uint COINJAKCPMH => OAEDAFBLDFB;

	public RepeatedField<uint> FPHLKBKOMFL => CFGPILKHIMN;

	public uint PFIACKMECOC => LJDFOFDHOKE;

	public uint JBNJDCABBEB => LECEFHDHPNI;

	public bool BBCKKPOFODC => KEFBMKIPGOP;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHLEALMPIJP);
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
		if (LGDLOANHHGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LGDLOANHHGP);
		}
		if (NHGJFHDBOKM != DLCIMLGEAID.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NHGJFHDBOKM);
		}
		if (OAEDAFBLDFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAEDAFBLDFB);
		}
		num += NJEHCDIOBNF.CalculateSize(BLCFLAMHAPK);
		if (LJDFOFDHOKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJDFOFDHOKE);
		}
		if (LECEFHDHPNI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LECEFHDHPNI);
		}
		if (KEFBMKIPGOP)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CHLEALMPIJP Clone()
	{
		return new CHLEALMPIJP(this);
	}

	[DebuggerNonUserCode]
	public CHLEALMPIJP(CHLEALMPIJP FAGMGGJEEDO)
		: this()
	{
		LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
		APFFCLMCJAH = ((FAGMGGJEEDO.LIMNJKFAJBE != null) ? FAGMGGJEEDO.APFFCLMCJAH.Clone() : null);
		BGFODNKHJGD = FAGMGGJEEDO.BGFODNKHJGD;
		AJKNLAIIMND = FAGMGGJEEDO.AJKNLAIIMND;
		MNMIOPHHKFJ = FAGMGGJEEDO.MNMIOPHHKFJ;
		NJEHCDIOBNF = FAGMGGJEEDO.NJEHCDIOBNF.Clone();
		DJEDBDHHHIC = FAGMGGJEEDO.DJEDBDHHHIC;
		GMENJFEMBEO = FAGMGGJEEDO.GMENJFEMBEO;
		AOPMEDKJIOH = FAGMGGJEEDO.AOPMEDKJIOH;
	}

	public override long GetID()
	{
		return AEBGIGLHENM;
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
		if (LGDLOANHHGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LGDLOANHHGP);
		}
		if (NHGJFHDBOKM != DLCIMLGEAID.None)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)NHGJFHDBOKM);
		}
		if (OAEDAFBLDFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OAEDAFBLDFB);
		}
		NJEHCDIOBNF.WriteTo(PIDKCNDGKEF, BLCFLAMHAPK);
		if (LJDFOFDHOKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LJDFOFDHOKE);
		}
		if (LECEFHDHPNI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LECEFHDHPNI);
		}
		if (KEFBMKIPGOP)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(KEFBMKIPGOP);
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
				LGDLOANHHGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AJKNLAIIMND = (DLCIMLGEAID)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				OAEDAFBLDFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				NJEHCDIOBNF.AddEntriesFrom(NJLELAOLJLP, BLCFLAMHAPK);
				break;
			case 56u:
				LJDFOFDHOKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LECEFHDHPNI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				KEFBMKIPGOP = NJLELAOLJLP.ReadBool();
				break;
			}
		}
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
		if (LGDLOANHHGP != 0)
		{
			num ^= LGDLOANHHGP.GetHashCode();
		}
		if (NHGJFHDBOKM != DLCIMLGEAID.None)
		{
			num ^= NHGJFHDBOKM.GetHashCode();
		}
		if (OAEDAFBLDFB != 0)
		{
			num ^= OAEDAFBLDFB.GetHashCode();
		}
		num ^= NJEHCDIOBNF.GetHashCode();
		if (LJDFOFDHOKE != 0)
		{
			num ^= LJDFOFDHOKE.GetHashCode();
		}
		if (LECEFHDHPNI != 0)
		{
			num ^= LECEFHDHPNI.GetHashCode();
		}
		if (KEFBMKIPGOP)
		{
			num ^= KEFBMKIPGOP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CHLEALMPIJP()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CHLEALMPIJP FAGMGGJEEDO)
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
		if (LGDLOANHHGP != FAGMGGJEEDO.LGDLOANHHGP)
		{
			return false;
		}
		if (NHGJFHDBOKM != FAGMGGJEEDO.NHGJFHDBOKM)
		{
			return false;
		}
		if (OAEDAFBLDFB != FAGMGGJEEDO.OAEDAFBLDFB)
		{
			return false;
		}
		if (!NJEHCDIOBNF.Equals(FAGMGGJEEDO.NJEHCDIOBNF))
		{
			return false;
		}
		if (LJDFOFDHOKE != FAGMGGJEEDO.LJDFOFDHOKE)
		{
			return false;
		}
		if (LECEFHDHPNI != FAGMGGJEEDO.LECEFHDHPNI)
		{
			return false;
		}
		if (KEFBMKIPGOP != FAGMGGJEEDO.KEFBMKIPGOP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHLEALMPIJP FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LGDLOANHHGP != 0)
		{
			LGDLOANHHGP = FAGMGGJEEDO.LGDLOANHHGP;
		}
		if (FAGMGGJEEDO.NHGJFHDBOKM != DLCIMLGEAID.None)
		{
			NHGJFHDBOKM = FAGMGGJEEDO.NHGJFHDBOKM;
		}
		if (FAGMGGJEEDO.OAEDAFBLDFB != 0)
		{
			OAEDAFBLDFB = FAGMGGJEEDO.OAEDAFBLDFB;
		}
		NJEHCDIOBNF.Add(FAGMGGJEEDO.NJEHCDIOBNF);
		if (FAGMGGJEEDO.LJDFOFDHOKE != 0)
		{
			LJDFOFDHOKE = FAGMGGJEEDO.LJDFOFDHOKE;
		}
		if (FAGMGGJEEDO.LECEFHDHPNI != 0)
		{
			LECEFHDHPNI = FAGMGGJEEDO.LECEFHDHPNI;
		}
		if (FAGMGGJEEDO.KEFBMKIPGOP)
		{
			KEFBMKIPGOP = FAGMGGJEEDO.KEFBMKIPGOP;
		}
	}
}
