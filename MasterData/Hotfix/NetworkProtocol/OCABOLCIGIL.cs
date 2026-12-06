using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OCABOLCIGIL : IMessage<OCABOLCIGIL>, IMessage, IEquatable<OCABOLCIGIL>, IDeepCloneable<OCABOLCIGIL>, IBufferMessage
{
	private static readonly MessageParser<OCABOLCIGIL> MMNJJHHIGGP = new MessageParser<OCABOLCIGIL>(() => new OCABOLCIGIL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NHJDKFINDCD = 1;

	private static readonly FieldCodec<uint> ILLKNLOCILA = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> OCMJKBFJFMF = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OCABOLCIGIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FHLHKEINJIN => OCMJKBFJFMF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OCMJKBFJFMF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OCABOLCIGIL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OCABOLCIGIL Clone()
	{
		return new OCABOLCIGIL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OCABOLCIGIL(OCABOLCIGIL FAGMGGJEEDO)
		: this()
	{
		OCMJKBFJFMF = FAGMGGJEEDO.OCMJKBFJFMF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OCMJKBFJFMF.WriteTo(ref PIDKCNDGKEF, ILLKNLOCILA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OCABOLCIGIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OCMJKBFJFMF.Add(FAGMGGJEEDO.OCMJKBFJFMF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				OCMJKBFJFMF.AddEntriesFrom(ref NJLELAOLJLP, ILLKNLOCILA);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OCABOLCIGIL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += OCMJKBFJFMF.CalculateSize(ILLKNLOCILA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OCABOLCIGIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OCMJKBFJFMF.Equals(FAGMGGJEEDO.OCMJKBFJFMF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
