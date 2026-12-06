using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CBGMMBFHHAJ : IMessage<CBGMMBFHHAJ>, IMessage, IEquatable<CBGMMBFHHAJ>, IDeepCloneable<CBGMMBFHHAJ>, IBufferMessage
{
	private static readonly MessageParser<CBGMMBFHHAJ> MMNJJHHIGGP = new MessageParser<CBGMMBFHHAJ>(() => new CBGMMBFHHAJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EHEAOPCADNA = 1;

	private static readonly MapField<int, LPCHFKKMEOA>.Codec IGHNLBHHLGL = new MapField<int, LPCHFKKMEOA>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage(18u, LPCHFKKMEOA.IDHIIDONIOL), 10u);

	private readonly MapField<int, LPCHFKKMEOA> LAACGKKBKIB = new MapField<int, LPCHFKKMEOA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CBGMMBFHHAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(37);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<int, LPCHFKKMEOA> AEBOPNHKLJD => LAACGKKBKIB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CBGMMBFHHAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AEBOPNHKLJD.Equals(FAGMGGJEEDO.AEBOPNHKLJD))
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AEBOPNHKLJD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBGMMBFHHAJ Clone()
	{
		return new CBGMMBFHHAJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LAACGKKBKIB.WriteTo(ref PIDKCNDGKEF, IGHNLBHHLGL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBGMMBFHHAJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += LAACGKKBKIB.CalculateSize(IGHNLBHHLGL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBGMMBFHHAJ(CBGMMBFHHAJ FAGMGGJEEDO)
		: this()
	{
		LAACGKKBKIB = FAGMGGJEEDO.LAACGKKBKIB.Clone();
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
				LAACGKKBKIB.AddEntriesFrom(ref NJLELAOLJLP, IGHNLBHHLGL);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CBGMMBFHHAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LAACGKKBKIB.Add(FAGMGGJEEDO.LAACGKKBKIB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBGMMBFHHAJ()
	{
	}
}
