using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DGCLLOMMHCN : IMessage<DGCLLOMMHCN>, IMessage, IEquatable<DGCLLOMMHCN>, IDeepCloneable<DGCLLOMMHCN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DGCLLOMMHCN> MMNJJHHIGGP = new MessageParser<DGCLLOMMHCN>(() => new DGCLLOMMHCN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKGBIMMJFME = 1;

	private EHLNLGMDLCK EJLBNPGPJAF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DGCLLOMMHCN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(83);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHLNLGMDLCK BKBOJJGDJMC
	{
		get
		{
			return EJLBNPGPJAF;
		}
		set
		{
			EJLBNPGPJAF = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10379u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EJLBNPGPJAF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKBOJJGDJMC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGCLLOMMHCN Clone()
	{
		return new DGCLLOMMHCN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DGCLLOMMHCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EJLBNPGPJAF != null)
		{
			if (EJLBNPGPJAF == null)
			{
				BKBOJJGDJMC = new EHLNLGMDLCK();
			}
			BKBOJJGDJMC.MergeFrom(FAGMGGJEEDO.BKBOJJGDJMC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DGCLLOMMHCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(BKBOJJGDJMC, FAGMGGJEEDO.BKBOJJGDJMC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EJLBNPGPJAF != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(BKBOJJGDJMC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGCLLOMMHCN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGCLLOMMHCN(DGCLLOMMHCN FAGMGGJEEDO)
		: this()
	{
		EJLBNPGPJAF = ((FAGMGGJEEDO.EJLBNPGPJAF != null) ? FAGMGGJEEDO.EJLBNPGPJAF.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			if (EJLBNPGPJAF == null)
			{
				BKBOJJGDJMC = new EHLNLGMDLCK();
			}
			NJLELAOLJLP.ReadMessage(BKBOJJGDJMC);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGCLLOMMHCN()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (EJLBNPGPJAF != null)
		{
			num ^= BKBOJJGDJMC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
