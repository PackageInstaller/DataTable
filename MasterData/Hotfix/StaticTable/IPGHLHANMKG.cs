using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPGHLHANMKG : FNJFJGIKAEC, IMessage<IPGHLHANMKG>, IMessage, IEquatable<IPGHLHANMKG>, IDeepCloneable<IPGHLHANMKG>
{
	private static readonly MessageParser<IPGHLHANMKG> MMNJJHHIGGP = new MessageParser<IPGHLHANMKG>(() => new IPGHLHANMKG());

	public const int JDNOFOONMDK = 1;

	private uint HBIFOIEEMPK;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int ALLFMMKEGPC = 3;

	private uint OLGJPOIBPMM;

	public const int BGIEDKDNMDF = 4;

	private uint CIIHHNLPIJL;

	public const int FGHBIEJGPAL = 5;

	private uint PNAEENDMOFE;

	public const int LABEINDAOBI = 6;

	private uint OKFPJPGNJBN;

	public const int HHKKDFPKEAB = 7;

	private uint DMGDCENELOI;

	public const int NIAOEOJEEDF = 8;

	private uint BOPHIGGLLEH;

	public const int BNOPOFCDIDL = 9;

	private uint JCCKCPGHEHB;

	public const int ACHMANPJGGP = 10;

	private uint DIAEHNPIOGH;

	public const int OHBALAADBNN = 11;

	private uint HFGLAPEFCMM;

	public const int DGHGCFJGKAA = 12;

	private static readonly MapField<uint, uint>.Codec NCFIAKANFON = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> AANBOGCLMFN = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IPGHLHANMKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameWitnessReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FOCADKENHOP
	{
		get
		{
			return HBIFOIEEMPK;
		}
		set
		{
			HBIFOIEEMPK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DMGDPLAHCGC
	{
		get
		{
			return CIIHHNLPIJL;
		}
		set
		{
			CIIHHNLPIJL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGKDJOAJPGD
	{
		get
		{
			return PNAEENDMOFE;
		}
		set
		{
			PNAEENDMOFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LNPEIEIBGBL
	{
		get
		{
			return OKFPJPGNJBN;
		}
		set
		{
			OKFPJPGNJBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ILLFIGFIKID
	{
		get
		{
			return DMGDCENELOI;
		}
		set
		{
			DMGDCENELOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OAFOIGIHEEI
	{
		get
		{
			return BOPHIGGLLEH;
		}
		set
		{
			BOPHIGGLLEH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GEIOFHPHFDO
	{
		get
		{
			return JCCKCPGHEHB;
		}
		set
		{
			JCCKCPGHEHB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MADBMNDKMHD
	{
		get
		{
			return DIAEHNPIOGH;
		}
		set
		{
			DIAEHNPIOGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFDHDNIGMGM
	{
		get
		{
			return HFGLAPEFCMM;
		}
		set
		{
			HFGLAPEFCMM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> CKMCMPKBDMB => AANBOGCLMFN;

	public uint JMKKBGLBBEP => FOCADKENHOP;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint PJGLDKEOBNI => INGKKACELNO;

	public uint MCFNCFFNAAJ => DMGDPLAHCGC;

	public uint FCMKJABEDAA => NGKDJOAJPGD;

	public uint PEFIKOHHFCA => LNPEIEIBGBL;

	public uint KENHNJAEDFL => ILLFIGFIKID;

	public uint JIEJEGEBNDJ => OAFOIGIHEEI;

	public uint LHHDFCELKMB => GEIOFHPHFDO;

	public uint MMKJDGLHHMH => MADBMNDKMHD;

	public uint PHDLJEFEJFD => NFDHDNIGMGM;

	public MapField<uint, uint> PDEEOEDOEGA => CKMCMPKBDMB;

	[DebuggerNonUserCode]
	public void MergeFrom(IPGHLHANMKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FOCADKENHOP != 0)
			{
				FOCADKENHOP = FAGMGGJEEDO.FOCADKENHOP;
			}
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			if (FAGMGGJEEDO.INGKKACELNO != 0)
			{
				INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
			}
			if (FAGMGGJEEDO.DMGDPLAHCGC != 0)
			{
				DMGDPLAHCGC = FAGMGGJEEDO.DMGDPLAHCGC;
			}
			if (FAGMGGJEEDO.NGKDJOAJPGD != 0)
			{
				NGKDJOAJPGD = FAGMGGJEEDO.NGKDJOAJPGD;
			}
			if (FAGMGGJEEDO.LNPEIEIBGBL != 0)
			{
				LNPEIEIBGBL = FAGMGGJEEDO.LNPEIEIBGBL;
			}
			if (FAGMGGJEEDO.ILLFIGFIKID != 0)
			{
				ILLFIGFIKID = FAGMGGJEEDO.ILLFIGFIKID;
			}
			if (FAGMGGJEEDO.OAFOIGIHEEI != 0)
			{
				OAFOIGIHEEI = FAGMGGJEEDO.OAFOIGIHEEI;
			}
			if (FAGMGGJEEDO.GEIOFHPHFDO != 0)
			{
				GEIOFHPHFDO = FAGMGGJEEDO.GEIOFHPHFDO;
			}
			if (FAGMGGJEEDO.MADBMNDKMHD != 0)
			{
				MADBMNDKMHD = FAGMGGJEEDO.MADBMNDKMHD;
			}
			if (FAGMGGJEEDO.NFDHDNIGMGM != 0)
			{
				NFDHDNIGMGM = FAGMGGJEEDO.NFDHDNIGMGM;
			}
			AANBOGCLMFN.Add(FAGMGGJEEDO.AANBOGCLMFN);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPGHLHANMKG);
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
				FOCADKENHOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				INGKKACELNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DMGDPLAHCGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NGKDJOAJPGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LNPEIEIBGBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				ILLFIGFIKID = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OAFOIGIHEEI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				GEIOFHPHFDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MADBMNDKMHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				NFDHDNIGMGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				AANBOGCLMFN.AddEntriesFrom(NJLELAOLJLP, NCFIAKANFON);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IPGHLHANMKG()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FOCADKENHOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FOCADKENHOP);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (INGKKACELNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(INGKKACELNO);
		}
		if (DMGDPLAHCGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DMGDPLAHCGC);
		}
		if (NGKDJOAJPGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NGKDJOAJPGD);
		}
		if (LNPEIEIBGBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LNPEIEIBGBL);
		}
		if (ILLFIGFIKID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(ILLFIGFIKID);
		}
		if (OAFOIGIHEEI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OAFOIGIHEEI);
		}
		if (GEIOFHPHFDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GEIOFHPHFDO);
		}
		if (MADBMNDKMHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MADBMNDKMHD);
		}
		if (NFDHDNIGMGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NFDHDNIGMGM);
		}
		AANBOGCLMFN.WriteTo(PIDKCNDGKEF, NCFIAKANFON);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FOCADKENHOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FOCADKENHOP);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (INGKKACELNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(INGKKACELNO);
		}
		if (DMGDPLAHCGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMGDPLAHCGC);
		}
		if (NGKDJOAJPGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGKDJOAJPGD);
		}
		if (LNPEIEIBGBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNPEIEIBGBL);
		}
		if (ILLFIGFIKID != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ILLFIGFIKID);
		}
		if (OAFOIGIHEEI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAFOIGIHEEI);
		}
		if (GEIOFHPHFDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEIOFHPHFDO);
		}
		if (MADBMNDKMHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MADBMNDKMHD);
		}
		if (NFDHDNIGMGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFDHDNIGMGM);
		}
		return num + AANBOGCLMFN.CalculateSize(NCFIAKANFON);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IPGHLHANMKG Clone()
	{
		return new IPGHLHANMKG(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IPGHLHANMKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FOCADKENHOP != FAGMGGJEEDO.FOCADKENHOP)
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (DMGDPLAHCGC != FAGMGGJEEDO.DMGDPLAHCGC)
		{
			return false;
		}
		if (NGKDJOAJPGD != FAGMGGJEEDO.NGKDJOAJPGD)
		{
			return false;
		}
		if (LNPEIEIBGBL != FAGMGGJEEDO.LNPEIEIBGBL)
		{
			return false;
		}
		if (ILLFIGFIKID != FAGMGGJEEDO.ILLFIGFIKID)
		{
			return false;
		}
		if (OAFOIGIHEEI != FAGMGGJEEDO.OAFOIGIHEEI)
		{
			return false;
		}
		if (GEIOFHPHFDO != FAGMGGJEEDO.GEIOFHPHFDO)
		{
			return false;
		}
		if (MADBMNDKMHD != FAGMGGJEEDO.MADBMNDKMHD)
		{
			return false;
		}
		if (NFDHDNIGMGM != FAGMGGJEEDO.NFDHDNIGMGM)
		{
			return false;
		}
		if (!CKMCMPKBDMB.Equals(FAGMGGJEEDO.CKMCMPKBDMB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FOCADKENHOP != 0)
		{
			num ^= FOCADKENHOP.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (INGKKACELNO != 0)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (DMGDPLAHCGC != 0)
		{
			num ^= DMGDPLAHCGC.GetHashCode();
		}
		if (NGKDJOAJPGD != 0)
		{
			num ^= NGKDJOAJPGD.GetHashCode();
		}
		if (LNPEIEIBGBL != 0)
		{
			num ^= LNPEIEIBGBL.GetHashCode();
		}
		if (ILLFIGFIKID != 0)
		{
			num ^= ILLFIGFIKID.GetHashCode();
		}
		if (OAFOIGIHEEI != 0)
		{
			num ^= OAFOIGIHEEI.GetHashCode();
		}
		if (GEIOFHPHFDO != 0)
		{
			num ^= GEIOFHPHFDO.GetHashCode();
		}
		if (MADBMNDKMHD != 0)
		{
			num ^= MADBMNDKMHD.GetHashCode();
		}
		if (NFDHDNIGMGM != 0)
		{
			num ^= NFDHDNIGMGM.GetHashCode();
		}
		return num ^ CKMCMPKBDMB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public IPGHLHANMKG(IPGHLHANMKG FAGMGGJEEDO)
		: this()
	{
		HBIFOIEEMPK = FAGMGGJEEDO.HBIFOIEEMPK;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		CIIHHNLPIJL = FAGMGGJEEDO.CIIHHNLPIJL;
		PNAEENDMOFE = FAGMGGJEEDO.PNAEENDMOFE;
		OKFPJPGNJBN = FAGMGGJEEDO.OKFPJPGNJBN;
		DMGDCENELOI = FAGMGGJEEDO.DMGDCENELOI;
		BOPHIGGLLEH = FAGMGGJEEDO.BOPHIGGLLEH;
		JCCKCPGHEHB = FAGMGGJEEDO.JCCKCPGHEHB;
		DIAEHNPIOGH = FAGMGGJEEDO.DIAEHNPIOGH;
		HFGLAPEFCMM = FAGMGGJEEDO.HFGLAPEFCMM;
		AANBOGCLMFN = FAGMGGJEEDO.AANBOGCLMFN.Clone();
	}

	public override long GetID()
	{
		return FOCADKENHOP;
	}
}
