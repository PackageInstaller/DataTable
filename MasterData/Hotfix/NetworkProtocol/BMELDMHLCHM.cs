using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BMELDMHLCHM : IMessage<BMELDMHLCHM>, IMessage, IEquatable<BMELDMHLCHM>, IDeepCloneable<BMELDMHLCHM>, IBufferMessage
{
	public enum FOIBMIIGEID
	{
		None = 0,
		Skill = 3,
		StandBy = 4,
		Move = 5,
		Actions = 6,
		Interaction = 7
	}

	private static readonly MessageParser<BMELDMHLCHM> MMNJJHHIGGP = new MessageParser<BMELDMHLCHM>(() => new BMELDMHLCHM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IMKHJDLJJOA = 1;

	private int AMHDGPMMEFH;

	public const int CBAJKBNLJGH = 2;

	private long GOAJGHEMLFI;

	public const int PDKAIMKPEFJ = 8;

	private bool KKHAMEMOIKI;

	public const int LKLGFFBMGNN = 3;

	public const int FCHDIAJNBPC = 4;

	public const int BHPKEFCGCLK = 5;

	public const int NOHDEBFPAHF = 6;

	public const int HDFPHLMDPAM = 7;

	public const int DLICOMACDLJ = 9;

	private int HDPJAIMEAMB;

	private object ADCPJPLDBEE;

	private FOIBMIIGEID FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BMELDMHLCHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HDDGKBNFCJN
	{
		get
		{
			return KKHAMEMOIKI;
		}
		set
		{
			KKHAMEMOIKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLJGDBPFNEI AMOOGBFOCCJ
	{
		get
		{
			if (FMJKOJJGBMA != FOIBMIIGEID.Skill)
			{
				return null;
			}
			return (CLJGDBPFNEI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? FOIBMIIGEID.Skill : FOIBMIIGEID.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JANPBAMKOMC PILIIKBCPIM
	{
		get
		{
			if (FMJKOJJGBMA != FOIBMIIGEID.StandBy)
			{
				return null;
			}
			return (JANPBAMKOMC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? FOIBMIIGEID.StandBy : FOIBMIIGEID.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HFHEDHDPEHI FEEJPOONKEC
	{
		get
		{
			if (FMJKOJJGBMA != FOIBMIIGEID.Move)
			{
				return null;
			}
			return (HFHEDHDPEHI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? FOIBMIIGEID.Move : FOIBMIIGEID.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LDMKIIINIAC PGKHFAIIAJA
	{
		get
		{
			if (FMJKOJJGBMA != FOIBMIIGEID.Actions)
			{
				return null;
			}
			return (LDMKIIINIAC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? FOIBMIIGEID.Actions : FOIBMIIGEID.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADOIHFJCKCD DAMCOCEBPJB
	{
		get
		{
			if (FMJKOJJGBMA != FOIBMIIGEID.Interaction)
			{
				return null;
			}
			return (ADOIHFJCKCD)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? FOIBMIIGEID.Interaction : FOIBMIIGEID.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CNLDLBNDOJO
	{
		get
		{
			return HDPJAIMEAMB;
		}
		set
		{
			HDPJAIMEAMB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FOIBMIIGEID OCBKOKIHDOB => FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BMELDMHLCHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (HDDGKBNFCJN != FAGMGGJEEDO.HDDGKBNFCJN)
		{
			return false;
		}
		if (!object.Equals(AMOOGBFOCCJ, FAGMGGJEEDO.AMOOGBFOCCJ))
		{
			return false;
		}
		if (!object.Equals(PILIIKBCPIM, FAGMGGJEEDO.PILIIKBCPIM))
		{
			return false;
		}
		if (!object.Equals(FEEJPOONKEC, FAGMGGJEEDO.FEEJPOONKEC))
		{
			return false;
		}
		if (!object.Equals(PGKHFAIIAJA, FAGMGGJEEDO.PGKHFAIIAJA))
		{
			return false;
		}
		if (!object.Equals(DAMCOCEBPJB, FAGMGGJEEDO.DAMCOCEBPJB))
		{
			return false;
		}
		if (CNLDLBNDOJO != FAGMGGJEEDO.CNLDLBNDOJO)
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMELDMHLCHM()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMELDMHLCHM Clone()
	{
		return new BMELDMHLCHM(this);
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
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
			{
				CLJGDBPFNEI cLJGDBPFNEI = new CLJGDBPFNEI();
				if (FMJKOJJGBMA == FOIBMIIGEID.Skill)
				{
					cLJGDBPFNEI.MergeFrom(AMOOGBFOCCJ);
				}
				NJLELAOLJLP.ReadMessage(cLJGDBPFNEI);
				AMOOGBFOCCJ = cLJGDBPFNEI;
				break;
			}
			case 34u:
			{
				JANPBAMKOMC jANPBAMKOMC = new JANPBAMKOMC();
				if (FMJKOJJGBMA == FOIBMIIGEID.StandBy)
				{
					jANPBAMKOMC.MergeFrom(PILIIKBCPIM);
				}
				NJLELAOLJLP.ReadMessage(jANPBAMKOMC);
				PILIIKBCPIM = jANPBAMKOMC;
				break;
			}
			case 42u:
			{
				HFHEDHDPEHI hFHEDHDPEHI = new HFHEDHDPEHI();
				if (FMJKOJJGBMA == FOIBMIIGEID.Move)
				{
					hFHEDHDPEHI.MergeFrom(FEEJPOONKEC);
				}
				NJLELAOLJLP.ReadMessage(hFHEDHDPEHI);
				FEEJPOONKEC = hFHEDHDPEHI;
				break;
			}
			case 50u:
			{
				LDMKIIINIAC lDMKIIINIAC = new LDMKIIINIAC();
				if (FMJKOJJGBMA == FOIBMIIGEID.Actions)
				{
					lDMKIIINIAC.MergeFrom(PGKHFAIIAJA);
				}
				NJLELAOLJLP.ReadMessage(lDMKIIINIAC);
				PGKHFAIIAJA = lDMKIIINIAC;
				break;
			}
			case 58u:
			{
				ADOIHFJCKCD aDOIHFJCKCD = new ADOIHFJCKCD();
				if (FMJKOJJGBMA == FOIBMIIGEID.Interaction)
				{
					aDOIHFJCKCD.MergeFrom(DAMCOCEBPJB);
				}
				NJLELAOLJLP.ReadMessage(aDOIHFJCKCD);
				DAMCOCEBPJB = aDOIHFJCKCD;
				break;
			}
			case 64u:
				HDDGKBNFCJN = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				CNLDLBNDOJO = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Skill)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(AMOOGBFOCCJ);
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.StandBy)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PILIIKBCPIM);
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Move)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FEEJPOONKEC);
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Actions)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(PGKHFAIIAJA);
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Interaction)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(DAMCOCEBPJB);
		}
		if (HDDGKBNFCJN)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(HDDGKBNFCJN);
		}
		if (CNLDLBNDOJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt32(CNLDLBNDOJO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BMELDMHLCHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
		{
			HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
		}
		if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
		{
			GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
		}
		if (FAGMGGJEEDO.HDDGKBNFCJN)
		{
			HDDGKBNFCJN = FAGMGGJEEDO.HDDGKBNFCJN;
		}
		if (FAGMGGJEEDO.CNLDLBNDOJO != 0)
		{
			CNLDLBNDOJO = FAGMGGJEEDO.CNLDLBNDOJO;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case FOIBMIIGEID.Skill:
			if (AMOOGBFOCCJ == null)
			{
				AMOOGBFOCCJ = new CLJGDBPFNEI();
			}
			AMOOGBFOCCJ.MergeFrom(FAGMGGJEEDO.AMOOGBFOCCJ);
			break;
		case FOIBMIIGEID.StandBy:
			if (PILIIKBCPIM == null)
			{
				PILIIKBCPIM = new JANPBAMKOMC();
			}
			PILIIKBCPIM.MergeFrom(FAGMGGJEEDO.PILIIKBCPIM);
			break;
		case FOIBMIIGEID.Move:
			if (FEEJPOONKEC == null)
			{
				FEEJPOONKEC = new HFHEDHDPEHI();
			}
			FEEJPOONKEC.MergeFrom(FAGMGGJEEDO.FEEJPOONKEC);
			break;
		case FOIBMIIGEID.Actions:
			if (PGKHFAIIAJA == null)
			{
				PGKHFAIIAJA = new LDMKIIINIAC();
			}
			PGKHFAIIAJA.MergeFrom(FAGMGGJEEDO.PGKHFAIIAJA);
			break;
		case FOIBMIIGEID.Interaction:
			if (DAMCOCEBPJB == null)
			{
				DAMCOCEBPJB = new ADOIHFJCKCD();
			}
			DAMCOCEBPJB.MergeFrom(FAGMGGJEEDO.DAMCOCEBPJB);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (HDDGKBNFCJN)
		{
			num ^= HDDGKBNFCJN.GetHashCode();
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Skill)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.StandBy)
		{
			num ^= PILIIKBCPIM.GetHashCode();
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Move)
		{
			num ^= FEEJPOONKEC.GetHashCode();
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Actions)
		{
			num ^= PGKHFAIIAJA.GetHashCode();
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Interaction)
		{
			num ^= DAMCOCEBPJB.GetHashCode();
		}
		if (CNLDLBNDOJO != 0)
		{
			num ^= CNLDLBNDOJO.GetHashCode();
		}
		num ^= (int)FMJKOJJGBMA;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = FOIBMIIGEID.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMELDMHLCHM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (HDDGKBNFCJN)
		{
			num += 2;
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Skill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AMOOGBFOCCJ);
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.StandBy)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PILIIKBCPIM);
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Move)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FEEJPOONKEC);
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Actions)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGKHFAIIAJA);
		}
		if (FMJKOJJGBMA == FOIBMIIGEID.Interaction)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DAMCOCEBPJB);
		}
		if (CNLDLBNDOJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CNLDLBNDOJO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMELDMHLCHM(BMELDMHLCHM FAGMGGJEEDO)
		: this()
	{
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		KKHAMEMOIKI = FAGMGGJEEDO.KKHAMEMOIKI;
		HDPJAIMEAMB = FAGMGGJEEDO.HDPJAIMEAMB;
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case FOIBMIIGEID.Skill:
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ.Clone();
			break;
		case FOIBMIIGEID.StandBy:
			PILIIKBCPIM = FAGMGGJEEDO.PILIIKBCPIM.Clone();
			break;
		case FOIBMIIGEID.Move:
			FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC.Clone();
			break;
		case FOIBMIIGEID.Actions:
			PGKHFAIIAJA = FAGMGGJEEDO.PGKHFAIIAJA.Clone();
			break;
		case FOIBMIIGEID.Interaction:
			DAMCOCEBPJB = FAGMGGJEEDO.DAMCOCEBPJB.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
