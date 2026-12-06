using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LIHOAHAFLIP : IMessage<LIHOAHAFLIP>, IMessage, IEquatable<LIHOAHAFLIP>, IDeepCloneable<LIHOAHAFLIP>, IBufferMessage
{
	private static readonly MessageParser<LIHOAHAFLIP> MMNJJHHIGGP = new MessageParser<LIHOAHAFLIP>(() => new LIHOAHAFLIP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AKNKCAAFDKP = 1;

	private static readonly MapField<uint, EBHLBJFPNDH>.Codec CGCEIDJBGNO = new MapField<uint, EBHLBJFPNDH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EBHLBJFPNDH.IDHIIDONIOL), 10u);

	private readonly MapField<uint, EBHLBJFPNDH> PKKPKJEJBBG = new MapField<uint, EBHLBJFPNDH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LIHOAHAFLIP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StoreReflection.Descriptor.MessageTypes.get_Item(9);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EBHLBJFPNDH> MENDCPIOPNP => PKKPKJEJBBG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LIHOAHAFLIP Clone()
	{
		return new LIHOAHAFLIP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		PKKPKJEJBBG.WriteTo(ref PIDKCNDGKEF, CGCEIDJBGNO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LIHOAHAFLIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PKKPKJEJBBG.Add(FAGMGGJEEDO.PKKPKJEJBBG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIHOAHAFLIP(LIHOAHAFLIP FAGMGGJEEDO)
		: this()
	{
		PKKPKJEJBBG = FAGMGGJEEDO.PKKPKJEJBBG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIHOAHAFLIP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MENDCPIOPNP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LIHOAHAFLIP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MENDCPIOPNP.Equals(FAGMGGJEEDO.MENDCPIOPNP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				PKKPKJEJBBG.AddEntriesFrom(ref NJLELAOLJLP, CGCEIDJBGNO);
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PKKPKJEJBBG.CalculateSize(CGCEIDJBGNO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LIHOAHAFLIP()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
