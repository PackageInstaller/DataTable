using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FBHKOCFHDDP : IMessage<FBHKOCFHDDP>, IMessage, IEquatable<FBHKOCFHDDP>, IDeepCloneable<FBHKOCFHDDP>, IBufferMessage
{
	public enum LHPMNFKGING
	{
		None = 0,
		TargetRole = 3,
		TargetGrid = 4
	}

	private static readonly MessageParser<FBHKOCFHDDP> MMNJJHHIGGP = new MessageParser<FBHKOCFHDDP>(() => new FBHKOCFHDDP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IMKHJDLJJOA = 1;

	private int AMHDGPMMEFH;

	public const int OHFIOGIAFCG = 2;

	private long HMEGJJHHANN;

	public const int EHJEDLFFEKO = 3;

	public const int CIBDNDPHGAD = 4;

	private object ADCPJPLDBEE;

	private LHPMNFKGING FMJKOJJGBMA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FBHKOCFHDDP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(17);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LPBDKLADNIF
	{
		get
		{
			return HMEGJJHHANN;
		}
		set
		{
			HMEGJJHHANN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long MEPGNAHLAMK
	{
		get
		{
			if (FMJKOJJGBMA != LHPMNFKGING.TargetRole)
			{
				return 0L;
			}
			return (long)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = LHPMNFKGING.TargetRole;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long MCLOGDOBJIH
	{
		get
		{
			if (FMJKOJJGBMA != LHPMNFKGING.TargetGrid)
			{
				return 0L;
			}
			return (long)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = LHPMNFKGING.TargetGrid;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LHPMNFKGING OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (LPBDKLADNIF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LPBDKLADNIF);
		}
		if (FMJKOJJGBMA == LHPMNFKGING.TargetRole)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MEPGNAHLAMK);
		}
		if (FMJKOJJGBMA == LHPMNFKGING.TargetGrid)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MCLOGDOBJIH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBHKOCFHDDP()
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
	public void MergeFrom(FBHKOCFHDDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
			{
				HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
			}
			if (FAGMGGJEEDO.LPBDKLADNIF != 0L)
			{
				LPBDKLADNIF = FAGMGGJEEDO.LPBDKLADNIF;
			}
			switch (FAGMGGJEEDO.OCBKOKIHDOB)
			{
			case LHPMNFKGING.TargetRole:
				MEPGNAHLAMK = FAGMGGJEEDO.MEPGNAHLAMK;
				break;
			case LHPMNFKGING.TargetGrid:
				MCLOGDOBJIH = FAGMGGJEEDO.MCLOGDOBJIH;
				break;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBHKOCFHDDP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				LPBDKLADNIF = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				MEPGNAHLAMK = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				MCLOGDOBJIH = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBHKOCFHDDP(FBHKOCFHDDP FAGMGGJEEDO)
		: this()
	{
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		HMEGJJHHANN = FAGMGGJEEDO.HMEGJJHHANN;
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case LHPMNFKGING.TargetRole:
			MEPGNAHLAMK = FAGMGGJEEDO.MEPGNAHLAMK;
			break;
		case LHPMNFKGING.TargetGrid:
			MCLOGDOBJIH = FAGMGGJEEDO.MCLOGDOBJIH;
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FBHKOCFHDDP FAGMGGJEEDO)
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
		if (LPBDKLADNIF != FAGMGGJEEDO.LPBDKLADNIF)
		{
			return false;
		}
		if (MEPGNAHLAMK != FAGMGGJEEDO.MEPGNAHLAMK)
		{
			return false;
		}
		if (MCLOGDOBJIH != FAGMGGJEEDO.MCLOGDOBJIH)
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
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = LHPMNFKGING.None;
		ADCPJPLDBEE = null;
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
		if (LPBDKLADNIF != 0L)
		{
			num ^= LPBDKLADNIF.GetHashCode();
		}
		if (FMJKOJJGBMA == LHPMNFKGING.TargetRole)
		{
			num ^= MEPGNAHLAMK.GetHashCode();
		}
		if (FMJKOJJGBMA == LHPMNFKGING.TargetGrid)
		{
			num ^= MCLOGDOBJIH.GetHashCode();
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (LPBDKLADNIF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(LPBDKLADNIF);
		}
		if (FMJKOJJGBMA == LHPMNFKGING.TargetRole)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(MEPGNAHLAMK);
		}
		if (FMJKOJJGBMA == LHPMNFKGING.TargetGrid)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(MCLOGDOBJIH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public FBHKOCFHDDP Clone()
	{
		return new FBHKOCFHDDP(this);
	}
}
