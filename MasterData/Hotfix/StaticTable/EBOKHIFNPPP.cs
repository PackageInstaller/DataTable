using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EBOKHIFNPPP : FNJFJGIKAEC, IMessage<EBOKHIFNPPP>, IMessage, IEquatable<EBOKHIFNPPP>, IDeepCloneable<EBOKHIFNPPP>
{
	private static readonly MessageParser<EBOKHIFNPPP> MMNJJHHIGGP = new MessageParser<EBOKHIFNPPP>(() => new EBOKHIFNPPP());

	public const int HFNNGJHKBGA = 1;

	private uint OJOPFCGMGIM;

	public const int AFFACCAOKGF = 2;

	private uint KJDKPBGECEE;

	public const int GBDHDCOKKAH = 3;

	private uint HCOJDKJBFPP;

	public const int JMPOABJDLHA = 4;

	private uint DJPMDJCNKND;

	public const int AGCNLBKJHEE = 5;

	private uint IHFLPJIBIAA;

	public const int KLBHHDDOALP = 6;

	private uint FJHMANDKNMG;

	public const int MMOILFNJMHL = 7;

	private static readonly MapField<uint, uint>.Codec IKBNBFPKHLL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> NCKNPFLHHMK = new MapField<uint, uint>();

	public const int GJIINPACIGJ = 8;

	private uint NJKAPIGDONI;

	public const int GAHEENAJFJO = 9;

	private uint GGPFHJGJPJF;

	public const int FGEBNPBCJKA = 10;

	private string HDHAIMFONOM = "";

	[DebuggerNonUserCode]
	public static MessageParser<EBOKHIFNPPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveLevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IKFEJIEOGIP
	{
		get
		{
			return OJOPFCGMGIM;
		}
		set
		{
			OJOPFCGMGIM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KEBPCGHDCNO
	{
		get
		{
			return KJDKPBGECEE;
		}
		set
		{
			KJDKPBGECEE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PFECPFBGNDL
	{
		get
		{
			return DJPMDJCNKND;
		}
		set
		{
			DJPMDJCNKND = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PJIJMMODBJA
	{
		get
		{
			return IHFLPJIBIAA;
		}
		set
		{
			IHFLPJIBIAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJJBAEICBJF
	{
		get
		{
			return FJHMANDKNMG;
		}
		set
		{
			FJHMANDKNMG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> PGHMPHGMIDB => NCKNPFLHHMK;

	[DebuggerNonUserCode]
	public uint ECHJCDHMGHK
	{
		get
		{
			return NJKAPIGDONI;
		}
		set
		{
			NJKAPIGDONI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDDLGPNEFMO
	{
		get
		{
			return GGPFHJGJPJF;
		}
		set
		{
			GGPFHJGJPJF = value;
		}
	}

	[DebuggerNonUserCode]
	public string KBFBBFBGJDG
	{
		get
		{
			return HDHAIMFONOM;
		}
		set
		{
			HDHAIMFONOM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint BGFEOLEEFFE => IKFEJIEOGIP;

	public uint EGNKMFPPLDL => KEBPCGHDCNO;

	public uint EAHLKOBOILN => EGMMPPMFOHG;

	public uint IHLBHNFAMGG => PFECPFBGNDL;

	public uint LLDNGHMDOKF => PJIJMMODBJA;

	public uint CFOCGEJILOI => OJJBAEICBJF;

	public MapField<uint, uint> OABAEIPIPHE => PGHMPHGMIDB;

	public uint FKHILEHKBOL => ECHJCDHMGHK;

	public uint HFPBPPFINMM => DDDLGPNEFMO;

	public string HNGNOKHMMBH => KBFBBFBGJDG;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBOKHIFNPPP);
	}

	[DebuggerNonUserCode]
	public bool Equals(EBOKHIFNPPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IKFEJIEOGIP != FAGMGGJEEDO.IKFEJIEOGIP)
		{
			return false;
		}
		if (KEBPCGHDCNO != FAGMGGJEEDO.KEBPCGHDCNO)
		{
			return false;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (PFECPFBGNDL != FAGMGGJEEDO.PFECPFBGNDL)
		{
			return false;
		}
		if (PJIJMMODBJA != FAGMGGJEEDO.PJIJMMODBJA)
		{
			return false;
		}
		if (OJJBAEICBJF != FAGMGGJEEDO.OJJBAEICBJF)
		{
			return false;
		}
		if (!PGHMPHGMIDB.Equals(FAGMGGJEEDO.PGHMPHGMIDB))
		{
			return false;
		}
		if (ECHJCDHMGHK != FAGMGGJEEDO.ECHJCDHMGHK)
		{
			return false;
		}
		if (DDDLGPNEFMO != FAGMGGJEEDO.DDDLGPNEFMO)
		{
			return false;
		}
		if (KBFBBFBGJDG != FAGMGGJEEDO.KBFBBFBGJDG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IKFEJIEOGIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKFEJIEOGIP);
		}
		if (KEBPCGHDCNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KEBPCGHDCNO);
		}
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (PFECPFBGNDL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFECPFBGNDL);
		}
		if (PJIJMMODBJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PJIJMMODBJA);
		}
		if (OJJBAEICBJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJJBAEICBJF);
		}
		num += NCKNPFLHHMK.CalculateSize(IKBNBFPKHLL);
		if (ECHJCDHMGHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ECHJCDHMGHK);
		}
		if (DDDLGPNEFMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDDLGPNEFMO);
		}
		if (KBFBBFBGJDG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KBFBBFBGJDG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBOKHIFNPPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IKFEJIEOGIP != 0)
			{
				IKFEJIEOGIP = FAGMGGJEEDO.IKFEJIEOGIP;
			}
			if (FAGMGGJEEDO.KEBPCGHDCNO != 0)
			{
				KEBPCGHDCNO = FAGMGGJEEDO.KEBPCGHDCNO;
			}
			if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
			{
				EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
			}
			if (FAGMGGJEEDO.PFECPFBGNDL != 0)
			{
				PFECPFBGNDL = FAGMGGJEEDO.PFECPFBGNDL;
			}
			if (FAGMGGJEEDO.PJIJMMODBJA != 0)
			{
				PJIJMMODBJA = FAGMGGJEEDO.PJIJMMODBJA;
			}
			if (FAGMGGJEEDO.OJJBAEICBJF != 0)
			{
				OJJBAEICBJF = FAGMGGJEEDO.OJJBAEICBJF;
			}
			NCKNPFLHHMK.Add(FAGMGGJEEDO.NCKNPFLHHMK);
			if (FAGMGGJEEDO.ECHJCDHMGHK != 0)
			{
				ECHJCDHMGHK = FAGMGGJEEDO.ECHJCDHMGHK;
			}
			if (FAGMGGJEEDO.DDDLGPNEFMO != 0)
			{
				DDDLGPNEFMO = FAGMGGJEEDO.DDDLGPNEFMO;
			}
			if (FAGMGGJEEDO.KBFBBFBGJDG.Length != 0)
			{
				KBFBBFBGJDG = FAGMGGJEEDO.KBFBBFBGJDG;
			}
		}
	}

	[DebuggerNonUserCode]
	public EBOKHIFNPPP(EBOKHIFNPPP FAGMGGJEEDO)
		: this()
	{
		OJOPFCGMGIM = FAGMGGJEEDO.OJOPFCGMGIM;
		KJDKPBGECEE = FAGMGGJEEDO.KJDKPBGECEE;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		DJPMDJCNKND = FAGMGGJEEDO.DJPMDJCNKND;
		IHFLPJIBIAA = FAGMGGJEEDO.IHFLPJIBIAA;
		FJHMANDKNMG = FAGMGGJEEDO.FJHMANDKNMG;
		NCKNPFLHHMK = FAGMGGJEEDO.NCKNPFLHHMK.Clone();
		NJKAPIGDONI = FAGMGGJEEDO.NJKAPIGDONI;
		GGPFHJGJPJF = FAGMGGJEEDO.GGPFHJGJPJF;
		HDHAIMFONOM = FAGMGGJEEDO.HDHAIMFONOM;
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
				IKFEJIEOGIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KEBPCGHDCNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PFECPFBGNDL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PJIJMMODBJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OJJBAEICBJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				NCKNPFLHHMK.AddEntriesFrom(NJLELAOLJLP, IKBNBFPKHLL);
				break;
			case 64u:
				ECHJCDHMGHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DDDLGPNEFMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				KBFBBFBGJDG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EBOKHIFNPPP Clone()
	{
		return new EBOKHIFNPPP(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IKFEJIEOGIP != 0)
		{
			num ^= IKFEJIEOGIP.GetHashCode();
		}
		if (KEBPCGHDCNO != 0)
		{
			num ^= KEBPCGHDCNO.GetHashCode();
		}
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (PFECPFBGNDL != 0)
		{
			num ^= PFECPFBGNDL.GetHashCode();
		}
		if (PJIJMMODBJA != 0)
		{
			num ^= PJIJMMODBJA.GetHashCode();
		}
		if (OJJBAEICBJF != 0)
		{
			num ^= OJJBAEICBJF.GetHashCode();
		}
		num ^= PGHMPHGMIDB.GetHashCode();
		if (ECHJCDHMGHK != 0)
		{
			num ^= ECHJCDHMGHK.GetHashCode();
		}
		if (DDDLGPNEFMO != 0)
		{
			num ^= DDDLGPNEFMO.GetHashCode();
		}
		if (KBFBBFBGJDG.Length != 0)
		{
			num ^= KBFBBFBGJDG.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return IKFEJIEOGIP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IKFEJIEOGIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IKFEJIEOGIP);
		}
		if (KEBPCGHDCNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KEBPCGHDCNO);
		}
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (PFECPFBGNDL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PFECPFBGNDL);
		}
		if (PJIJMMODBJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PJIJMMODBJA);
		}
		if (OJJBAEICBJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OJJBAEICBJF);
		}
		NCKNPFLHHMK.WriteTo(PIDKCNDGKEF, IKBNBFPKHLL);
		if (ECHJCDHMGHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(ECHJCDHMGHK);
		}
		if (DDDLGPNEFMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DDDLGPNEFMO);
		}
		if (KBFBBFBGJDG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(KBFBBFBGJDG);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EBOKHIFNPPP()
	{
	}
}
