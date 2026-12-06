using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EHDEGINAGIB : IMessage<EHDEGINAGIB>, IMessage, IEquatable<EHDEGINAGIB>, IDeepCloneable<EHDEGINAGIB>, IBufferMessage
{
	private static readonly MessageParser<EHDEGINAGIB> MMNJJHHIGGP = new MessageParser<EHDEGINAGIB>(() => new EHDEGINAGIB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OHPAHHNAPFA = 1;

	private static readonly FieldCodec<JAHFLAFPBBB> BPDAOKHGMDL = FieldCodec.ForMessage(10u, JAHFLAFPBBB.IDHIIDONIOL);

	private readonly RepeatedField<JAHFLAFPBBB> JLIJHAEAKIK = new RepeatedField<JAHFLAFPBBB>();

	public const int KHOOGHMJCLP = 2;

	private static readonly MapField<long, JAHFLAFPBBB>.Codec JJEJIBKOHBE = new MapField<long, JAHFLAFPBBB>.Codec(FieldCodec.ForInt64(8u, 0L), FieldCodec.ForMessage(18u, JAHFLAFPBBB.IDHIIDONIOL), 18u);

	private readonly MapField<long, JAHFLAFPBBB> EKLKMJIAOCI = new MapField<long, JAHFLAFPBBB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EHDEGINAGIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ChatReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JAHFLAFPBBB> KJMIGODKNEA => JLIJHAEAKIK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<long, JAHFLAFPBBB> JPDMBBLKAOK => EKLKMJIAOCI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHDEGINAGIB(EHDEGINAGIB FAGMGGJEEDO)
		: this()
	{
		JLIJHAEAKIK = FAGMGGJEEDO.JLIJHAEAKIK.Clone();
		EKLKMJIAOCI = FAGMGGJEEDO.EKLKMJIAOCI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EHDEGINAGIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JLIJHAEAKIK.Equals(FAGMGGJEEDO.JLIJHAEAKIK))
		{
			return false;
		}
		if (!JPDMBBLKAOK.Equals(FAGMGGJEEDO.JPDMBBLKAOK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHDEGINAGIB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EHDEGINAGIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JLIJHAEAKIK.Add(FAGMGGJEEDO.JLIJHAEAKIK);
			EKLKMJIAOCI.Add(FAGMGGJEEDO.EKLKMJIAOCI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += JLIJHAEAKIK.CalculateSize(BPDAOKHGMDL);
		num += EKLKMJIAOCI.CalculateSize(JJEJIBKOHBE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EHDEGINAGIB Clone()
	{
		return new EHDEGINAGIB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JLIJHAEAKIK.WriteTo(ref PIDKCNDGKEF, BPDAOKHGMDL);
		EKLKMJIAOCI.WriteTo(ref PIDKCNDGKEF, JJEJIBKOHBE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EHDEGINAGIB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 10u:
				JLIJHAEAKIK.AddEntriesFrom(ref NJLELAOLJLP, BPDAOKHGMDL);
				break;
			case 18u:
				EKLKMJIAOCI.AddEntriesFrom(ref NJLELAOLJLP, JJEJIBKOHBE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JLIJHAEAKIK.GetHashCode();
		num ^= JPDMBBLKAOK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
