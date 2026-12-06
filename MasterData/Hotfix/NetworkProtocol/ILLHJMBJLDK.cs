using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ILLHJMBJLDK : IMessage<ILLHJMBJLDK>, IMessage, IEquatable<ILLHJMBJLDK>, IDeepCloneable<ILLHJMBJLDK>, IBufferMessage
{
	private static readonly MessageParser<ILLHJMBJLDK> MMNJJHHIGGP = new MessageParser<ILLHJMBJLDK>(() => new ILLHJMBJLDK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IPFLCKFIDLB = 1;

	private int BADEPGACCMI;

	public const int EAOCPIOAAIL = 2;

	private int BOMOCDMIHJH;

	public const int CAJGAFIGGEN = 3;

	private int CPJBKHEBDIO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ILLHJMBJLDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CPBCCELOMJJ
	{
		get
		{
			return BADEPGACCMI;
		}
		set
		{
			BADEPGACCMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ECFJNJHLJDG
	{
		get
		{
			return BOMOCDMIHJH;
		}
		set
		{
			BOMOCDMIHJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int HNGACEDKJOA
	{
		get
		{
			return CPJBKHEBDIO;
		}
		set
		{
			CPJBKHEBDIO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ILLHJMBJLDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CPBCCELOMJJ != FAGMGGJEEDO.CPBCCELOMJJ)
		{
			return false;
		}
		if (ECFJNJHLJDG != FAGMGGJEEDO.ECFJNJHLJDG)
		{
			return false;
		}
		if (HNGACEDKJOA != FAGMGGJEEDO.HNGACEDKJOA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ILLHJMBJLDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CPBCCELOMJJ != 0)
			{
				CPBCCELOMJJ = FAGMGGJEEDO.CPBCCELOMJJ;
			}
			if (FAGMGGJEEDO.ECFJNJHLJDG != 0)
			{
				ECFJNJHLJDG = FAGMGGJEEDO.ECFJNJHLJDG;
			}
			if (FAGMGGJEEDO.HNGACEDKJOA != 0)
			{
				HNGACEDKJOA = FAGMGGJEEDO.HNGACEDKJOA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				CPBCCELOMJJ = NJLELAOLJLP.ReadInt32();
				break;
			case 16u:
				ECFJNJHLJDG = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				HNGACEDKJOA = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ILLHJMBJLDK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILLHJMBJLDK Clone()
	{
		return new ILLHJMBJLDK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILLHJMBJLDK(ILLHJMBJLDK FAGMGGJEEDO)
		: this()
	{
		BADEPGACCMI = FAGMGGJEEDO.BADEPGACCMI;
		BOMOCDMIHJH = FAGMGGJEEDO.BOMOCDMIHJH;
		CPJBKHEBDIO = FAGMGGJEEDO.CPJBKHEBDIO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (CPBCCELOMJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CPBCCELOMJJ);
		}
		if (ECFJNJHLJDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ECFJNJHLJDG);
		}
		if (HNGACEDKJOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HNGACEDKJOA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILLHJMBJLDK()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CPBCCELOMJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(CPBCCELOMJJ);
		}
		if (ECFJNJHLJDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(ECFJNJHLJDG);
		}
		if (HNGACEDKJOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(HNGACEDKJOA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CPBCCELOMJJ != 0)
		{
			num ^= CPBCCELOMJJ.GetHashCode();
		}
		if (ECFJNJHLJDG != 0)
		{
			num ^= ECFJNJHLJDG.GetHashCode();
		}
		if (HNGACEDKJOA != 0)
		{
			num ^= HNGACEDKJOA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
