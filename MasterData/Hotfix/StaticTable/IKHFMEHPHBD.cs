using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IKHFMEHPHBD : FNJFJGIKAEC, IMessage<IKHFMEHPHBD>, IMessage, IEquatable<IKHFMEHPHBD>, IDeepCloneable<IKHFMEHPHBD>
{
	private static readonly MessageParser<IKHFMEHPHBD> MMNJJHHIGGP = new MessageParser<IKHFMEHPHBD>(() => new IKHFMEHPHBD());

	public const int EJOHHBAHCEJ = 1;

	private uint DPENDGLNNDG;

	public const int LNIDPKGAPMP = 2;

	private uint FKABFKJAJII;

	public const int EAGBHCIAGPL = 3;

	private double CGDJGMONPLI;

	public const int AFEBLBENOHB = 4;

	private double GEDDLMIHBMH;

	public const int JBLEAMFOIMM = 5;

	private uint EDEKCEIHBED;

	public const int JDMMCOLIHMB = 6;

	private uint PIHDABNKKPM;

	public const int EDFGLIFHDPL = 7;

	private double CJOFDHLBLIF;

	public const int GPGHBAHBDOO = 8;

	private uint MACNJOMBKCD;

	public const int BBIKLKNPAEO = 9;

	private uint PGKPLKJANDG;

	[DebuggerNonUserCode]
	public static MessageParser<IKHFMEHPHBD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameTreadmillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HDMEHBJOEJO
	{
		get
		{
			return FKABFKJAJII;
		}
		set
		{
			FKABFKJAJII = value;
		}
	}

	[DebuggerNonUserCode]
	public double BIFFBGBMLDE
	{
		get
		{
			return CGDJGMONPLI;
		}
		set
		{
			CGDJGMONPLI = value;
		}
	}

	[DebuggerNonUserCode]
	public double CILIMPOAOFG
	{
		get
		{
			return GEDDLMIHBMH;
		}
		set
		{
			GEDDLMIHBMH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMDMKLHBOGB
	{
		get
		{
			return EDEKCEIHBED;
		}
		set
		{
			EDEKCEIHBED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ICLDELJCEGH
	{
		get
		{
			return PIHDABNKKPM;
		}
		set
		{
			PIHDABNKKPM = value;
		}
	}

	[DebuggerNonUserCode]
	public double JJHMINOOFHE
	{
		get
		{
			return CJOFDHLBLIF;
		}
		set
		{
			CJOFDHLBLIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHFJGPDFBLG
	{
		get
		{
			return MACNJOMBKCD;
		}
		set
		{
			MACNJOMBKCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DOCKIGPDLHA
	{
		get
		{
			return PGKPLKJANDG;
		}
		set
		{
			PGKPLKJANDG = value;
		}
	}

	public uint EHPGDGCOFFM => OENEJHIJDPC;

	public uint FIHLMNMHBKD => HDMEHBJOEJO;

	public double BJEDIILCABO => BIFFBGBMLDE;

	public double MCGBBMPMHFJ => CILIMPOAOFG;

	public uint NJEHODGINEC => KMDMKLHBOGB;

	public uint LIMINDKHALF => ICLDELJCEGH;

	public double LCABNPIICNG => JJHMINOOFHE;

	public uint JPDOJLPNKED => BHFJGPDFBLG;

	public uint CBLFOPKFALO => DOCKIGPDLHA;

	[DebuggerNonUserCode]
	public IKHFMEHPHBD(IKHFMEHPHBD FAGMGGJEEDO)
		: this()
	{
		DPENDGLNNDG = FAGMGGJEEDO.DPENDGLNNDG;
		FKABFKJAJII = FAGMGGJEEDO.FKABFKJAJII;
		CGDJGMONPLI = FAGMGGJEEDO.CGDJGMONPLI;
		GEDDLMIHBMH = FAGMGGJEEDO.GEDDLMIHBMH;
		EDEKCEIHBED = FAGMGGJEEDO.EDEKCEIHBED;
		PIHDABNKKPM = FAGMGGJEEDO.PIHDABNKKPM;
		CJOFDHLBLIF = FAGMGGJEEDO.CJOFDHLBLIF;
		MACNJOMBKCD = FAGMGGJEEDO.MACNJOMBKCD;
		PGKPLKJANDG = FAGMGGJEEDO.PGKPLKJANDG;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OENEJHIJDPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OENEJHIJDPC);
		}
		if (HDMEHBJOEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HDMEHBJOEJO);
		}
		if (BIFFBGBMLDE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(BIFFBGBMLDE);
		}
		if (CILIMPOAOFG != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(CILIMPOAOFG);
		}
		if (KMDMKLHBOGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KMDMKLHBOGB);
		}
		if (ICLDELJCEGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ICLDELJCEGH);
		}
		if (JJHMINOOFHE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(57);
			PIDKCNDGKEF.WriteDouble(JJHMINOOFHE);
		}
		if (BHFJGPDFBLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BHFJGPDFBLG);
		}
		if (DOCKIGPDLHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(DOCKIGPDLHA);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OENEJHIJDPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OENEJHIJDPC);
		}
		if (HDMEHBJOEJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDMEHBJOEJO);
		}
		if (BIFFBGBMLDE != 0.0)
		{
			num += 9;
		}
		if (CILIMPOAOFG != 0.0)
		{
			num += 9;
		}
		if (KMDMKLHBOGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMDMKLHBOGB);
		}
		if (ICLDELJCEGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICLDELJCEGH);
		}
		if (JJHMINOOFHE != 0.0)
		{
			num += 9;
		}
		if (BHFJGPDFBLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHFJGPDFBLG);
		}
		if (DOCKIGPDLHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOCKIGPDLHA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKHFMEHPHBD);
	}

	[DebuggerNonUserCode]
	public IKHFMEHPHBD()
	{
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
			case 16u:
				HDMEHBJOEJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 25u:
				BIFFBGBMLDE = NJLELAOLJLP.ReadDouble();
				break;
			case 33u:
				CILIMPOAOFG = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				KMDMKLHBOGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ICLDELJCEGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 57u:
				JJHMINOOFHE = NJLELAOLJLP.ReadDouble();
				break;
			case 64u:
				BHFJGPDFBLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DOCKIGPDLHA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKHFMEHPHBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OENEJHIJDPC != 0)
			{
				OENEJHIJDPC = FAGMGGJEEDO.OENEJHIJDPC;
			}
			if (FAGMGGJEEDO.HDMEHBJOEJO != 0)
			{
				HDMEHBJOEJO = FAGMGGJEEDO.HDMEHBJOEJO;
			}
			if (FAGMGGJEEDO.BIFFBGBMLDE != 0.0)
			{
				BIFFBGBMLDE = FAGMGGJEEDO.BIFFBGBMLDE;
			}
			if (FAGMGGJEEDO.CILIMPOAOFG != 0.0)
			{
				CILIMPOAOFG = FAGMGGJEEDO.CILIMPOAOFG;
			}
			if (FAGMGGJEEDO.KMDMKLHBOGB != 0)
			{
				KMDMKLHBOGB = FAGMGGJEEDO.KMDMKLHBOGB;
			}
			if (FAGMGGJEEDO.ICLDELJCEGH != 0)
			{
				ICLDELJCEGH = FAGMGGJEEDO.ICLDELJCEGH;
			}
			if (FAGMGGJEEDO.JJHMINOOFHE != 0.0)
			{
				JJHMINOOFHE = FAGMGGJEEDO.JJHMINOOFHE;
			}
			if (FAGMGGJEEDO.BHFJGPDFBLG != 0)
			{
				BHFJGPDFBLG = FAGMGGJEEDO.BHFJGPDFBLG;
			}
			if (FAGMGGJEEDO.DOCKIGPDLHA != 0)
			{
				DOCKIGPDLHA = FAGMGGJEEDO.DOCKIGPDLHA;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OENEJHIJDPC != 0)
		{
			num ^= OENEJHIJDPC.GetHashCode();
		}
		if (HDMEHBJOEJO != 0)
		{
			num ^= HDMEHBJOEJO.GetHashCode();
		}
		if (BIFFBGBMLDE != 0.0)
		{
			num ^= BIFFBGBMLDE.GetHashCode();
		}
		if (CILIMPOAOFG != 0.0)
		{
			num ^= CILIMPOAOFG.GetHashCode();
		}
		if (KMDMKLHBOGB != 0)
		{
			num ^= KMDMKLHBOGB.GetHashCode();
		}
		if (ICLDELJCEGH != 0)
		{
			num ^= ICLDELJCEGH.GetHashCode();
		}
		if (JJHMINOOFHE != 0.0)
		{
			num ^= JJHMINOOFHE.GetHashCode();
		}
		if (BHFJGPDFBLG != 0)
		{
			num ^= BHFJGPDFBLG.GetHashCode();
		}
		if (DOCKIGPDLHA != 0)
		{
			num ^= DOCKIGPDLHA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IKHFMEHPHBD Clone()
	{
		return new IKHFMEHPHBD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IKHFMEHPHBD FAGMGGJEEDO)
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
		if (HDMEHBJOEJO != FAGMGGJEEDO.HDMEHBJOEJO)
		{
			return false;
		}
		if (BIFFBGBMLDE != FAGMGGJEEDO.BIFFBGBMLDE)
		{
			return false;
		}
		if (CILIMPOAOFG != FAGMGGJEEDO.CILIMPOAOFG)
		{
			return false;
		}
		if (KMDMKLHBOGB != FAGMGGJEEDO.KMDMKLHBOGB)
		{
			return false;
		}
		if (ICLDELJCEGH != FAGMGGJEEDO.ICLDELJCEGH)
		{
			return false;
		}
		if (JJHMINOOFHE != FAGMGGJEEDO.JJHMINOOFHE)
		{
			return false;
		}
		if (BHFJGPDFBLG != FAGMGGJEEDO.BHFJGPDFBLG)
		{
			return false;
		}
		if (DOCKIGPDLHA != FAGMGGJEEDO.DOCKIGPDLHA)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return OENEJHIJDPC;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
