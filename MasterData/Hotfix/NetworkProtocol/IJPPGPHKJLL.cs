using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IJPPGPHKJLL : IMessage<IJPPGPHKJLL>, IMessage, IEquatable<IJPPGPHKJLL>, IDeepCloneable<IJPPGPHKJLL>, IBufferMessage
{
	private static readonly MessageParser<IJPPGPHKJLL> MMNJJHHIGGP = new MessageParser<IJPPGPHKJLL>(() => new IJPPGPHKJLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JLGBDCAMLPJ = 1;

	private NMIHBHGFCGC MLOCOGCPKAM;

	public const int GNKCNDGKDKI = 2;

	private int EKDIAMJNLNE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IJPPGPHKJLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMIHBHGFCGC KNENHEMPCIB
	{
		get
		{
			return MLOCOGCPKAM;
		}
		set
		{
			MLOCOGCPKAM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KFBBKDNAHNC
	{
		get
		{
			return EKDIAMJNLNE;
		}
		set
		{
			EKDIAMJNLNE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJPPGPHKJLL Clone()
	{
		return new IJPPGPHKJLL(this);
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
				if (MLOCOGCPKAM == null)
				{
					KNENHEMPCIB = new NMIHBHGFCGC();
				}
				NJLELAOLJLP.ReadMessage(KNENHEMPCIB);
				break;
			case 16u:
				KFBBKDNAHNC = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJPPGPHKJLL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IJPPGPHKJLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MLOCOGCPKAM != null)
		{
			if (MLOCOGCPKAM == null)
			{
				KNENHEMPCIB = new NMIHBHGFCGC();
			}
			KNENHEMPCIB.MergeFrom(FAGMGGJEEDO.KNENHEMPCIB);
		}
		if (FAGMGGJEEDO.KFBBKDNAHNC != 0)
		{
			KFBBKDNAHNC = FAGMGGJEEDO.KFBBKDNAHNC;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MLOCOGCPKAM != null)
		{
			num ^= KNENHEMPCIB.GetHashCode();
		}
		if (KFBBKDNAHNC != 0)
		{
			num ^= KFBBKDNAHNC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MLOCOGCPKAM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KNENHEMPCIB);
		}
		if (KFBBKDNAHNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KFBBKDNAHNC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IJPPGPHKJLL()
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
	public IJPPGPHKJLL(IJPPGPHKJLL FAGMGGJEEDO)
		: this()
	{
		MLOCOGCPKAM = ((FAGMGGJEEDO.MLOCOGCPKAM != null) ? FAGMGGJEEDO.MLOCOGCPKAM.Clone() : null);
		EKDIAMJNLNE = FAGMGGJEEDO.EKDIAMJNLNE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IJPPGPHKJLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KNENHEMPCIB, FAGMGGJEEDO.KNENHEMPCIB))
		{
			return false;
		}
		if (KFBBKDNAHNC != FAGMGGJEEDO.KFBBKDNAHNC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MLOCOGCPKAM != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KNENHEMPCIB);
		}
		if (KFBBKDNAHNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(KFBBKDNAHNC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
