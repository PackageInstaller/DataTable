using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OHPOJLGMLGP : IMessage<OHPOJLGMLGP>, IMessage, IEquatable<OHPOJLGMLGP>, IDeepCloneable<OHPOJLGMLGP>, IBufferMessage
{
	private static readonly MessageParser<OHPOJLGMLGP> MMNJJHHIGGP = new MessageParser<OHPOJLGMLGP>(() => new OHPOJLGMLGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DKFOKLBOKLK = 1;

	private uint CBCFKOOAJHC;

	public const int DFKKHEGNHHK = 2;

	private uint ICJBBAFADBF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OHPOJLGMLGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJLPIHGNCKG
	{
		get
		{
			return CBCFKOOAJHC;
		}
		set
		{
			CBCFKOOAJHC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DKELJJCIECN
	{
		get
		{
			return ICJBBAFADBF;
		}
		set
		{
			ICJBBAFADBF = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (MJLPIHGNCKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJLPIHGNCKG);
		}
		if (DKELJJCIECN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKELJJCIECN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OHPOJLGMLGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MJLPIHGNCKG != 0)
			{
				MJLPIHGNCKG = FAGMGGJEEDO.MJLPIHGNCKG;
			}
			if (FAGMGGJEEDO.DKELJJCIECN != 0)
			{
				DKELJJCIECN = FAGMGGJEEDO.DKELJJCIECN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				MJLPIHGNCKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DKELJJCIECN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MJLPIHGNCKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MJLPIHGNCKG);
		}
		if (DKELJJCIECN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DKELJJCIECN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHPOJLGMLGP Clone()
	{
		return new OHPOJLGMLGP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHPOJLGMLGP(OHPOJLGMLGP FAGMGGJEEDO)
		: this()
	{
		CBCFKOOAJHC = FAGMGGJEEDO.CBCFKOOAJHC;
		ICJBBAFADBF = FAGMGGJEEDO.ICJBBAFADBF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OHPOJLGMLGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJLPIHGNCKG != FAGMGGJEEDO.MJLPIHGNCKG)
		{
			return false;
		}
		if (DKELJJCIECN != FAGMGGJEEDO.DKELJJCIECN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHPOJLGMLGP()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHPOJLGMLGP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJLPIHGNCKG != 0)
		{
			num ^= MJLPIHGNCKG.GetHashCode();
		}
		if (DKELJJCIECN != 0)
		{
			num ^= DKELJJCIECN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
