using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KFMPGEDIGLL : IMessage<KFMPGEDIGLL>, IMessage, IEquatable<KFMPGEDIGLL>, IDeepCloneable<KFMPGEDIGLL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KFMPGEDIGLL> MMNJJHHIGGP = new MessageParser<KFMPGEDIGLL>(() => new KFMPGEDIGLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HEKKICINCFN = 1;

	private HHKBPAPLLIM JFPPPNMMPDB;

	public const int BDLOHMFMBNI = 2;

	private bool NPCCCEHPOON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KFMPGEDIGLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(188);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHKBPAPLLIM IPPMDHLADAE
	{
		get
		{
			return JFPPPNMMPDB;
		}
		set
		{
			JFPPPNMMPDB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LBDGCFBIDNI
	{
		get
		{
			return NPCCCEHPOON;
		}
		set
		{
			NPCCCEHPOON = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KFMPGEDIGLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(IPPMDHLADAE, FAGMGGJEEDO.IPPMDHLADAE))
		{
			return false;
		}
		if (LBDGCFBIDNI != FAGMGGJEEDO.LBDGCFBIDNI)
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
		if (JFPPPNMMPDB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IPPMDHLADAE);
		}
		if (LBDGCFBIDNI)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JFPPPNMMPDB != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(IPPMDHLADAE);
		}
		if (LBDGCFBIDNI)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(LBDGCFBIDNI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFPPPNMMPDB != null)
		{
			num ^= IPPMDHLADAE.GetHashCode();
		}
		if (LBDGCFBIDNI)
		{
			num ^= LBDGCFBIDNI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KFMPGEDIGLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JFPPPNMMPDB != null)
		{
			if (JFPPPNMMPDB == null)
			{
				IPPMDHLADAE = new HHKBPAPLLIM();
			}
			IPPMDHLADAE.MergeFrom(FAGMGGJEEDO.IPPMDHLADAE);
		}
		if (FAGMGGJEEDO.LBDGCFBIDNI)
		{
			LBDGCFBIDNI = FAGMGGJEEDO.LBDGCFBIDNI;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMPGEDIGLL Clone()
	{
		return new KFMPGEDIGLL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFMPGEDIGLL(KFMPGEDIGLL FAGMGGJEEDO)
		: this()
	{
		JFPPPNMMPDB = ((FAGMGGJEEDO.JFPPPNMMPDB != null) ? FAGMGGJEEDO.JFPPPNMMPDB.Clone() : null);
		NPCCCEHPOON = FAGMGGJEEDO.NPCCCEHPOON;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29192u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMPGEDIGLL()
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
				if (JFPPPNMMPDB == null)
				{
					IPPMDHLADAE = new HHKBPAPLLIM();
				}
				NJLELAOLJLP.ReadMessage(IPPMDHLADAE);
				break;
			case 16u:
				LBDGCFBIDNI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFMPGEDIGLL);
	}
}
