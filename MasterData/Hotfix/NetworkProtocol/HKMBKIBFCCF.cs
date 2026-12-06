using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HKMBKIBFCCF : IMessage<HKMBKIBFCCF>, IMessage, IEquatable<HKMBKIBFCCF>, IDeepCloneable<HKMBKIBFCCF>, IBufferMessage
{
	private static readonly MessageParser<HKMBKIBFCCF> MMNJJHHIGGP = new MessageParser<HKMBKIBFCCF>(() => new HKMBKIBFCCF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFLDGAGHJKL = 1;

	private ulong MADLHENDHOI;

	public const int MKIENBNBLCF = 2;

	private ulong JBONGHFFIED;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HKMBKIBFCCF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MKAOHNMNKNB
	{
		get
		{
			return MADLHENDHOI;
		}
		set
		{
			MADLHENDHOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong CHFJPDJNOMC
	{
		get
		{
			return JBONGHFFIED;
		}
		set
		{
			JBONGHFFIED = value;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKMBKIBFCCF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HKMBKIBFCCF Clone()
	{
		return new HKMBKIBFCCF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HKMBKIBFCCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MKAOHNMNKNB != FAGMGGJEEDO.MKAOHNMNKNB)
		{
			return false;
		}
		if (CHFJPDJNOMC != FAGMGGJEEDO.CHFJPDJNOMC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HKMBKIBFCCF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MKAOHNMNKNB != 0L)
			{
				MKAOHNMNKNB = FAGMGGJEEDO.MKAOHNMNKNB;
			}
			if (FAGMGGJEEDO.CHFJPDJNOMC != 0L)
			{
				CHFJPDJNOMC = FAGMGGJEEDO.CHFJPDJNOMC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKMBKIBFCCF(HKMBKIBFCCF FAGMGGJEEDO)
		: this()
	{
		MADLHENDHOI = FAGMGGJEEDO.MADLHENDHOI;
		JBONGHFFIED = FAGMGGJEEDO.JBONGHFFIED;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MKAOHNMNKNB != 0L)
		{
			num ^= MKAOHNMNKNB.GetHashCode();
		}
		if (CHFJPDJNOMC != 0L)
		{
			num ^= CHFJPDJNOMC.GetHashCode();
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
				MKAOHNMNKNB = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				CHFJPDJNOMC = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MKAOHNMNKNB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MKAOHNMNKNB);
		}
		if (CHFJPDJNOMC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(CHFJPDJNOMC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HKMBKIBFCCF()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MKAOHNMNKNB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(MKAOHNMNKNB);
		}
		if (CHFJPDJNOMC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(CHFJPDJNOMC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
