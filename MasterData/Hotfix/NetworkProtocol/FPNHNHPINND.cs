using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FPNHNHPINND : IMessage<FPNHNHPINND>, IMessage, IEquatable<FPNHNHPINND>, IDeepCloneable<FPNHNHPINND>, IBufferMessage
{
	private static readonly MessageParser<FPNHNHPINND> MMNJJHHIGGP = new MessageParser<FPNHNHPINND>(() => new FPNHNHPINND());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OGHJBOHLNCG = 1;

	private static readonly MapField<ulong, GPBJKNLKBAN>.Codec CEPOLJDHBPB = new MapField<ulong, GPBJKNLKBAN>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, GPBJKNLKBAN.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, GPBJKNLKBAN> JLJLALJPCGA = new MapField<ulong, GPBJKNLKBAN>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FPNHNHPINND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, GPBJKNLKBAN> OEIMDNJLCCO => JLJLALJPCGA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPNHNHPINND Clone()
	{
		return new FPNHNHPINND(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JLJLALJPCGA.WriteTo(ref PIDKCNDGKEF, CEPOLJDHBPB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OEIMDNJLCCO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPNHNHPINND()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FPNHNHPINND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JLJLALJPCGA.Add(FAGMGGJEEDO.JLJLALJPCGA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += JLJLALJPCGA.CalculateSize(CEPOLJDHBPB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPNHNHPINND);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FPNHNHPINND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OEIMDNJLCCO.Equals(FAGMGGJEEDO.OEIMDNJLCCO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				JLJLALJPCGA.AddEntriesFrom(ref NJLELAOLJLP, CEPOLJDHBPB);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPNHNHPINND(FPNHNHPINND FAGMGGJEEDO)
		: this()
	{
		JLJLALJPCGA = FAGMGGJEEDO.JLJLALJPCGA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
