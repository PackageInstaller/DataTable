using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class AHKGBCAEBCA : IMessage<AHKGBCAEBCA>, IMessage, IEquatable<AHKGBCAEBCA>, IDeepCloneable<AHKGBCAEBCA>, IBufferMessage
{
	public enum JLJHPAHKPNL
	{
		None = 0,
		BattleNode = 4,
		ShopNode = 5,
		SelectNode = 6,
		GunNode = 7,
		SupplyNode = 8
	}

	private static readonly MessageParser<AHKGBCAEBCA> MMNJJHHIGGP = new MessageParser<AHKGBCAEBCA>(() => new AHKGBCAEBCA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GDDHAGFDNEG = 1;

	private uint IJFHMODNJJJ;

	public const int DJGNMKEIMEK = 2;

	private uint JIBHHIOHEJH;

	public const int ABEOPJPGCCA = 3;

	private bool MCAPKBKGIOI;

	public const int ELPCJKIDNBN = 4;

	public const int OPABIGIBOCC = 5;

	public const int IKJBEEICHPF = 6;

	public const int EKOCDIMFGEA = 7;

	public const int KOGNIGMDIBM = 8;

	private object FMFPFONDHKP;

	private JLJHPAHKPNL MMLFLEDMAAH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AHKGBCAEBCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LPPNHNIELOA
	{
		get
		{
			return IJFHMODNJJJ;
		}
		set
		{
			IJFHMODNJJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BLDJLHNKEBF
	{
		get
		{
			return JIBHHIOHEJH;
		}
		set
		{
			JIBHHIOHEJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool IHFPCLKLNDO
	{
		get
		{
			return MCAPKBKGIOI;
		}
		set
		{
			MCAPKBKGIOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public BNLFOIOEADH GNJNEPJOOIC
	{
		get
		{
			if (MMLFLEDMAAH != JLJHPAHKPNL.BattleNode)
			{
				return null;
			}
			return (BNLFOIOEADH)FMFPFONDHKP;
		}
		set
		{
			FMFPFONDHKP = value;
			MMLFLEDMAAH = ((value != null) ? JLJHPAHKPNL.BattleNode : JLJHPAHKPNL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[Obsolete]
	[DebuggerNonUserCode]
	public AFLNJBBBCJK KBDNCCKEGNE
	{
		get
		{
			if (MMLFLEDMAAH != JLJHPAHKPNL.ShopNode)
			{
				return null;
			}
			return (AFLNJBBBCJK)FMFPFONDHKP;
		}
		set
		{
			FMFPFONDHKP = value;
			MMLFLEDMAAH = ((value != null) ? JLJHPAHKPNL.ShopNode : JLJHPAHKPNL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public KPLJBLBHABM OHPIIKLAGPA
	{
		get
		{
			if (MMLFLEDMAAH != JLJHPAHKPNL.SelectNode)
			{
				return null;
			}
			return (KPLJBLBHABM)FMFPFONDHKP;
		}
		set
		{
			FMFPFONDHKP = value;
			MMLFLEDMAAH = ((value != null) ? JLJHPAHKPNL.SelectNode : JLJHPAHKPNL.None);
		}
	}

	[Obsolete]
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OPAHOFKOIEJ EPDLMPFHOAB
	{
		get
		{
			if (MMLFLEDMAAH != JLJHPAHKPNL.GunNode)
			{
				return null;
			}
			return (OPAHOFKOIEJ)FMFPFONDHKP;
		}
		set
		{
			FMFPFONDHKP = value;
			MMLFLEDMAAH = ((value != null) ? JLJHPAHKPNL.GunNode : JLJHPAHKPNL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public DEKCJGDGIKK LKPKLOKNEJA
	{
		get
		{
			if (MMLFLEDMAAH != JLJHPAHKPNL.SupplyNode)
			{
				return null;
			}
			return (DEKCJGDGIKK)FMFPFONDHKP;
		}
		set
		{
			FMFPFONDHKP = value;
			MMLFLEDMAAH = ((value != null) ? JLJHPAHKPNL.SupplyNode : JLJHPAHKPNL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLJHPAHKPNL BAOMMFHMJEG => MMLFLEDMAAH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void GIOPMMPOPML()
	{
		MMLFLEDMAAH = JLJHPAHKPNL.None;
		FMFPFONDHKP = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHKGBCAEBCA Clone()
	{
		return new AHKGBCAEBCA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHKGBCAEBCA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPPNHNIELOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LPPNHNIELOA);
		}
		if (BLDJLHNKEBF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BLDJLHNKEBF);
		}
		if (IHFPCLKLNDO)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(IHFPCLKLNDO);
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.BattleNode)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GNJNEPJOOIC);
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.ShopNode)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(KBDNCCKEGNE);
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.SelectNode)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(OHPIIKLAGPA);
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.GunNode)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(EPDLMPFHOAB);
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.SupplyNode)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(LKPKLOKNEJA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LPPNHNIELOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPPNHNIELOA);
		}
		if (BLDJLHNKEBF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLDJLHNKEBF);
		}
		if (IHFPCLKLNDO)
		{
			num += 2;
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.BattleNode)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNJNEPJOOIC);
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.ShopNode)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KBDNCCKEGNE);
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.SelectNode)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OHPIIKLAGPA);
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.GunNode)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EPDLMPFHOAB);
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.SupplyNode)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LKPKLOKNEJA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AHKGBCAEBCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LPPNHNIELOA != 0)
		{
			LPPNHNIELOA = FAGMGGJEEDO.LPPNHNIELOA;
		}
		if (FAGMGGJEEDO.BLDJLHNKEBF != 0)
		{
			BLDJLHNKEBF = FAGMGGJEEDO.BLDJLHNKEBF;
		}
		if (FAGMGGJEEDO.IHFPCLKLNDO)
		{
			IHFPCLKLNDO = FAGMGGJEEDO.IHFPCLKLNDO;
		}
		switch (FAGMGGJEEDO.BAOMMFHMJEG)
		{
		case JLJHPAHKPNL.BattleNode:
			if (GNJNEPJOOIC == null)
			{
				GNJNEPJOOIC = new BNLFOIOEADH();
			}
			GNJNEPJOOIC.MergeFrom(FAGMGGJEEDO.GNJNEPJOOIC);
			break;
		case JLJHPAHKPNL.ShopNode:
			if (KBDNCCKEGNE == null)
			{
				KBDNCCKEGNE = new AFLNJBBBCJK();
			}
			KBDNCCKEGNE.MergeFrom(FAGMGGJEEDO.KBDNCCKEGNE);
			break;
		case JLJHPAHKPNL.SelectNode:
			if (OHPIIKLAGPA == null)
			{
				OHPIIKLAGPA = new KPLJBLBHABM();
			}
			OHPIIKLAGPA.MergeFrom(FAGMGGJEEDO.OHPIIKLAGPA);
			break;
		case JLJHPAHKPNL.GunNode:
			if (EPDLMPFHOAB == null)
			{
				EPDLMPFHOAB = new OPAHOFKOIEJ();
			}
			EPDLMPFHOAB.MergeFrom(FAGMGGJEEDO.EPDLMPFHOAB);
			break;
		case JLJHPAHKPNL.SupplyNode:
			if (LKPKLOKNEJA == null)
			{
				LKPKLOKNEJA = new DEKCJGDGIKK();
			}
			LKPKLOKNEJA.MergeFrom(FAGMGGJEEDO.LKPKLOKNEJA);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHKGBCAEBCA(AHKGBCAEBCA FAGMGGJEEDO)
		: this()
	{
		IJFHMODNJJJ = FAGMGGJEEDO.IJFHMODNJJJ;
		JIBHHIOHEJH = FAGMGGJEEDO.JIBHHIOHEJH;
		MCAPKBKGIOI = FAGMGGJEEDO.MCAPKBKGIOI;
		switch (FAGMGGJEEDO.BAOMMFHMJEG)
		{
		case JLJHPAHKPNL.BattleNode:
			GNJNEPJOOIC = FAGMGGJEEDO.GNJNEPJOOIC.Clone();
			break;
		case JLJHPAHKPNL.ShopNode:
			KBDNCCKEGNE = FAGMGGJEEDO.KBDNCCKEGNE.Clone();
			break;
		case JLJHPAHKPNL.SelectNode:
			OHPIIKLAGPA = FAGMGGJEEDO.OHPIIKLAGPA.Clone();
			break;
		case JLJHPAHKPNL.GunNode:
			EPDLMPFHOAB = FAGMGGJEEDO.EPDLMPFHOAB.Clone();
			break;
		case JLJHPAHKPNL.SupplyNode:
			LKPKLOKNEJA = FAGMGGJEEDO.LKPKLOKNEJA.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AHKGBCAEBCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LPPNHNIELOA != FAGMGGJEEDO.LPPNHNIELOA)
		{
			return false;
		}
		if (BLDJLHNKEBF != FAGMGGJEEDO.BLDJLHNKEBF)
		{
			return false;
		}
		if (IHFPCLKLNDO != FAGMGGJEEDO.IHFPCLKLNDO)
		{
			return false;
		}
		if (!object.Equals(GNJNEPJOOIC, FAGMGGJEEDO.GNJNEPJOOIC))
		{
			return false;
		}
		if (!object.Equals(KBDNCCKEGNE, FAGMGGJEEDO.KBDNCCKEGNE))
		{
			return false;
		}
		if (!object.Equals(OHPIIKLAGPA, FAGMGGJEEDO.OHPIIKLAGPA))
		{
			return false;
		}
		if (!object.Equals(EPDLMPFHOAB, FAGMGGJEEDO.EPDLMPFHOAB))
		{
			return false;
		}
		if (!object.Equals(LKPKLOKNEJA, FAGMGGJEEDO.LKPKLOKNEJA))
		{
			return false;
		}
		if (BAOMMFHMJEG != FAGMGGJEEDO.BAOMMFHMJEG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHKGBCAEBCA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LPPNHNIELOA != 0)
		{
			num ^= LPPNHNIELOA.GetHashCode();
		}
		if (BLDJLHNKEBF != 0)
		{
			num ^= BLDJLHNKEBF.GetHashCode();
		}
		if (IHFPCLKLNDO)
		{
			num ^= IHFPCLKLNDO.GetHashCode();
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.BattleNode)
		{
			num ^= GNJNEPJOOIC.GetHashCode();
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.ShopNode)
		{
			num ^= KBDNCCKEGNE.GetHashCode();
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.SelectNode)
		{
			num ^= OHPIIKLAGPA.GetHashCode();
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.GunNode)
		{
			num ^= EPDLMPFHOAB.GetHashCode();
		}
		if (MMLFLEDMAAH == JLJHPAHKPNL.SupplyNode)
		{
			num ^= LKPKLOKNEJA.GetHashCode();
		}
		num ^= (int)MMLFLEDMAAH;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				LPPNHNIELOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BLDJLHNKEBF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IHFPCLKLNDO = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
			{
				BNLFOIOEADH bNLFOIOEADH = new BNLFOIOEADH();
				if (MMLFLEDMAAH == JLJHPAHKPNL.BattleNode)
				{
					bNLFOIOEADH.MergeFrom(GNJNEPJOOIC);
				}
				NJLELAOLJLP.ReadMessage(bNLFOIOEADH);
				GNJNEPJOOIC = bNLFOIOEADH;
				break;
			}
			case 42u:
			{
				AFLNJBBBCJK aFLNJBBBCJK = new AFLNJBBBCJK();
				if (MMLFLEDMAAH == JLJHPAHKPNL.ShopNode)
				{
					aFLNJBBBCJK.MergeFrom(KBDNCCKEGNE);
				}
				NJLELAOLJLP.ReadMessage(aFLNJBBBCJK);
				KBDNCCKEGNE = aFLNJBBBCJK;
				break;
			}
			case 50u:
			{
				KPLJBLBHABM kPLJBLBHABM = new KPLJBLBHABM();
				if (MMLFLEDMAAH == JLJHPAHKPNL.SelectNode)
				{
					kPLJBLBHABM.MergeFrom(OHPIIKLAGPA);
				}
				NJLELAOLJLP.ReadMessage(kPLJBLBHABM);
				OHPIIKLAGPA = kPLJBLBHABM;
				break;
			}
			case 58u:
			{
				OPAHOFKOIEJ oPAHOFKOIEJ = new OPAHOFKOIEJ();
				if (MMLFLEDMAAH == JLJHPAHKPNL.GunNode)
				{
					oPAHOFKOIEJ.MergeFrom(EPDLMPFHOAB);
				}
				NJLELAOLJLP.ReadMessage(oPAHOFKOIEJ);
				EPDLMPFHOAB = oPAHOFKOIEJ;
				break;
			}
			case 66u:
			{
				DEKCJGDGIKK dEKCJGDGIKK = new DEKCJGDGIKK();
				if (MMLFLEDMAAH == JLJHPAHKPNL.SupplyNode)
				{
					dEKCJGDGIKK.MergeFrom(LKPKLOKNEJA);
				}
				NJLELAOLJLP.ReadMessage(dEKCJGDGIKK);
				LKPKLOKNEJA = dEKCJGDGIKK;
				break;
			}
			}
		}
	}
}
