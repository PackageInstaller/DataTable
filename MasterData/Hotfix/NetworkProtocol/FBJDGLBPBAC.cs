using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FBJDGLBPBAC : IMessage<FBJDGLBPBAC>, IMessage, IEquatable<FBJDGLBPBAC>, IDeepCloneable<FBJDGLBPBAC>, IBufferMessage
{
	private static readonly MessageParser<FBJDGLBPBAC> MMNJJHHIGGP = new MessageParser<FBJDGLBPBAC>(() => new FBJDGLBPBAC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int HKLGPGBBGEP = 2;

	private uint MJPGMLOANAB;

	public const int HJBJNINBLDH = 3;

	private ulong CKJADDOFCEI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FBJDGLBPBAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(36);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CDKIMPJAELO
	{
		get
		{
			return MJPGMLOANAB;
		}
		set
		{
			MJPGMLOANAB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong FFEKGHBPMJC
	{
		get
		{
			return CKJADDOFCEI;
		}
		set
		{
			CKJADDOFCEI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBJDGLBPBAC Clone()
	{
		return new FBJDGLBPBAC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBJDGLBPBAC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CDKIMPJAELO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FFEKGHBPMJC = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FBJDGLBPBAC(FBJDGLBPBAC FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MJPGMLOANAB = FAGMGGJEEDO.MJPGMLOANAB;
		CKJADDOFCEI = FAGMGGJEEDO.CKJADDOFCEI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FBJDGLBPBAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (CDKIMPJAELO != FAGMGGJEEDO.CDKIMPJAELO)
		{
			return false;
		}
		if (FFEKGHBPMJC != FAGMGGJEEDO.FFEKGHBPMJC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FBJDGLBPBAC()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (CDKIMPJAELO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDKIMPJAELO);
		}
		if (FFEKGHBPMJC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(FFEKGHBPMJC);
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
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (CDKIMPJAELO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CDKIMPJAELO);
		}
		if (FFEKGHBPMJC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(FFEKGHBPMJC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FBJDGLBPBAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.CDKIMPJAELO != 0)
			{
				CDKIMPJAELO = FAGMGGJEEDO.CDKIMPJAELO;
			}
			if (FAGMGGJEEDO.FFEKGHBPMJC != 0L)
			{
				FFEKGHBPMJC = FAGMGGJEEDO.FFEKGHBPMJC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (CDKIMPJAELO != 0)
		{
			num ^= CDKIMPJAELO.GetHashCode();
		}
		if (FFEKGHBPMJC != 0L)
		{
			num ^= FFEKGHBPMJC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
