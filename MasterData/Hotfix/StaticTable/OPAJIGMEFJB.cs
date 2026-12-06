using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OPAJIGMEFJB : FNJFJGIKAEC, IMessage<OPAJIGMEFJB>, IMessage, IEquatable<OPAJIGMEFJB>, IDeepCloneable<OPAJIGMEFJB>
{
	private static readonly MessageParser<OPAJIGMEFJB> MMNJJHHIGGP = new MessageParser<OPAJIGMEFJB>(() => new OPAJIGMEFJB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BLBFINJGBCH = 2;

	private string GFGIOBEPGDA = "";

	public const int FIEJNCGKHBM = 3;

	private string BJEGIONIMCE = "";

	public const int BKCDBOFMIDJ = 4;

	private int IEFPILIKGCE;

	public const int ICLOGPJPJNF = 5;

	private string JIOPOJFNLGN = "";

	public const int GDEHBHJEBGK = 6;

	private string HPJMPOCHHBG = "";

	public const int CDHAHFHMKMJ = 7;

	private string KAEDFKPDEKH = "";

	public const int HBGOFNHFGNK = 8;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<OPAJIGMEFJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleEnergyPropReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string HLBDOICPBKM
	{
		get
		{
			return GFGIOBEPGDA;
		}
		set
		{
			GFGIOBEPGDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NHPPCBMOBAP
	{
		get
		{
			return BJEGIONIMCE;
		}
		set
		{
			BJEGIONIMCE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int MPGDGALNHOB
	{
		get
		{
			return IEFPILIKGCE;
		}
		set
		{
			IEFPILIKGCE = value;
		}
	}

	[DebuggerNonUserCode]
	public string AJHKFGAHIEL
	{
		get
		{
			return JIOPOJFNLGN;
		}
		set
		{
			JIOPOJFNLGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AGCBCEKILEO
	{
		get
		{
			return HPJMPOCHHBG;
		}
		set
		{
			HPJMPOCHHBG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OJBADDCFKGM
	{
		get
		{
			return KAEDFKPDEKH;
		}
		set
		{
			KAEDFKPDEKH = ProtoPreconditions.CheckNotNull(value, "value");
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BMOJBAPBCFL => HLBDOICPBKM;

	public string FNDIHPPLJBF => NHPPCBMOBAP;

	public int MOOIAKONNFG => MPGDGALNHOB;

	public string PJFEHMFBJJF => AJHKFGAHIEL;

	public string CFLMMLIFFKL => AGCBCEKILEO;

	public string OEHBJHOIKDN => OJBADDCFKGM;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HLBDOICPBKM.Length != 0)
		{
			num ^= HLBDOICPBKM.GetHashCode();
		}
		if (NHPPCBMOBAP.Length != 0)
		{
			num ^= NHPPCBMOBAP.GetHashCode();
		}
		if (MPGDGALNHOB != 0)
		{
			num ^= MPGDGALNHOB.GetHashCode();
		}
		if (AJHKFGAHIEL.Length != 0)
		{
			num ^= AJHKFGAHIEL.GetHashCode();
		}
		if (AGCBCEKILEO.Length != 0)
		{
			num ^= AGCBCEKILEO.GetHashCode();
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num ^= OJBADDCFKGM.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OPAJIGMEFJB Clone()
	{
		return new OPAJIGMEFJB(this);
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
				HLBDOICPBKM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				NHPPCBMOBAP = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				MPGDGALNHOB = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				AJHKFGAHIEL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				AGCBCEKILEO = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				OJBADDCFKGM = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OPAJIGMEFJB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OPAJIGMEFJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HLBDOICPBKM.Length != 0)
			{
				HLBDOICPBKM = FAGMGGJEEDO.HLBDOICPBKM;
			}
			if (FAGMGGJEEDO.NHPPCBMOBAP.Length != 0)
			{
				NHPPCBMOBAP = FAGMGGJEEDO.NHPPCBMOBAP;
			}
			if (FAGMGGJEEDO.MPGDGALNHOB != 0)
			{
				MPGDGALNHOB = FAGMGGJEEDO.MPGDGALNHOB;
			}
			if (FAGMGGJEEDO.AJHKFGAHIEL.Length != 0)
			{
				AJHKFGAHIEL = FAGMGGJEEDO.AJHKFGAHIEL;
			}
			if (FAGMGGJEEDO.AGCBCEKILEO.Length != 0)
			{
				AGCBCEKILEO = FAGMGGJEEDO.AGCBCEKILEO;
			}
			if (FAGMGGJEEDO.OJBADDCFKGM.Length != 0)
			{
				OJBADDCFKGM = FAGMGGJEEDO.OJBADDCFKGM;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
		}
	}

	[DebuggerNonUserCode]
	public OPAJIGMEFJB()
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
		if (HLBDOICPBKM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(HLBDOICPBKM);
		}
		if (NHPPCBMOBAP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NHPPCBMOBAP);
		}
		if (MPGDGALNHOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(MPGDGALNHOB);
		}
		if (AJHKFGAHIEL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(AJHKFGAHIEL);
		}
		if (AGCBCEKILEO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(AGCBCEKILEO);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(OJBADDCFKGM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OPAJIGMEFJB FAGMGGJEEDO)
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
		if (HLBDOICPBKM != FAGMGGJEEDO.HLBDOICPBKM)
		{
			return false;
		}
		if (NHPPCBMOBAP != FAGMGGJEEDO.NHPPCBMOBAP)
		{
			return false;
		}
		if (MPGDGALNHOB != FAGMGGJEEDO.MPGDGALNHOB)
		{
			return false;
		}
		if (AJHKFGAHIEL != FAGMGGJEEDO.AJHKFGAHIEL)
		{
			return false;
		}
		if (AGCBCEKILEO != FAGMGGJEEDO.AGCBCEKILEO)
		{
			return false;
		}
		if (OJBADDCFKGM != FAGMGGJEEDO.OJBADDCFKGM)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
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
		if (HLBDOICPBKM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLBDOICPBKM);
		}
		if (NHPPCBMOBAP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NHPPCBMOBAP);
		}
		if (MPGDGALNHOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MPGDGALNHOB);
		}
		if (AJHKFGAHIEL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AJHKFGAHIEL);
		}
		if (AGCBCEKILEO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AGCBCEKILEO);
		}
		if (OJBADDCFKGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJBADDCFKGM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OPAJIGMEFJB(OPAJIGMEFJB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GFGIOBEPGDA = FAGMGGJEEDO.GFGIOBEPGDA;
		BJEGIONIMCE = FAGMGGJEEDO.BJEGIONIMCE;
		IEFPILIKGCE = FAGMGGJEEDO.IEFPILIKGCE;
		JIOPOJFNLGN = FAGMGGJEEDO.JIOPOJFNLGN;
		HPJMPOCHHBG = FAGMGGJEEDO.HPJMPOCHHBG;
		KAEDFKPDEKH = FAGMGGJEEDO.KAEDFKPDEKH;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}
}
