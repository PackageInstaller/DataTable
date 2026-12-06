using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NDDINPKCHDA : IMessage<NDDINPKCHDA>, IMessage, IEquatable<NDDINPKCHDA>, IDeepCloneable<NDDINPKCHDA>, IBufferMessage
{
	private static readonly MessageParser<NDDINPKCHDA> MMNJJHHIGGP = new MessageParser<NDDINPKCHDA>(() => new NDDINPKCHDA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGGOKEBMFA = 1;

	private static readonly FieldCodec<KBCDOBMMMBL> JEPEKLGOBAL = FieldCodec.ForMessage(10u, KBCDOBMMMBL.IDHIIDONIOL);

	private readonly RepeatedField<KBCDOBMMMBL> POICPELCKFO = new RepeatedField<KBCDOBMMMBL>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NDDINPKCHDA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KBCDOBMMMBL> EPFNNEOGOBN => POICPELCKFO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NDDINPKCHDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!POICPELCKFO.Equals(FAGMGGJEEDO.POICPELCKFO))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		POICPELCKFO.WriteTo(ref PIDKCNDGKEF, JEPEKLGOBAL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= POICPELCKFO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NDDINPKCHDA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			POICPELCKFO.Add(FAGMGGJEEDO.POICPELCKFO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDDINPKCHDA(NDDINPKCHDA FAGMGGJEEDO)
		: this()
	{
		POICPELCKFO = FAGMGGJEEDO.POICPELCKFO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				POICPELCKFO.AddEntriesFrom(ref NJLELAOLJLP, JEPEKLGOBAL);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDDINPKCHDA Clone()
	{
		return new NDDINPKCHDA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDDINPKCHDA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDDINPKCHDA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += POICPELCKFO.CalculateSize(JEPEKLGOBAL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
