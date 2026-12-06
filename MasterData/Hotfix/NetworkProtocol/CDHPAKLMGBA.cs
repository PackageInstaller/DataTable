using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CDHPAKLMGBA : IMessage<CDHPAKLMGBA>, IMessage, IEquatable<CDHPAKLMGBA>, IDeepCloneable<CDHPAKLMGBA>, IBufferMessage
{
	private static readonly MessageParser<CDHPAKLMGBA> MMNJJHHIGGP = new MessageParser<CDHPAKLMGBA>(() => new CDHPAKLMGBA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JBFLBAJNLCE = 1;

	private uint AKPECJKOCFM;

	public const int PDOMOGNOMGJ = 2;

	private uint EACDIIILGGL;

	public const int CFLDEFECDNE = 3;

	private uint CGMGGKHNBND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CDHPAKLMGBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(87);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CFOFLEGDLCJ
	{
		get
		{
			return AKPECJKOCFM;
		}
		set
		{
			AKPECJKOCFM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AEMDKCEOGNN
	{
		get
		{
			return EACDIIILGGL;
		}
		set
		{
			EACDIIILGGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ABEHCPCHJPL
	{
		get
		{
			return CGMGGKHNBND;
		}
		set
		{
			CGMGGKHNBND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CDHPAKLMGBA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CFOFLEGDLCJ != 0)
		{
			num ^= CFOFLEGDLCJ.GetHashCode();
		}
		if (AEMDKCEOGNN != 0)
		{
			num ^= AEMDKCEOGNN.GetHashCode();
		}
		if (ABEHCPCHJPL != 0)
		{
			num ^= ABEHCPCHJPL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CFOFLEGDLCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CFOFLEGDLCJ);
		}
		if (AEMDKCEOGNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AEMDKCEOGNN);
		}
		if (ABEHCPCHJPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ABEHCPCHJPL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDHPAKLMGBA()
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
	public int CalculateSize()
	{
		int num = 0;
		if (CFOFLEGDLCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CFOFLEGDLCJ);
		}
		if (AEMDKCEOGNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEMDKCEOGNN);
		}
		if (ABEHCPCHJPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABEHCPCHJPL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CDHPAKLMGBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CFOFLEGDLCJ != FAGMGGJEEDO.CFOFLEGDLCJ)
		{
			return false;
		}
		if (AEMDKCEOGNN != FAGMGGJEEDO.AEMDKCEOGNN)
		{
			return false;
		}
		if (ABEHCPCHJPL != FAGMGGJEEDO.ABEHCPCHJPL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				CFOFLEGDLCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AEMDKCEOGNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ABEHCPCHJPL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CDHPAKLMGBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CFOFLEGDLCJ != 0)
			{
				CFOFLEGDLCJ = FAGMGGJEEDO.CFOFLEGDLCJ;
			}
			if (FAGMGGJEEDO.AEMDKCEOGNN != 0)
			{
				AEMDKCEOGNN = FAGMGGJEEDO.AEMDKCEOGNN;
			}
			if (FAGMGGJEEDO.ABEHCPCHJPL != 0)
			{
				ABEHCPCHJPL = FAGMGGJEEDO.ABEHCPCHJPL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDHPAKLMGBA Clone()
	{
		return new CDHPAKLMGBA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDHPAKLMGBA(CDHPAKLMGBA FAGMGGJEEDO)
		: this()
	{
		AKPECJKOCFM = FAGMGGJEEDO.AKPECJKOCFM;
		EACDIIILGGL = FAGMGGJEEDO.EACDIIILGGL;
		CGMGGKHNBND = FAGMGGJEEDO.CGMGGKHNBND;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
