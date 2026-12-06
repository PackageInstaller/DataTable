using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LLHHKJGIBFM : IMessage<LLHHKJGIBFM>, IMessage, IEquatable<LLHHKJGIBFM>, IDeepCloneable<LLHHKJGIBFM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LLHHKJGIBFM> MMNJJHHIGGP = new MessageParser<LLHHKJGIBFM>(() => new LLHHKJGIBFM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NBLIJEMIKNN = 1;

	private CAEGLBFAMDG PMFAKMGBBAB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LLHHKJGIBFM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FriendReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAEGLBFAMDG AGIBHKEALKF
	{
		get
		{
			return PMFAKMGBBAB;
		}
		set
		{
			PMFAKMGBBAB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMFAKMGBBAB != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(AGIBHKEALKF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PMFAKMGBBAB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AGIBHKEALKF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LLHHKJGIBFM(LLHHKJGIBFM FAGMGGJEEDO)
		: this()
	{
		PMFAKMGBBAB = ((FAGMGGJEEDO.PMFAKMGBBAB != null) ? FAGMGGJEEDO.PMFAKMGBBAB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LLHHKJGIBFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(AGIBHKEALKF, FAGMGGJEEDO.AGIBHKEALKF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LLHHKJGIBFM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PMFAKMGBBAB != null)
		{
			if (PMFAKMGBBAB == null)
			{
				AGIBHKEALKF = new CAEGLBFAMDG();
			}
			AGIBHKEALKF.MergeFrom(FAGMGGJEEDO.AGIBHKEALKF);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLHHKJGIBFM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMFAKMGBBAB != null)
		{
			num ^= AGIBHKEALKF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10610u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LLHHKJGIBFM()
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
	public LLHHKJGIBFM Clone()
	{
		return new LLHHKJGIBFM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			if (PMFAKMGBBAB == null)
			{
				AGIBHKEALKF = new CAEGLBFAMDG();
			}
			NJLELAOLJLP.ReadMessage(AGIBHKEALKF);
		}
	}
}
