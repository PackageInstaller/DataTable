using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class EDHHJCKBGMA : IMessage<EDHHJCKBGMA>, IMessage, IEquatable<EDHHJCKBGMA>, IDeepCloneable<EDHHJCKBGMA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EDHHJCKBGMA> MMNJJHHIGGP = new MessageParser<EDHHJCKBGMA>(() => new EDHHJCKBGMA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JIDMBJCEAMH = 1;

	private NMHBECAIFPC IJPCDFPDOMG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EDHHJCKBGMA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(21);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMHBECAIFPC KJFKFBKHAPP
	{
		get
		{
			return IJPCDFPDOMG;
		}
		set
		{
			IJPCDFPDOMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EDHHJCKBGMA()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EDHHJCKBGMA Clone()
	{
		return new EDHHJCKBGMA(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12415u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EDHHJCKBGMA(EDHHJCKBGMA FAGMGGJEEDO)
		: this()
	{
		IJPCDFPDOMG = ((FAGMGGJEEDO.IJPCDFPDOMG != null) ? FAGMGGJEEDO.IJPCDFPDOMG.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EDHHJCKBGMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KJFKFBKHAPP, FAGMGGJEEDO.KJFKFBKHAPP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EDHHJCKBGMA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IJPCDFPDOMG != null)
		{
			num ^= KJFKFBKHAPP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				continue;
			}
			if (IJPCDFPDOMG == null)
			{
				KJFKFBKHAPP = new NMHBECAIFPC();
			}
			NJLELAOLJLP.ReadMessage(KJFKFBKHAPP);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EDHHJCKBGMA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IJPCDFPDOMG != null)
		{
			if (IJPCDFPDOMG == null)
			{
				KJFKFBKHAPP = new NMHBECAIFPC();
			}
			KJFKFBKHAPP.MergeFrom(FAGMGGJEEDO.KJFKFBKHAPP);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IJPCDFPDOMG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KJFKFBKHAPP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IJPCDFPDOMG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KJFKFBKHAPP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
