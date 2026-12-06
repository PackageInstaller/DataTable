using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GFCKEPLJBKE : IMessage<GFCKEPLJBKE>, IMessage, IEquatable<GFCKEPLJBKE>, IDeepCloneable<GFCKEPLJBKE>, IBufferMessage, DJNHOCIIBMF
{
	public enum JDKEMLMGAKJ
	{
		None = 0,
		ChangeDiscountEvent = 3,
		AddNewGoodEvent = 4,
		AddToken = 5
	}

	private static readonly MessageParser<GFCKEPLJBKE> MMNJJHHIGGP = new MessageParser<GFCKEPLJBKE>(() => new GFCKEPLJBKE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int GBDHDCOKKAH = 2;

	private uint HCOJDKJBFPP;

	public const int ECIEKJGNKJC = 6;

	private uint PLBKMBPGKKC;

	public const int GIGBBEMKHLM = 3;

	public const int KKFHAJECHGH = 4;

	public const int LGBGGJMJFDL = 5;

	private object BKFPCMNDBBA;

	private JDKEMLMGAKJ IIBJDMDJJMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GFCKEPLJBKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(188);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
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
	[GeneratedCode("protoc", null)]
	public uint FKCGMDOLMEF
	{
		get
		{
			return PLBKMBPGKKC;
		}
		set
		{
			PLBKMBPGKKC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GEBOAAEPCJE NLMEKNIDCDC
	{
		get
		{
			if (IIBJDMDJJMA != JDKEMLMGAKJ.ChangeDiscountEvent)
			{
				return null;
			}
			return (GEBOAAEPCJE)BKFPCMNDBBA;
		}
		set
		{
			BKFPCMNDBBA = value;
			IIBJDMDJJMA = ((value != null) ? JDKEMLMGAKJ.ChangeDiscountEvent : JDKEMLMGAKJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ELJBBNMGNLL KHOJPCDFDOO
	{
		get
		{
			if (IIBJDMDJJMA != JDKEMLMGAKJ.AddNewGoodEvent)
			{
				return null;
			}
			return (ELJBBNMGNLL)BKFPCMNDBBA;
		}
		set
		{
			BKFPCMNDBBA = value;
			IIBJDMDJJMA = ((value != null) ? JDKEMLMGAKJ.AddNewGoodEvent : JDKEMLMGAKJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PPDEDEFKDID CCMKHEDGEKC
	{
		get
		{
			if (IIBJDMDJJMA != JDKEMLMGAKJ.AddToken)
			{
				return null;
			}
			return (PPDEDEFKDID)BKFPCMNDBBA;
		}
		set
		{
			BKFPCMNDBBA = value;
			IIBJDMDJJMA = ((value != null) ? JDKEMLMGAKJ.AddToken : JDKEMLMGAKJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JDKEMLMGAKJ BMKOODNIEIN => IIBJDMDJJMA;

	public uint KGGCAEPMFHB()
	{
		return 12639u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GFCKEPLJBKE(GFCKEPLJBKE FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		PLBKMBPGKKC = FAGMGGJEEDO.PLBKMBPGKKC;
		switch (FAGMGGJEEDO.BMKOODNIEIN)
		{
		case JDKEMLMGAKJ.ChangeDiscountEvent:
			NLMEKNIDCDC = FAGMGGJEEDO.NLMEKNIDCDC.Clone();
			break;
		case JDKEMLMGAKJ.AddNewGoodEvent:
			KHOJPCDFDOO = FAGMGGJEEDO.KHOJPCDFDOO.Clone();
			break;
		case JDKEMLMGAKJ.AddToken:
			CCMKHEDGEKC = FAGMGGJEEDO.CCMKHEDGEKC.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GFCKEPLJBKE()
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
	public void MergeFrom(GFCKEPLJBKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
		{
			EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
		}
		if (FAGMGGJEEDO.FKCGMDOLMEF != 0)
		{
			FKCGMDOLMEF = FAGMGGJEEDO.FKCGMDOLMEF;
		}
		switch (FAGMGGJEEDO.BMKOODNIEIN)
		{
		case JDKEMLMGAKJ.ChangeDiscountEvent:
			if (NLMEKNIDCDC == null)
			{
				NLMEKNIDCDC = new GEBOAAEPCJE();
			}
			NLMEKNIDCDC.MergeFrom(FAGMGGJEEDO.NLMEKNIDCDC);
			break;
		case JDKEMLMGAKJ.AddNewGoodEvent:
			if (KHOJPCDFDOO == null)
			{
				KHOJPCDFDOO = new ELJBBNMGNLL();
			}
			KHOJPCDFDOO.MergeFrom(FAGMGGJEEDO.KHOJPCDFDOO);
			break;
		case JDKEMLMGAKJ.AddToken:
			if (CCMKHEDGEKC == null)
			{
				CCMKHEDGEKC = new PPDEDEFKDID();
			}
			CCMKHEDGEKC.MergeFrom(FAGMGGJEEDO.CCMKHEDGEKC);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
			{
				GEBOAAEPCJE gEBOAAEPCJE = new GEBOAAEPCJE();
				if (IIBJDMDJJMA == JDKEMLMGAKJ.ChangeDiscountEvent)
				{
					gEBOAAEPCJE.MergeFrom(NLMEKNIDCDC);
				}
				NJLELAOLJLP.ReadMessage(gEBOAAEPCJE);
				NLMEKNIDCDC = gEBOAAEPCJE;
				break;
			}
			case 34u:
			{
				ELJBBNMGNLL eLJBBNMGNLL = new ELJBBNMGNLL();
				if (IIBJDMDJJMA == JDKEMLMGAKJ.AddNewGoodEvent)
				{
					eLJBBNMGNLL.MergeFrom(KHOJPCDFDOO);
				}
				NJLELAOLJLP.ReadMessage(eLJBBNMGNLL);
				KHOJPCDFDOO = eLJBBNMGNLL;
				break;
			}
			case 42u:
			{
				PPDEDEFKDID pPDEDEFKDID = new PPDEDEFKDID();
				if (IIBJDMDJJMA == JDKEMLMGAKJ.AddToken)
				{
					pPDEDEFKDID.MergeFrom(CCMKHEDGEKC);
				}
				NJLELAOLJLP.ReadMessage(pPDEDEFKDID);
				CCMKHEDGEKC = pPDEDEFKDID;
				break;
			}
			case 48u:
				FKCGMDOLMEF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFCKEPLJBKE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		if (FKCGMDOLMEF != 0)
		{
			num ^= FKCGMDOLMEF.GetHashCode();
		}
		if (IIBJDMDJJMA == JDKEMLMGAKJ.ChangeDiscountEvent)
		{
			num ^= NLMEKNIDCDC.GetHashCode();
		}
		if (IIBJDMDJJMA == JDKEMLMGAKJ.AddNewGoodEvent)
		{
			num ^= KHOJPCDFDOO.GetHashCode();
		}
		if (IIBJDMDJJMA == JDKEMLMGAKJ.AddToken)
		{
			num ^= CCMKHEDGEKC.GetHashCode();
		}
		num ^= (int)IIBJDMDJJMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		if (IIBJDMDJJMA == JDKEMLMGAKJ.ChangeDiscountEvent)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NLMEKNIDCDC);
		}
		if (IIBJDMDJJMA == JDKEMLMGAKJ.AddNewGoodEvent)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KHOJPCDFDOO);
		}
		if (IIBJDMDJJMA == JDKEMLMGAKJ.AddToken)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CCMKHEDGEKC);
		}
		if (FKCGMDOLMEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FKCGMDOLMEF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		if (FKCGMDOLMEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKCGMDOLMEF);
		}
		if (IIBJDMDJJMA == JDKEMLMGAKJ.ChangeDiscountEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLMEKNIDCDC);
		}
		if (IIBJDMDJJMA == JDKEMLMGAKJ.AddNewGoodEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KHOJPCDFDOO);
		}
		if (IIBJDMDJJMA == JDKEMLMGAKJ.AddToken)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CCMKHEDGEKC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void KEIFEJENKHO()
	{
		IIBJDMDJJMA = JDKEMLMGAKJ.None;
		BKFPCMNDBBA = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GFCKEPLJBKE Clone()
	{
		return new GFCKEPLJBKE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GFCKEPLJBKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (FKCGMDOLMEF != FAGMGGJEEDO.FKCGMDOLMEF)
		{
			return false;
		}
		if (!object.Equals(NLMEKNIDCDC, FAGMGGJEEDO.NLMEKNIDCDC))
		{
			return false;
		}
		if (!object.Equals(KHOJPCDFDOO, FAGMGGJEEDO.KHOJPCDFDOO))
		{
			return false;
		}
		if (!object.Equals(CCMKHEDGEKC, FAGMGGJEEDO.CCMKHEDGEKC))
		{
			return false;
		}
		if (BMKOODNIEIN != FAGMGGJEEDO.BMKOODNIEIN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
