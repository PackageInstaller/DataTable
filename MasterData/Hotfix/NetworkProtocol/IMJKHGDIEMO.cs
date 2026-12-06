using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IMJKHGDIEMO : IMessage<IMJKHGDIEMO>, IMessage, IEquatable<IMJKHGDIEMO>, IDeepCloneable<IMJKHGDIEMO>, IBufferMessage
{
	private static readonly MessageParser<IMJKHGDIEMO> MMNJJHHIGGP = new MessageParser<IMJKHGDIEMO>(() => new IMJKHGDIEMO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DACPKBFJEJK = 2;

	private uint BFPKBMJMIMO;

	public const int GPHHOAEELGJ = 3;

	private bool MKIPMFLODFE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IMJKHGDIEMO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AfkReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LLEGOJJGBKK
	{
		get
		{
			return MKIPMFLODFE;
		}
		set
		{
			MKIPMFLODFE = value;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMJKHGDIEMO()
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
	public IMJKHGDIEMO Clone()
	{
		return new IMJKHGDIEMO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (LLEGOJJGBKK)
		{
			num ^= LLEGOJJGBKK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IMJKHGDIEMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.LLEGOJJGBKK)
			{
				LLEGOJJGBKK = FAGMGGJEEDO.LLEGOJJGBKK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMJKHGDIEMO(IMJKHGDIEMO FAGMGGJEEDO)
		: this()
	{
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		MKIPMFLODFE = FAGMGGJEEDO.MKIPMFLODFE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 16u:
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LLEGOJJGBKK = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMJKHGDIEMO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (LLEGOJJGBKK)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IMJKHGDIEMO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (LLEGOJJGBKK != FAGMGGJEEDO.LLEGOJJGBKK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (LLEGOJJGBKK)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(LLEGOJJGBKK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
