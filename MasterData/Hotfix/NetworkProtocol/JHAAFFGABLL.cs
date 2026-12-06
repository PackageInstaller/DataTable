using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JHAAFFGABLL : IMessage<JHAAFFGABLL>, IMessage, IEquatable<JHAAFFGABLL>, IDeepCloneable<JHAAFFGABLL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JHAAFFGABLL> MMNJJHHIGGP = new MessageParser<JHAAFFGABLL>(() => new JHAAFFGABLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAHJGJKJEAO = 1;

	private JPMPMFICJBO KDKDCJEPJPN;

	public const int PCHLFGPMOOA = 2;

	private uint GHKHKMLBNOE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JHAAFFGABLL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPMPMFICJBO KPOBJBNKLJP
	{
		get
		{
			return KDKDCJEPJPN;
		}
		set
		{
			KDKDCJEPJPN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOKMJLBFECG
	{
		get
		{
			return GHKHKMLBNOE;
		}
		set
		{
			GHKHKMLBNOE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JHAAFFGABLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KPOBJBNKLJP, FAGMGGJEEDO.KPOBJBNKLJP))
		{
			return false;
		}
		if (BOKMJLBFECG != FAGMGGJEEDO.BOKMJLBFECG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 22013u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JHAAFFGABLL Clone()
	{
		return new JHAAFFGABLL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KDKDCJEPJPN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KPOBJBNKLJP);
		}
		if (BOKMJLBFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOKMJLBFECG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JHAAFFGABLL(JHAAFFGABLL FAGMGGJEEDO)
		: this()
	{
		KDKDCJEPJPN = ((FAGMGGJEEDO.KDKDCJEPJPN != null) ? FAGMGGJEEDO.KDKDCJEPJPN.Clone() : null);
		GHKHKMLBNOE = FAGMGGJEEDO.GHKHKMLBNOE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JHAAFFGABLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KDKDCJEPJPN != null)
		{
			if (KDKDCJEPJPN == null)
			{
				KPOBJBNKLJP = new JPMPMFICJBO();
			}
			KPOBJBNKLJP.MergeFrom(FAGMGGJEEDO.KPOBJBNKLJP);
		}
		if (FAGMGGJEEDO.BOKMJLBFECG != 0)
		{
			BOKMJLBFECG = FAGMGGJEEDO.BOKMJLBFECG;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JHAAFFGABLL()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KDKDCJEPJPN != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KPOBJBNKLJP);
		}
		if (BOKMJLBFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BOKMJLBFECG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHAAFFGABLL);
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
				if (KDKDCJEPJPN == null)
				{
					KPOBJBNKLJP = new JPMPMFICJBO();
				}
				NJLELAOLJLP.ReadMessage(KPOBJBNKLJP);
				break;
			case 16u:
				BOKMJLBFECG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KDKDCJEPJPN != null)
		{
			num ^= KPOBJBNKLJP.GetHashCode();
		}
		if (BOKMJLBFECG != 0)
		{
			num ^= BOKMJLBFECG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
