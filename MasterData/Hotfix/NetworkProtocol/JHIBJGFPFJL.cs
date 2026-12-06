using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class JHIBJGFPFJL : IMessage<JHIBJGFPFJL>, IMessage, IEquatable<JHIBJGFPFJL>, IDeepCloneable<JHIBJGFPFJL>, IBufferMessage
{
	private static readonly MessageParser<JHIBJGFPFJL> MMNJJHHIGGP = new MessageParser<JHIBJGFPFJL>(() => new JHIBJGFPFJL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EJOKPOGLHOE = 1;

	private long AKEIIHNAOKB;

	public const int HKAAMAAMPGM = 2;

	private uint OKAFJHFIDGC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JHIBJGFPFJL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(24);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CINGKCFMPDI
	{
		get
		{
			return AKEIIHNAOKB;
		}
		set
		{
			AKEIIHNAOKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GOFELJIOFLI
	{
		get
		{
			return OKAFJHFIDGC;
		}
		set
		{
			OKAFJHFIDGC = value;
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
				CINGKCFMPDI = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				GOFELJIOFLI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CINGKCFMPDI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(CINGKCFMPDI);
		}
		if (GOFELJIOFLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GOFELJIOFLI);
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
		if (CINGKCFMPDI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CINGKCFMPDI);
		}
		if (GOFELJIOFLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOFELJIOFLI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JHIBJGFPFJL(JHIBJGFPFJL FAGMGGJEEDO)
		: this()
	{
		AKEIIHNAOKB = FAGMGGJEEDO.AKEIIHNAOKB;
		OKAFJHFIDGC = FAGMGGJEEDO.OKAFJHFIDGC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JHIBJGFPFJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CINGKCFMPDI != 0L)
			{
				CINGKCFMPDI = FAGMGGJEEDO.CINGKCFMPDI;
			}
			if (FAGMGGJEEDO.GOFELJIOFLI != 0)
			{
				GOFELJIOFLI = FAGMGGJEEDO.GOFELJIOFLI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JHIBJGFPFJL Clone()
	{
		return new JHIBJGFPFJL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (CINGKCFMPDI != 0L)
		{
			num ^= CINGKCFMPDI.GetHashCode();
		}
		if (GOFELJIOFLI != 0)
		{
			num ^= GOFELJIOFLI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JHIBJGFPFJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CINGKCFMPDI != FAGMGGJEEDO.CINGKCFMPDI)
		{
			return false;
		}
		if (GOFELJIOFLI != FAGMGGJEEDO.GOFELJIOFLI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JHIBJGFPFJL()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHIBJGFPFJL);
	}
}
