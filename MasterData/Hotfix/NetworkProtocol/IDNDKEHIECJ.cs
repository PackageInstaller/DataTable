using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IDNDKEHIECJ : IMessage<IDNDKEHIECJ>, IMessage, IEquatable<IDNDKEHIECJ>, IDeepCloneable<IDNDKEHIECJ>, IBufferMessage
{
	private static readonly MessageParser<IDNDKEHIECJ> MMNJJHHIGGP = new MessageParser<IDNDKEHIECJ>(() => new IDNDKEHIECJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GFFKMDNFIBN = 1;

	private static readonly MapField<ulong, OIHDMGBIGKO>.Codec DMFMEALCAPE = new MapField<ulong, OIHDMGBIGKO>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, OIHDMGBIGKO.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, OIHDMGBIGKO> AILMACHBHLC = new MapField<ulong, OIHDMGBIGKO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IDNDKEHIECJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ManagerReflection.Descriptor.MessageTypes.get_Item(2);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<ulong, OIHDMGBIGKO> FDADICAIGDD => AILMACHBHLC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FDADICAIGDD.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += AILMACHBHLC.CalculateSize(DMFMEALCAPE);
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
				AILMACHBHLC.AddEntriesFrom(ref NJLELAOLJLP, DMFMEALCAPE);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IDNDKEHIECJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FDADICAIGDD.Equals(FAGMGGJEEDO.FDADICAIGDD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IDNDKEHIECJ Clone()
	{
		return new IDNDKEHIECJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IDNDKEHIECJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			AILMACHBHLC.Add(FAGMGGJEEDO.AILMACHBHLC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDNDKEHIECJ(IDNDKEHIECJ FAGMGGJEEDO)
		: this()
	{
		AILMACHBHLC = FAGMGGJEEDO.AILMACHBHLC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDNDKEHIECJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDNDKEHIECJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		AILMACHBHLC.WriteTo(ref PIDKCNDGKEF, DMFMEALCAPE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
