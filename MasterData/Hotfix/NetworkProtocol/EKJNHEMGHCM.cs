using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EKJNHEMGHCM : IMessage<EKJNHEMGHCM>, IMessage, IEquatable<EKJNHEMGHCM>, IDeepCloneable<EKJNHEMGHCM>, IBufferMessage
{
	private static readonly MessageParser<EKJNHEMGHCM> MMNJJHHIGGP = new MessageParser<EKJNHEMGHCM>(() => new EKJNHEMGHCM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DCPMGKFPCCM = 1;

	private uint ADBAKIBEEBH;

	public const int KKEDJCAKBMI = 2;

	private uint MGGDLPCHEAM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EKJNHEMGHCM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => CommandRoomReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BPBGGLJHHIO
	{
		get
		{
			return ADBAKIBEEBH;
		}
		set
		{
			ADBAKIBEEBH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JMOHKNGKKKH
	{
		get
		{
			return MGGDLPCHEAM;
		}
		set
		{
			MGGDLPCHEAM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKJNHEMGHCM(EKJNHEMGHCM FAGMGGJEEDO)
		: this()
	{
		ADBAKIBEEBH = FAGMGGJEEDO.ADBAKIBEEBH;
		MGGDLPCHEAM = FAGMGGJEEDO.MGGDLPCHEAM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EKJNHEMGHCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BPBGGLJHHIO != 0)
			{
				BPBGGLJHHIO = FAGMGGJEEDO.BPBGGLJHHIO;
			}
			if (FAGMGGJEEDO.JMOHKNGKKKH != 0)
			{
				JMOHKNGKKKH = FAGMGGJEEDO.JMOHKNGKKKH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BPBGGLJHHIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPBGGLJHHIO);
		}
		if (JMOHKNGKKKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMOHKNGKKKH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BPBGGLJHHIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BPBGGLJHHIO);
		}
		if (JMOHKNGKKKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JMOHKNGKKKH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKJNHEMGHCM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKJNHEMGHCM()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EKJNHEMGHCM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BPBGGLJHHIO != FAGMGGJEEDO.BPBGGLJHHIO)
		{
			return false;
		}
		if (JMOHKNGKKKH != FAGMGGJEEDO.JMOHKNGKKKH)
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
				BPBGGLJHHIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JMOHKNGKKKH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BPBGGLJHHIO != 0)
		{
			num ^= BPBGGLJHHIO.GetHashCode();
		}
		if (JMOHKNGKKKH != 0)
		{
			num ^= JMOHKNGKKKH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKJNHEMGHCM Clone()
	{
		return new EKJNHEMGHCM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
