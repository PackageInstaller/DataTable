using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LAGFIHBLOBI : FNJFJGIKAEC, IMessage<LAGFIHBLOBI>, IMessage, IEquatable<LAGFIHBLOBI>, IDeepCloneable<LAGFIHBLOBI>
{
	private static readonly MessageParser<LAGFIHBLOBI> MMNJJHHIGGP = new MessageParser<LAGFIHBLOBI>(() => new LAGFIHBLOBI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FGLNKOMNFAA = 2;

	private string FCOJBMPHJFD = "";

	public const int LLDAELEDCPI = 3;

	private static readonly FieldCodec<string> IOGJFNHLKAI = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> INFLPFPOAOP = new RepeatedField<string>();

	public const int JJPCGMOCPEN = 4;

	private string HHBILMIFPBH = "";

	public const int ILGNCEKLDCI = 5;

	private uint JNLKMFNAODC;

	public const int LJNICNJBOMH = 6;

	private static readonly FieldCodec<uint> DDPNFNCDFGL = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LJMHJANAINF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LAGFIHBLOBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaClothesBackgroundReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string CLEPCENDDDA
	{
		get
		{
			return FCOJBMPHJFD;
		}
		set
		{
			FCOJBMPHJFD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> EIDODBDDEIE => INFLPFPOAOP;

	[DebuggerNonUserCode]
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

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
	public RepeatedField<uint> FEFAFNNJBJD => LJMHJANAINF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string DOBECFGDNCH => CLEPCENDDDA;

	public RepeatedField<string> DOHENJNBHGB => EIDODBDDEIE;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	public uint NFNNCOGKONI => LCGJGHODNLB;

	public RepeatedField<uint> NLAPNGKEJNJ => FEFAFNNJBJD;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAGFIHBLOBI);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CLEPCENDDDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CLEPCENDDDA);
		}
		INFLPFPOAOP.WriteTo(PIDKCNDGKEF, IOGJFNHLKAI);
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
		if (LCGJGHODNLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LCGJGHODNLB);
		}
		LJMHJANAINF.WriteTo(PIDKCNDGKEF, DDPNFNCDFGL);
	}

	[DebuggerNonUserCode]
	public LAGFIHBLOBI(LAGFIHBLOBI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FCOJBMPHJFD = FAGMGGJEEDO.FCOJBMPHJFD;
		INFLPFPOAOP = FAGMGGJEEDO.INFLPFPOAOP.Clone();
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
		JNLKMFNAODC = FAGMGGJEEDO.JNLKMFNAODC;
		LJMHJANAINF = FAGMGGJEEDO.LJMHJANAINF.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LAGFIHBLOBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CLEPCENDDDA.Length != 0)
			{
				CLEPCENDDDA = FAGMGGJEEDO.CLEPCENDDDA;
			}
			INFLPFPOAOP.Add(FAGMGGJEEDO.INFLPFPOAOP);
			if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
			{
				PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
			}
			if (FAGMGGJEEDO.LCGJGHODNLB != 0)
			{
				LCGJGHODNLB = FAGMGGJEEDO.LCGJGHODNLB;
			}
			LJMHJANAINF.Add(FAGMGGJEEDO.LJMHJANAINF);
		}
	}

	[DebuggerNonUserCode]
	public LAGFIHBLOBI()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(LAGFIHBLOBI FAGMGGJEEDO)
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
		if (CLEPCENDDDA != FAGMGGJEEDO.CLEPCENDDDA)
		{
			return false;
		}
		if (!INFLPFPOAOP.Equals(FAGMGGJEEDO.INFLPFPOAOP))
		{
			return false;
		}
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		if (LCGJGHODNLB != FAGMGGJEEDO.LCGJGHODNLB)
		{
			return false;
		}
		if (!LJMHJANAINF.Equals(FAGMGGJEEDO.LJMHJANAINF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CLEPCENDDDA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CLEPCENDDDA);
		}
		num += INFLPFPOAOP.CalculateSize(IOGJFNHLKAI);
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		if (LCGJGHODNLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCGJGHODNLB);
		}
		return num + LJMHJANAINF.CalculateSize(DDPNFNCDFGL);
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
				CLEPCENDDDA = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				INFLPFPOAOP.AddEntriesFrom(NJLELAOLJLP, IOGJFNHLKAI);
				break;
			case 34u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				LCGJGHODNLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				LJMHJANAINF.AddEntriesFrom(NJLELAOLJLP, DDPNFNCDFGL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LAGFIHBLOBI Clone()
	{
		return new LAGFIHBLOBI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CLEPCENDDDA.Length != 0)
		{
			num ^= CLEPCENDDDA.GetHashCode();
		}
		num ^= INFLPFPOAOP.GetHashCode();
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		if (LCGJGHODNLB != 0)
		{
			num ^= LCGJGHODNLB.GetHashCode();
		}
		return num ^ LJMHJANAINF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
