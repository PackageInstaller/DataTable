using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IJMMPKPPIAB : IMessage<IJMMPKPPIAB>, IMessage, IEquatable<IJMMPKPPIAB>, IDeepCloneable<IJMMPKPPIAB>, IBufferMessage
{
	private static readonly MessageParser<IJMMPKPPIAB> MMNJJHHIGGP = new MessageParser<IJMMPKPPIAB>(() => new IJMMPKPPIAB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DHAJAFKEAON = 1;

	private uint OADGOLOAAEB;

	public const int LNMIOBGAPKE = 2;

	private uint IFNMIKPCGBO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IJMMPKPPIAB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KNMGKLKOKCP
	{
		get
		{
			return OADGOLOAAEB;
		}
		set
		{
			OADGOLOAAEB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ALEKNNPEHFI
	{
		get
		{
			return IFNMIKPCGBO;
		}
		set
		{
			IFNMIKPCGBO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IJMMPKPPIAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KNMGKLKOKCP != 0)
			{
				KNMGKLKOKCP = FAGMGGJEEDO.KNMGKLKOKCP;
			}
			if (FAGMGGJEEDO.ALEKNNPEHFI != 0)
			{
				ALEKNNPEHFI = FAGMGGJEEDO.ALEKNNPEHFI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJMMPKPPIAB(IJMMPKPPIAB FAGMGGJEEDO)
		: this()
	{
		OADGOLOAAEB = FAGMGGJEEDO.OADGOLOAAEB;
		IFNMIKPCGBO = FAGMGGJEEDO.IFNMIKPCGBO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KNMGKLKOKCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNMGKLKOKCP);
		}
		if (ALEKNNPEHFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ALEKNNPEHFI);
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
		return Equals(FAGMGGJEEDO as IJMMPKPPIAB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KNMGKLKOKCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KNMGKLKOKCP);
		}
		if (ALEKNNPEHFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ALEKNNPEHFI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJMMPKPPIAB()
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
	public override int GetHashCode()
	{
		int num = 1;
		if (KNMGKLKOKCP != 0)
		{
			num ^= KNMGKLKOKCP.GetHashCode();
		}
		if (ALEKNNPEHFI != 0)
		{
			num ^= ALEKNNPEHFI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IJMMPKPPIAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KNMGKLKOKCP != FAGMGGJEEDO.KNMGKLKOKCP)
		{
			return false;
		}
		if (ALEKNNPEHFI != FAGMGGJEEDO.ALEKNNPEHFI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJMMPKPPIAB Clone()
	{
		return new IJMMPKPPIAB(this);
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
				KNMGKLKOKCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ALEKNNPEHFI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
