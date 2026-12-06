using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JIPGEIIMFKB : FNJFJGIKAEC, IMessage<JIPGEIIMFKB>, IMessage, IEquatable<JIPGEIIMFKB>, IDeepCloneable<JIPGEIIMFKB>
{
	private static readonly MessageParser<JIPGEIIMFKB> MMNJJHHIGGP = new MessageParser<JIPGEIIMFKB>(() => new JIPGEIIMFKB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AAFLMJLEHCK = 2;

	private uint OPNNHCGJNBJ;

	public const int KPKNHBOFNKJ = 3;

	private string ICBMAKDANBF = "";

	public const int GBJALDAPADH = 4;

	private bool NNBACDDKHEM;

	public const int MDEBBNPGAJJ = 5;

	private uint KLOAJHMENFF;

	public const int EJIBKKDPJJE = 6;

	private uint AEPIEIIFLCA;

	public const int BFGAEDGCJJB = 7;

	private uint INPDDMEOCCO;

	public const int BCFMNMHLNIL = 8;

	private uint KDNPAPDBKBE;

	public const int GCMONOOOCDB = 9;

	private uint CADGKOPNDLA;

	public const int FKICJCAONJK = 10;

	private uint OBBEBFLGFEG;

	public const int IDJHJFOFAGA = 11;

	private string BJNGJICDPDE = "";

	[DebuggerNonUserCode]
	public static MessageParser<JIPGEIIMFKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => JumpListContentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint DPDJOFEMJFE
	{
		get
		{
			return OPNNHCGJNBJ;
		}
		set
		{
			OPNNHCGJNBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool IHPKHPDNOAI
	{
		get
		{
			return NNBACDDKHEM;
		}
		set
		{
			NNBACDDKHEM = value;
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
	public uint MHIFHLKBLDI
	{
		get
		{
			return AEPIEIIFLCA;
		}
		set
		{
			AEPIEIIFLCA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PAACBBMHEOM
	{
		get
		{
			return INPDDMEOCCO;
		}
		set
		{
			INPDDMEOCCO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GKAEAPEEOCK
	{
		get
		{
			return KDNPAPDBKBE;
		}
		set
		{
			KDNPAPDBKBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DJOEIDIIMIK
	{
		get
		{
			return CADGKOPNDLA;
		}
		set
		{
			CADGKOPNDLA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KNJIBOLEPNL
	{
		get
		{
			return OBBEBFLGFEG;
		}
		set
		{
			OBBEBFLGFEG = value;
		}
	}

	[DebuggerNonUserCode]
	public string FEFPCADDDLG
	{
		get
		{
			return BJNGJICDPDE;
		}
		set
		{
			BJNGJICDPDE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MEEEPLDGHBJ => DPDJOFEMJFE;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	public bool NPKCOFJKJOJ => IHPKHPDNOAI;

	public uint IDFIBFNELBG => MIGCHIKPBIL;

	public uint GIEEPMMPKCF => MHIFHLKBLDI;

	public uint KNMNMJJOFFF => PAACBBMHEOM;

	public uint JIJENJDOGMM => GKAEAPEEOCK;

	public uint LPCOBPKLNCO => DJOEIDIIMIK;

	public uint KFFBMPKMLCL => KNJIBOLEPNL;

	public string PLHCMMLOBOE => FEFPCADDDLG;

	[DebuggerNonUserCode]
	public JIPGEIIMFKB Clone()
	{
		return new JIPGEIIMFKB(this);
	}

	[DebuggerNonUserCode]
	public JIPGEIIMFKB(JIPGEIIMFKB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OPNNHCGJNBJ = FAGMGGJEEDO.OPNNHCGJNBJ;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
		NNBACDDKHEM = FAGMGGJEEDO.NNBACDDKHEM;
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
		AEPIEIIFLCA = FAGMGGJEEDO.AEPIEIIFLCA;
		INPDDMEOCCO = FAGMGGJEEDO.INPDDMEOCCO;
		KDNPAPDBKBE = FAGMGGJEEDO.KDNPAPDBKBE;
		CADGKOPNDLA = FAGMGGJEEDO.CADGKOPNDLA;
		OBBEBFLGFEG = FAGMGGJEEDO.OBBEBFLGFEG;
		BJNGJICDPDE = FAGMGGJEEDO.BJNGJICDPDE;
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
				DPDJOFEMJFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				IHPKHPDNOAI = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MHIFHLKBLDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PAACBBMHEOM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				GKAEAPEEOCK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DJOEIDIIMIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				KNJIBOLEPNL = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				FEFPCADDDLG = NJLELAOLJLP.ReadString();
				break;
			}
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
		if (DPDJOFEMJFE != 0)
		{
			num ^= DPDJOFEMJFE.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		if (IHPKHPDNOAI)
		{
			num ^= IHPKHPDNOAI.GetHashCode();
		}
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		if (MHIFHLKBLDI != 0)
		{
			num ^= MHIFHLKBLDI.GetHashCode();
		}
		if (PAACBBMHEOM != 0)
		{
			num ^= PAACBBMHEOM.GetHashCode();
		}
		if (GKAEAPEEOCK != 0)
		{
			num ^= GKAEAPEEOCK.GetHashCode();
		}
		if (DJOEIDIIMIK != 0)
		{
			num ^= DJOEIDIIMIK.GetHashCode();
		}
		if (KNJIBOLEPNL != 0)
		{
			num ^= KNJIBOLEPNL.GetHashCode();
		}
		if (FEFPCADDDLG.Length != 0)
		{
			num ^= FEFPCADDDLG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIPGEIIMFKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DPDJOFEMJFE != 0)
			{
				DPDJOFEMJFE = FAGMGGJEEDO.DPDJOFEMJFE;
			}
			if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
			}
			if (FAGMGGJEEDO.IHPKHPDNOAI)
			{
				IHPKHPDNOAI = FAGMGGJEEDO.IHPKHPDNOAI;
			}
			if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
			{
				MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
			}
			if (FAGMGGJEEDO.MHIFHLKBLDI != 0)
			{
				MHIFHLKBLDI = FAGMGGJEEDO.MHIFHLKBLDI;
			}
			if (FAGMGGJEEDO.PAACBBMHEOM != 0)
			{
				PAACBBMHEOM = FAGMGGJEEDO.PAACBBMHEOM;
			}
			if (FAGMGGJEEDO.GKAEAPEEOCK != 0)
			{
				GKAEAPEEOCK = FAGMGGJEEDO.GKAEAPEEOCK;
			}
			if (FAGMGGJEEDO.DJOEIDIIMIK != 0)
			{
				DJOEIDIIMIK = FAGMGGJEEDO.DJOEIDIIMIK;
			}
			if (FAGMGGJEEDO.KNJIBOLEPNL != 0)
			{
				KNJIBOLEPNL = FAGMGGJEEDO.KNJIBOLEPNL;
			}
			if (FAGMGGJEEDO.FEFPCADDDLG.Length != 0)
			{
				FEFPCADDDLG = FAGMGGJEEDO.FEFPCADDDLG;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JIPGEIIMFKB FAGMGGJEEDO)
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
		if (DPDJOFEMJFE != FAGMGGJEEDO.DPDJOFEMJFE)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		if (IHPKHPDNOAI != FAGMGGJEEDO.IHPKHPDNOAI)
		{
			return false;
		}
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		if (MHIFHLKBLDI != FAGMGGJEEDO.MHIFHLKBLDI)
		{
			return false;
		}
		if (PAACBBMHEOM != FAGMGGJEEDO.PAACBBMHEOM)
		{
			return false;
		}
		if (GKAEAPEEOCK != FAGMGGJEEDO.GKAEAPEEOCK)
		{
			return false;
		}
		if (DJOEIDIIMIK != FAGMGGJEEDO.DJOEIDIIMIK)
		{
			return false;
		}
		if (KNJIBOLEPNL != FAGMGGJEEDO.KNJIBOLEPNL)
		{
			return false;
		}
		if (FEFPCADDDLG != FAGMGGJEEDO.FEFPCADDDLG)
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
	public JIPGEIIMFKB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DPDJOFEMJFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DPDJOFEMJFE);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
		if (IHPKHPDNOAI)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(IHPKHPDNOAI);
		}
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
		if (MHIFHLKBLDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MHIFHLKBLDI);
		}
		if (PAACBBMHEOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PAACBBMHEOM);
		}
		if (GKAEAPEEOCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GKAEAPEEOCK);
		}
		if (DJOEIDIIMIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DJOEIDIIMIK);
		}
		if (KNJIBOLEPNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(KNJIBOLEPNL);
		}
		if (FEFPCADDDLG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(FEFPCADDDLG);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIPGEIIMFKB);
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
		if (DPDJOFEMJFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPDJOFEMJFE);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		if (IHPKHPDNOAI)
		{
			num += 2;
		}
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
		}
		if (MHIFHLKBLDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHIFHLKBLDI);
		}
		if (PAACBBMHEOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAACBBMHEOM);
		}
		if (GKAEAPEEOCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKAEAPEEOCK);
		}
		if (DJOEIDIIMIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJOEIDIIMIK);
		}
		if (KNJIBOLEPNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNJIBOLEPNL);
		}
		if (FEFPCADDDLG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FEFPCADDDLG);
		}
		return num;
	}
}
