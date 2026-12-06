using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DJAAAOJPPJL : IMessage<DJAAAOJPPJL>, IMessage, IEquatable<DJAAAOJPPJL>, IDeepCloneable<DJAAAOJPPJL>, IBufferMessage
{
	private static readonly MessageParser<DJAAAOJPPJL> MMNJJHHIGGP = new MessageParser<DJAAAOJPPJL>(() => new DJAAAOJPPJL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MKLHNHLPMKF = 3;

	private IPAEHFDFHKG EHMHAIMEEDB;

	public const int DCHILPHNCMC = 4;

	private IPAEHFDFHKG AIFEBPCPDEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DJAAAOJPPJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IPAEHFDFHKG LAAPKKFBGKO
	{
		get
		{
			return EHMHAIMEEDB;
		}
		set
		{
			EHMHAIMEEDB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IPAEHFDFHKG PAHIFHJIHFK
	{
		get
		{
			return AIFEBPCPDEM;
		}
		set
		{
			AIFEBPCPDEM = value;
		}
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
			case 26u:
				if (EHMHAIMEEDB == null)
				{
					LAAPKKFBGKO = new IPAEHFDFHKG();
				}
				NJLELAOLJLP.ReadMessage(LAAPKKFBGKO);
				break;
			case 34u:
				if (AIFEBPCPDEM == null)
				{
					PAHIFHJIHFK = new IPAEHFDFHKG();
				}
				NJLELAOLJLP.ReadMessage(PAHIFHJIHFK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJAAAOJPPJL()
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
	public DJAAAOJPPJL(DJAAAOJPPJL FAGMGGJEEDO)
		: this()
	{
		EHMHAIMEEDB = ((FAGMGGJEEDO.EHMHAIMEEDB != null) ? FAGMGGJEEDO.EHMHAIMEEDB.Clone() : null);
		AIFEBPCPDEM = ((FAGMGGJEEDO.AIFEBPCPDEM != null) ? FAGMGGJEEDO.AIFEBPCPDEM.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EHMHAIMEEDB != null)
		{
			num ^= LAAPKKFBGKO.GetHashCode();
		}
		if (AIFEBPCPDEM != null)
		{
			num ^= PAHIFHJIHFK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public DJAAAOJPPJL Clone()
	{
		return new DJAAAOJPPJL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DJAAAOJPPJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EHMHAIMEEDB != null)
		{
			if (EHMHAIMEEDB == null)
			{
				LAAPKKFBGKO = new IPAEHFDFHKG();
			}
			LAAPKKFBGKO.MergeFrom(FAGMGGJEEDO.LAAPKKFBGKO);
		}
		if (FAGMGGJEEDO.AIFEBPCPDEM != null)
		{
			if (AIFEBPCPDEM == null)
			{
				PAHIFHJIHFK = new IPAEHFDFHKG();
			}
			PAHIFHJIHFK.MergeFrom(FAGMGGJEEDO.PAHIFHJIHFK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJAAAOJPPJL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EHMHAIMEEDB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LAAPKKFBGKO);
		}
		if (AIFEBPCPDEM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PAHIFHJIHFK);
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
		if (EHMHAIMEEDB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LAAPKKFBGKO);
		}
		if (AIFEBPCPDEM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PAHIFHJIHFK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DJAAAOJPPJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LAAPKKFBGKO, FAGMGGJEEDO.LAAPKKFBGKO))
		{
			return false;
		}
		if (!object.Equals(PAHIFHJIHFK, FAGMGGJEEDO.PAHIFHJIHFK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
