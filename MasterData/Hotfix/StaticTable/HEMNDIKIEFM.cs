using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HEMNDIKIEFM : FNJFJGIKAEC, IMessage<HEMNDIKIEFM>, IMessage, IEquatable<HEMNDIKIEFM>, IDeepCloneable<HEMNDIKIEFM>
{
	private static readonly MessageParser<HEMNDIKIEFM> MMNJJHHIGGP = new MessageParser<HEMNDIKIEFM>(() => new HEMNDIKIEFM());

	public const int GHPLEHIOGKO = 1;

	private uint MENPNNIPDNJ;

	public const int JFDKDJEDCEM = 2;

	private string AEIJLIKEOKL = "";

	public const int JGBKCDDACBN = 3;

	private uint IABHDFGEIKK;

	public const int FPHOAPANIHC = 4;

	private uint POPDACDONAC;

	public const int OOKFLDGBEJH = 5;

	private uint BPBEJINANDP;

	public const int KGHILKFEHDJ = 6;

	private uint HHHBIIPCIKI;

	public const int ILHHDPPGMBD = 7;

	private uint KLECMPGFKMD;

	[DebuggerNonUserCode]
	public static MessageParser<HEMNDIKIEFM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalEffectReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public string MJPDCLOOJNJ
	{
		get
		{
			return AEIJLIKEOKL;
		}
		set
		{
			AEIJLIKEOKL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint OJCCLPHJJGB
	{
		get
		{
			return IABHDFGEIKK;
		}
		set
		{
			IABHDFGEIKK = value;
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

	public uint MCJJDDBIOCH => EFJHHNBNDHC;

	public string DDAGFEBDEMP => MJPDCLOOJNJ;

	public uint ICMBLMOGINJ => OJCCLPHJJGB;

	public uint BGHNGDJOPPC => EIJHCFIFEOE;

	public uint MLFAICGELIL => MOMDNMIEKKE;

	public uint MOJFFFDCIOM => PNKOHEKIGCP;

	public uint BJLEOIPFPBO => ICEANNMBOCO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EFJHHNBNDHC != 0)
		{
			num ^= EFJHHNBNDHC.GetHashCode();
		}
		if (MJPDCLOOJNJ.Length != 0)
		{
			num ^= MJPDCLOOJNJ.GetHashCode();
		}
		if (OJCCLPHJJGB != 0)
		{
			num ^= OJCCLPHJJGB.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEMNDIKIEFM);
	}

	public override long GetID()
	{
		return EFJHHNBNDHC;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EFJHHNBNDHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EFJHHNBNDHC);
		}
		if (MJPDCLOOJNJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MJPDCLOOJNJ);
		}
		if (OJCCLPHJJGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OJCCLPHJJGB);
		}
		if (EIJHCFIFEOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EIJHCFIFEOE);
		}
		if (MOMDNMIEKKE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MOMDNMIEKKE);
		}
		if (PNKOHEKIGCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PNKOHEKIGCP);
		}
		if (ICEANNMBOCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ICEANNMBOCO);
		}
	}

	[DebuggerNonUserCode]
	public HEMNDIKIEFM(HEMNDIKIEFM FAGMGGJEEDO)
		: this()
	{
		MENPNNIPDNJ = FAGMGGJEEDO.MENPNNIPDNJ;
		AEIJLIKEOKL = FAGMGGJEEDO.AEIJLIKEOKL;
		IABHDFGEIKK = FAGMGGJEEDO.IABHDFGEIKK;
		POPDACDONAC = FAGMGGJEEDO.POPDACDONAC;
		BPBEJINANDP = FAGMGGJEEDO.BPBEJINANDP;
		HHHBIIPCIKI = FAGMGGJEEDO.HHHBIIPCIKI;
		KLECMPGFKMD = FAGMGGJEEDO.KLECMPGFKMD;
	}

	[DebuggerNonUserCode]
	public HEMNDIKIEFM Clone()
	{
		return new HEMNDIKIEFM(this);
	}

	[DebuggerNonUserCode]
	public HEMNDIKIEFM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HEMNDIKIEFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EFJHHNBNDHC != FAGMGGJEEDO.EFJHHNBNDHC)
		{
			return false;
		}
		if (MJPDCLOOJNJ != FAGMGGJEEDO.MJPDCLOOJNJ)
		{
			return false;
		}
		if (OJCCLPHJJGB != FAGMGGJEEDO.OJCCLPHJJGB)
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EFJHHNBNDHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFJHHNBNDHC);
		}
		if (MJPDCLOOJNJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MJPDCLOOJNJ);
		}
		if (OJCCLPHJJGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJCCLPHJJGB);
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
				EFJHHNBNDHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MJPDCLOOJNJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				OJCCLPHJJGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EIJHCFIFEOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MOMDNMIEKKE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PNKOHEKIGCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ICEANNMBOCO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEMNDIKIEFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EFJHHNBNDHC != 0)
			{
				EFJHHNBNDHC = FAGMGGJEEDO.EFJHHNBNDHC;
			}
			if (FAGMGGJEEDO.MJPDCLOOJNJ.Length != 0)
			{
				MJPDCLOOJNJ = FAGMGGJEEDO.MJPDCLOOJNJ;
			}
			if (FAGMGGJEEDO.OJCCLPHJJGB != 0)
			{
				OJCCLPHJJGB = FAGMGGJEEDO.OJCCLPHJJGB;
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
}
