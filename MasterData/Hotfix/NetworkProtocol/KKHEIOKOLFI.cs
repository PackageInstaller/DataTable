using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KKHEIOKOLFI : IMessage<KKHEIOKOLFI>, IMessage, IEquatable<KKHEIOKOLFI>, IDeepCloneable<KKHEIOKOLFI>, IBufferMessage
{
	private static readonly MessageParser<KKHEIOKOLFI> MMNJJHHIGGP = new MessageParser<KKHEIOKOLFI>(() => new KKHEIOKOLFI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGKFANLDBHM = 2;

	private uint CEGHDBIJHMO;

	public const int MFOCKEJGLFC = 1;

	private uint KPEDFJNNPMP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KKHEIOKOLFI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(26);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CPJHOLBBDFN
	{
		get
		{
			return CEGHDBIJHMO;
		}
		set
		{
			CEGHDBIJHMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FNECFFMCLPM
	{
		get
		{
			return KPEDFJNNPMP;
		}
		set
		{
			KPEDFJNNPMP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKHEIOKOLFI Clone()
	{
		return new KKHEIOKOLFI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CPJHOLBBDFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPJHOLBBDFN);
		}
		if (FNECFFMCLPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNECFFMCLPM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				FNECFFMCLPM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CPJHOLBBDFN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKHEIOKOLFI()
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
	public void MergeFrom(KKHEIOKOLFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CPJHOLBBDFN != 0)
			{
				CPJHOLBBDFN = FAGMGGJEEDO.CPJHOLBBDFN;
			}
			if (FAGMGGJEEDO.FNECFFMCLPM != 0)
			{
				FNECFFMCLPM = FAGMGGJEEDO.FNECFFMCLPM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKHEIOKOLFI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FNECFFMCLPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FNECFFMCLPM);
		}
		if (CPJHOLBBDFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CPJHOLBBDFN);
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
		if (CPJHOLBBDFN != 0)
		{
			num ^= CPJHOLBBDFN.GetHashCode();
		}
		if (FNECFFMCLPM != 0)
		{
			num ^= FNECFFMCLPM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKHEIOKOLFI(KKHEIOKOLFI FAGMGGJEEDO)
		: this()
	{
		CEGHDBIJHMO = FAGMGGJEEDO.CEGHDBIJHMO;
		KPEDFJNNPMP = FAGMGGJEEDO.KPEDFJNNPMP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KKHEIOKOLFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CPJHOLBBDFN != FAGMGGJEEDO.CPJHOLBBDFN)
		{
			return false;
		}
		if (FNECFFMCLPM != FAGMGGJEEDO.FNECFFMCLPM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
