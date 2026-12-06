using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OCLHLDECKLJ : IMessage<OCLHLDECKLJ>, IMessage, IEquatable<OCLHLDECKLJ>, IDeepCloneable<OCLHLDECKLJ>, IBufferMessage
{
	public enum JIIKMBDGDIG
	{
		None = 0,
		Skill = 3,
		Move = 4,
		Actions = 5
	}

	private static readonly MessageParser<OCLHLDECKLJ> MMNJJHHIGGP = new MessageParser<OCLHLDECKLJ>(() => new OCLHLDECKLJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IMKHJDLJJOA = 1;

	private int AMHDGPMMEFH;

	public const int CBAJKBNLJGH = 2;

	private long GOAJGHEMLFI;

	public const int LKLGFFBMGNN = 3;

	public const int BHPKEFCGCLK = 4;

	public const int NOHDEBFPAHF = 5;

	public const int DLICOMACDLJ = 6;

	private int HDPJAIMEAMB;

	private object ADCPJPLDBEE;

	private JIIKMBDGDIG FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OCLHLDECKLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public CLJGDBPFNEI AMOOGBFOCCJ
	{
		get
		{
			if (FMJKOJJGBMA != JIIKMBDGDIG.Skill)
			{
				return null;
			}
			return (CLJGDBPFNEI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? JIIKMBDGDIG.Skill : JIIKMBDGDIG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HFHEDHDPEHI FEEJPOONKEC
	{
		get
		{
			if (FMJKOJJGBMA != JIIKMBDGDIG.Move)
			{
				return null;
			}
			return (HFHEDHDPEHI)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? JIIKMBDGDIG.Move : JIIKMBDGDIG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LDMKIIINIAC PGKHFAIIAJA
	{
		get
		{
			if (FMJKOJJGBMA != JIIKMBDGDIG.Actions)
			{
				return null;
			}
			return (LDMKIIINIAC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? JIIKMBDGDIG.Actions : JIIKMBDGDIG.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public JIIKMBDGDIG OCBKOKIHDOB => FMJKOJJGBMA;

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
				if (FMJKOJJGBMA == JIIKMBDGDIG.Skill)
				{
					cLJGDBPFNEI.MergeFrom(AMOOGBFOCCJ);
				}
				NJLELAOLJLP.ReadMessage(cLJGDBPFNEI);
				AMOOGBFOCCJ = cLJGDBPFNEI;
				break;
			}
			case 34u:
			{
				HFHEDHDPEHI hFHEDHDPEHI = new HFHEDHDPEHI();
				if (FMJKOJJGBMA == JIIKMBDGDIG.Move)
				{
					hFHEDHDPEHI.MergeFrom(FEEJPOONKEC);
				}
				NJLELAOLJLP.ReadMessage(hFHEDHDPEHI);
				FEEJPOONKEC = hFHEDHDPEHI;
				break;
			}
			case 42u:
			{
				LDMKIIINIAC lDMKIIINIAC = new LDMKIIINIAC();
				if (FMJKOJJGBMA == JIIKMBDGDIG.Actions)
				{
					lDMKIIINIAC.MergeFrom(PGKHFAIIAJA);
				}
				NJLELAOLJLP.ReadMessage(lDMKIIINIAC);
				PGKHFAIIAJA = lDMKIIINIAC;
				break;
			}
			case 48u:
				CNLDLBNDOJO = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		if (FMJKOJJGBMA == JIIKMBDGDIG.Skill)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (FMJKOJJGBMA == JIIKMBDGDIG.Move)
		{
			num ^= FEEJPOONKEC.GetHashCode();
		}
		if (FMJKOJJGBMA == JIIKMBDGDIG.Actions)
		{
			num ^= PGKHFAIIAJA.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCLHLDECKLJ Clone()
	{
		return new OCLHLDECKLJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = JIIKMBDGDIG.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OCLHLDECKLJ FAGMGGJEEDO)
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
		if (!object.Equals(AMOOGBFOCCJ, FAGMGGJEEDO.AMOOGBFOCCJ))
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
	public OCLHLDECKLJ(OCLHLDECKLJ FAGMGGJEEDO)
		: this()
	{
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		HDPJAIMEAMB = FAGMGGJEEDO.HDPJAIMEAMB;
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case JIIKMBDGDIG.Skill:
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ.Clone();
			break;
		case JIIKMBDGDIG.Move:
			FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC.Clone();
			break;
		case JIIKMBDGDIG.Actions:
			PGKHFAIIAJA = FAGMGGJEEDO.PGKHFAIIAJA.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCLHLDECKLJ()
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
	public void MergeFrom(OCLHLDECKLJ FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.CNLDLBNDOJO != 0)
		{
			CNLDLBNDOJO = FAGMGGJEEDO.CNLDLBNDOJO;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case JIIKMBDGDIG.Skill:
			if (AMOOGBFOCCJ == null)
			{
				AMOOGBFOCCJ = new CLJGDBPFNEI();
			}
			AMOOGBFOCCJ.MergeFrom(FAGMGGJEEDO.AMOOGBFOCCJ);
			break;
		case JIIKMBDGDIG.Move:
			if (FEEJPOONKEC == null)
			{
				FEEJPOONKEC = new HFHEDHDPEHI();
			}
			FEEJPOONKEC.MergeFrom(FAGMGGJEEDO.FEEJPOONKEC);
			break;
		case JIIKMBDGDIG.Actions:
			if (PGKHFAIIAJA == null)
			{
				PGKHFAIIAJA = new LDMKIIINIAC();
			}
			PGKHFAIIAJA.MergeFrom(FAGMGGJEEDO.PGKHFAIIAJA);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		if (FMJKOJJGBMA == JIIKMBDGDIG.Skill)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(AMOOGBFOCCJ);
		}
		if (FMJKOJJGBMA == JIIKMBDGDIG.Move)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(FEEJPOONKEC);
		}
		if (FMJKOJJGBMA == JIIKMBDGDIG.Actions)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PGKHFAIIAJA);
		}
		if (CNLDLBNDOJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(CNLDLBNDOJO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OCLHLDECKLJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (FMJKOJJGBMA == JIIKMBDGDIG.Skill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AMOOGBFOCCJ);
		}
		if (FMJKOJJGBMA == JIIKMBDGDIG.Move)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FEEJPOONKEC);
		}
		if (FMJKOJJGBMA == JIIKMBDGDIG.Actions)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGKHFAIIAJA);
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
}
