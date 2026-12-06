using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PDIGOCPAIDE : IMessage<PDIGOCPAIDE>, IMessage, IEquatable<PDIGOCPAIDE>, IDeepCloneable<PDIGOCPAIDE>, IBufferMessage
{
	private static readonly MessageParser<PDIGOCPAIDE> MMNJJHHIGGP = new MessageParser<PDIGOCPAIDE>(() => new PDIGOCPAIDE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IIAFOLNPJLE = 1;

	private long DHCOECEBOOA;

	public const int MPEMJMLDCMC = 2;

	private static readonly FieldCodec<GCENHIFKCIF> JFFENANLLHA = FieldCodec.ForMessage(18u, GCENHIFKCIF.IDHIIDONIOL);

	private readonly RepeatedField<GCENHIFKCIF> PMCKPLIDMKN = new RepeatedField<GCENHIFKCIF>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PDIGOCPAIDE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GLNBLEOKKKC.AJBGJDMNCDO.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long NNABKFKCLGO
	{
		get
		{
			return DHCOECEBOOA;
		}
		set
		{
			DHCOECEBOOA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GCENHIFKCIF> BPAMDEBIHLO => PMCKPLIDMKN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDIGOCPAIDE(PDIGOCPAIDE FAGMGGJEEDO)
		: this()
	{
		DHCOECEBOOA = FAGMGGJEEDO.DHCOECEBOOA;
		PMCKPLIDMKN = FAGMGGJEEDO.PMCKPLIDMKN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (NNABKFKCLGO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(NNABKFKCLGO);
		}
		PMCKPLIDMKN.WriteTo(ref PIDKCNDGKEF, JFFENANLLHA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				NNABKFKCLGO = NJLELAOLJLP.ReadInt64();
				break;
			case 18u:
				PMCKPLIDMKN.AddEntriesFrom(ref NJLELAOLJLP, JFFENANLLHA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDIGOCPAIDE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PDIGOCPAIDE Clone()
	{
		return new PDIGOCPAIDE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NNABKFKCLGO != 0L)
		{
			num ^= NNABKFKCLGO.GetHashCode();
		}
		num ^= PMCKPLIDMKN.GetHashCode();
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
		if (NNABKFKCLGO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NNABKFKCLGO);
		}
		num += PMCKPLIDMKN.CalculateSize(JFFENANLLHA);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PDIGOCPAIDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NNABKFKCLGO != FAGMGGJEEDO.NNABKFKCLGO)
		{
			return false;
		}
		if (!PMCKPLIDMKN.Equals(FAGMGGJEEDO.PMCKPLIDMKN))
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
	public void MergeFrom(PDIGOCPAIDE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NNABKFKCLGO != 0L)
			{
				NNABKFKCLGO = FAGMGGJEEDO.NNABKFKCLGO;
			}
			PMCKPLIDMKN.Add(FAGMGGJEEDO.PMCKPLIDMKN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PDIGOCPAIDE()
	{
	}
}
