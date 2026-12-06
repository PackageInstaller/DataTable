using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LBNKKPBIFKD : IMessage<LBNKKPBIFKD>, IMessage, IEquatable<LBNKKPBIFKD>, IDeepCloneable<LBNKKPBIFKD>, IBufferMessage
{
	private static readonly MessageParser<LBNKKPBIFKD> MMNJJHHIGGP = new MessageParser<LBNKKPBIFKD>(() => new LBNKKPBIFKD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EHNAKONEFOC = 1;

	private uint OKPBJOFNPLG;

	public const int FHAKFMPEAFK = 2;

	private string AOIBKPIFOBB = "";

	public const int IDDNPEIEHDO = 3;

	private ulong CMKHAPCDGJO;

	public const int OOHHPNGMAJH = 4;

	private string EKCPKCLHPOP = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LBNKKPBIFKD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChatChannelReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMLLHNECHED
	{
		get
		{
			return OKPBJOFNPLG;
		}
		set
		{
			OKPBJOFNPLG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ELMAKPBGKPE
	{
		get
		{
			return AOIBKPIFOBB;
		}
		set
		{
			AOIBKPIFOBB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JAKBEEPLLGA
	{
		get
		{
			return CMKHAPCDGJO;
		}
		set
		{
			CMKHAPCDGJO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string OCNCJAOJOKJ
	{
		get
		{
			return EKCPKCLHPOP;
		}
		set
		{
			EKCPKCLHPOP = ProtoPreconditions.CheckNotNull(value, "value");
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
				OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				ELMAKPBGKPE = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				JAKBEEPLLGA = NJLELAOLJLP.ReadUInt64();
				break;
			case 34u:
				OCNCJAOJOKJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMLLHNECHED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
		}
		if (ELMAKPBGKPE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(ELMAKPBGKPE);
		}
		if (JAKBEEPLLGA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(JAKBEEPLLGA);
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OCNCJAOJOKJ);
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
		return Equals(FAGMGGJEEDO as LBNKKPBIFKD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LBNKKPBIFKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
		{
			return false;
		}
		if (ELMAKPBGKPE != FAGMGGJEEDO.ELMAKPBGKPE)
		{
			return false;
		}
		if (JAKBEEPLLGA != FAGMGGJEEDO.JAKBEEPLLGA)
		{
			return false;
		}
		if (OCNCJAOJOKJ != FAGMGGJEEDO.OCNCJAOJOKJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBNKKPBIFKD Clone()
	{
		return new LBNKKPBIFKD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBNKKPBIFKD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LBNKKPBIFKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMLLHNECHED != 0)
			{
				OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
			}
			if (FAGMGGJEEDO.ELMAKPBGKPE.Length != 0)
			{
				ELMAKPBGKPE = FAGMGGJEEDO.ELMAKPBGKPE;
			}
			if (FAGMGGJEEDO.JAKBEEPLLGA != 0L)
			{
				JAKBEEPLLGA = FAGMGGJEEDO.JAKBEEPLLGA;
			}
			if (FAGMGGJEEDO.OCNCJAOJOKJ.Length != 0)
			{
				OCNCJAOJOKJ = FAGMGGJEEDO.OCNCJAOJOKJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LBNKKPBIFKD(LBNKKPBIFKD FAGMGGJEEDO)
		: this()
	{
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
		AOIBKPIFOBB = FAGMGGJEEDO.AOIBKPIFOBB;
		CMKHAPCDGJO = FAGMGGJEEDO.CMKHAPCDGJO;
		EKCPKCLHPOP = FAGMGGJEEDO.EKCPKCLHPOP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public int CalculateSize()
	{
		int num = 0;
		if (OMLLHNECHED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
		}
		if (ELMAKPBGKPE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ELMAKPBGKPE);
		}
		if (JAKBEEPLLGA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JAKBEEPLLGA);
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OCNCJAOJOKJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (OMLLHNECHED != 0)
		{
			num ^= OMLLHNECHED.GetHashCode();
		}
		if (ELMAKPBGKPE.Length != 0)
		{
			num ^= ELMAKPBGKPE.GetHashCode();
		}
		if (JAKBEEPLLGA != 0L)
		{
			num ^= JAKBEEPLLGA.GetHashCode();
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			num ^= OCNCJAOJOKJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
