using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KHEAHIPIION : FNJFJGIKAEC, IMessage<KHEAHIPIION>, IMessage, IEquatable<KHEAHIPIION>, IDeepCloneable<KHEAHIPIION>
{
	private static readonly MessageParser<KHEAHIPIION> MMNJJHHIGGP = new MessageParser<KHEAHIPIION>(() => new KHEAHIPIION());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int FPHOAPANIHC = 3;

	private uint POPDACDONAC;

	public const int OOKFLDGBEJH = 4;

	private uint BPBEJINANDP;

	public const int KGHILKFEHDJ = 5;

	private uint HHHBIIPCIKI;

	public const int ILHHDPPGMBD = 6;

	private uint KLECMPGFKMD;

	public const int KEADKOJFMEM = 7;

	private string MEGPDEJLKLB = "";

	public const int ACMODHFHFOC = 8;

	private string CNNNPGMIEJM = "";

	public const int LGCNFNOCHCD = 9;

	private string MDNMNEMINIK = "";

	public const int CIJKMPDLAHP = 10;

	private string LLDCHLMPIDA = "";

	[DebuggerNonUserCode]
	public static MessageParser<KHEAHIPIION> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EIJHCFIFEOE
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
	public uint MOMDNMIEKKE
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
	public uint PNKOHEKIGCP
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
	public uint ICEANNMBOCO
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

	[DebuggerNonUserCode]
	public string BLIMNJAIMGH
	{
		get
		{
			return MEGPDEJLKLB;
		}
		set
		{
			MEGPDEJLKLB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NHKICBALKCE
	{
		get
		{
			return CNNNPGMIEJM;
		}
		set
		{
			CNNNPGMIEJM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KBKJENNAAPJ
	{
		get
		{
			return MDNMNEMINIK;
		}
		set
		{
			MDNMNEMINIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CBABBOBMEME
	{
		get
		{
			return LLDCHLMPIDA;
		}
		set
		{
			LLDCHLMPIDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint BGHNGDJOPPC => EIJHCFIFEOE;

	public uint MLFAICGELIL => MOMDNMIEKKE;

	public uint MOJFFFDCIOM => PNKOHEKIGCP;

	public uint BJLEOIPFPBO => ICEANNMBOCO;

	public string CCNKHOAEILO => BLIMNJAIMGH;

	public string FCJHJEPIJJO => NHKICBALKCE;

	public string AGGDIBBDHAO => KBKJENNAAPJ;

	public string NANAOPEKNFF => CBABBOBMEME;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (EIJHCFIFEOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIJHCFIFEOE);
		}
		if (MOMDNMIEKKE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOMDNMIEKKE);
		}
		if (PNKOHEKIGCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNKOHEKIGCP);
		}
		if (ICEANNMBOCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICEANNMBOCO);
		}
		if (BLIMNJAIMGH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BLIMNJAIMGH);
		}
		if (NHKICBALKCE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NHKICBALKCE);
		}
		if (KBKJENNAAPJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KBKJENNAAPJ);
		}
		if (CBABBOBMEME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBABBOBMEME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KHEAHIPIION FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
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
			if (FAGMGGJEEDO.BLIMNJAIMGH.Length != 0)
			{
				BLIMNJAIMGH = FAGMGGJEEDO.BLIMNJAIMGH;
			}
			if (FAGMGGJEEDO.NHKICBALKCE.Length != 0)
			{
				NHKICBALKCE = FAGMGGJEEDO.NHKICBALKCE;
			}
			if (FAGMGGJEEDO.KBKJENNAAPJ.Length != 0)
			{
				KBKJENNAAPJ = FAGMGGJEEDO.KBKJENNAAPJ;
			}
			if (FAGMGGJEEDO.CBABBOBMEME.Length != 0)
			{
				CBABBOBMEME = FAGMGGJEEDO.CBABBOBMEME;
			}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EIJHCFIFEOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MOMDNMIEKKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PNKOHEKIGCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ICEANNMBOCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				BLIMNJAIMGH = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				NHKICBALKCE = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				KBKJENNAAPJ = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				CBABBOBMEME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHEAHIPIION);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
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
		if (BLIMNJAIMGH.Length != 0)
		{
			num ^= BLIMNJAIMGH.GetHashCode();
		}
		if (NHKICBALKCE.Length != 0)
		{
			num ^= NHKICBALKCE.GetHashCode();
		}
		if (KBKJENNAAPJ.Length != 0)
		{
			num ^= KBKJENNAAPJ.GetHashCode();
		}
		if (CBABBOBMEME.Length != 0)
		{
			num ^= CBABBOBMEME.GetHashCode();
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (EIJHCFIFEOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EIJHCFIFEOE);
		}
		if (MOMDNMIEKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MOMDNMIEKKE);
		}
		if (PNKOHEKIGCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PNKOHEKIGCP);
		}
		if (ICEANNMBOCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ICEANNMBOCO);
		}
		if (BLIMNJAIMGH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BLIMNJAIMGH);
		}
		if (NHKICBALKCE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(NHKICBALKCE);
		}
		if (KBKJENNAAPJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(KBKJENNAAPJ);
		}
		if (CBABBOBMEME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(CBABBOBMEME);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(KHEAHIPIION FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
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
		if (BLIMNJAIMGH != FAGMGGJEEDO.BLIMNJAIMGH)
		{
			return false;
		}
		if (NHKICBALKCE != FAGMGGJEEDO.NHKICBALKCE)
		{
			return false;
		}
		if (KBKJENNAAPJ != FAGMGGJEEDO.KBKJENNAAPJ)
		{
			return false;
		}
		if (CBABBOBMEME != FAGMGGJEEDO.CBABBOBMEME)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KHEAHIPIION(KHEAHIPIION FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
		BPBEJINANDP = FAGMGGJEEDO.BPBEJINANDP;
		HHHBIIPCIKI = FAGMGGJEEDO.HHHBIIPCIKI;
		KLECMPGFKMD = FAGMGGJEEDO.KLECMPGFKMD;
		MEGPDEJLKLB = FAGMGGJEEDO.MEGPDEJLKLB;
		CNNNPGMIEJM = FAGMGGJEEDO.CNNNPGMIEJM;
		MDNMNEMINIK = FAGMGGJEEDO.MDNMNEMINIK;
		LLDCHLMPIDA = FAGMGGJEEDO.LLDCHLMPIDA;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KHEAHIPIION Clone()
	{
		return new KHEAHIPIION(this);
	}

	[DebuggerNonUserCode]
	public KHEAHIPIION()
	{
	}
}
