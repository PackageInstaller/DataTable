using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AKJBPCLBIGH : IMessage<AKJBPCLBIGH>, IMessage, IEquatable<AKJBPCLBIGH>, IDeepCloneable<AKJBPCLBIGH>, IBufferMessage
{
	private static readonly MessageParser<AKJBPCLBIGH> MMNJJHHIGGP = new MessageParser<AKJBPCLBIGH>(() => new AKJBPCLBIGH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OELOJMBEAOP = 1;

	private static readonly FieldCodec<PKGAMGGALAG> MJIKNPCBLCN = FieldCodec.ForMessage(10u, PKGAMGGALAG.IDHIIDONIOL);

	private readonly RepeatedField<PKGAMGGALAG> OAEALIJCKOI = new RepeatedField<PKGAMGGALAG>();

	public const int KHOOGHMJCLP = 2;

	private static readonly MapField<ulong, PKGAMGGALAG>.Codec JJEJIBKOHBE = new MapField<ulong, PKGAMGGALAG>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, PKGAMGGALAG.IDHIIDONIOL), 18u);

	private readonly MapField<ulong, PKGAMGGALAG> EKLKMJIAOCI = new MapField<ulong, PKGAMGGALAG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AKJBPCLBIGH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChannelMessageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PKGAMGGALAG> KHFNKFFHFAL => OAEALIJCKOI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, PKGAMGGALAG> JPDMBBLKAOK => EKLKMJIAOCI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		OAEALIJCKOI.WriteTo(ref PIDKCNDGKEF, MJIKNPCBLCN);
		EKLKMJIAOCI.WriteTo(ref PIDKCNDGKEF, JJEJIBKOHBE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AKJBPCLBIGH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AKJBPCLBIGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			OAEALIJCKOI.Add(FAGMGGJEEDO.OAEALIJCKOI);
			EKLKMJIAOCI.Add(FAGMGGJEEDO.EKLKMJIAOCI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AKJBPCLBIGH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OAEALIJCKOI.Equals(FAGMGGJEEDO.OAEALIJCKOI))
		{
			return false;
		}
		if (!JPDMBBLKAOK.Equals(FAGMGGJEEDO.JPDMBBLKAOK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += OAEALIJCKOI.CalculateSize(MJIKNPCBLCN);
		num += EKLKMJIAOCI.CalculateSize(JJEJIBKOHBE);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OAEALIJCKOI.GetHashCode();
		num ^= JPDMBBLKAOK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKJBPCLBIGH Clone()
	{
		return new AKJBPCLBIGH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKJBPCLBIGH);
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
			case 10u:
				OAEALIJCKOI.AddEntriesFrom(ref NJLELAOLJLP, MJIKNPCBLCN);
				break;
			case 18u:
				EKLKMJIAOCI.AddEntriesFrom(ref NJLELAOLJLP, JJEJIBKOHBE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AKJBPCLBIGH(AKJBPCLBIGH FAGMGGJEEDO)
		: this()
	{
		OAEALIJCKOI = FAGMGGJEEDO.OAEALIJCKOI.Clone();
		EKLKMJIAOCI = FAGMGGJEEDO.EKLKMJIAOCI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
