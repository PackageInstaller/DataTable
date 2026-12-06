using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GICAIAAJKCK : FNJFJGIKAEC, IMessage<GICAIAAJKCK>, IMessage, IEquatable<GICAIAAJKCK>, IDeepCloneable<GICAIAAJKCK>
{
	private static readonly MessageParser<GICAIAAJKCK> MMNJJHHIGGP = new MessageParser<GICAIAAJKCK>(() => new GICAIAAJKCK());

	public const int GKJAFIJLKJL = 1;

	private uint MOHIJOIBJGP;

	public const int GECCGCEDHHA = 2;

	private uint KIBDODBFGKI;

	public const int DLNCFHAKKHN = 3;

	private static readonly FieldCodec<uint> OCPBIMOLLAO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PAMEFOFNGEK = new RepeatedField<uint>();

	public const int MFDELEIJPIF = 4;

	private static readonly FieldCodec<ulong> NMAFIIFMGNF = FieldCodec.ForUInt64(34u);

	private readonly RepeatedField<ulong> NLPCGKNEDGM = new RepeatedField<ulong>();

	public const int IDJHJFOFAGA = 5;

	private uint BJNGJICDPDE;

	public const int GGOECJMOCLC = 6;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	public const int AFJJAPJDKIG = 8;

	private static readonly FieldCodec<ulong> NPOBKHFKLND = FieldCodec.ForUInt64(66u);

	private readonly RepeatedField<ulong> EDEEKEHJPNL = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<GICAIAAJKCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SquadTalentTreeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IAADGFFKECA
	{
		get
		{
			return MOHIJOIBJGP;
		}
		set
		{
			MOHIJOIBJGP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JCIGEJGDFLN
	{
		get
		{
			return KIBDODBFGKI;
		}
		set
		{
			KIBDODBFGKI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FFDENNKBLOE => PAMEFOFNGEK;

	[DebuggerNonUserCode]
	public RepeatedField<ulong> JPHAGICBCEJ => NLPCGKNEDGM;

	[DebuggerNonUserCode]
	public uint FEFPCADDDLG
	{
		get
		{
			return BJNGJICDPDE;
		}
		set
		{
			BJNGJICDPDE = value;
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
	public RepeatedField<ulong> DHHMCAOGLEP => EDEEKEHJPNL;

	public uint NPPAPPFAGNN => IAADGFFKECA;

	public uint PIHIEJGKPIK => JCIGEJGDFLN;

	public RepeatedField<uint> EKPIKNBPJAN => FFDENNKBLOE;

	public RepeatedField<ulong> FELFHNFGMEN => JPHAGICBCEJ;

	public uint PLHCMMLOBOE => FEFPCADDDLG;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public RepeatedField<ulong> GEAAKLEOAOG => DHHMCAOGLEP;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GICAIAAJKCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IAADGFFKECA != FAGMGGJEEDO.IAADGFFKECA)
		{
			return false;
		}
		if (JCIGEJGDFLN != FAGMGGJEEDO.JCIGEJGDFLN)
		{
			return false;
		}
		if (!PAMEFOFNGEK.Equals(FAGMGGJEEDO.PAMEFOFNGEK))
		{
			return false;
		}
		if (!NLPCGKNEDGM.Equals(FAGMGGJEEDO.NLPCGKNEDGM))
		{
			return false;
		}
		if (FEFPCADDDLG != FAGMGGJEEDO.FEFPCADDDLG)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!EDEEKEHJPNL.Equals(FAGMGGJEEDO.EDEEKEHJPNL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IAADGFFKECA != 0)
		{
			num ^= IAADGFFKECA.GetHashCode();
		}
		if (JCIGEJGDFLN != 0)
		{
			num ^= JCIGEJGDFLN.GetHashCode();
		}
		num ^= PAMEFOFNGEK.GetHashCode();
		num ^= NLPCGKNEDGM.GetHashCode();
		if (FEFPCADDDLG != 0)
		{
			num ^= FEFPCADDDLG.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num ^ EDEEKEHJPNL.GetHashCode();
	}

	public override long GetID()
	{
		return IAADGFFKECA;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IAADGFFKECA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IAADGFFKECA);
		}
		if (JCIGEJGDFLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JCIGEJGDFLN);
		}
		PAMEFOFNGEK.WriteTo(PIDKCNDGKEF, OCPBIMOLLAO);
		NLPCGKNEDGM.WriteTo(PIDKCNDGKEF, NMAFIIFMGNF);
		if (FEFPCADDDLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FEFPCADDDLG);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		EDEEKEHJPNL.WriteTo(PIDKCNDGKEF, NPOBKHFKLND);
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
				IAADGFFKECA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JCIGEJGDFLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				PAMEFOFNGEK.AddEntriesFrom(NJLELAOLJLP, OCPBIMOLLAO);
				break;
			case 32u:
			case 34u:
				NLPCGKNEDGM.AddEntriesFrom(NJLELAOLJLP, NMAFIIFMGNF);
				break;
			case 40u:
				FEFPCADDDLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 64u:
			case 66u:
				EDEEKEHJPNL.AddEntriesFrom(NJLELAOLJLP, NPOBKHFKLND);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GICAIAAJKCK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GICAIAAJKCK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GICAIAAJKCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IAADGFFKECA != 0)
		{
			IAADGFFKECA = FAGMGGJEEDO.IAADGFFKECA;
		}
		if (FAGMGGJEEDO.JCIGEJGDFLN != 0)
		{
			JCIGEJGDFLN = FAGMGGJEEDO.JCIGEJGDFLN;
		}
		PAMEFOFNGEK.Add(FAGMGGJEEDO.PAMEFOFNGEK);
		NLPCGKNEDGM.Add(FAGMGGJEEDO.NLPCGKNEDGM);
		if (FAGMGGJEEDO.FEFPCADDDLG != 0)
		{
			FEFPCADDDLG = FAGMGGJEEDO.FEFPCADDDLG;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		EDEEKEHJPNL.Add(FAGMGGJEEDO.EDEEKEHJPNL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IAADGFFKECA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAADGFFKECA);
		}
		if (JCIGEJGDFLN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCIGEJGDFLN);
		}
		num += PAMEFOFNGEK.CalculateSize(OCPBIMOLLAO);
		num += NLPCGKNEDGM.CalculateSize(NMAFIIFMGNF);
		if (FEFPCADDDLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEFPCADDDLG);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num + EDEEKEHJPNL.CalculateSize(NPOBKHFKLND);
	}

	[DebuggerNonUserCode]
	public GICAIAAJKCK Clone()
	{
		return new GICAIAAJKCK(this);
	}

	[DebuggerNonUserCode]
	public GICAIAAJKCK(GICAIAAJKCK FAGMGGJEEDO)
		: this()
	{
		MOHIJOIBJGP = FAGMGGJEEDO.MOHIJOIBJGP;
		KIBDODBFGKI = FAGMGGJEEDO.KIBDODBFGKI;
		PAMEFOFNGEK = FAGMGGJEEDO.PAMEFOFNGEK.Clone();
		NLPCGKNEDGM = FAGMGGJEEDO.NLPCGKNEDGM.Clone();
		BJNGJICDPDE = FAGMGGJEEDO.BJNGJICDPDE;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		EDEEKEHJPNL = FAGMGGJEEDO.EDEEKEHJPNL.Clone();
	}
}
