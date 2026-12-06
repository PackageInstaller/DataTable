using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class HAKPMJJAHMB : IMessage<HAKPMJJAHMB>, IMessage, IEquatable<HAKPMJJAHMB>, IDeepCloneable<HAKPMJJAHMB>, IBufferMessage
{
	private static readonly MessageParser<HAKPMJJAHMB> MMNJJHHIGGP = new MessageParser<HAKPMJJAHMB>(() => new HAKPMJJAHMB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EHCGKLIEPLN = 1;

	private static readonly FieldCodec<uint> BCMCCLANPEH = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> AMPCKOCHDEM = new RepeatedField<uint>();

	public const int DHDHFOJPMEH = 2;

	private static readonly FieldCodec<uint> ABCFJNCBIGJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CDOBEJLDIAM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HAKPMJJAHMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BingoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OGMDFKMFONP => AMPCKOCHDEM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NIKAGLOABFC => CDOBEJLDIAM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
			case 10u:
				AMPCKOCHDEM.AddEntriesFrom(ref NJLELAOLJLP, BCMCCLANPEH);
				break;
			case 16u:
			case 18u:
				CDOBEJLDIAM.AddEntriesFrom(ref NJLELAOLJLP, ABCFJNCBIGJ);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAKPMJJAHMB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HAKPMJJAHMB(HAKPMJJAHMB FAGMGGJEEDO)
		: this()
	{
		AMPCKOCHDEM = FAGMGGJEEDO.AMPCKOCHDEM.Clone();
		CDOBEJLDIAM = FAGMGGJEEDO.CDOBEJLDIAM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AMPCKOCHDEM.GetHashCode();
		num ^= CDOBEJLDIAM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HAKPMJJAHMB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HAKPMJJAHMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AMPCKOCHDEM.Equals(FAGMGGJEEDO.AMPCKOCHDEM))
		{
			return false;
		}
		if (!CDOBEJLDIAM.Equals(FAGMGGJEEDO.CDOBEJLDIAM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HAKPMJJAHMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AMPCKOCHDEM.Add(FAGMGGJEEDO.AMPCKOCHDEM);
			CDOBEJLDIAM.Add(FAGMGGJEEDO.CDOBEJLDIAM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HAKPMJJAHMB Clone()
	{
		return new HAKPMJJAHMB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AMPCKOCHDEM.WriteTo(ref PIDKCNDGKEF, BCMCCLANPEH);
		CDOBEJLDIAM.WriteTo(ref PIDKCNDGKEF, ABCFJNCBIGJ);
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
		num += AMPCKOCHDEM.CalculateSize(BCMCCLANPEH);
		num += CDOBEJLDIAM.CalculateSize(ABCFJNCBIGJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
