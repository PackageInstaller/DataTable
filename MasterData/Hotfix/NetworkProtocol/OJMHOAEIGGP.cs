using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OJMHOAEIGGP : IMessage<OJMHOAEIGGP>, IMessage, IEquatable<OJMHOAEIGGP>, IDeepCloneable<OJMHOAEIGGP>, IBufferMessage
{
	private static readonly MessageParser<OJMHOAEIGGP> MMNJJHHIGGP = new MessageParser<OJMHOAEIGGP>(() => new OJMHOAEIGGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JHLHDDBHILL = 3;

	private BCJHIPAHACF KGLLOKPPJNP;

	public const int IGIDLMCJPGK = 4;

	private uint KAFNPOMGOAN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OJMHOAEIGGP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BCJHIPAHACF JGCAHNDNPEB
	{
		get
		{
			return KGLLOKPPJNP;
		}
		set
		{
			KGLLOKPPJNP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OFNOEMPJMJD
	{
		get
		{
			return KAFNPOMGOAN;
		}
		set
		{
			KAFNPOMGOAN = value;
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
		return Equals(FAGMGGJEEDO as OJMHOAEIGGP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KGLLOKPPJNP != null)
		{
			num ^= JGCAHNDNPEB.GetHashCode();
		}
		if (OFNOEMPJMJD != 0)
		{
			num ^= OFNOEMPJMJD.GetHashCode();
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
		if (KGLLOKPPJNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JGCAHNDNPEB);
		}
		if (OFNOEMPJMJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OFNOEMPJMJD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMHOAEIGGP()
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
			case 26u:
				if (KGLLOKPPJNP == null)
				{
					JGCAHNDNPEB = new BCJHIPAHACF();
				}
				NJLELAOLJLP.ReadMessage(JGCAHNDNPEB);
				break;
			case 32u:
				OFNOEMPJMJD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJMHOAEIGGP(OJMHOAEIGGP FAGMGGJEEDO)
		: this()
	{
		KGLLOKPPJNP = ((FAGMGGJEEDO.KGLLOKPPJNP != null) ? FAGMGGJEEDO.KGLLOKPPJNP.Clone() : null);
		KAFNPOMGOAN = FAGMGGJEEDO.KAFNPOMGOAN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OJMHOAEIGGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JGCAHNDNPEB, FAGMGGJEEDO.JGCAHNDNPEB))
		{
			return false;
		}
		if (OFNOEMPJMJD != FAGMGGJEEDO.OFNOEMPJMJD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJMHOAEIGGP Clone()
	{
		return new OJMHOAEIGGP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KGLLOKPPJNP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JGCAHNDNPEB);
		}
		if (OFNOEMPJMJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OFNOEMPJMJD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OJMHOAEIGGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KGLLOKPPJNP != null)
		{
			if (KGLLOKPPJNP == null)
			{
				JGCAHNDNPEB = new BCJHIPAHACF();
			}
			JGCAHNDNPEB.MergeFrom(FAGMGGJEEDO.JGCAHNDNPEB);
		}
		if (FAGMGGJEEDO.OFNOEMPJMJD != 0)
		{
			OFNOEMPJMJD = FAGMGGJEEDO.OFNOEMPJMJD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
