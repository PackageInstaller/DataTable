using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OOLOPGGKGLC : IMessage<OOLOPGGKGLC>, IMessage, IEquatable<OOLOPGGKGLC>, IDeepCloneable<OOLOPGGKGLC>, IBufferMessage
{
	private static readonly MessageParser<OOLOPGGKGLC> MMNJJHHIGGP = new MessageParser<OOLOPGGKGLC>(() => new OOLOPGGKGLC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HMFBGAFEEAK = 1;

	private static readonly MapField<uint, KOPHNMLEBBA>.Codec NOIGGPPKNKP = new MapField<uint, KOPHNMLEBBA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KOPHNMLEBBA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, KOPHNMLEBBA> FIDPGKABFAP = new MapField<uint, KOPHNMLEBBA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OOLOPGGKGLC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KOPHNMLEBBA> DMCEFHHALJA => FIDPGKABFAP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOLOPGGKGLC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				FIDPGKABFAP.AddEntriesFrom(ref NJLELAOLJLP, NOIGGPPKNKP);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FIDPGKABFAP.WriteTo(ref PIDKCNDGKEF, NOIGGPPKNKP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOLOPGGKGLC Clone()
	{
		return new OOLOPGGKGLC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FIDPGKABFAP.CalculateSize(NOIGGPPKNKP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOLOPGGKGLC(OOLOPGGKGLC FAGMGGJEEDO)
		: this()
	{
		FIDPGKABFAP = FAGMGGJEEDO.FIDPGKABFAP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OOLOPGGKGLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DMCEFHHALJA.Equals(FAGMGGJEEDO.DMCEFHHALJA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DMCEFHHALJA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OOLOPGGKGLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FIDPGKABFAP.Add(FAGMGGJEEDO.FIDPGKABFAP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOLOPGGKGLC()
	{
	}
}
