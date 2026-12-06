using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KBAPCOAGKOE : IMessage<KBAPCOAGKOE>, IMessage, IEquatable<KBAPCOAGKOE>, IDeepCloneable<KBAPCOAGKOE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KBAPCOAGKOE> MMNJJHHIGGP = new MessageParser<KBAPCOAGKOE>(() => new KBAPCOAGKOE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AOBABHBAJCM = 1;

	private ENAIMFJPCBI BHBLMIKHIKF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KBAPCOAGKOE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(66);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENAIMFJPCBI DOBPJKAEKBP
	{
		get
		{
			return BHBLMIKHIKF;
		}
		set
		{
			BHBLMIKHIKF = value;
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
			if (BHBLMIKHIKF == null)
			{
				DOBPJKAEKBP = new ENAIMFJPCBI();
			}
			NJLELAOLJLP.ReadMessage(DOBPJKAEKBP);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBAPCOAGKOE Clone()
	{
		return new KBAPCOAGKOE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BHBLMIKHIKF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(DOBPJKAEKBP);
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
		if (BHBLMIKHIKF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DOBPJKAEKBP);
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
		return Equals(FAGMGGJEEDO as KBAPCOAGKOE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBAPCOAGKOE()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBAPCOAGKOE(KBAPCOAGKOE FAGMGGJEEDO)
		: this()
	{
		BHBLMIKHIKF = ((FAGMGGJEEDO.BHBLMIKHIKF != null) ? FAGMGGJEEDO.BHBLMIKHIKF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BHBLMIKHIKF != null)
		{
			num ^= DOBPJKAEKBP.GetHashCode();
		}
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

	public uint KGGCAEPMFHB()
	{
		return 12561u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KBAPCOAGKOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BHBLMIKHIKF != null)
		{
			if (BHBLMIKHIKF == null)
			{
				DOBPJKAEKBP = new ENAIMFJPCBI();
			}
			DOBPJKAEKBP.MergeFrom(FAGMGGJEEDO.DOBPJKAEKBP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KBAPCOAGKOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(DOBPJKAEKBP, FAGMGGJEEDO.DOBPJKAEKBP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
