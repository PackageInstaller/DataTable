using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FKJHOOFHHAE : FNJFJGIKAEC, IMessage<FKJHOOFHHAE>, IMessage, IEquatable<FKJHOOFHHAE>, IDeepCloneable<FKJHOOFHHAE>
{
	private static readonly MessageParser<FKJHOOFHHAE> MMNJJHHIGGP = new MessageParser<FKJHOOFHHAE>(() => new FKJHOOFHHAE());

	public const int OAGMJJIGLHF = 1;

	private uint EMPOALIKOMG;

	public const int ILODPIGIPJP = 2;

	private string APMJGIGHIMF = "";

	public const int GHPLEHIOGKO = 3;

	private uint MENPNNIPDNJ;

	public const int FINFIKPNLKP = 4;

	private bool CJEELHDDOCJ;

	public const int FPHOAPANIHC = 5;

	private int POPDACDONAC;

	public const int OOKFLDGBEJH = 6;

	private int BPBEJINANDP;

	public const int KGHILKFEHDJ = 7;

	private int HHHBIIPCIKI;

	public const int ILHHDPPGMBD = 8;

	private int KLECMPGFKMD;

	[DebuggerNonUserCode]
	public static MessageParser<FKJHOOFHHAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalBuffReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public string JKHLOJHBMDD
	{
		get
		{
			return APMJGIGHIMF;
		}
		set
		{
			APMJGIGHIMF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EFJHHNBNDHC
	{
		get
		{
			return MENPNNIPDNJ;
		}
		set
		{
			MENPNNIPDNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MNPBFIGBCDO
	{
		get
		{
			return CJEELHDDOCJ;
		}
		set
		{
			CJEELHDDOCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EIJHCFIFEOE
	{
		get
		{
			return POPDACDONAC;
		}
		set
		{
			POPDACDONAC = value;
		}
	}

	[DebuggerNonUserCode]
	public int MOMDNMIEKKE
	{
		get
		{
			return BPBEJINANDP;
		}
		set
		{
			BPBEJINANDP = value;
		}
	}

	[DebuggerNonUserCode]
	public int PNKOHEKIGCP
	{
		get
		{
			return HHHBIIPCIKI;
		}
		set
		{
			HHHBIIPCIKI = value;
		}
	}

	[DebuggerNonUserCode]
	public int ICEANNMBOCO
	{
		get
		{
			return KLECMPGFKMD;
		}
		set
		{
			KLECMPGFKMD = value;
		}
	}

	public uint MOELFJNGPDD => MCECGOJNAPA;

	public string MFDGJNDEAPN => JKHLOJHBMDD;

	public uint MCJJDDBIOCH => EFJHHNBNDHC;

	public bool KPJPHFAIIAN => MNPBFIGBCDO;

	public int BGHNGDJOPPC => EIJHCFIFEOE;

	public int MLFAICGELIL => MOMDNMIEKKE;

	public int MOJFFFDCIOM => PNKOHEKIGCP;

	public int BJLEOIPFPBO => ICEANNMBOCO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (JKHLOJHBMDD.Length != 0)
		{
			num ^= JKHLOJHBMDD.GetHashCode();
		}
		if (EFJHHNBNDHC != 0)
		{
			num ^= EFJHHNBNDHC.GetHashCode();
		}
		if (MNPBFIGBCDO)
		{
			num ^= MNPBFIGBCDO.GetHashCode();
		}
		if (EIJHCFIFEOE != 0)
		{
			num ^= EIJHCFIFEOE.GetHashCode();
		}
		if (MOMDNMIEKKE != 0)
		{
			num ^= MOMDNMIEKKE.GetHashCode();
		}
		if (PNKOHEKIGCP != 0)
		{
			num ^= PNKOHEKIGCP.GetHashCode();
		}
		if (ICEANNMBOCO != 0)
		{
			num ^= ICEANNMBOCO.GetHashCode();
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
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				JKHLOJHBMDD = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				EFJHHNBNDHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MNPBFIGBCDO = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				EIJHCFIFEOE = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				MOMDNMIEKKE = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				PNKOHEKIGCP = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				ICEANNMBOCO = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FKJHOOFHHAE(FKJHOOFHHAE FAGMGGJEEDO)
		: this()
	{
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		APMJGIGHIMF = FAGMGGJEEDO.APMJGIGHIMF;
		MENPNNIPDNJ = FAGMGGJEEDO.MENPNNIPDNJ;
		CJEELHDDOCJ = FAGMGGJEEDO.CJEELHDDOCJ;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
		BPBEJINANDP = FAGMGGJEEDO.BPBEJINANDP;
		HHHBIIPCIKI = FAGMGGJEEDO.HHHBIIPCIKI;
		KLECMPGFKMD = FAGMGGJEEDO.KLECMPGFKMD;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKJHOOFHHAE);
	}

	[DebuggerNonUserCode]
	public bool Equals(FKJHOOFHHAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (JKHLOJHBMDD != FAGMGGJEEDO.JKHLOJHBMDD)
		{
			return false;
		}
		if (EFJHHNBNDHC != FAGMGGJEEDO.EFJHHNBNDHC)
		{
			return false;
		}
		if (MNPBFIGBCDO != FAGMGGJEEDO.MNPBFIGBCDO)
		{
			return false;
		}
		if (EIJHCFIFEOE != FAGMGGJEEDO.EIJHCFIFEOE)
		{
			return false;
		}
		if (MOMDNMIEKKE != FAGMGGJEEDO.MOMDNMIEKKE)
		{
			return false;
		}
		if (PNKOHEKIGCP != FAGMGGJEEDO.PNKOHEKIGCP)
		{
			return false;
		}
		if (ICEANNMBOCO != FAGMGGJEEDO.ICEANNMBOCO)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return MCECGOJNAPA;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (JKHLOJHBMDD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JKHLOJHBMDD);
		}
		if (EFJHHNBNDHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFJHHNBNDHC);
		}
		if (MNPBFIGBCDO)
		{
			num += 2;
		}
		if (EIJHCFIFEOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EIJHCFIFEOE);
		}
		if (MOMDNMIEKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MOMDNMIEKKE);
		}
		if (PNKOHEKIGCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PNKOHEKIGCP);
		}
		if (ICEANNMBOCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ICEANNMBOCO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FKJHOOFHHAE Clone()
	{
		return new FKJHOOFHHAE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FKJHOOFHHAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.JKHLOJHBMDD.Length != 0)
			{
				JKHLOJHBMDD = FAGMGGJEEDO.JKHLOJHBMDD;
			}
			if (FAGMGGJEEDO.EFJHHNBNDHC != 0)
			{
				EFJHHNBNDHC = FAGMGGJEEDO.EFJHHNBNDHC;
			}
			if (FAGMGGJEEDO.MNPBFIGBCDO)
			{
				MNPBFIGBCDO = FAGMGGJEEDO.MNPBFIGBCDO;
			}
			if (FAGMGGJEEDO.EIJHCFIFEOE != 0)
			{
				EIJHCFIFEOE = FAGMGGJEEDO.EIJHCFIFEOE;
			}
			if (FAGMGGJEEDO.MOMDNMIEKKE != 0)
			{
				MOMDNMIEKKE = FAGMGGJEEDO.MOMDNMIEKKE;
			}
			if (FAGMGGJEEDO.PNKOHEKIGCP != 0)
			{
				PNKOHEKIGCP = FAGMGGJEEDO.PNKOHEKIGCP;
			}
			if (FAGMGGJEEDO.ICEANNMBOCO != 0)
			{
				ICEANNMBOCO = FAGMGGJEEDO.ICEANNMBOCO;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (JKHLOJHBMDD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(JKHLOJHBMDD);
		}
		if (EFJHHNBNDHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EFJHHNBNDHC);
		}
		if (MNPBFIGBCDO)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(MNPBFIGBCDO);
		}
		if (EIJHCFIFEOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(EIJHCFIFEOE);
		}
		if (MOMDNMIEKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(MOMDNMIEKKE);
		}
		if (PNKOHEKIGCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(PNKOHEKIGCP);
		}
		if (ICEANNMBOCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(ICEANNMBOCO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FKJHOOFHHAE()
	{
	}
}
