using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JBBLHKOHMPF : FNJFJGIKAEC, IMessage<JBBLHKOHMPF>, IMessage, IEquatable<JBBLHKOHMPF>, IDeepCloneable<JBBLHKOHMPF>
{
	private static readonly MessageParser<JBBLHKOHMPF> MMNJJHHIGGP = new MessageParser<JBBLHKOHMPF>(() => new JBBLHKOHMPF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int EIBNJCDKFLB = 4;

	private uint KMDNFAAHNIH;

	public const int ONOHHBBPDMG = 5;

	private static readonly FieldCodec<uint> NEOHKMGLMAA = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> OJPAIPCCBAA = new RepeatedField<uint>();

	public const int PFNBDLJCNEF = 6;

	private static readonly FieldCodec<uint> LHEENKMAIOM = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> JFODHCBJLDJ = new RepeatedField<uint>();

	public const int FDDONMCJBNE = 7;

	private static readonly FieldCodec<int> NINFJNHLOPC = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> NEJNLPHKCNE = new RepeatedField<int>();

	public const int PJBPJMPBJGL = 8;

	private int JJPCBHMMJEJ;

	public const int HBICBHLMMNN = 9;

	private uint HCFDCJAGION;

	[DebuggerNonUserCode]
	public static MessageParser<JBBLHKOHMPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NMoodDefinitionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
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
	public uint LHJJEBANGKI
	{
		get
		{
			return KMDNFAAHNIH;
		}
		set
		{
			KMDNFAAHNIH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CHGPKLPIOLG => OJPAIPCCBAA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> FDDCEOPCIDA => JFODHCBJLDJ;

	[DebuggerNonUserCode]
	public RepeatedField<int> GMPCMLKEEEB => NEJNLPHKCNE;

	[DebuggerNonUserCode]
	public int HPDKHEDKEFP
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

	[DebuggerNonUserCode]
	public uint OLDDFFCJHHO
	{
		get
		{
			return HCFDCJAGION;
		}
		set
		{
			HCFDCJAGION = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint FAJBGOLODJG => LHJJEBANGKI;

	public RepeatedField<uint> DHKBIKLGEEO => CHGPKLPIOLG;

	public RepeatedField<uint> PIHMCGALGGN => FDDCEOPCIDA;

	public RepeatedField<int> CIFHDPKIFCE => GMPCMLKEEEB;

	public int BELBFACBIAH => HPDKHEDKEFP;

	public uint KKCJNNJLHDG => OLDDFFCJHHO;

	[DebuggerNonUserCode]
	public void MergeFrom(JBBLHKOHMPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			if (FAGMGGJEEDO.LHJJEBANGKI != 0)
			{
				LHJJEBANGKI = FAGMGGJEEDO.LHJJEBANGKI;
			}
			OJPAIPCCBAA.Add(FAGMGGJEEDO.OJPAIPCCBAA);
			JFODHCBJLDJ.Add(FAGMGGJEEDO.JFODHCBJLDJ);
			NEJNLPHKCNE.Add(FAGMGGJEEDO.NEJNLPHKCNE);
			if (FAGMGGJEEDO.HPDKHEDKEFP != 0)
			{
				HPDKHEDKEFP = FAGMGGJEEDO.HPDKHEDKEFP;
			}
			if (FAGMGGJEEDO.OLDDFFCJHHO != 0)
			{
				OLDDFFCJHHO = FAGMGGJEEDO.OLDDFFCJHHO;
			}
		}
	}

	[DebuggerNonUserCode]
	public JBBLHKOHMPF()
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (LHJJEBANGKI != 0)
		{
			num ^= LHJJEBANGKI.GetHashCode();
		}
		num ^= OJPAIPCCBAA.GetHashCode();
		num ^= JFODHCBJLDJ.GetHashCode();
		num ^= NEJNLPHKCNE.GetHashCode();
		if (HPDKHEDKEFP != 0)
		{
			num ^= HPDKHEDKEFP.GetHashCode();
		}
		if (OLDDFFCJHHO != 0)
		{
			num ^= OLDDFFCJHHO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (LHJJEBANGKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LHJJEBANGKI);
		}
		OJPAIPCCBAA.WriteTo(PIDKCNDGKEF, NEOHKMGLMAA);
		JFODHCBJLDJ.WriteTo(PIDKCNDGKEF, LHEENKMAIOM);
		NEJNLPHKCNE.WriteTo(PIDKCNDGKEF, NINFJNHLOPC);
		if (HPDKHEDKEFP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(HPDKHEDKEFP);
		}
		if (OLDDFFCJHHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OLDDFFCJHHO);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JBBLHKOHMPF Clone()
	{
		return new JBBLHKOHMPF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JBBLHKOHMPF FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (LHJJEBANGKI != FAGMGGJEEDO.LHJJEBANGKI)
		{
			return false;
		}
		if (!OJPAIPCCBAA.Equals(FAGMGGJEEDO.OJPAIPCCBAA))
		{
			return false;
		}
		if (!JFODHCBJLDJ.Equals(FAGMGGJEEDO.JFODHCBJLDJ))
		{
			return false;
		}
		if (!NEJNLPHKCNE.Equals(FAGMGGJEEDO.NEJNLPHKCNE))
		{
			return false;
		}
		if (HPDKHEDKEFP != FAGMGGJEEDO.HPDKHEDKEFP)
		{
			return false;
		}
		if (OLDDFFCJHHO != FAGMGGJEEDO.OLDDFFCJHHO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JBBLHKOHMPF);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (LHJJEBANGKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHJJEBANGKI);
		}
		num += OJPAIPCCBAA.CalculateSize(NEOHKMGLMAA);
		num += JFODHCBJLDJ.CalculateSize(LHEENKMAIOM);
		num += NEJNLPHKCNE.CalculateSize(NINFJNHLOPC);
		if (HPDKHEDKEFP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPDKHEDKEFP);
		}
		if (OLDDFFCJHHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLDDFFCJHHO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JBBLHKOHMPF(JBBLHKOHMPF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		KMDNFAAHNIH = FAGMGGJEEDO.KMDNFAAHNIH;
		OJPAIPCCBAA = FAGMGGJEEDO.OJPAIPCCBAA.Clone();
		JFODHCBJLDJ = FAGMGGJEEDO.JFODHCBJLDJ.Clone();
		NEJNLPHKCNE = FAGMGGJEEDO.NEJNLPHKCNE.Clone();
		JJPCBHMMJEJ = FAGMGGJEEDO.JJPCBHMMJEJ;
		HCFDCJAGION = FAGMGGJEEDO.HCFDCJAGION;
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				LHJJEBANGKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				OJPAIPCCBAA.AddEntriesFrom(NJLELAOLJLP, NEOHKMGLMAA);
				break;
			case 48u:
			case 50u:
				JFODHCBJLDJ.AddEntriesFrom(NJLELAOLJLP, LHEENKMAIOM);
				break;
			case 56u:
			case 58u:
				NEJNLPHKCNE.AddEntriesFrom(NJLELAOLJLP, NINFJNHLOPC);
				break;
			case 64u:
				HPDKHEDKEFP = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
				OLDDFFCJHHO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
