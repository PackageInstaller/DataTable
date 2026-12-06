using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FAIDIKHBKGE : IMessage<FAIDIKHBKGE>, IMessage, IEquatable<FAIDIKHBKGE>, IDeepCloneable<FAIDIKHBKGE>, IBufferMessage
{
	private static readonly MessageParser<FAIDIKHBKGE> MMNJJHHIGGP = new MessageParser<FAIDIKHBKGE>(() => new FAIDIKHBKGE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MDLPCEBEILP = 1;

	private bool BGNDPHKBHIM;

	public const int LBLJPBLODFA = 2;

	private int BPPJACNPFIE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FAIDIKHBKGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GCHCBHBKPML
	{
		get
		{
			return BGNDPHKBHIM;
		}
		set
		{
			BGNDPHKBHIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int JBAADMBMJJE
	{
		get
		{
			return BPPJACNPFIE;
		}
		set
		{
			BPPJACNPFIE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GCHCBHBKPML)
		{
			num += 2;
		}
		if (JBAADMBMJJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JBAADMBMJJE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAIDIKHBKGE Clone()
	{
		return new FAIDIKHBKGE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FAIDIKHBKGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GCHCBHBKPML)
			{
				GCHCBHBKPML = FAGMGGJEEDO.GCHCBHBKPML;
			}
			if (FAGMGGJEEDO.JBAADMBMJJE != 0)
			{
				JBAADMBMJJE = FAGMGGJEEDO.JBAADMBMJJE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAIDIKHBKGE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FAIDIKHBKGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GCHCBHBKPML != FAGMGGJEEDO.GCHCBHBKPML)
		{
			return false;
		}
		if (JBAADMBMJJE != FAGMGGJEEDO.JBAADMBMJJE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GCHCBHBKPML)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(GCHCBHBKPML);
		}
		if (JBAADMBMJJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(JBAADMBMJJE);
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
		if (GCHCBHBKPML)
		{
			num ^= GCHCBHBKPML.GetHashCode();
		}
		if (JBAADMBMJJE != 0)
		{
			num ^= JBAADMBMJJE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAIDIKHBKGE(FAIDIKHBKGE FAGMGGJEEDO)
		: this()
	{
		BGNDPHKBHIM = FAGMGGJEEDO.BGNDPHKBHIM;
		BPPJACNPFIE = FAGMGGJEEDO.BPPJACNPFIE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAIDIKHBKGE()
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
				GCHCBHBKPML = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
				JBAADMBMJJE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
