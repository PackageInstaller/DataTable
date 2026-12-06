using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PHMGPDPMNGG : IMessage<PHMGPDPMNGG>, IMessage, IEquatable<PHMGPDPMNGG>, IDeepCloneable<PHMGPDPMNGG>, IBufferMessage
{
	private static readonly MessageParser<PHMGPDPMNGG> MMNJJHHIGGP = new MessageParser<PHMGPDPMNGG>(() => new PHMGPDPMNGG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MCGPIMLLFFO = 1;

	private static readonly MapField<uint, BGCCKAECDFN>.Codec ECFNGNEPMJH = new MapField<uint, BGCCKAECDFN>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BGCCKAECDFN.IDHIIDONIOL), 10u);

	private readonly MapField<uint, BGCCKAECDFN> MLBEMOLBOGG = new MapField<uint, BGCCKAECDFN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PHMGPDPMNGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(13);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, BGCCKAECDFN> HGAFMAIFLHP => MLBEMOLBOGG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HGAFMAIFLHP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHMGPDPMNGG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHMGPDPMNGG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PHMGPDPMNGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MLBEMOLBOGG.Add(FAGMGGJEEDO.MLBEMOLBOGG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHMGPDPMNGG Clone()
	{
		return new PHMGPDPMNGG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MLBEMOLBOGG.CalculateSize(ECFNGNEPMJH);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHMGPDPMNGG(PHMGPDPMNGG FAGMGGJEEDO)
		: this()
	{
		MLBEMOLBOGG = FAGMGGJEEDO.MLBEMOLBOGG.Clone();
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
				MLBEMOLBOGG.AddEntriesFrom(ref NJLELAOLJLP, ECFNGNEPMJH);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PHMGPDPMNGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HGAFMAIFLHP.Equals(FAGMGGJEEDO.HGAFMAIFLHP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MLBEMOLBOGG.WriteTo(ref PIDKCNDGKEF, ECFNGNEPMJH);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
