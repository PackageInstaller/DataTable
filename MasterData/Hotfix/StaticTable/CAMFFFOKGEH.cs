using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CAMFFFOKGEH : FNJFJGIKAEC, IMessage<CAMFFFOKGEH>, IMessage, IEquatable<CAMFFFOKGEH>, IDeepCloneable<CAMFFFOKGEH>
{
	private static readonly MessageParser<CAMFFFOKGEH> MMNJJHHIGGP = new MessageParser<CAMFFFOKGEH>(() => new CAMFFFOKGEH());

	public const int MEKHACHLAGF = 1;

	private uint MNLDCBAGAKL;

	public const int CLJOAFDMCBB = 2;

	private uint DBGAODFHNAA;

	public const int HLMHIFBDCHN = 3;

	private uint KBEPEIOFOJL;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PPPLJNOFOCB = 5;

	private static readonly FieldCodec<string> BPDMELOICOE = FieldCodec.ForString(42u);

	private readonly RepeatedField<string> JFFLAOLHPJG = new RepeatedField<string>();

	public const int HBGOFNHFGNK = 6;

	private string IJLNFFBALJC = "";

	public const int KLCJMIIPCIC = 7;

	private uint ANGLNHPKLGM;

	[DebuggerNonUserCode]
	public static MessageParser<CAMFFFOKGEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySelfieActionReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LJEJOEMNIPO
	{
		get
		{
			return MNLDCBAGAKL;
		}
		set
		{
			MNLDCBAGAKL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLIEGIBHCGJ
	{
		get
		{
			return DBGAODFHNAA;
		}
		set
		{
			DBGAODFHNAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OCNCKBBJNLP
	{
		get
		{
			return KBEPEIOFOJL;
		}
		set
		{
			KBEPEIOFOJL = value;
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
	public RepeatedField<string> LDICGGIPEOF => JFFLAOLHPJG;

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
	public uint BBEMADFJCNO
	{
		get
		{
			return ANGLNHPKLGM;
		}
		set
		{
			ANGLNHPKLGM = value;
		}
	}

	public uint GEFBMLGCNOA => LJEJOEMNIPO;

	public uint OLJKGCBCGJN => BLIEGIBHCGJ;

	public uint KGJAJFPHMLP => OCNCKBBJNLP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<string> DKFBIEBJFDN => LDICGGIPEOF;

	public string HJANMMINPGN => GPCAEFFCAME;

	public uint FIKGBNBAOAI => BBEMADFJCNO;

	[DebuggerNonUserCode]
	public CAMFFFOKGEH(CAMFFFOKGEH FAGMGGJEEDO)
		: this()
	{
		MNLDCBAGAKL = FAGMGGJEEDO.MNLDCBAGAKL;
		DBGAODFHNAA = FAGMGGJEEDO.DBGAODFHNAA;
		KBEPEIOFOJL = FAGMGGJEEDO.KBEPEIOFOJL;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JFFLAOLHPJG = FAGMGGJEEDO.JFFLAOLHPJG.Clone();
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		ANGLNHPKLGM = FAGMGGJEEDO.ANGLNHPKLGM;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CAMFFFOKGEH()
	{
	}

	[DebuggerNonUserCode]
	public CAMFFFOKGEH Clone()
	{
		return new CAMFFFOKGEH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LJEJOEMNIPO != 0)
		{
			num ^= LJEJOEMNIPO.GetHashCode();
		}
		if (BLIEGIBHCGJ != 0)
		{
			num ^= BLIEGIBHCGJ.GetHashCode();
		}
		if (OCNCKBBJNLP != 0)
		{
			num ^= OCNCKBBJNLP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= JFFLAOLHPJG.GetHashCode();
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (BBEMADFJCNO != 0)
		{
			num ^= BBEMADFJCNO.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return LJEJOEMNIPO;
	}

	[DebuggerNonUserCode]
	public bool Equals(CAMFFFOKGEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LJEJOEMNIPO != FAGMGGJEEDO.LJEJOEMNIPO)
		{
			return false;
		}
		if (BLIEGIBHCGJ != FAGMGGJEEDO.BLIEGIBHCGJ)
		{
			return false;
		}
		if (OCNCKBBJNLP != FAGMGGJEEDO.OCNCKBBJNLP)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!JFFLAOLHPJG.Equals(FAGMGGJEEDO.JFFLAOLHPJG))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (BBEMADFJCNO != FAGMGGJEEDO.BBEMADFJCNO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LJEJOEMNIPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJEJOEMNIPO);
		}
		if (BLIEGIBHCGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLIEGIBHCGJ);
		}
		if (OCNCKBBJNLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OCNCKBBJNLP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += JFFLAOLHPJG.CalculateSize(BPDMELOICOE);
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (BBEMADFJCNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBEMADFJCNO);
		}
		return num;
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
				LJEJOEMNIPO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BLIEGIBHCGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OCNCKBBJNLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 42u:
				JFFLAOLHPJG.AddEntriesFrom(NJLELAOLJLP, BPDMELOICOE);
				break;
			case 50u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				BBEMADFJCNO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAMFFFOKGEH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LJEJOEMNIPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LJEJOEMNIPO);
		}
		if (BLIEGIBHCGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLIEGIBHCGJ);
		}
		if (OCNCKBBJNLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OCNCKBBJNLP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		JFFLAOLHPJG.WriteTo(PIDKCNDGKEF, BPDMELOICOE);
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (BBEMADFJCNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(BBEMADFJCNO);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAMFFFOKGEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LJEJOEMNIPO != 0)
		{
			LJEJOEMNIPO = FAGMGGJEEDO.LJEJOEMNIPO;
		}
		if (FAGMGGJEEDO.BLIEGIBHCGJ != 0)
		{
			BLIEGIBHCGJ = FAGMGGJEEDO.BLIEGIBHCGJ;
		}
		if (FAGMGGJEEDO.OCNCKBBJNLP != 0)
		{
			OCNCKBBJNLP = FAGMGGJEEDO.OCNCKBBJNLP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		JFFLAOLHPJG.Add(FAGMGGJEEDO.JFFLAOLHPJG);
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.BBEMADFJCNO != 0)
		{
			BBEMADFJCNO = FAGMGGJEEDO.BBEMADFJCNO;
		}
	}
}
