using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HABGINIGALC : IMessage<HABGINIGALC>, IMessage, IEquatable<HABGINIGALC>, IDeepCloneable<HABGINIGALC>, IBufferMessage
{
	private static readonly MessageParser<HABGINIGALC> MMNJJHHIGGP = new MessageParser<HABGINIGALC>(() => new HABGINIGALC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MMIFKHEDEMN = 1;

	private int ANDJEOKFLIM;

	public const int GPHAPEPCJAJ = 2;

	private uint LLPECLHGDPG;

	public const int EMGCKEFFLGC = 3;

	private uint LIKMEEPNLEB;

	public const int EMGNCDIGPMG = 4;

	private uint NBAHGEENMPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HABGINIGALC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HKFLIBNNIOL.AJBGJDMNCDO.MessageTypes.get_Item(59);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CIFOEEDKKJG
	{
		get
		{
			return ANDJEOKFLIM;
		}
		set
		{
			ANDJEOKFLIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EBKLHNHBFHJ
	{
		get
		{
			return LLPECLHGDPG;
		}
		set
		{
			LLPECLHGDPG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IOMLNFKKGBH
	{
		get
		{
			return LIKMEEPNLEB;
		}
		set
		{
			LIKMEEPNLEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PBHLHLOBMAD
	{
		get
		{
			return NBAHGEENMPH;
		}
		set
		{
			NBAHGEENMPH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HABGINIGALC Clone()
	{
		return new HABGINIGALC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CIFOEEDKKJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CIFOEEDKKJG);
		}
		if (EBKLHNHBFHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EBKLHNHBFHJ);
		}
		if (IOMLNFKKGBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOMLNFKKGBH);
		}
		if (PBHLHLOBMAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBHLHLOBMAD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HABGINIGALC()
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
		if (CIFOEEDKKJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(CIFOEEDKKJG);
		}
		if (EBKLHNHBFHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EBKLHNHBFHJ);
		}
		if (IOMLNFKKGBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IOMLNFKKGBH);
		}
		if (PBHLHLOBMAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PBHLHLOBMAD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HABGINIGALC(HABGINIGALC FAGMGGJEEDO)
		: this()
	{
		ANDJEOKFLIM = FAGMGGJEEDO.ANDJEOKFLIM;
		LLPECLHGDPG = FAGMGGJEEDO.LLPECLHGDPG;
		LIKMEEPNLEB = FAGMGGJEEDO.LIKMEEPNLEB;
		NBAHGEENMPH = FAGMGGJEEDO.NBAHGEENMPH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				CIFOEEDKKJG = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				EBKLHNHBFHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IOMLNFKKGBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PBHLHLOBMAD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HABGINIGALC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CIFOEEDKKJG != FAGMGGJEEDO.CIFOEEDKKJG)
		{
			return false;
		}
		if (EBKLHNHBFHJ != FAGMGGJEEDO.EBKLHNHBFHJ)
		{
			return false;
		}
		if (IOMLNFKKGBH != FAGMGGJEEDO.IOMLNFKKGBH)
		{
			return false;
		}
		if (PBHLHLOBMAD != FAGMGGJEEDO.PBHLHLOBMAD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CIFOEEDKKJG != 0)
		{
			num ^= CIFOEEDKKJG.GetHashCode();
		}
		if (EBKLHNHBFHJ != 0)
		{
			num ^= EBKLHNHBFHJ.GetHashCode();
		}
		if (IOMLNFKKGBH != 0)
		{
			num ^= IOMLNFKKGBH.GetHashCode();
		}
		if (PBHLHLOBMAD != 0)
		{
			num ^= PBHLHLOBMAD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HABGINIGALC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HABGINIGALC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CIFOEEDKKJG != 0)
			{
				CIFOEEDKKJG = FAGMGGJEEDO.CIFOEEDKKJG;
			}
			if (FAGMGGJEEDO.EBKLHNHBFHJ != 0)
			{
				EBKLHNHBFHJ = FAGMGGJEEDO.EBKLHNHBFHJ;
			}
			if (FAGMGGJEEDO.IOMLNFKKGBH != 0)
			{
				IOMLNFKKGBH = FAGMGGJEEDO.IOMLNFKKGBH;
			}
			if (FAGMGGJEEDO.PBHLHLOBMAD != 0)
			{
				PBHLHLOBMAD = FAGMGGJEEDO.PBHLHLOBMAD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
