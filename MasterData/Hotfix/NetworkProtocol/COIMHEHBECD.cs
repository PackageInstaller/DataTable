using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class COIMHEHBECD : IMessage<COIMHEHBECD>, IMessage, IEquatable<COIMHEHBECD>, IDeepCloneable<COIMHEHBECD>, IBufferMessage
{
	private static readonly MessageParser<COIMHEHBECD> MMNJJHHIGGP = new MessageParser<COIMHEHBECD>(() => new COIMHEHBECD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHOOJMDLAOH = 1;

	private GODMBHJLDDM FKKHLOBNPJF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<COIMHEHBECD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GODMBHJLDDM LCKPJBPHNOJ
	{
		get
		{
			return FKKHLOBNPJF;
		}
		set
		{
			FKKHLOBNPJF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			if (FKKHLOBNPJF == null)
			{
				LCKPJBPHNOJ = new GODMBHJLDDM();
			}
			NJLELAOLJLP.ReadMessage(LCKPJBPHNOJ);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FKKHLOBNPJF != null)
		{
			num ^= LCKPJBPHNOJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FKKHLOBNPJF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LCKPJBPHNOJ);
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
	public COIMHEHBECD Clone()
	{
		return new COIMHEHBECD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public COIMHEHBECD(COIMHEHBECD FAGMGGJEEDO)
		: this()
	{
		FKKHLOBNPJF = ((FAGMGGJEEDO.FKKHLOBNPJF != null) ? FAGMGGJEEDO.FKKHLOBNPJF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(COIMHEHBECD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FKKHLOBNPJF != null)
		{
			if (FKKHLOBNPJF == null)
			{
				LCKPJBPHNOJ = new GODMBHJLDDM();
			}
			LCKPJBPHNOJ.MergeFrom(FAGMGGJEEDO.LCKPJBPHNOJ);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FKKHLOBNPJF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LCKPJBPHNOJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as COIMHEHBECD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public COIMHEHBECD()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(COIMHEHBECD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LCKPJBPHNOJ, FAGMGGJEEDO.LCKPJBPHNOJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
