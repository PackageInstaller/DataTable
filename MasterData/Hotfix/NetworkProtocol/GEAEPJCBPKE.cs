using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GEAEPJCBPKE : IMessage<GEAEPJCBPKE>, IMessage, IEquatable<GEAEPJCBPKE>, IDeepCloneable<GEAEPJCBPKE>, IBufferMessage
{
	private static readonly MessageParser<GEAEPJCBPKE> MMNJJHHIGGP = new MessageParser<GEAEPJCBPKE>(() => new GEAEPJCBPKE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LHJBCCHLLHB = 1;

	private NMKOLJCEHFA OABFILPBLDD;

	public const int OOHHPNGMAJH = 2;

	private string EKCPKCLHPOP = "";

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GEAEPJCBPKE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMKOLJCEHFA BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public GEAEPJCBPKE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GEAEPJCBPKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (OCNCJAOJOKJ != FAGMGGJEEDO.OCNCJAOJOKJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BFNMHCFDELN != NMKOLJCEHFA.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		if (OCNCJAOJOKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OCNCJAOJOKJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEAEPJCBPKE(GEAEPJCBPKE FAGMGGJEEDO)
		: this()
	{
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		EKCPKCLHPOP = FAGMGGJEEDO.EKCPKCLHPOP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEAEPJCBPKE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GEAEPJCBPKE Clone()
	{
		return new GEAEPJCBPKE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BFNMHCFDELN != NMKOLJCEHFA.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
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
				BFNMHCFDELN = (NMKOLJCEHFA)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				OCNCJAOJOKJ = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GEAEPJCBPKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BFNMHCFDELN != NMKOLJCEHFA.None)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.OCNCJAOJOKJ.Length != 0)
			{
				OCNCJAOJOKJ = FAGMGGJEEDO.OCNCJAOJOKJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BFNMHCFDELN != NMKOLJCEHFA.None)
		{
			num ^= BFNMHCFDELN.GetHashCode();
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
