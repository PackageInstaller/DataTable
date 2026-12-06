using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LJBHBIOKLCB : IMessage<LJBHBIOKLCB>, IMessage, IEquatable<LJBHBIOKLCB>, IDeepCloneable<LJBHBIOKLCB>, IBufferMessage
{
	private static readonly MessageParser<LJBHBIOKLCB> MMNJJHHIGGP = new MessageParser<LJBHBIOKLCB>(() => new LJBHBIOKLCB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DPFGHPAJFBA = 1;

	private static readonly MapField<uint, MPIJAONDIEH>.Codec KNNKMCECNGH = new MapField<uint, MPIJAONDIEH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MPIJAONDIEH.IDHIIDONIOL), 10u);

	private readonly MapField<uint, MPIJAONDIEH> IFFEJMJHOCE = new MapField<uint, MPIJAONDIEH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LJBHBIOKLCB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, MPIJAONDIEH> MNJADJDMLBC => IFFEJMJHOCE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LJBHBIOKLCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MNJADJDMLBC.Equals(FAGMGGJEEDO.MNJADJDMLBC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJBHBIOKLCB);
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
				IFFEJMJHOCE.AddEntriesFrom(ref NJLELAOLJLP, KNNKMCECNGH);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LJBHBIOKLCB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LJBHBIOKLCB(LJBHBIOKLCB FAGMGGJEEDO)
		: this()
	{
		IFFEJMJHOCE = FAGMGGJEEDO.IFFEJMJHOCE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LJBHBIOKLCB Clone()
	{
		return new LJBHBIOKLCB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MNJADJDMLBC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IFFEJMJHOCE.WriteTo(ref PIDKCNDGKEF, KNNKMCECNGH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LJBHBIOKLCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IFFEJMJHOCE.Add(FAGMGGJEEDO.IFFEJMJHOCE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IFFEJMJHOCE.CalculateSize(KNNKMCECNGH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
