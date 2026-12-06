using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MADOOIHADMB : FNJFJGIKAEC, IMessage<MADOOIHADMB>, IMessage, IEquatable<MADOOIHADMB>, IDeepCloneable<MADOOIHADMB>
{
	private static readonly MessageParser<MADOOIHADMB> MMNJJHHIGGP = new MessageParser<MADOOIHADMB>(() => new MADOOIHADMB());

	public const int EJOHHBAHCEJ = 1;

	private uint DPENDGLNNDG;

	public const int FDMELADOBHF = 2;

	private double OBGFCNAKJDI;

	public const int HLDPOCFANIH = 3;

	private double AMCIKKNMLID;

	public const int LNAKEECFEPO = 4;

	private double LOMEGNKMKJL;

	public const int JNKDIDKHKAL = 5;

	private uint GKJLIFJMBNK;

	public const int OMDKHKDLPIN = 6;

	private uint AKGANPCOGNN;

	public const int MIJGKMLJCMI = 7;

	private uint LKCGHKCABGK;

	public const int ANDDEABFBFC = 8;

	private uint CKBJKBKIDBE;

	public const int FCKHLBDABPA = 9;

	private uint NFDGKLDPHMM;

	public const int LLHLBEKCEPK = 10;

	private uint CMDOIIICMBK;

	[DebuggerNonUserCode]
	public static MessageParser<MADOOIHADMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameBenchReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OENEJHIJDPC
	{
		get
		{
			return DPENDGLNNDG;
		}
		set
		{
			DPENDGLNNDG = value;
		}
	}

	[DebuggerNonUserCode]
	public double EBPPKAIIDMF
	{
		get
		{
			return OBGFCNAKJDI;
		}
		set
		{
			OBGFCNAKJDI = value;
		}
	}

	[DebuggerNonUserCode]
	public double LFMLAGNJOLI
	{
		get
		{
			return AMCIKKNMLID;
		}
		set
		{
			AMCIKKNMLID = value;
		}
	}

	[DebuggerNonUserCode]
	public double IBPHOMIAKAM
	{
		get
		{
			return LOMEGNKMKJL;
		}
		set
		{
			LOMEGNKMKJL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBCHPEHPCHK
	{
		get
		{
			return GKJLIFJMBNK;
		}
		set
		{
			GKJLIFJMBNK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FJAMMJAJJEO
	{
		get
		{
			return AKGANPCOGNN;
		}
		set
		{
			AKGANPCOGNN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GPBONJLDCND
	{
		get
		{
			return LKCGHKCABGK;
		}
		set
		{
			LKCGHKCABGK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJOJBHBALCJ
	{
		get
		{
			return CKBJKBKIDBE;
		}
		set
		{
			CKBJKBKIDBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EBKEOIKBAIP
	{
		get
		{
			return NFDGKLDPHMM;
		}
		set
		{
			NFDGKLDPHMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CMPMOGOGDAM
	{
		get
		{
			return CMDOIIICMBK;
		}
		set
		{
			CMDOIIICMBK = value;
		}
	}

	public uint EHPGDGCOFFM => OENEJHIJDPC;

	public double FLLCKEAKHNF => EBPPKAIIDMF;

	public double JEJJIAIFELK => LFMLAGNJOLI;

	public double DJODKOPFLNP => IBPHOMIAKAM;

	public uint EOJIEBINPCP => CBCHPEHPCHK;

	public uint FEDHJICGDNC => FJAMMJAJJEO;

	public uint DBELKBKEPJK => GPBONJLDCND;

	public uint OEFHGFIKIKG => KJOJBHBALCJ;

	public uint HIFFCBEGEMH => EBKEOIKBAIP;

	public uint AGKFGDMFKDA => CMPMOGOGDAM;

	[DebuggerNonUserCode]
	public MADOOIHADMB Clone()
	{
		return new MADOOIHADMB(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MADOOIHADMB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OENEJHIJDPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OENEJHIJDPC);
		}
		if (EBPPKAIIDMF != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(EBPPKAIIDMF);
		}
		if (LFMLAGNJOLI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(LFMLAGNJOLI);
		}
		if (IBPHOMIAKAM != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(IBPHOMIAKAM);
		}
		if (CBCHPEHPCHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CBCHPEHPCHK);
		}
		if (FJAMMJAJJEO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FJAMMJAJJEO);
		}
		if (GPBONJLDCND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GPBONJLDCND);
		}
		if (KJOJBHBALCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KJOJBHBALCJ);
		}
		if (EBKEOIKBAIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EBKEOIKBAIP);
		}
		if (CMPMOGOGDAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CMPMOGOGDAM);
		}
	}

	[DebuggerNonUserCode]
	public MADOOIHADMB(MADOOIHADMB FAGMGGJEEDO)
		: this()
	{
		DPENDGLNNDG = FAGMGGJEEDO.DPENDGLNNDG;
		OBGFCNAKJDI = FAGMGGJEEDO.OBGFCNAKJDI;
		AMCIKKNMLID = FAGMGGJEEDO.AMCIKKNMLID;
		LOMEGNKMKJL = FAGMGGJEEDO.LOMEGNKMKJL;
		GKJLIFJMBNK = FAGMGGJEEDO.GKJLIFJMBNK;
		AKGANPCOGNN = FAGMGGJEEDO.AKGANPCOGNN;
		LKCGHKCABGK = FAGMGGJEEDO.LKCGHKCABGK;
		CKBJKBKIDBE = FAGMGGJEEDO.CKBJKBKIDBE;
		NFDGKLDPHMM = FAGMGGJEEDO.NFDGKLDPHMM;
		CMDOIIICMBK = FAGMGGJEEDO.CMDOIIICMBK;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OENEJHIJDPC != 0)
		{
			num ^= OENEJHIJDPC.GetHashCode();
		}
		if (EBPPKAIIDMF != 0.0)
		{
			num ^= EBPPKAIIDMF.GetHashCode();
		}
		if (LFMLAGNJOLI != 0.0)
		{
			num ^= LFMLAGNJOLI.GetHashCode();
		}
		if (IBPHOMIAKAM != 0.0)
		{
			num ^= IBPHOMIAKAM.GetHashCode();
		}
		if (CBCHPEHPCHK != 0)
		{
			num ^= CBCHPEHPCHK.GetHashCode();
		}
		if (FJAMMJAJJEO != 0)
		{
			num ^= FJAMMJAJJEO.GetHashCode();
		}
		if (GPBONJLDCND != 0)
		{
			num ^= GPBONJLDCND.GetHashCode();
		}
		if (KJOJBHBALCJ != 0)
		{
			num ^= KJOJBHBALCJ.GetHashCode();
		}
		if (EBKEOIKBAIP != 0)
		{
			num ^= EBKEOIKBAIP.GetHashCode();
		}
		if (CMPMOGOGDAM != 0)
		{
			num ^= CMPMOGOGDAM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MADOOIHADMB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MADOOIHADMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OENEJHIJDPC != 0)
			{
				OENEJHIJDPC = FAGMGGJEEDO.OENEJHIJDPC;
			}
			if (FAGMGGJEEDO.EBPPKAIIDMF != 0.0)
			{
				EBPPKAIIDMF = FAGMGGJEEDO.EBPPKAIIDMF;
			}
			if (FAGMGGJEEDO.LFMLAGNJOLI != 0.0)
			{
				LFMLAGNJOLI = FAGMGGJEEDO.LFMLAGNJOLI;
			}
			if (FAGMGGJEEDO.IBPHOMIAKAM != 0.0)
			{
				IBPHOMIAKAM = FAGMGGJEEDO.IBPHOMIAKAM;
			}
			if (FAGMGGJEEDO.CBCHPEHPCHK != 0)
			{
				CBCHPEHPCHK = FAGMGGJEEDO.CBCHPEHPCHK;
			}
			if (FAGMGGJEEDO.FJAMMJAJJEO != 0)
			{
				FJAMMJAJJEO = FAGMGGJEEDO.FJAMMJAJJEO;
			}
			if (FAGMGGJEEDO.GPBONJLDCND != 0)
			{
				GPBONJLDCND = FAGMGGJEEDO.GPBONJLDCND;
			}
			if (FAGMGGJEEDO.KJOJBHBALCJ != 0)
			{
				KJOJBHBALCJ = FAGMGGJEEDO.KJOJBHBALCJ;
			}
			if (FAGMGGJEEDO.EBKEOIKBAIP != 0)
			{
				EBKEOIKBAIP = FAGMGGJEEDO.EBKEOIKBAIP;
			}
			if (FAGMGGJEEDO.CMPMOGOGDAM != 0)
			{
				CMPMOGOGDAM = FAGMGGJEEDO.CMPMOGOGDAM;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MADOOIHADMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OENEJHIJDPC != FAGMGGJEEDO.OENEJHIJDPC)
		{
			return false;
		}
		if (EBPPKAIIDMF != FAGMGGJEEDO.EBPPKAIIDMF)
		{
			return false;
		}
		if (LFMLAGNJOLI != FAGMGGJEEDO.LFMLAGNJOLI)
		{
			return false;
		}
		if (IBPHOMIAKAM != FAGMGGJEEDO.IBPHOMIAKAM)
		{
			return false;
		}
		if (CBCHPEHPCHK != FAGMGGJEEDO.CBCHPEHPCHK)
		{
			return false;
		}
		if (FJAMMJAJJEO != FAGMGGJEEDO.FJAMMJAJJEO)
		{
			return false;
		}
		if (GPBONJLDCND != FAGMGGJEEDO.GPBONJLDCND)
		{
			return false;
		}
		if (KJOJBHBALCJ != FAGMGGJEEDO.KJOJBHBALCJ)
		{
			return false;
		}
		if (EBKEOIKBAIP != FAGMGGJEEDO.EBKEOIKBAIP)
		{
			return false;
		}
		if (CMPMOGOGDAM != FAGMGGJEEDO.CMPMOGOGDAM)
		{
			return false;
		}
		return true;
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
				OENEJHIJDPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 17u:
				EBPPKAIIDMF = NJLELAOLJLP.ReadDouble();
				break;
			case 25u:
				LFMLAGNJOLI = NJLELAOLJLP.ReadDouble();
				break;
			case 33u:
				IBPHOMIAKAM = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				CBCHPEHPCHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FJAMMJAJJEO = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GPBONJLDCND = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KJOJBHBALCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EBKEOIKBAIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				CMPMOGOGDAM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return OENEJHIJDPC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OENEJHIJDPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OENEJHIJDPC);
		}
		if (EBPPKAIIDMF != 0.0)
		{
			num += 9;
		}
		if (LFMLAGNJOLI != 0.0)
		{
			num += 9;
		}
		if (IBPHOMIAKAM != 0.0)
		{
			num += 9;
		}
		if (CBCHPEHPCHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBCHPEHPCHK);
		}
		if (FJAMMJAJJEO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FJAMMJAJJEO);
		}
		if (GPBONJLDCND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPBONJLDCND);
		}
		if (KJOJBHBALCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJOJBHBALCJ);
		}
		if (EBKEOIKBAIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBKEOIKBAIP);
		}
		if (CMPMOGOGDAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMPMOGOGDAM);
		}
		return num;
	}
}
