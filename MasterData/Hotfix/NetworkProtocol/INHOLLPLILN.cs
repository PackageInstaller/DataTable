using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class INHOLLPLILN : IMessage<INHOLLPLILN>, IMessage, IEquatable<INHOLLPLILN>, IDeepCloneable<INHOLLPLILN>, IBufferMessage
{
	private static readonly MessageParser<INHOLLPLILN> MMNJJHHIGGP = new MessageParser<INHOLLPLILN>(() => new INHOLLPLILN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IEFJDFIPEJE = 1;

	private static readonly FieldCodec<MHMHPCFBAJL> CAMAIAFEJCJ = FieldCodec.ForMessage(10u, MHMHPCFBAJL.IDHIIDONIOL);

	private readonly RepeatedField<MHMHPCFBAJL> MIPHPFNMFPF = new RepeatedField<MHMHPCFBAJL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<INHOLLPLILN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MHMHPCFBAJL> LBPOADKAFHA => MIPHPFNMFPF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public INHOLLPLILN(INHOLLPLILN FAGMGGJEEDO)
		: this()
	{
		MIPHPFNMFPF = FAGMGGJEEDO.MIPHPFNMFPF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(INHOLLPLILN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MIPHPFNMFPF.Equals(FAGMGGJEEDO.MIPHPFNMFPF))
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				MIPHPFNMFPF.AddEntriesFrom(ref NJLELAOLJLP, CAMAIAFEJCJ);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public INHOLLPLILN Clone()
	{
		return new INHOLLPLILN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INHOLLPLILN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public INHOLLPLILN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(INHOLLPLILN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MIPHPFNMFPF.Add(FAGMGGJEEDO.MIPHPFNMFPF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MIPHPFNMFPF.WriteTo(ref PIDKCNDGKEF, CAMAIAFEJCJ);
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
		num += MIPHPFNMFPF.CalculateSize(CAMAIAFEJCJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MIPHPFNMFPF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
