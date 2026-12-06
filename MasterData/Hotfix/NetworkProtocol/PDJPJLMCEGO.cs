using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PDJPJLMCEGO : IMessage<PDJPJLMCEGO>, IMessage, IEquatable<PDJPJLMCEGO>, IDeepCloneable<PDJPJLMCEGO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PDJPJLMCEGO> MMNJJHHIGGP = new MessageParser<PDJPJLMCEGO>(() => new PDJPJLMCEGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HEJDNPFJAJD = 1;

	private static readonly FieldCodec<OLBLCLNJPFK> KDGDFGHDFGC = FieldCodec.ForMessage(10u, OLBLCLNJPFK.IDHIIDONIOL);

	private readonly RepeatedField<OLBLCLNJPFK> OMGJGEFHFGD = new RepeatedField<OLBLCLNJPFK>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PDJPJLMCEGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(41);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<OLBLCLNJPFK> BAAFFGEDLBK => OMGJGEFHFGD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OMGJGEFHFGD.WriteTo(ref PIDKCNDGKEF, KDGDFGHDFGC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PDJPJLMCEGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OMGJGEFHFGD.Add(FAGMGGJEEDO.OMGJGEFHFGD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDJPJLMCEGO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OMGJGEFHFGD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += OMGJGEFHFGD.CalculateSize(KDGDFGHDFGC);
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
	public bool Equals(PDJPJLMCEGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OMGJGEFHFGD.Equals(FAGMGGJEEDO.OMGJGEFHFGD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDJPJLMCEGO(PDJPJLMCEGO FAGMGGJEEDO)
		: this()
	{
		OMGJGEFHFGD = FAGMGGJEEDO.OMGJGEFHFGD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				OMGJGEFHFGD.AddEntriesFrom(ref NJLELAOLJLP, KDGDFGHDFGC);
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21939u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDJPJLMCEGO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDJPJLMCEGO Clone()
	{
		return new PDJPJLMCEGO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
