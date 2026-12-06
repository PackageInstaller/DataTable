using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PFDJJDMDPMK : IMessage<PFDJJDMDPMK>, IMessage, IEquatable<PFDJJDMDPMK>, IDeepCloneable<PFDJJDMDPMK>, IBufferMessage
{
	private static readonly MessageParser<PFDJJDMDPMK> MMNJJHHIGGP = new MessageParser<PFDJJDMDPMK>(() => new PFDJJDMDPMK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KGAPDNNELLH = 1;

	private uint OGAHMFHPCEC;

	public const int NFFKLFNKNMN = 2;

	private ulong CFKNGNGLEOK;

	public const int PLCJGKHMEGN = 3;

	private uint JJCEBNAMNJD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PFDJJDMDPMK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(46);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GKPFKAGLMBB
	{
		get
		{
			return OGAHMFHPCEC;
		}
		set
		{
			OGAHMFHPCEC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong LMCEFIBOBLK
	{
		get
		{
			return CFKNGNGLEOK;
		}
		set
		{
			CFKNGNGLEOK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GAELANHOPDJ
	{
		get
		{
			return JJCEBNAMNJD;
		}
		set
		{
			JJCEBNAMNJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PFDJJDMDPMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GKPFKAGLMBB != FAGMGGJEEDO.GKPFKAGLMBB)
		{
			return false;
		}
		if (LMCEFIBOBLK != FAGMGGJEEDO.LMCEFIBOBLK)
		{
			return false;
		}
		if (GAELANHOPDJ != FAGMGGJEEDO.GAELANHOPDJ)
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GKPFKAGLMBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GKPFKAGLMBB);
		}
		if (LMCEFIBOBLK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(LMCEFIBOBLK);
		}
		if (GAELANHOPDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GAELANHOPDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFDJJDMDPMK(PFDJJDMDPMK FAGMGGJEEDO)
		: this()
	{
		OGAHMFHPCEC = FAGMGGJEEDO.OGAHMFHPCEC;
		CFKNGNGLEOK = FAGMGGJEEDO.CFKNGNGLEOK;
		JJCEBNAMNJD = FAGMGGJEEDO.JJCEBNAMNJD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFDJJDMDPMK Clone()
	{
		return new PFDJJDMDPMK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PFDJJDMDPMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GKPFKAGLMBB != 0)
			{
				GKPFKAGLMBB = FAGMGGJEEDO.GKPFKAGLMBB;
			}
			if (FAGMGGJEEDO.LMCEFIBOBLK != 0L)
			{
				LMCEFIBOBLK = FAGMGGJEEDO.LMCEFIBOBLK;
			}
			if (FAGMGGJEEDO.GAELANHOPDJ != 0)
			{
				GAELANHOPDJ = FAGMGGJEEDO.GAELANHOPDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GKPFKAGLMBB != 0)
		{
			num ^= GKPFKAGLMBB.GetHashCode();
		}
		if (LMCEFIBOBLK != 0L)
		{
			num ^= LMCEFIBOBLK.GetHashCode();
		}
		if (GAELANHOPDJ != 0)
		{
			num ^= GAELANHOPDJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				GKPFKAGLMBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LMCEFIBOBLK = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				GAELANHOPDJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PFDJJDMDPMK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PFDJJDMDPMK()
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
	public int CalculateSize()
	{
		int num = 0;
		if (GKPFKAGLMBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKPFKAGLMBB);
		}
		if (LMCEFIBOBLK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(LMCEFIBOBLK);
		}
		if (GAELANHOPDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAELANHOPDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
