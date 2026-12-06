using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LKIHNAKJBAM : IMessage<LKIHNAKJBAM>, IMessage, IEquatable<LKIHNAKJBAM>, IDeepCloneable<LKIHNAKJBAM>, IBufferMessage
{
	private static readonly MessageParser<LKIHNAKJBAM> MMNJJHHIGGP = new MessageParser<LKIHNAKJBAM>(() => new LKIHNAKJBAM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PCEDEEDJPEA = 1;

	private static readonly MapField<uint, PDCEJAFBIOG>.Codec IKOACDMOMBD = new MapField<uint, PDCEJAFBIOG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PDCEJAFBIOG.IDHIIDONIOL), 10u);

	private readonly MapField<uint, PDCEJAFBIOG> LIGLHBDNJLF = new MapField<uint, PDCEJAFBIOG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LKIHNAKJBAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, PDCEJAFBIOG> PDMJNELNEHN => LIGLHBDNJLF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LKIHNAKJBAM Clone()
	{
		return new LKIHNAKJBAM(this);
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
				LIGLHBDNJLF.AddEntriesFrom(ref NJLELAOLJLP, IKOACDMOMBD);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LKIHNAKJBAM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LIGLHBDNJLF.CalculateSize(IKOACDMOMBD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LKIHNAKJBAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LIGLHBDNJLF.Add(FAGMGGJEEDO.LIGLHBDNJLF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LKIHNAKJBAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PDMJNELNEHN.Equals(FAGMGGJEEDO.PDMJNELNEHN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LKIHNAKJBAM(LKIHNAKJBAM FAGMGGJEEDO)
		: this()
	{
		LIGLHBDNJLF = FAGMGGJEEDO.LIGLHBDNJLF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		return Equals(FAGMGGJEEDO as LKIHNAKJBAM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LIGLHBDNJLF.WriteTo(ref PIDKCNDGKEF, IKOACDMOMBD);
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
		num ^= PDMJNELNEHN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
