using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MFBEAGHDPJH : IMessage<MFBEAGHDPJH>, IMessage, IEquatable<MFBEAGHDPJH>, IDeepCloneable<MFBEAGHDPJH>, IBufferMessage
{
	private static readonly MessageParser<MFBEAGHDPJH> MMNJJHHIGGP = new MessageParser<MFBEAGHDPJH>(() => new MFBEAGHDPJH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FBMELGGHDHA = 2;

	private uint FLFOEKPLICD;

	public const int NKNMHLACOHC = 3;

	private uint AACEGJBIMID;

	public const int ACJOIOJCNFI = 4;

	private ulong OHHNPFCDMGA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MFBEAGHDPJH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JNMBCMFDCOD
	{
		get
		{
			return AACEGJBIMID;
		}
		set
		{
			AACEGJBIMID = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = value;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFBEAGHDPJH()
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
	public bool Equals(MFBEAGHDPJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (JNMBCMFDCOD != FAGMGGJEEDO.JNMBCMFDCOD)
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFBEAGHDPJH Clone()
	{
		return new MFBEAGHDPJH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFBEAGHDPJH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
		}
		if (JNMBCMFDCOD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JNMBCMFDCOD);
		}
		if (JINKPHMFNAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(JINKPHMFNAN);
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
			case 16u:
				PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JNMBCMFDCOD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JINKPHMFNAN = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		if (JNMBCMFDCOD != 0)
		{
			num ^= JNMBCMFDCOD.GetHashCode();
		}
		if (JINKPHMFNAN != 0L)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
		}
		if (JNMBCMFDCOD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JNMBCMFDCOD);
		}
		if (JINKPHMFNAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JINKPHMFNAN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFBEAGHDPJH(MFBEAGHDPJH FAGMGGJEEDO)
		: this()
	{
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		AACEGJBIMID = FAGMGGJEEDO.AACEGJBIMID;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MFBEAGHDPJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
			{
				PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
			}
			if (FAGMGGJEEDO.JNMBCMFDCOD != 0)
			{
				JNMBCMFDCOD = FAGMGGJEEDO.JNMBCMFDCOD;
			}
			if (FAGMGGJEEDO.JINKPHMFNAN != 0L)
			{
				JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
