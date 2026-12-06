using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PECALGDCHPP : IMessage<PECALGDCHPP>, IMessage, IEquatable<PECALGDCHPP>, IDeepCloneable<PECALGDCHPP>, IBufferMessage
{
	private static readonly MessageParser<PECALGDCHPP> MMNJJHHIGGP = new MessageParser<PECALGDCHPP>(() => new PECALGDCHPP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FEIGNLCKHGF = 1;

	private KIBHIIEOPFP APPFEGGDEKE;

	public const int LLINOFBFNED = 2;

	private KIBHIIEOPFP MNKMGCGMAAA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PECALGDCHPP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(50);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIBHIIEOPFP AOHLNEHFHOG
	{
		get
		{
			return APPFEGGDEKE;
		}
		set
		{
			APPFEGGDEKE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIBHIIEOPFP NLEIEDLHLHO
	{
		get
		{
			return MNKMGCGMAAA;
		}
		set
		{
			MNKMGCGMAAA = value;
		}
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
			case 10u:
				if (APPFEGGDEKE == null)
				{
					AOHLNEHFHOG = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(AOHLNEHFHOG);
				break;
			case 18u:
				if (MNKMGCGMAAA == null)
				{
					NLEIEDLHLHO = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(NLEIEDLHLHO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PECALGDCHPP Clone()
	{
		return new PECALGDCHPP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PECALGDCHPP(PECALGDCHPP FAGMGGJEEDO)
		: this()
	{
		APPFEGGDEKE = ((FAGMGGJEEDO.APPFEGGDEKE != null) ? FAGMGGJEEDO.APPFEGGDEKE.Clone() : null);
		MNKMGCGMAAA = ((FAGMGGJEEDO.MNKMGCGMAAA != null) ? FAGMGGJEEDO.MNKMGCGMAAA.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (APPFEGGDEKE != null)
		{
			num ^= AOHLNEHFHOG.GetHashCode();
		}
		if (MNKMGCGMAAA != null)
		{
			num ^= NLEIEDLHLHO.GetHashCode();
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
		if (APPFEGGDEKE != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(AOHLNEHFHOG);
		}
		if (MNKMGCGMAAA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NLEIEDLHLHO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PECALGDCHPP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PECALGDCHPP()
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
	public bool Equals(PECALGDCHPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(AOHLNEHFHOG, FAGMGGJEEDO.AOHLNEHFHOG))
		{
			return false;
		}
		if (!object.Equals(NLEIEDLHLHO, FAGMGGJEEDO.NLEIEDLHLHO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (APPFEGGDEKE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AOHLNEHFHOG);
		}
		if (MNKMGCGMAAA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLEIEDLHLHO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public void MergeFrom(PECALGDCHPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.APPFEGGDEKE != null)
		{
			if (APPFEGGDEKE == null)
			{
				AOHLNEHFHOG = new KIBHIIEOPFP();
			}
			AOHLNEHFHOG.MergeFrom(FAGMGGJEEDO.AOHLNEHFHOG);
		}
		if (FAGMGGJEEDO.MNKMGCGMAAA != null)
		{
			if (MNKMGCGMAAA == null)
			{
				NLEIEDLHLHO = new KIBHIIEOPFP();
			}
			NLEIEDLHLHO.MergeFrom(FAGMGGJEEDO.NLEIEDLHLHO);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
