using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HLBPMHHKNDN : IMessage<HLBPMHHKNDN>, IMessage, IEquatable<HLBPMHHKNDN>, IDeepCloneable<HLBPMHHKNDN>, IBufferMessage
{
	public enum OKNLBMPGPDJ
	{
		None = 0,
		Player = 101,
		Enemy = 102,
		Summoned = 103
	}

	private static readonly MessageParser<HLBPMHHKNDN> MMNJJHHIGGP = new MessageParser<HLBPMHHKNDN>(() => new HLBPMHHKNDN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NOFOOCMELHL = 101;

	public const int EGOHLHCAFLK = 102;

	public const int FPPNKLGPPFK = 103;

	private object IFGEKNPHOLG;

	private OKNLBMPGPDJ NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HLBPMHHKNDN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFHBGHGAILP NEPGIDBICHN
	{
		get
		{
			if (NFMKFPDAPIK != OKNLBMPGPDJ.Player)
			{
				return null;
			}
			return (OFHBGHGAILP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OKNLBMPGPDJ.Player : OKNLBMPGPDJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CMDBCCHBLFP DMDLFEDPPDD
	{
		get
		{
			if (NFMKFPDAPIK != OKNLBMPGPDJ.Enemy)
			{
				return null;
			}
			return (CMDBCCHBLFP)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OKNLBMPGPDJ.Enemy : OKNLBMPGPDJ.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOIEGLOIPCN MIPDEAGPMJL
	{
		get
		{
			if (NFMKFPDAPIK != OKNLBMPGPDJ.Summoned)
			{
				return null;
			}
			return (OOIEGLOIPCN)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? OKNLBMPGPDJ.Summoned : OKNLBMPGPDJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OKNLBMPGPDJ BMNIEEOHEIA => NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HLBPMHHKNDN Clone()
	{
		return new HLBPMHHKNDN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HLBPMHHKNDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case OKNLBMPGPDJ.Player:
			if (NEPGIDBICHN == null)
			{
				NEPGIDBICHN = new OFHBGHGAILP();
			}
			NEPGIDBICHN.MergeFrom(FAGMGGJEEDO.NEPGIDBICHN);
			break;
		case OKNLBMPGPDJ.Enemy:
			if (DMDLFEDPPDD == null)
			{
				DMDLFEDPPDD = new CMDBCCHBLFP();
			}
			DMDLFEDPPDD.MergeFrom(FAGMGGJEEDO.DMDLFEDPPDD);
			break;
		case OKNLBMPGPDJ.Summoned:
			if (MIPDEAGPMJL == null)
			{
				MIPDEAGPMJL = new OOIEGLOIPCN();
			}
			MIPDEAGPMJL.MergeFrom(FAGMGGJEEDO.MIPDEAGPMJL);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = OKNLBMPGPDJ.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NFMKFPDAPIK == OKNLBMPGPDJ.Player)
		{
			num ^= NEPGIDBICHN.GetHashCode();
		}
		if (NFMKFPDAPIK == OKNLBMPGPDJ.Enemy)
		{
			num ^= DMDLFEDPPDD.GetHashCode();
		}
		if (NFMKFPDAPIK == OKNLBMPGPDJ.Summoned)
		{
			num ^= MIPDEAGPMJL.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HLBPMHHKNDN()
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
	public bool Equals(HLBPMHHKNDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NEPGIDBICHN, FAGMGGJEEDO.NEPGIDBICHN))
		{
			return false;
		}
		if (!object.Equals(DMDLFEDPPDD, FAGMGGJEEDO.DMDLFEDPPDD))
		{
			return false;
		}
		if (!object.Equals(MIPDEAGPMJL, FAGMGGJEEDO.MIPDEAGPMJL))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HLBPMHHKNDN(HLBPMHHKNDN FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case OKNLBMPGPDJ.Player:
			NEPGIDBICHN = FAGMGGJEEDO.NEPGIDBICHN.Clone();
			break;
		case OKNLBMPGPDJ.Enemy:
			DMDLFEDPPDD = FAGMGGJEEDO.DMDLFEDPPDD.Clone();
			break;
		case OKNLBMPGPDJ.Summoned:
			MIPDEAGPMJL = FAGMGGJEEDO.MIPDEAGPMJL.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NFMKFPDAPIK == OKNLBMPGPDJ.Player)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NEPGIDBICHN);
		}
		if (NFMKFPDAPIK == OKNLBMPGPDJ.Enemy)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(DMDLFEDPPDD);
		}
		if (NFMKFPDAPIK == OKNLBMPGPDJ.Summoned)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(MIPDEAGPMJL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLBPMHHKNDN);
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
			case 810u:
			{
				OFHBGHGAILP oFHBGHGAILP = new OFHBGHGAILP();
				if (NFMKFPDAPIK == OKNLBMPGPDJ.Player)
				{
					oFHBGHGAILP.MergeFrom(NEPGIDBICHN);
				}
				NJLELAOLJLP.ReadMessage(oFHBGHGAILP);
				NEPGIDBICHN = oFHBGHGAILP;
				break;
			}
			case 818u:
			{
				CMDBCCHBLFP cMDBCCHBLFP = new CMDBCCHBLFP();
				if (NFMKFPDAPIK == OKNLBMPGPDJ.Enemy)
				{
					cMDBCCHBLFP.MergeFrom(DMDLFEDPPDD);
				}
				NJLELAOLJLP.ReadMessage(cMDBCCHBLFP);
				DMDLFEDPPDD = cMDBCCHBLFP;
				break;
			}
			case 826u:
			{
				OOIEGLOIPCN oOIEGLOIPCN = new OOIEGLOIPCN();
				if (NFMKFPDAPIK == OKNLBMPGPDJ.Summoned)
				{
					oOIEGLOIPCN.MergeFrom(MIPDEAGPMJL);
				}
				NJLELAOLJLP.ReadMessage(oOIEGLOIPCN);
				MIPDEAGPMJL = oOIEGLOIPCN;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NFMKFPDAPIK == OKNLBMPGPDJ.Player)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(NEPGIDBICHN);
		}
		if (NFMKFPDAPIK == OKNLBMPGPDJ.Enemy)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(DMDLFEDPPDD);
		}
		if (NFMKFPDAPIK == OKNLBMPGPDJ.Summoned)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(MIPDEAGPMJL);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
