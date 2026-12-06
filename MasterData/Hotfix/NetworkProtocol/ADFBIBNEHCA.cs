using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ADFBIBNEHCA : IMessage<ADFBIBNEHCA>, IMessage, IEquatable<ADFBIBNEHCA>, IDeepCloneable<ADFBIBNEHCA>, IBufferMessage
{
	private static readonly MessageParser<ADFBIBNEHCA> MMNJJHHIGGP = new MessageParser<ADFBIBNEHCA>(() => new ADFBIBNEHCA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ECJFBHIPCCM = 1;

	private uint IONGFPCBNAC;

	public const int BDEKKFFNKEA = 2;

	private uint EFNAFNACBDD;

	public const int JLFKHBDAEOI = 3;

	private uint HMHCHPPPDOD;

	public const int LLCEPMNGMPE = 4;

	private bool PBEIMANNDBJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ADFBIBNEHCA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LFMMHPPNMOA
	{
		get
		{
			return IONGFPCBNAC;
		}
		set
		{
			IONGFPCBNAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FGGGIPGKKOL
	{
		get
		{
			return EFNAFNACBDD;
		}
		set
		{
			EFNAFNACBDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JLKAHDFNFPB
	{
		get
		{
			return HMHCHPPPDOD;
		}
		set
		{
			HMHCHPPPDOD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IFOEBHMMOFP
	{
		get
		{
			return PBEIMANNDBJ;
		}
		set
		{
			PBEIMANNDBJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LFMMHPPNMOA != 0)
		{
			num ^= LFMMHPPNMOA.GetHashCode();
		}
		if (FGGGIPGKKOL != 0)
		{
			num ^= FGGGIPGKKOL.GetHashCode();
		}
		if (JLKAHDFNFPB != 0)
		{
			num ^= JLKAHDFNFPB.GetHashCode();
		}
		if (IFOEBHMMOFP)
		{
			num ^= IFOEBHMMOFP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				LFMMHPPNMOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FGGGIPGKKOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JLKAHDFNFPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IFOEBHMMOFP = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADFBIBNEHCA()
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
	public int CalculateSize()
	{
		int num = 0;
		if (LFMMHPPNMOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFMMHPPNMOA);
		}
		if (FGGGIPGKKOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGGGIPGKKOL);
		}
		if (JLKAHDFNFPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JLKAHDFNFPB);
		}
		if (IFOEBHMMOFP)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADFBIBNEHCA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ADFBIBNEHCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LFMMHPPNMOA != FAGMGGJEEDO.LFMMHPPNMOA)
		{
			return false;
		}
		if (FGGGIPGKKOL != FAGMGGJEEDO.FGGGIPGKKOL)
		{
			return false;
		}
		if (JLKAHDFNFPB != FAGMGGJEEDO.JLKAHDFNFPB)
		{
			return false;
		}
		if (IFOEBHMMOFP != FAGMGGJEEDO.IFOEBHMMOFP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADFBIBNEHCA Clone()
	{
		return new ADFBIBNEHCA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ADFBIBNEHCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LFMMHPPNMOA != 0)
			{
				LFMMHPPNMOA = FAGMGGJEEDO.LFMMHPPNMOA;
			}
			if (FAGMGGJEEDO.FGGGIPGKKOL != 0)
			{
				FGGGIPGKKOL = FAGMGGJEEDO.FGGGIPGKKOL;
			}
			if (FAGMGGJEEDO.JLKAHDFNFPB != 0)
			{
				JLKAHDFNFPB = FAGMGGJEEDO.JLKAHDFNFPB;
			}
			if (FAGMGGJEEDO.IFOEBHMMOFP)
			{
				IFOEBHMMOFP = FAGMGGJEEDO.IFOEBHMMOFP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADFBIBNEHCA(ADFBIBNEHCA FAGMGGJEEDO)
		: this()
	{
		IONGFPCBNAC = FAGMGGJEEDO.IONGFPCBNAC;
		EFNAFNACBDD = FAGMGGJEEDO.EFNAFNACBDD;
		HMHCHPPPDOD = FAGMGGJEEDO.HMHCHPPPDOD;
		PBEIMANNDBJ = FAGMGGJEEDO.PBEIMANNDBJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LFMMHPPNMOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LFMMHPPNMOA);
		}
		if (FGGGIPGKKOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FGGGIPGKKOL);
		}
		if (JLKAHDFNFPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JLKAHDFNFPB);
		}
		if (IFOEBHMMOFP)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(IFOEBHMMOFP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
