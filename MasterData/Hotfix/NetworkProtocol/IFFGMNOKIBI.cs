using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IFFGMNOKIBI : IMessage<IFFGMNOKIBI>, IMessage, IEquatable<IFFGMNOKIBI>, IDeepCloneable<IFFGMNOKIBI>, IBufferMessage
{
	private static readonly MessageParser<IFFGMNOKIBI> MMNJJHHIGGP = new MessageParser<IFFGMNOKIBI>(() => new IFFGMNOKIBI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AABDMBJINAC = 1;

	private uint AHHEHLBBKCC;

	public const int HJEPPIFLFHM = 2;

	private uint PNDLPHKHEPD;

	public const int AICAKIJMKPK = 3;

	private uint FHDIIPPKCDD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IFFGMNOKIBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(58);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BPOLPJFNNCJ
	{
		get
		{
			return AHHEHLBBKCC;
		}
		set
		{
			AHHEHLBBKCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GJOKCGAFKPJ
	{
		get
		{
			return PNDLPHKHEPD;
		}
		set
		{
			PNDLPHKHEPD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ICDKCONJBMH
	{
		get
		{
			return FHDIIPPKCDD;
		}
		set
		{
			FHDIIPPKCDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFFGMNOKIBI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFFGMNOKIBI()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BPOLPJFNNCJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BPOLPJFNNCJ);
		}
		if (GJOKCGAFKPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GJOKCGAFKPJ);
		}
		if (ICDKCONJBMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ICDKCONJBMH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public IFFGMNOKIBI(IFFGMNOKIBI FAGMGGJEEDO)
		: this()
	{
		AHHEHLBBKCC = FAGMGGJEEDO.AHHEHLBBKCC;
		PNDLPHKHEPD = FAGMGGJEEDO.PNDLPHKHEPD;
		FHDIIPPKCDD = FAGMGGJEEDO.FHDIIPPKCDD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFFGMNOKIBI Clone()
	{
		return new IFFGMNOKIBI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IFFGMNOKIBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BPOLPJFNNCJ != 0)
			{
				BPOLPJFNNCJ = FAGMGGJEEDO.BPOLPJFNNCJ;
			}
			if (FAGMGGJEEDO.GJOKCGAFKPJ != 0)
			{
				GJOKCGAFKPJ = FAGMGGJEEDO.GJOKCGAFKPJ;
			}
			if (FAGMGGJEEDO.ICDKCONJBMH != 0)
			{
				ICDKCONJBMH = FAGMGGJEEDO.ICDKCONJBMH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BPOLPJFNNCJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPOLPJFNNCJ);
		}
		if (GJOKCGAFKPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJOKCGAFKPJ);
		}
		if (ICDKCONJBMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ICDKCONJBMH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				BPOLPJFNNCJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GJOKCGAFKPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				ICDKCONJBMH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BPOLPJFNNCJ != 0)
		{
			num ^= BPOLPJFNNCJ.GetHashCode();
		}
		if (GJOKCGAFKPJ != 0)
		{
			num ^= GJOKCGAFKPJ.GetHashCode();
		}
		if (ICDKCONJBMH != 0)
		{
			num ^= ICDKCONJBMH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public bool Equals(IFFGMNOKIBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BPOLPJFNNCJ != FAGMGGJEEDO.BPOLPJFNNCJ)
		{
			return false;
		}
		if (GJOKCGAFKPJ != FAGMGGJEEDO.GJOKCGAFKPJ)
		{
			return false;
		}
		if (ICDKCONJBMH != FAGMGGJEEDO.ICDKCONJBMH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
