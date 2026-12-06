using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KKNDKLKCAMN : IMessage<KKNDKLKCAMN>, IMessage, IEquatable<KKNDKLKCAMN>, IDeepCloneable<KKNDKLKCAMN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KKNDKLKCAMN> MMNJJHHIGGP = new MessageParser<KKNDKLKCAMN>(() => new KKNDKLKCAMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DLMPEAMKMBI = 1;

	private static readonly MapField<uint, EEMFKFAFAHK>.Codec EKBIJNFNLDN = new MapField<uint, EEMFKFAFAHK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, EEMFKFAFAHK.IDHIIDONIOL), 10u);

	private readonly MapField<uint, EEMFKFAFAHK> HLAMMMEAFEL = new MapField<uint, EEMFKFAFAHK>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KKNDKLKCAMN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StorageReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, EEMFKFAFAHK> KCLHKINCMAJ => HLAMMMEAFEL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HLAMMMEAFEL.CalculateSize(EKBIJNFNLDN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKNDKLKCAMN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KKNDKLKCAMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HLAMMMEAFEL.Add(FAGMGGJEEDO.HLAMMMEAFEL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public KKNDKLKCAMN(KKNDKLKCAMN FAGMGGJEEDO)
		: this()
	{
		HLAMMMEAFEL = FAGMGGJEEDO.HLAMMMEAFEL.Clone();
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
				HLAMMMEAFEL.AddEntriesFrom(ref NJLELAOLJLP, EKBIJNFNLDN);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KKNDKLKCAMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!KCLHKINCMAJ.Equals(FAGMGGJEEDO.KCLHKINCMAJ))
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
		HLAMMMEAFEL.WriteTo(ref PIDKCNDGKEF, EKBIJNFNLDN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKNDKLKCAMN Clone()
	{
		return new KKNDKLKCAMN(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11232u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= KCLHKINCMAJ.GetHashCode();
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
		return Equals(FAGMGGJEEDO as KKNDKLKCAMN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
