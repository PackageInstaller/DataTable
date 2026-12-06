using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CMDBCCHBLFP : IMessage<CMDBCCHBLFP>, IMessage, IEquatable<CMDBCCHBLFP>, IDeepCloneable<CMDBCCHBLFP>, IBufferMessage
{
	public enum MMKODLMOEAC
	{
		None = 0,
		NpcFigureRole = 100,
		MultiPartRole = 101
	}

	private static readonly MessageParser<CMDBCCHBLFP> MMNJJHHIGGP = new MessageParser<CMDBCCHBLFP>(() => new CMDBCCHBLFP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CKDJNEFLOFK = 1;

	private uint LBGKLMEFHNL;

	public const int CPAIODBBMGK = 100;

	public const int BPOCPNIABNO = 101;

	private object IFGEKNPHOLG;

	private MMKODLMOEAC NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CMDBCCHBLFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EKNFKEKBCBK
	{
		get
		{
			return LBGKLMEFHNL;
		}
		set
		{
			LBGKLMEFHNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GJFCLNLAPOK NCHPJCAHFPK
	{
		get
		{
			if (NFMKFPDAPIK != MMKODLMOEAC.NpcFigureRole)
			{
				return null;
			}
			return (GJFCLNLAPOK)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? MMKODLMOEAC.NpcFigureRole : MMKODLMOEAC.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDGIGKCKBGD JLHMKBPLDGB
	{
		get
		{
			if (NFMKFPDAPIK != MMKODLMOEAC.MultiPartRole)
			{
				return null;
			}
			return (CDGIGKCKBGD)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? MMKODLMOEAC.MultiPartRole : MMKODLMOEAC.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MMKODLMOEAC BMNIEEOHEIA => NFMKFPDAPIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CMDBCCHBLFP()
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
	public bool Equals(CMDBCCHBLFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EKNFKEKBCBK != FAGMGGJEEDO.EKNFKEKBCBK)
		{
			return false;
		}
		if (!object.Equals(NCHPJCAHFPK, FAGMGGJEEDO.NCHPJCAHFPK))
		{
			return false;
		}
		if (!object.Equals(JLHMKBPLDGB, FAGMGGJEEDO.JLHMKBPLDGB))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EKNFKEKBCBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EKNFKEKBCBK);
		}
		if (NFMKFPDAPIK == MMKODLMOEAC.NpcFigureRole)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(NCHPJCAHFPK);
		}
		if (NFMKFPDAPIK == MMKODLMOEAC.MultiPartRole)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(JLHMKBPLDGB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EKNFKEKBCBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKNFKEKBCBK);
		}
		if (NFMKFPDAPIK == MMKODLMOEAC.NpcFigureRole)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NCHPJCAHFPK);
		}
		if (NFMKFPDAPIK == MMKODLMOEAC.MultiPartRole)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(JLHMKBPLDGB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CMDBCCHBLFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EKNFKEKBCBK != 0)
		{
			EKNFKEKBCBK = FAGMGGJEEDO.EKNFKEKBCBK;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case MMKODLMOEAC.NpcFigureRole:
			if (NCHPJCAHFPK == null)
			{
				NCHPJCAHFPK = new GJFCLNLAPOK();
			}
			NCHPJCAHFPK.MergeFrom(FAGMGGJEEDO.NCHPJCAHFPK);
			break;
		case MMKODLMOEAC.MultiPartRole:
			if (JLHMKBPLDGB == null)
			{
				JLHMKBPLDGB = new CDGIGKCKBGD();
			}
			JLHMKBPLDGB.MergeFrom(FAGMGGJEEDO.JLHMKBPLDGB);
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
	public CMDBCCHBLFP(CMDBCCHBLFP FAGMGGJEEDO)
		: this()
	{
		LBGKLMEFHNL = FAGMGGJEEDO.LBGKLMEFHNL;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case MMKODLMOEAC.NpcFigureRole:
			NCHPJCAHFPK = FAGMGGJEEDO.NCHPJCAHFPK.Clone();
			break;
		case MMKODLMOEAC.MultiPartRole:
			JLHMKBPLDGB = FAGMGGJEEDO.JLHMKBPLDGB.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = MMKODLMOEAC.None;
		IFGEKNPHOLG = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CMDBCCHBLFP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CMDBCCHBLFP Clone()
	{
		return new CMDBCCHBLFP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EKNFKEKBCBK != 0)
		{
			num ^= EKNFKEKBCBK.GetHashCode();
		}
		if (NFMKFPDAPIK == MMKODLMOEAC.NpcFigureRole)
		{
			num ^= NCHPJCAHFPK.GetHashCode();
		}
		if (NFMKFPDAPIK == MMKODLMOEAC.MultiPartRole)
		{
			num ^= JLHMKBPLDGB.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				EKNFKEKBCBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 802u:
			{
				GJFCLNLAPOK gJFCLNLAPOK = new GJFCLNLAPOK();
				if (NFMKFPDAPIK == MMKODLMOEAC.NpcFigureRole)
				{
					gJFCLNLAPOK.MergeFrom(NCHPJCAHFPK);
				}
				NJLELAOLJLP.ReadMessage(gJFCLNLAPOK);
				NCHPJCAHFPK = gJFCLNLAPOK;
				break;
			}
			case 810u:
			{
				CDGIGKCKBGD cDGIGKCKBGD = new CDGIGKCKBGD();
				if (NFMKFPDAPIK == MMKODLMOEAC.MultiPartRole)
				{
					cDGIGKCKBGD.MergeFrom(JLHMKBPLDGB);
				}
				NJLELAOLJLP.ReadMessage(cDGIGKCKBGD);
				JLHMKBPLDGB = cDGIGKCKBGD;
				break;
			}
			}
		}
	}
}
