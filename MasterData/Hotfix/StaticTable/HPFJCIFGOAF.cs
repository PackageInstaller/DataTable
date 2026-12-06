using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HPFJCIFGOAF : FNJFJGIKAEC, IMessage<HPFJCIFGOAF>, IMessage, IEquatable<HPFJCIFGOAF>, IDeepCloneable<HPFJCIFGOAF>
{
	private static readonly MessageParser<HPFJCIFGOAF> MMNJJHHIGGP = new MessageParser<HPFJCIFGOAF>(() => new HPFJCIFGOAF());

	public const int LJNICNJBOMH = 1;

	private uint LJMHJANAINF;

	public const int CAGBDCFIJBJ = 2;

	private uint HEJFCIHMCHG;

	public const int NIIONJHDINK = 3;

	private static readonly FieldCodec<uint> GLGONNHKPJE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PAKHBKBAFBN = new RepeatedField<uint>();

	public const int BNBJPNEDLKD = 4;

	private uint DNLPJJOMKAB;

	public const int KBCJEHBLHAK = 5;

	private uint DKDKIKMKAJP;

	public const int OIOIAIJKDPD = 6;

	private uint PBIAOLFIJOP;

	public const int MABBEHKBHNL = 7;

	private uint HLBOAFNCONF;

	public const int AFNKJDFKIDG = 8;

	private uint COADAFIBOJN;

	public const int PJMBPKPFAKA = 9;

	private bool BJKBPFDFCNG;

	[DebuggerNonUserCode]
	public static MessageParser<HPFJCIFGOAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PartsListReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FEFAFNNJBJD
	{
		get
		{
			return LJMHJANAINF;
		}
		set
		{
			LJMHJANAINF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJBHLDKGPEO
	{
		get
		{
			return HEJFCIHMCHG;
		}
		set
		{
			HEJFCIHMCHG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HLENHFPIGJE => PAKHBKBAFBN;

	[DebuggerNonUserCode]
	public uint HPIFEMHEEMJ
	{
		get
		{
			return DNLPJJOMKAB;
		}
		set
		{
			DNLPJJOMKAB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MHLBFDCIHJG
	{
		get
		{
			return DKDKIKMKAJP;
		}
		set
		{
			DKDKIKMKAJP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBOCMGIHOJL
	{
		get
		{
			return HLBOAFNCONF;
		}
		set
		{
			HLBOAFNCONF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HAGOLPHIIIC
	{
		get
		{
			return COADAFIBOJN;
		}
		set
		{
			COADAFIBOJN = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AMEAPIPGBAK
	{
		get
		{
			return BJKBPFDFCNG;
		}
		set
		{
			BJKBPFDFCNG = value;
		}
	}

	public uint NLAPNGKEJNJ => FEFAFNNJBJD;

	public uint KOBNLBNFJHA => FJBHLDKGPEO;

	public RepeatedField<uint> LMCOACNPLMM => HLENHFPIGJE;

	public uint BGCNNINBNOJ => HPIFEMHEEMJ;

	public uint MJBHKKOHIMM => MHLBFDCIHJG;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint KMCKMINCOFJ => MBOCMGIHOJL;

	public uint HPCJHAGGGNI => HAGOLPHIIIC;

	public bool CLLFEDBAJNE => AMEAPIPGBAK;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPFJCIFGOAF);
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
				FEFAFNNJBJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FJBHLDKGPEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				PAKHBKBAFBN.AddEntriesFrom(NJLELAOLJLP, GLGONNHKPJE);
				break;
			case 32u:
				HPIFEMHEEMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MHLBFDCIHJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MBOCMGIHOJL = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				HAGOLPHIIIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				AMEAPIPGBAK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	public override long GetID()
	{
		return FEFAFNNJBJD;
	}

	[DebuggerNonUserCode]
	public HPFJCIFGOAF()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FEFAFNNJBJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FEFAFNNJBJD);
		}
		if (FJBHLDKGPEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FJBHLDKGPEO);
		}
		PAKHBKBAFBN.WriteTo(PIDKCNDGKEF, GLGONNHKPJE);
		if (HPIFEMHEEMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HPIFEMHEEMJ);
		}
		if (MHLBFDCIHJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MHLBFDCIHJG);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (MBOCMGIHOJL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MBOCMGIHOJL);
		}
		if (HAGOLPHIIIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HAGOLPHIIIC);
		}
		if (AMEAPIPGBAK)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(AMEAPIPGBAK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPFJCIFGOAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FEFAFNNJBJD != 0)
			{
				FEFAFNNJBJD = FAGMGGJEEDO.FEFAFNNJBJD;
			}
			if (FAGMGGJEEDO.FJBHLDKGPEO != 0)
			{
				FJBHLDKGPEO = FAGMGGJEEDO.FJBHLDKGPEO;
			}
			PAKHBKBAFBN.Add(FAGMGGJEEDO.PAKHBKBAFBN);
			if (FAGMGGJEEDO.HPIFEMHEEMJ != 0)
			{
				HPIFEMHEEMJ = FAGMGGJEEDO.HPIFEMHEEMJ;
			}
			if (FAGMGGJEEDO.MHLBFDCIHJG != 0)
			{
				MHLBFDCIHJG = FAGMGGJEEDO.MHLBFDCIHJG;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.MBOCMGIHOJL != 0)
			{
				MBOCMGIHOJL = FAGMGGJEEDO.MBOCMGIHOJL;
			}
			if (FAGMGGJEEDO.HAGOLPHIIIC != 0)
			{
				HAGOLPHIIIC = FAGMGGJEEDO.HAGOLPHIIIC;
			}
			if (FAGMGGJEEDO.AMEAPIPGBAK)
			{
				AMEAPIPGBAK = FAGMGGJEEDO.AMEAPIPGBAK;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FEFAFNNJBJD != 0)
		{
			num ^= FEFAFNNJBJD.GetHashCode();
		}
		if (FJBHLDKGPEO != 0)
		{
			num ^= FJBHLDKGPEO.GetHashCode();
		}
		num ^= PAKHBKBAFBN.GetHashCode();
		if (HPIFEMHEEMJ != 0)
		{
			num ^= HPIFEMHEEMJ.GetHashCode();
		}
		if (MHLBFDCIHJG != 0)
		{
			num ^= MHLBFDCIHJG.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (MBOCMGIHOJL != 0)
		{
			num ^= MBOCMGIHOJL.GetHashCode();
		}
		if (HAGOLPHIIIC != 0)
		{
			num ^= HAGOLPHIIIC.GetHashCode();
		}
		if (AMEAPIPGBAK)
		{
			num ^= AMEAPIPGBAK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HPFJCIFGOAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FEFAFNNJBJD != FAGMGGJEEDO.FEFAFNNJBJD)
		{
			return false;
		}
		if (FJBHLDKGPEO != FAGMGGJEEDO.FJBHLDKGPEO)
		{
			return false;
		}
		if (!PAKHBKBAFBN.Equals(FAGMGGJEEDO.PAKHBKBAFBN))
		{
			return false;
		}
		if (HPIFEMHEEMJ != FAGMGGJEEDO.HPIFEMHEEMJ)
		{
			return false;
		}
		if (MHLBFDCIHJG != FAGMGGJEEDO.MHLBFDCIHJG)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (MBOCMGIHOJL != FAGMGGJEEDO.MBOCMGIHOJL)
		{
			return false;
		}
		if (HAGOLPHIIIC != FAGMGGJEEDO.HAGOLPHIIIC)
		{
			return false;
		}
		if (AMEAPIPGBAK != FAGMGGJEEDO.AMEAPIPGBAK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HPFJCIFGOAF(HPFJCIFGOAF FAGMGGJEEDO)
		: this()
	{
		LJMHJANAINF = FAGMGGJEEDO.LJMHJANAINF;
		HEJFCIHMCHG = FAGMGGJEEDO.HEJFCIHMCHG;
		PAKHBKBAFBN = FAGMGGJEEDO.PAKHBKBAFBN.Clone();
		DNLPJJOMKAB = FAGMGGJEEDO.DNLPJJOMKAB;
		DKDKIKMKAJP = FAGMGGJEEDO.DKDKIKMKAJP;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		HLBOAFNCONF = FAGMGGJEEDO.HLBOAFNCONF;
		COADAFIBOJN = FAGMGGJEEDO.COADAFIBOJN;
		BJKBPFDFCNG = FAGMGGJEEDO.BJKBPFDFCNG;
	}

	[DebuggerNonUserCode]
	public HPFJCIFGOAF Clone()
	{
		return new HPFJCIFGOAF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FEFAFNNJBJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FEFAFNNJBJD);
		}
		if (FJBHLDKGPEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJBHLDKGPEO);
		}
		num += PAKHBKBAFBN.CalculateSize(GLGONNHKPJE);
		if (HPIFEMHEEMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HPIFEMHEEMJ);
		}
		if (MHLBFDCIHJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHLBFDCIHJG);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (MBOCMGIHOJL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBOCMGIHOJL);
		}
		if (HAGOLPHIIIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HAGOLPHIIIC);
		}
		if (AMEAPIPGBAK)
		{
			num += 2;
		}
		return num;
	}
}
