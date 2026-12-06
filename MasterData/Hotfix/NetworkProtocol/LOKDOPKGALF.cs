using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LOKDOPKGALF : IMessage<LOKDOPKGALF>, IMessage, IEquatable<LOKDOPKGALF>, IDeepCloneable<LOKDOPKGALF>, IBufferMessage
{
	private static readonly MessageParser<LOKDOPKGALF> MMNJJHHIGGP = new MessageParser<LOKDOPKGALF>(() => new LOKDOPKGALF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HLBAODPAFKL = 1;

	private long BKCOGPJPJMM;

	public const int LKBJIOKHGDL = 2;

	private uint FEAGPJOMFEL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LOKDOPKGALF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(57);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PMBNHFBBLDJ
	{
		get
		{
			return BKCOGPJPJMM;
		}
		set
		{
			BKCOGPJPJMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OHNMMOEDKCL
	{
		get
		{
			return FEAGPJOMFEL;
		}
		set
		{
			FEAGPJOMFEL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOKDOPKGALF(LOKDOPKGALF FAGMGGJEEDO)
		: this()
	{
		BKCOGPJPJMM = FAGMGGJEEDO.BKCOGPJPJMM;
		FEAGPJOMFEL = FAGMGGJEEDO.FEAGPJOMFEL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PMBNHFBBLDJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PMBNHFBBLDJ);
		}
		if (OHNMMOEDKCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHNMMOEDKCL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LOKDOPKGALF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PMBNHFBBLDJ != FAGMGGJEEDO.PMBNHFBBLDJ)
		{
			return false;
		}
		if (OHNMMOEDKCL != FAGMGGJEEDO.OHNMMOEDKCL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PMBNHFBBLDJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(PMBNHFBBLDJ);
		}
		if (OHNMMOEDKCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OHNMMOEDKCL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				PMBNHFBBLDJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				OHNMMOEDKCL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LOKDOPKGALF()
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
	public void MergeFrom(LOKDOPKGALF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PMBNHFBBLDJ != 0L)
			{
				PMBNHFBBLDJ = FAGMGGJEEDO.PMBNHFBBLDJ;
			}
			if (FAGMGGJEEDO.OHNMMOEDKCL != 0)
			{
				OHNMMOEDKCL = FAGMGGJEEDO.OHNMMOEDKCL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LOKDOPKGALF Clone()
	{
		return new LOKDOPKGALF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LOKDOPKGALF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PMBNHFBBLDJ != 0L)
		{
			num ^= PMBNHFBBLDJ.GetHashCode();
		}
		if (OHNMMOEDKCL != 0)
		{
			num ^= OHNMMOEDKCL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
