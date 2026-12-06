using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DHBOADAMEPN : FNJFJGIKAEC, IMessage<DHBOADAMEPN>, IMessage, IEquatable<DHBOADAMEPN>, IDeepCloneable<DHBOADAMEPN>
{
	private static readonly MessageParser<DHBOADAMEPN> MMNJJHHIGGP = new MessageParser<DHBOADAMEPN>(() => new DHBOADAMEPN());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int PPCFGPNJBPE = 2;

	private bool LADEDCCCDNI;

	public const int NOBNAFHDAJJ = 3;

	private int BFBJFDBPJJO;

	public const int EPGHCCHGANF = 4;

	private int OILDDOHCOIN;

	public const int LKMOMCBMOMO = 5;

	private int OKHJDKHBANK;

	[DebuggerNonUserCode]
	public static MessageParser<DHBOADAMEPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleLoadPropertyReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public bool KFGDGKBFAAB
	{
		get
		{
			return LADEDCCCDNI;
		}
		set
		{
			LADEDCCCDNI = value;
		}
	}

	[DebuggerNonUserCode]
	public int OLCCKIFEKOG
	{
		get
		{
			return BFBJFDBPJJO;
		}
		set
		{
			BFBJFDBPJJO = value;
		}
	}

	[DebuggerNonUserCode]
	public int BGDJBCFMLBB
	{
		get
		{
			return OILDDOHCOIN;
		}
		set
		{
			OILDDOHCOIN = value;
		}
	}

	[DebuggerNonUserCode]
	public int JNFCAIFEJIL
	{
		get
		{
			return OKHJDKHBANK;
		}
		set
		{
			OKHJDKHBANK = value;
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public bool EPDAAMPCFFF => KFGDGKBFAAB;

	public int AHODKMPDNEP => OLCCKIFEKOG;

	public int ALBCAKCKPJB => BGDJBCFMLBB;

	public int OIPKEAMLJCO => JNFCAIFEJIL;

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
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (KFGDGKBFAAB)
		{
			num += 2;
		}
		if (OLCCKIFEKOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OLCCKIFEKOG);
		}
		if (BGDJBCFMLBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BGDJBCFMLBB);
		}
		if (JNFCAIFEJIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JNFCAIFEJIL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHBOADAMEPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KFGDGKBFAAB)
			{
				KFGDGKBFAAB = FAGMGGJEEDO.KFGDGKBFAAB;
			}
			if (FAGMGGJEEDO.OLCCKIFEKOG != 0)
			{
				OLCCKIFEKOG = FAGMGGJEEDO.OLCCKIFEKOG;
			}
			if (FAGMGGJEEDO.BGDJBCFMLBB != 0)
			{
				BGDJBCFMLBB = FAGMGGJEEDO.BGDJBCFMLBB;
			}
			if (FAGMGGJEEDO.JNFCAIFEJIL != 0)
			{
				JNFCAIFEJIL = FAGMGGJEEDO.JNFCAIFEJIL;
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
		if (KFGDGKBFAAB)
		{
			num ^= KFGDGKBFAAB.GetHashCode();
		}
		if (OLCCKIFEKOG != 0)
		{
			num ^= OLCCKIFEKOG.GetHashCode();
		}
		if (BGDJBCFMLBB != 0)
		{
			num ^= BGDJBCFMLBB.GetHashCode();
		}
		if (JNFCAIFEJIL != 0)
		{
			num ^= JNFCAIFEJIL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DHBOADAMEPN(DHBOADAMEPN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LADEDCCCDNI = FAGMGGJEEDO.LADEDCCCDNI;
		BFBJFDBPJJO = FAGMGGJEEDO.BFBJFDBPJJO;
		OILDDOHCOIN = FAGMGGJEEDO.OILDDOHCOIN;
		OKHJDKHBANK = FAGMGGJEEDO.OKHJDKHBANK;
	}

	[DebuggerNonUserCode]
	public DHBOADAMEPN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DHBOADAMEPN FAGMGGJEEDO)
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
		if (KFGDGKBFAAB != FAGMGGJEEDO.KFGDGKBFAAB)
		{
			return false;
		}
		if (OLCCKIFEKOG != FAGMGGJEEDO.OLCCKIFEKOG)
		{
			return false;
		}
		if (BGDJBCFMLBB != FAGMGGJEEDO.BGDJBCFMLBB)
		{
			return false;
		}
		if (JNFCAIFEJIL != FAGMGGJEEDO.JNFCAIFEJIL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (KFGDGKBFAAB)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(KFGDGKBFAAB);
		}
		if (OLCCKIFEKOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(OLCCKIFEKOG);
		}
		if (BGDJBCFMLBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BGDJBCFMLBB);
		}
		if (JNFCAIFEJIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(JNFCAIFEJIL);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				KFGDGKBFAAB = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				OLCCKIFEKOG = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				BGDJBCFMLBB = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				JNFCAIFEJIL = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DHBOADAMEPN Clone()
	{
		return new DHBOADAMEPN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHBOADAMEPN);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
