using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class EAGHEJKKEKI : IMessage<EAGHEJKKEKI>, IMessage, IEquatable<EAGHEJKKEKI>, IDeepCloneable<EAGHEJKKEKI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EAGHEJKKEKI> MMNJJHHIGGP = new MessageParser<EAGHEJKKEKI>(() => new EAGHEJKKEKI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EHCGKLIEPLN = 1;

	private static readonly FieldCodec<uint> BCMCCLANPEH = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> AMPCKOCHDEM = new RepeatedField<uint>();

	public const int DHDHFOJPMEH = 2;

	private static readonly FieldCodec<uint> ABCFJNCBIGJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CDOBEJLDIAM = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EAGHEJKKEKI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BingoReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> OGMDFKMFONP => AMPCKOCHDEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NIKAGLOABFC => CDOBEJLDIAM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAGHEJKKEKI(EAGHEJKKEKI FAGMGGJEEDO)
		: this()
	{
		AMPCKOCHDEM = FAGMGGJEEDO.AMPCKOCHDEM.Clone();
		CDOBEJLDIAM = FAGMGGJEEDO.CDOBEJLDIAM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EAGHEJKKEKI FAGMGGJEEDO)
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EAGHEJKKEKI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EAGHEJKKEKI FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAGHEJKKEKI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EAGHEJKKEKI Clone()
	{
		return new EAGHEJKKEKI(this);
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

	public uint KGGCAEPMFHB()
	{
		return 12446u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
}
