using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HIMPHJDOANO : IMessage<HIMPHJDOANO>, IMessage, IEquatable<HIMPHJDOANO>, IDeepCloneable<HIMPHJDOANO>, IBufferMessage
{
	private static readonly MessageParser<HIMPHJDOANO> MMNJJHHIGGP = new MessageParser<HIMPHJDOANO>(() => new HIMPHJDOANO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IPKIDIKABNI = 1;

	private ulong MMCKDOPMGAL;

	public const int JHHPGOLAKND = 2;

	private string CPAPOCJKHEC = "";

	public const int MKEBICELJOB = 3;

	private JPNJANBHAMF NLPHBCMCIKP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HIMPHJDOANO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(85);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EOCLLJOADCG
	{
		get
		{
			return MMCKDOPMGAL;
		}
		set
		{
			MMCKDOPMGAL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HIEIHIIIDAM
	{
		get
		{
			return CPAPOCJKHEC;
		}
		set
		{
			CPAPOCJKHEC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPNJANBHAMF MOMFBGBNCDD
	{
		get
		{
			return NLPHBCMCIKP;
		}
		set
		{
			NLPHBCMCIKP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HIMPHJDOANO Clone()
	{
		return new HIMPHJDOANO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HIMPHJDOANO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EOCLLJOADCG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EOCLLJOADCG);
		}
		if (HIEIHIIIDAM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(HIEIHIIIDAM);
		}
		if (MOMFBGBNCDD != JPNJANBHAMF.FriendChatNone)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)MOMFBGBNCDD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EOCLLJOADCG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EOCLLJOADCG);
		}
		if (HIEIHIIIDAM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HIEIHIIIDAM);
		}
		if (MOMFBGBNCDD != JPNJANBHAMF.FriendChatNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MOMFBGBNCDD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIMPHJDOANO(HIMPHJDOANO FAGMGGJEEDO)
		: this()
	{
		MMCKDOPMGAL = FAGMGGJEEDO.MMCKDOPMGAL;
		CPAPOCJKHEC = FAGMGGJEEDO.CPAPOCJKHEC;
		NLPHBCMCIKP = FAGMGGJEEDO.NLPHBCMCIKP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HIMPHJDOANO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EOCLLJOADCG != FAGMGGJEEDO.EOCLLJOADCG)
		{
			return false;
		}
		if (HIEIHIIIDAM != FAGMGGJEEDO.HIEIHIIIDAM)
		{
			return false;
		}
		if (MOMFBGBNCDD != FAGMGGJEEDO.MOMFBGBNCDD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				EOCLLJOADCG = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				HIEIHIIIDAM = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				MOMFBGBNCDD = (JPNJANBHAMF)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HIMPHJDOANO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EOCLLJOADCG != 0L)
			{
				EOCLLJOADCG = FAGMGGJEEDO.EOCLLJOADCG;
			}
			if (FAGMGGJEEDO.HIEIHIIIDAM.Length != 0)
			{
				HIEIHIIIDAM = FAGMGGJEEDO.HIEIHIIIDAM;
			}
			if (FAGMGGJEEDO.MOMFBGBNCDD != JPNJANBHAMF.FriendChatNone)
			{
				MOMFBGBNCDD = FAGMGGJEEDO.MOMFBGBNCDD;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIMPHJDOANO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EOCLLJOADCG != 0L)
		{
			num ^= EOCLLJOADCG.GetHashCode();
		}
		if (HIEIHIIIDAM.Length != 0)
		{
			num ^= HIEIHIIIDAM.GetHashCode();
		}
		if (MOMFBGBNCDD != JPNJANBHAMF.FriendChatNone)
		{
			num ^= MOMFBGBNCDD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
