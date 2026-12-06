using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DDOOKCBEAAO : IMessage<DDOOKCBEAAO>, IMessage, IEquatable<DDOOKCBEAAO>, IDeepCloneable<DDOOKCBEAAO>, IBufferMessage
{
	private static readonly MessageParser<DDOOKCBEAAO> MMNJJHHIGGP = new MessageParser<DDOOKCBEAAO>(() => new DDOOKCBEAAO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CLCNCIJILLL = 1;

	private static readonly FieldCodec<ulong> JAHDEKGOLIA = FieldCodec.ForUInt64(10u);

	private readonly RepeatedField<ulong> JAHCAJPGKKC = new RepeatedField<ulong>();

	public const int PMNJFJBCPOF = 2;

	private static readonly FieldCodec<uint> HAMLOEIKLOK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GMAEGAGBNEP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DDOOKCBEAAO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> CGEIPFNNNGC => JAHCAJPGKKC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GMNOFFPKLPG => GMAEGAGBNEP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDOOKCBEAAO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += JAHCAJPGKKC.CalculateSize(JAHDEKGOLIA);
		num += GMAEGAGBNEP.CalculateSize(HAMLOEIKLOK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DDOOKCBEAAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JAHCAJPGKKC.Add(FAGMGGJEEDO.JAHCAJPGKKC);
			GMAEGAGBNEP.Add(FAGMGGJEEDO.GMAEGAGBNEP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public bool Equals(DDOOKCBEAAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JAHCAJPGKKC.Equals(FAGMGGJEEDO.JAHCAJPGKKC))
		{
			return false;
		}
		if (!GMAEGAGBNEP.Equals(FAGMGGJEEDO.GMAEGAGBNEP))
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
			case 10u:
				JAHCAJPGKKC.AddEntriesFrom(ref NJLELAOLJLP, JAHDEKGOLIA);
				break;
			case 16u:
			case 18u:
				GMAEGAGBNEP.AddEntriesFrom(ref NJLELAOLJLP, HAMLOEIKLOK);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDOOKCBEAAO(DDOOKCBEAAO FAGMGGJEEDO)
		: this()
	{
		JAHCAJPGKKC = FAGMGGJEEDO.JAHCAJPGKKC.Clone();
		GMAEGAGBNEP = FAGMGGJEEDO.GMAEGAGBNEP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JAHCAJPGKKC.WriteTo(ref PIDKCNDGKEF, JAHDEKGOLIA);
		GMAEGAGBNEP.WriteTo(ref PIDKCNDGKEF, HAMLOEIKLOK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDOOKCBEAAO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JAHCAJPGKKC.GetHashCode();
		num ^= GMAEGAGBNEP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDOOKCBEAAO Clone()
	{
		return new DDOOKCBEAAO(this);
	}
}
