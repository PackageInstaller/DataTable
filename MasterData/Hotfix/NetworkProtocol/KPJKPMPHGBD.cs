using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KPJKPMPHGBD : IMessage<KPJKPMPHGBD>, IMessage, IEquatable<KPJKPMPHGBD>, IDeepCloneable<KPJKPMPHGBD>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KPJKPMPHGBD> MMNJJHHIGGP = new MessageParser<KPJKPMPHGBD>(() => new KPJKPMPHGBD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int INMHIEGOHKF = 2;

	private uint BNMEOMNFHGH;

	public const int NIHNOCKBDPG = 3;

	private OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD JMBBMBOMCKB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KPJKPMPHGBD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(48);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CKIPCENFILC
	{
		get
		{
			return BNMEOMNFHGH;
		}
		set
		{
			BNMEOMNFHGH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD MJCJGJMKAGE
	{
		get
		{
			return JMBBMBOMCKB;
		}
		set
		{
			JMBBMBOMCKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (CKIPCENFILC != 0)
		{
			num ^= CKIPCENFILC.GetHashCode();
		}
		if (MJCJGJMKAGE != OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD.Row)
		{
			num ^= MJCJGJMKAGE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CKIPCENFILC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MJCJGJMKAGE = (OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (CKIPCENFILC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKIPCENFILC);
		}
		if (MJCJGJMKAGE != OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD.Row)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MJCJGJMKAGE);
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
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (CKIPCENFILC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CKIPCENFILC);
		}
		if (MJCJGJMKAGE != OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD.Row)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)MJCJGJMKAGE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPJKPMPHGBD Clone()
	{
		return new KPJKPMPHGBD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KPJKPMPHGBD()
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
	public KPJKPMPHGBD(KPJKPMPHGBD FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		BNMEOMNFHGH = FAGMGGJEEDO.BNMEOMNFHGH;
		JMBBMBOMCKB = FAGMGGJEEDO.JMBBMBOMCKB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPJKPMPHGBD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KPJKPMPHGBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (CKIPCENFILC != FAGMGGJEEDO.CKIPCENFILC)
		{
			return false;
		}
		if (MJCJGJMKAGE != FAGMGGJEEDO.MJCJGJMKAGE)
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

	public uint KGGCAEPMFHB()
	{
		return 12543u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KPJKPMPHGBD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HADLJHNHFNC != 0)
			{
				HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
			}
			if (FAGMGGJEEDO.CKIPCENFILC != 0)
			{
				CKIPCENFILC = FAGMGGJEEDO.CKIPCENFILC;
			}
			if (FAGMGGJEEDO.MJCJGJMKAGE != OCAEPKKAOLL.NPHBDJKAFJC.HAFADLNOEFD.Row)
			{
				MJCJGJMKAGE = FAGMGGJEEDO.MJCJGJMKAGE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
