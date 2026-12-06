using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FJAALLCDJOJ : IMessage<FJAALLCDJOJ>, IMessage, IEquatable<FJAALLCDJOJ>, IDeepCloneable<FJAALLCDJOJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FJAALLCDJOJ> MMNJJHHIGGP = new MessageParser<FJAALLCDJOJ>(() => new FJAALLCDJOJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KOHPEHDDAKB = 1;

	private static readonly FieldCodec<DGNNDCPHAGO> GLCLJKIKEBK = FieldCodec.ForMessage(10u, DGNNDCPHAGO.IDHIIDONIOL);

	private readonly RepeatedField<DGNNDCPHAGO> JLEFJMKDBDL = new RepeatedField<DGNNDCPHAGO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FJAALLCDJOJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DGNNDCPHAGO> AFHGCNJJJEK => JLEFJMKDBDL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JLEFJMKDBDL.CalculateSize(GLCLJKIKEBK);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JLEFJMKDBDL.WriteTo(ref PIDKCNDGKEF, GLCLJKIKEBK);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				JLEFJMKDBDL.AddEntriesFrom(ref NJLELAOLJLP, GLCLJKIKEBK);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJAALLCDJOJ(FJAALLCDJOJ FAGMGGJEEDO)
		: this()
	{
		JLEFJMKDBDL = FAGMGGJEEDO.JLEFJMKDBDL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJAALLCDJOJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FJAALLCDJOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JLEFJMKDBDL.Add(FAGMGGJEEDO.JLEFJMKDBDL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJAALLCDJOJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FJAALLCDJOJ Clone()
	{
		return new FJAALLCDJOJ(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29293u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JLEFJMKDBDL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FJAALLCDJOJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JLEFJMKDBDL.Equals(FAGMGGJEEDO.JLEFJMKDBDL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
